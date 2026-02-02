using Backend.Application.Contracts;
using Backend.Application.Models.Identity;
using Backend.Infraestructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Backend.Application.Domain.Models.Identity;
using Backend.Application.Domain.Models;

namespace Backend.Infraestructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JWTSettings _jwtSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UniversityDbContext _context;
        private readonly TokenValidationParameters _tokenValidationParameters;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOptions<JWTSettings> jwtSettings,
            UniversityDbContext context,
            IHttpContextAccessor httpContextAccessor,
            TokenValidationParameters tokenValidationParameters
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettings = jwtSettings.Value;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _tokenValidationParameters = tokenValidationParameters;
        }
        public async Task<AuthResponse> Login(AuthRequest request)
        {
            var verifiUser = _context.Users.Where(x => x.Email == request.Email).FirstOrDefault();

            if (verifiUser == null)
                throw new Exception("Authentication Error");

            if (!verifiUser.IsActive)
                throw new Exception("Inactive user");

            var validPassword = await _userManager.CheckPasswordAsync(verifiUser, request.Password);

            if (!validPassword)
                throw new Exception("Invalid credentials");

            var token = await GenerateToken(verifiUser);
            var roles = await _userManager.GetRolesAsync(verifiUser);



            var authReponse = new AuthResponse
            {
                UserId = verifiUser.Id,
                Token = token.Item1,
                RefreshToken = token.Item2,
                Email = verifiUser.Email,
                Name = verifiUser.Name,
                Roles = roles.ToList()
            };
            return authReponse;
        }

        private async Task<Tuple<string, string>> GenerateToken(ApplicationUser user)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwtSettings.Key));

            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = new List<Claim>();
            foreach (var role in roles)
                roleClaims.Add(new Claim(ClaimTypes.Role, role));

            var claimsIdentity = new[]
            {
                new Claim("Id", user.Id),
                new Claim("UserName", user.UserName),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }
            .Union(userClaims)
            .Union(roleClaims);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                    claimsIdentity
                ),
                Expires = DateTime.UtcNow.Add(_jwtSettings.ExpireTime),
                SigningCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature)
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = jwtTokenHandler.WriteToken(token);

            var refreshToken = new RefreshToken
            {
                JwtId = token.Id,
                IsUsed = false,
                IsRevoked = false,
                UserId = user.Id,
                CreatedDate = DateTime.UtcNow,
                ExpireDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDurationInDays),
                Token = $"{GenerateRandomTokenCharacters(_jwtSettings.RefreshTokenCharacterLenght)}{Guid.NewGuid()}"
            };

            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();

            return new Tuple<string, string>(jwtToken, refreshToken.Token);
        }

        private string GenerateRandomTokenCharacters(int lenght)
        {
            var random = new Random();
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, lenght)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<AuthResponse> RefreshToken(TokenRequest request)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var tokenValidationParamsClone = _tokenValidationParameters.Clone();
            tokenValidationParamsClone.ValidateLifetime = false;

            try
            {
                var tokenVerification = jwtTokenHandler.ValidateToken(
                    request.Token,
                    tokenValidationParamsClone,
                    out var validatedToken);

                if (validatedToken is JwtSecurityToken jwtSecurityToken)
                {
                    var result = jwtSecurityToken.Header.Alg.Equals(
                        SecurityAlgorithms.HmacSha256,
                        StringComparison.InvariantCultureIgnoreCase);

                    if (result == false)
                        throw new Exception($"Token have encryption errors");
                }

                var utcExpiryDate = long.Parse(tokenVerification.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp).Value);
                var expiryDate = UnixTimeStampToDateTime(utcExpiryDate);


                var storedToken = await _context.RefreshTokens!.FirstOrDefaultAsync(t => t.Token == request.RefreshToken);
                if (storedToken is null)
                    throw new Exception($"Token not found");

                if (storedToken.IsUsed)
                    throw new Exception($"Token already used");

                if (storedToken.IsRevoked)
                    throw new Exception($"Token is revoked");

                var jti = tokenVerification.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti).Value;
                if (storedToken.JwtId != jti)
                    throw new Exception($"Invalid token");

                if (storedToken.ExpireDate < DateTime.UtcNow)
                    throw new Exception($"RefreshToken is expired");

                storedToken.IsUsed = true;
                _context.RefreshTokens!.Update(storedToken);
                await _context.SaveChangesAsync();

                var user = await _userManager.FindByIdAsync(storedToken.UserId);
                var token = await GenerateToken(user);
                var roles = await _userManager.GetRolesAsync(user);

                return new AuthResponse
                {
                    UserId = user.Id,
                    Token = token.Item1,
                    RefreshToken = token.Item2,
                    Email = user.Email,
                    Name = user.Name,
                    Roles = roles.ToList()
                };
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Lifetime validation failed. The token is expired"))
                    throw new Exception($"Token expired, try login again");
                else
                    throw new Exception(string.IsNullOrEmpty(ex.Message) ? $"Token have errors, try login again" : ex.Message);
            }
        }

        public async Task<AuthResponse> SignIn(RegistrationRequest request)
        {
            var existingEmail = await _userManager.FindByEmailAsync(request.Email);
            if (existingEmail != null)
                throw new Exception($"An account with email {request.Email} already exists");

            var user = new ApplicationUser
            {
                Name = request.Name,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                throw new Exception($"An error occured during user creation for user {request.Email}");

            var student = new Student
            {
                UserId = user.Id
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var token = await GenerateToken(user);

            await _userManager.AddToRoleAsync(user, "student");


            return new AuthResponse
            {
                UserId = user.Id,
                Email = user.Email,
                Name = user.Name,
                Token = token.Item1,
                RefreshToken = token.Item2
            };

            throw new Exception($"{result.Errors}");
        }

        public (string, Guid)? ValidateToken(string token)
        {
            if (token == null)
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Key);
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var userId = Guid.Parse(jwtToken.Claims.First(x => x.Type == "Id").Value);
                var user = jwtToken.Claims.First(x => x.Type == "UserName").Value.ToString();

                return (user, userId);
            }
            catch
            {
                return null;
            }
        }
        private DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            var dateTimeVal = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTimeVal = dateTimeVal.AddSeconds(unixTimeStamp).ToUniversalTime();
            return dateTimeVal;
        }
    }
}
