using Backend.Application.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Domain.Models
{
    public class Classroom : Entity
    {
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }
        public int ClassId { get; set; }
        public virtual Classe Class { get; set; }
        public Classroom(int studentId, int classId)
        {
            StudentId = studentId;
            ClassId = classId;
        }
        public Classroom() { }

    }
}
