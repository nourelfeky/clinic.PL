
using System.Linq.Expressions;
using clinic.DAL.Entities;

namespace clinic.DAL.Repo.abstraction
{
    public interface IPatientRepo
    {
        bool Create(Patient patient);
        public bool Edit(Patient _patient, string updatedby = "system");
        List<Patient> GetPatient(Expression<Func<Patient, bool>>? filter = null);
        Patient GetPatientById(int PatientId);
        public bool Delete(Patient _patient, string Deletedby = "system");
        public List<Patient> GetAllPatients();
    }
}
