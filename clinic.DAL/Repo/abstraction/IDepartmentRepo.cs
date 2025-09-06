
namespace clinic.DAL.Repo.abstraction
{
    public interface IDepartmentRepo
    {
        bool Create(Department department);
        bool Edit(int departmentId,Department department);
        List<Department> Getdepartments(Expression<Func<Department, bool>>? filter = null);
        Department GetdepartmentById(int DoctorId);
        bool Deleted(int DoctorId);
    }
}
