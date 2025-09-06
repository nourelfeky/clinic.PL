using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clinic.DAL.Entities;
using Microsoft.AspNetCore.Http;

namespace clinic.BLL.ModelVM.Doctor
{
    public class CreateDoctorVM
    {
        public int Id { get; private set; }
        public string LicenseNumber { get; private set; }
        public string Specialization { get; private set; }
        public int YearsOfExperience { get; private set; }
        public IFormFile DoctorImg { get; set; }
        public virtual Person Person { get; set; } 
    }
}
