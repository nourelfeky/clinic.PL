using AutoMapper;
using clinic.BLL.ModelVM.Department;
using clinic.BLL.ModelVM.Doctor;
using clinic.BLL.ModelVM.Patient;
using clinic.DAL.Entities;

namespace clinic.BLL.mapper
{
    public class DomainProfile:Profile
    {
        public DomainProfile()
        {
            CreateMap<Department, DepartmentVM>().ReverseMap();
            CreateMap<Department, GetAllDepartmentVM>().ReverseMap();
            CreateMap<Department, CreateDepartmentVM>().ReverseMap();

            CreateMap<Doctor, DoctorVM>().ReverseMap();
            CreateMap<Doctor, GetAllDoctorVM>().ReverseMap();
            CreateMap<Doctor, CreateDoctorVM>().ReverseMap();
            //CreateMap<User, UserVm>().ReverseMap();
            //CreateMap<User, UserVm>()
            //        .ForMember(dest => dest.PostsBody,
            //                   opt => opt.MapFrom(src => src.Posts.Select(p => p.Body).ToList())).ReverseMap();
            CreateMap<Patient, IndexPatientVM>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src => src.Person.FirstName + " " + src.Person.LastName))
            .ForMember(dest => dest.Phone,
                opt => opt.MapFrom(src => src.Person.Phone));



            CreateMap<Patient, DeletePatientVM>()
           .ForMember(dest => dest.FullName,
               opt => opt.MapFrom(src => src.Person.FirstName + " " + src.Person.LastName));


            CreateMap<CreatePatientVM, Patient>().ReverseMap();
            CreateMap<EditPatientVM, Patient>().ReverseMap();
        }
        
    }
}
