using AutoMapper;
using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Repository.Interface;
using HospitalManagementSystem.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Implementation
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointmentRepository, IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AppointmentDTO>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AppointmentDTO>>(appointments);
        }

        public async Task<AppointmentDTO?> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            return appointment != null ? _mapper.Map<AppointmentDTO>(appointment) : null;
        }

        public async Task<IEnumerable<AppointmentDTO>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            var appointments = await _appointmentRepository.GetAppointmentsByDoctorAsync(doctorId);
            return _mapper.Map<IEnumerable<AppointmentDTO>>(appointments);
        }

        public async Task<IEnumerable<AppointmentDTO>> GetAppointmentsByPatientAsync(int patientId)
        {
            var appointments = await _appointmentRepository.GetAppointmentsByPatientAsync(patientId);
            return _mapper.Map<IEnumerable<AppointmentDTO>>(appointments);
        }

        public async Task<IEnumerable<AppointmentDTO>> GetUpcomingAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetUpcomingAppointmentsAsync();
            return _mapper.Map<IEnumerable<AppointmentDTO>>(appointments);
        }

        public async Task<AppointmentDTO> CreateAppointmentAsync(CreateAppointmentDTO createAppointmentDTO)
        {
            if (createAppointmentDTO.AppointmentDate.Minute != 0 && createAppointmentDTO.AppointmentDate.Minute != 30)
            {
                throw new Exception("Appointments must be scheduled only at 30-minute intervals");
            }

            bool isAvailable = await _appointmentRepository.IsDoctorAvailableAsync(createAppointmentDTO.DoctorId, createAppointmentDTO.AppointmentDate);

            if (!isAvailable)
            {
                throw new Exception("The doctor is already booked for this time slot.");
            }

            var appointment = _mapper.Map<Appointment>(createAppointmentDTO);
            await _appointmentRepository.AddAsync(appointment);
            return _mapper.Map<AppointmentDTO>(appointment);
        }

        public async Task<AppointmentDTO> UpdateAppointmentAsync(UpdateAppointmentDTO updateAppointmentDTO)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(updateAppointmentDTO.Id);

            if (appointment == null)
            {
                throw new Exception("Appointment not found");
            }

            _mapper.Map(updateAppointmentDTO, appointment);
            await _appointmentRepository.UpdateAsync(appointment);

            return _mapper.Map<AppointmentDTO>(appointment);
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var exists = await _appointmentRepository.ExistsAsync(id);
            if (!exists) return false;

            await _appointmentRepository.DeleteAsync(id);
            return true;
        }
    }
}