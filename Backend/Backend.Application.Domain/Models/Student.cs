using Backend.Application.Domain.Models.Common;
using Backend.Application.Domain.Models.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Domain.Models
{
    public class Student: Entity
    {
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<Classroom> Classrooms { get; set; }
        public Student() { }

    }
}
