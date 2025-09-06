
using clinic.BLL.ModelVM.Department;

namespace clinic.BLL.Service.abstraction
{
    public interface IDepartmentService
    {
        (bool, string?) Create(CreateDepartmentVM department);
        (bool, string?, List<GetAllDepartmentVM>) GetAll();
        (bool, string?, DepartmentVM) GetDepartmentById(int id);
    }
}
