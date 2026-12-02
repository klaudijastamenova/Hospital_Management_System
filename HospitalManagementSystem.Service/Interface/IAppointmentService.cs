using HospitalManagementSystem.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDTO>> GetAllAppointmentsAsync();
        Task<AppointmentDTO?> GetAppointmentByIdAsync(int id);
        Task<IEnumerable<AppointmentDTO>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<IEnumerable<AppointmentDTO>> GetAppointmentsByPatientAsync(int patientId);
        Task<IEnumerable<AppointmentDTO>> GetUpcomingAppointmentsAsync();
        Task<AppointmentDTO> CreateAppointmentAsync(CreateAppointmentDTO createAppointmentDTO);
        Task<AppointmentDTO> UpdateAppointmentAsync(UpdateAppointmentDTO updateAppointmentDTO);
        Task<bool> DeleteAppointmentAsync(int id);
    }
}
