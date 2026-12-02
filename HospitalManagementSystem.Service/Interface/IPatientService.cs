using HospitalManagementSystem.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllPatientsAsync();
        Task<PatientDTO?> GetPatientByIdAsync(int id);
        Task<PatientDTO?> GetPatientWithAppointmentsAsync(int patientId);
        Task<PatientDTO> CreatePatientAsync(CreatePatientDTO createPatientDTO);
        Task<PatientDTO> UpdatePatientAsync(UpdatePatientDTO updatePatientDTO);
        Task<bool> DeletePatientAsync(int id);
    }
}
