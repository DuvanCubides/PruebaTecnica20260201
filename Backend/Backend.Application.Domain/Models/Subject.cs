using Backend.Application.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Domain.Models
{
    public class Subject : Entity
    {
        public string Name { get; set; }
        public int Credits { get; set; }
        public virtual ICollection<Classe> Classes { get; set; }
        public Subject (string name, int credits)
        {
            Name = name;
            Credits = credits;
        }
        public Subject() { }
    }
}
