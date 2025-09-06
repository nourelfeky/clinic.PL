
using Microsoft.AspNetCore.Http;

namespace clinic.BLL.ModelVM.Department
{
    public class CreateDepartmentVM
    {
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public IFormFile DepartmentImg { get; set; }
    }
}
