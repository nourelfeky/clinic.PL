
namespace clinic.DAL.Repo.abstraction
{
    public interface IDoctorRepo
    {
        bool Create(Doctor doctor);
        bool Edit(Doctor user);
        List<Doctor> GetDoctors(Expression<Func<Doctor, bool>>? filter = null);
        Doctor GetDoctorById(int DoctorId);
        bool Deleted(int DoctorId);
    }
}
