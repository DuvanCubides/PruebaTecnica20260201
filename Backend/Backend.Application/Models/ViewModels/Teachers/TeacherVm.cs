using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.ViewModels.Teachers
{
    public class TeacherVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Speciality { get; set; }
    }
}
