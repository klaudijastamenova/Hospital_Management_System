using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IPrescriptionService
    {
        Task<IEnumerable<PrescriptionDTO>> GetAllPrescriptionsAsync();
        Task<PrescriptionDTO?> GetPrescriptionByIdAsync(int id);
        Task<IEnumerable<PrescriptionDTO>> GetPrescriptionsByPatientAsync(int patientId);
        Task<IEnumerable<PrescriptionDTO>> GetPrescriptionsByDoctorAsync(int doctorId);
        Task<PrescriptionDTO> CreatePrescriptionAsync(CreatePrescriptionDTO createPrescriptionDTO);
        Task<PrescriptionDTO> UpdatePrescriptionAsync(UpdatePrescriptionDTO updatePrescriptionDTO);
        Task<bool> DeletePrescriptionAsync(int id);
    }
}