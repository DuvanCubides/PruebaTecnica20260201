using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.Identity
{
    public class TokenRequest
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}
