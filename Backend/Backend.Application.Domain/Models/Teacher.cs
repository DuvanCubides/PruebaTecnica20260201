using Backend.Application.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Domain.Models
{
    public class Teacher : Entity
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Speciality { get; set; }
        public virtual ICollection<Classe> Classes { get; set; }
        public Teacher(string name, string lastname, string email,string speciality)
        {
            Name = name;
            LastName = lastname;
            Email = email;
            Speciality = speciality;
        }
        public Teacher() { }
    }
}
