using AutoMapper;
using Backend.Application.Domain.Models;
using Backend.Application.Models.ViewModels.Classes;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Subjects;
using Backend.Application.Models.ViewModels.Teachers;


namespace Backend.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            var @types = new Dictionary<Type, Type>
            {
                {typeof(Teacher), typeof(TeacherVm) },
                {typeof(Subject), typeof(SubjectVm) },


            };

            #region Queries
            RegisterQueryMapings(@types);
            CreateMap<Classe, ClasseVm>()
                        .ForMember(d => d.TeacherName, o => o.MapFrom(s => $"{s.Teacher.Name} {s.Teacher.LastName}"))
                        .ForMember(d => d.SubjectName, o => o.MapFrom(s => s.Subject.Name));
            CreateMap<Classroom, ClassroomVm>()
                        .ForMember(d => d.TeacherName, o => o.MapFrom(s => $"{s.Class.Teacher.Name} {s.Class.Teacher.LastName}"))
                        .ForMember(d => d.SubjectName, o => o.MapFrom(s => s.Class.Subject.Name))
                        .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.User.Name} {s.Student.User.LastName}"));


            #endregion

            #region Commands
            RegisterCommandMapings(@types);
            #endregion
        }

        private void RegisterQueryMapings(Dictionary<Type, Type> @types)
        {
            foreach (var @type in @types)
                CreateMap(@type.Key, type.Value);
        }

        private void RegisterCommandMapings(Dictionary<Type, Type> @types)
        {
            foreach (var @type in @types)
                CreateMap(@type.Value, type.Key);
        }
    }
}
