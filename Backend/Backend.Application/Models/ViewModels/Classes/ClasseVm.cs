using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.ViewModels.Classes
{
    public class ClasseVm
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
    }
}
