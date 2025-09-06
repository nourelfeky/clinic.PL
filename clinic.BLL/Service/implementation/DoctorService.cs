
using AutoMapper;
using clinic.BLL.Helper;
using clinic.BLL.ModelVM.Doctor;
using clinic.BLL.ModelVM.Patient;
using clinic.DAL.Entities;
using clinic.DAL.Repo.abstraction;
using clinic.DAL.Repo.implementation;

namespace clinic.BLL.Service.implementation
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepo DoctorRepo;
        private readonly IMapper mapper;

        public DoctorService(IMapper mapper, IDoctorRepo userRepo)
        {
            this.DoctorRepo = userRepo;
            this.mapper = mapper;
        }
        public (bool, string?) Create(CreateDoctorVM Doctor)
        {
            try
            {
                var imagePath = Upload.UploadFile("files", Doctor.DoctorImg);
                var DoctorMapper = mapper.Map<Doctor>(Doctor);
                var result = DoctorRepo.Create(DoctorMapper);
                if (result)
                    return (false, null);

                return (true, "Failed to create user");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<GetAllDoctorVM>) GetAll()
        {
            try
            {
                var result = DoctorRepo.GetDoctors();
                var users = mapper.Map<List<GetAllDoctorVM>>(result);
                return (false, null, users);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool, string?, DoctorVM) GetDoctorById(int id)
        {
            try
            {
                var result = DoctorRepo.GetDoctorById(id);
                var mapp = mapper.Map<DoctorVM>(result);
                return (false, null, mapp);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        
        }

        public (bool success, string? errorMessage) Edit(EditDoctorVM DoctorVM)
        {
            var existingDoctor = DoctorRepo.GetDoctorById(DoctorVM.Id);
            if (existingDoctor == null)
                return (false, "Doctor is not found");


            string newImageUrl = existingDoctor.Person.imgPath;
            if (DoctorVM.DoctorImg != null)
            {

                if (!string.IsNullOrEmpty(existingDoctor.Person.imgPath))
                {
                    var oldFilePath = Path.Combine("wwwroot", "Files", existingDoctor.Person.imgPath);
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }


                newImageUrl = Upload.UploadFile("Files", DoctorVM.DoctorImg);
            }


            mapper.Map(DoctorVM, existingDoctor);

            bool updated = DoctorRepo.Edit(existingDoctor);
            return updated ? (true, null) : (false, "Failed to update ");
        }

        public (bool success, string? errorMessage) Delete(int id)
        {
            var patient = DoctorRepo.GetDoctorById(id);
            if (patient == null)
                return (false, "Doctor not found");

            bool deleted = DoctorRepo.Deleted(id);
            return deleted ? (true, null) : (false, "Failed to delete doctor");
        }


    }
}
