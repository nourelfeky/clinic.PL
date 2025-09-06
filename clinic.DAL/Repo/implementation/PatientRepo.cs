
using clinic.DAL.Entities;

namespace clinic.DAL.Repo.implementation
{
    public class PatientRepo
    {
        private readonly ClinicDbcontext Db;
        public PatientRepo(ClinicDbcontext Db)
        {
            this.Db = Db;
        }
        public bool Create(Patient patient)
        {
            try
            {
                var result = Db.Patients.Add(patient);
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

        public bool Delete(Patient _patient, string Deletedby = "system")
        {
            if (_patient == null) return false;
            Db.Patients.Remove(_patient);
            if (_patient.Person.ToggleStatus(Deletedby))
            {
                return Db.SaveChanges() > 0;
            }
            return false;
        }

        public bool Edit(Patient _patient, string updatedby = "system")
        {

            var found = Db.Patients.FirstOrDefault(s => s.Id == _patient.Id);
            if (found == null) throw new ArgumentNullException(nameof(_patient));
            if (found.Person.Update(_patient.Person.FirstName, _patient.Person.LastName, _patient.Person.NationalID, _patient.Person.Email,
                    _patient.Person.Phone, _patient.Person.Address, _patient.Person.Age, _patient.Person.BirthDate, _patient.Person.ModifiedBy))
            {
                return Db.SaveChanges() > 0;
            }
            return false;
        }

        public Patient GetPatientById(int patientId)
        {
            try
            {
                var result = Db.Patients.Where(a => a.Id == patientId).FirstOrDefault();
                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Patient> GetDoctors(Expression<Func<Patient, bool>>? filter = null)
        {
            try
            {
                if (filter != null)
                {
                    var result = Db.Patients.Where(filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.Patients.ToList();
                    return result;

                }

            }
            catch (Exception)
            {
                throw;
            }
        }



        public List<Patient> GetAllPatients()
        {
            var found = Db.Patients.ToList();
            if (found == null) throw new ArgumentNullException();
            return found;

        }
    }
}