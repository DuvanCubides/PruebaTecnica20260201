using Backend.Application.Domain.Models;
using Backend.Application.Domain.Models.Identity;
using Backend.Application.Domain.Models.Seeder;
using Backend.Infraestructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Infraestructure.Seeder
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<UniversityDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var seedData = JsonConvert.DeserializeObject<SeedData>(
                await File.ReadAllTextAsync("seed.json")
            );

            foreach (var roleName in seedData.Roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminEmail = seedData.Admin.Email;
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    Name = seedData.Admin.Name,
                    Email = seedData.Admin.Email,
                    UserName = seedData.Admin.Email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, seedData.Admin.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "admin");
                }
            }

            foreach (var subjectSeed in seedData.Subjects)
            {
                var exists = await context.Subjects
                    .AnyAsync(s => s.Name == subjectSeed.Name && s.IsActive);

                if (!exists)
                {
                    context.Subjects.Add(new Subject
                    {
                        Name = subjectSeed.Name,
                        Credits = subjectSeed.Credits
                    });
                }
            }

            await context.SaveChangesAsync();

            foreach (var teacherSeed in seedData.Teachers)
            {
                var exists = await context.Teachers
                    .AnyAsync(t => t.Email == teacherSeed.Email && t.IsActive);

                if (!exists)
                {
                    context.Teachers.Add(new Teacher
                    {
                        Name = teacherSeed.Name,
                        LastName = teacherSeed.LastName,
                        Email = teacherSeed.Email,
                        Speciality = teacherSeed.Speciality
                    });
                }
            }

            await context.SaveChangesAsync();

            foreach (var teacherSeed in seedData.Teachers)
            {
                var teacher = await context.Teachers
                    .FirstAsync(t => t.Email == teacherSeed.Email && t.IsActive);

                foreach (var subjectName in teacherSeed.Subjects)
                {
                    var subject = await context.Subjects
                        .FirstAsync(s => s.Name == subjectName && s.IsActive);

                    bool classExists = await context.Classes.AnyAsync(c =>
                        c.TeacherId == teacher.Id &&
                        c.SubjectId == subject.Id &&
                        c.IsActive
                    );

                    if (!classExists)
                    {
                        context.Classes.Add(new Classe
                        {
                            TeacherId = teacher.Id,
                            SubjectId = subject.Id
                        });
                    }
                }
            }
            await context.SaveChangesAsync();
        }
    }
}
