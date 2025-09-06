using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinic.BLL.ModelVM.Patient
{
    public class EditPatientVM :CreatePatientVM
    {
        public int Id { get; set; }
        //public int PersonId { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
