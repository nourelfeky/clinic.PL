using AutoMapper;
using clinic.BLL.Helper;
using clinic.BLL.ModelVM.Department;
using clinic.DAL.Entities;
using clinic.DAL.Repo.abstraction;
using clinic.DAL.Repo.implementation;

namespace clinic.BLL.Service.implementation
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo departmentRepo;
        private readonly IMapper mapper;

        public DepartmentService(IMapper mapper, IDepartmentRepo userRepo)
        {
            this.departmentRepo = userRepo;
            this.mapper = mapper;
        }
        public (bool, string?) Create(CreateDepartmentVM department)
        {
            try
            {
                var imagePath = Upload.UploadFile("files", department.DepartmentImg);
                var mapper = new Department(department.DepartmentName,department.Description, imagePath);
                var result = departmentRepo.Create(mapper);
                if (result)
                    return (false, null);

                return (true, "Failed to create user");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<GetAllDepartmentVM>) GetAll()
        {
            try
            {
                var result = departmentRepo.Getdepartments();
                var users = mapper.Map<List<GetAllDepartmentVM>>(result);
                return (false, null, users);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool, string?, DepartmentVM) GetDepartmentById(int id)
        {
            try
            {
                var result = departmentRepo.GetdepartmentById(id);
                var mapp = mapper.Map<DepartmentVM>(result);
                return (false, null, mapp);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}

