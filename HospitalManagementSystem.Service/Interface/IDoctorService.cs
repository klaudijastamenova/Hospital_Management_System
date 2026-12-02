using HospitalManagementSystem.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync();
        Task<DoctorDTO?> GetDoctorByIdAsync(int id);
        Task<IEnumerable<DoctorDTO>> GetDoctorsBySpecialtyAsync(string specialty);
        Task<IEnumerable<DoctorDTO>> GetDoctorsByDepartmentAsync(int departmentId);
        Task<DoctorDTO> CreateDoctorAsync(CreateDoctorDTO createDoctorDTO);
        Task<DoctorDTO> UpdateDoctorAsync(UpdateDoctorDTO updateDoctorDTO);
        Task<bool> DeleteDoctorAsync(int id);
    }
}
