using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.ViewModels.Classrooms
{
    public class ClassroomVm
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string SubjectName { get; set; }
        public string TeacherName { get; set; }
    }
}
