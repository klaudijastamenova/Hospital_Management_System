//using HospitalManagementSystem.Domain.DomainModels;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HospitalManagementSystem.Repository.Interface
//{
//    public interface IPrescriptionRepository : IRepository<Prescription>
//    {
//        Task<IEnumerable<Prescription>> GetPrescriptionsByPatientAsync(int patientId);
//    }
//}

using HospitalManagementSystem.Domain.DomainModels;

namespace HospitalManagementSystem.Repository.Interface
{
    public interface IPrescriptionRepository
    {
        Task<IEnumerable<Prescription>> GetAllAsync();
        Task<Prescription?> GetByIdAsync(int id);
        Task<IEnumerable<Prescription>> GetPrescriptionsByPatientAsync(int patientId);
        Task<IEnumerable<Prescription>> GetPrescriptionsByDoctorAsync(int doctorId);
        Task AddAsync(Prescription prescription);
        Task UpdateAsync(Prescription prescription);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}