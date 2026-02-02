using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Domain.Models.Seeder
{
    public class SeedData
    {
        public List<string> Roles { get; set; }
        public AdminData Admin { get; set; }
        public List<SubjectSeed> Subjects { get; set; }
        public List<TeacherSeed> Teachers { get; set; }

    }

    public class TeacherSeed
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Speciality { get; set; }
        public List<string> Subjects { get; set; }
    }
    public class SubjectSeed
    {
        public string Name { get; set; }
        public int Credits { get; set; }
    }
}
