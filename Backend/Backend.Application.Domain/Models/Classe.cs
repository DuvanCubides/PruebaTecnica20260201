using Backend.Application.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Domain.Models
{
    public class Classe : Entity
    {
        public int TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public int SubjectId { get; set; }
        public virtual Subject Subject { get; set; }
        public virtual ICollection<Classroom> Classrooms { get; set; }

        public Classe(int teacherId, int subjectId)
        {
            TeacherId = teacherId;
            SubjectId = subjectId;
        }
        public Classe() { }
    }
}
