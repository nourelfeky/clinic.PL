
namespace clinic.DAL.Repo.implementation
{
    public class DoctorRepo : IDoctorRepo
    {
        private readonly ClinicDbcontext Db;
        public DoctorRepo(ClinicDbcontext Db)
        {
            this.Db = Db;
        }
        public bool Create(Doctor doctor)
        {
            try
            {
                var result = Db.Doctors.Add(doctor);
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

        public bool Deleted(int DoctorId)
        {
            try
            {
                var result = Db.Doctors.Where(a => a.Id == DoctorId).FirstOrDefault();
                if (result != null)
                {
                    var r = result.Person.ToggleStatus(result.Person.FirstName);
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

        public bool Edit(Doctor doctor)
        {
            try
            {
                var result = Db.Doctors.Where(a => a.Id == doctor.Id).FirstOrDefault();
                if (result != null)
                {
                    var r = result.Person.Update(doctor.Person.FirstName, doctor.Person.LastName, doctor.Person.NationalID, doctor.Person.Email,
                    doctor.Person.Phone, doctor.Person.Address, doctor.Person.Age, doctor.Person.BirthDate, doctor.Person.ModifiedBy);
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

        public Doctor GetDoctorById(int UserId)
        {
            try
            {
                var result = Db.Doctors.Where(a => a.Id == UserId).FirstOrDefault();
                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Doctor> GetDoctors(Expression<Func<Doctor, bool>>? filter = null)
        {
            try
            {
                if (filter != null)
                {
                    var result = Db.Doctors.Where(filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.Doctors.ToList();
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
