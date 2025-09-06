
using AutoMapper;
using clinic.BLL.ModelVM.Patient;
using clinic.DAL.Repo.abstraction;

namespace clinic.BLL.Service.abstraction
{
    public interface IPatientServicecs
    {
        public (bool success, string? errorMessage) Create(CreatePatientVM patientVM);

        public (bool success, string? errorMessage) Delete(int id);

        public (bool fail, string? errorMessage, List<IndexPatientVM>? patients) GetAll();

        public (bool success, string? errorMessage) Edit(EditPatientVM patientVM);
    }
}
