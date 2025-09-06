
namespace clinic.DAL.Repo.implementation
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly ClinicDbcontext Db;
        public DepartmentRepo(ClinicDbcontext Db)
        {
            this.Db = Db;
        }
        public bool Create(Department department)
        {
            try
            {
                var result = Db.Departments.Add(department);
                Db.SaveChanges();
                if (result.Entity.Id > 0)
                    return true;
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Deleted(int departmentId)
        {
            try
            {
                var result = Db.Departments.Where(a => a.Id == departmentId).FirstOrDefault();
                if (result != null)
                {
                    var r = result.ToggleStatus(result.DepartmentName);
                    if (r)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Edit(int DepartmentId, Department department)
        {
            try
            {
                var result = Db.Departments.Where(a => a.Id == DepartmentId).FirstOrDefault();
                if (result != null)
                {
                    var r = result.Update(department.Description,department.DepartmentName,result.ModifiedBy);
                    if (r)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department GetdepartmentById(int UserId)
        {
            try
            {
                var result = Db.Departments.Where(a => a.Id == UserId).FirstOrDefault();
                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Department> Getdepartments(Expression<Func<Department, bool>>? filter = null)
        {
            try
            {
                if (filter != null)
                {
                    var result = Db.Departments.Where(filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.Departments.ToList();
                    return result;

                }

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
