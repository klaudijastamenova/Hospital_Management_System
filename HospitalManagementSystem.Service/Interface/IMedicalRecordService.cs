using HospitalManagementSystem.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IMedicalRecordService
    {
        Task<IEnumerable<MedicalRecordDTO>> GetAllMedicalRecordsAsync();
        Task<MedicalRecordDTO?> GetMedicalRecordByIdAsync(int id);
        Task<IEnumerable<MedicalRecordDTO>> GetRecordsByPatientAsync(int patientId);
        Task<MedicalRecordDTO> CreateMedicalRecordAsync(CreateMedicalRecordDTO createMedicalRecordDTO);
        Task<MedicalRecordDTO> UpdateMedicalRecordAsync(UpdateMedicalRecordDTO updateMedicalRecordDTO);
        Task<bool> DeleteMedicalRecordAsync(int id);
    }
}
