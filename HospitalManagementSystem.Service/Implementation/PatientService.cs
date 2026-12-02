using AutoMapper;
using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Domain.DTOs;
using HospitalManagementSystem.Repository.Interface;
using HospitalManagementSystem.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Implementation
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IPatientRepository patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PatientDTO>>(patients);
        }

        public async Task<PatientDTO?> GetPatientByIdAsync(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            return patient != null ? _mapper.Map<PatientDTO>(patient) : null;
        }

        public async Task<PatientDTO?> GetPatientWithAppointmentsAsync(int patientId)
        {
            var patient = await _patientRepository.GetPatientWithAppointmentsAsync(patientId);
            return patient != null ? _mapper.Map<PatientDTO>(patient) : null;
        }

        public async Task<PatientDTO> CreatePatientAsync(CreatePatientDTO createPatientDTO)
        {
            var patient = _mapper.Map<Patient>(createPatientDTO);
            await _patientRepository.AddAsync(patient);
            return _mapper.Map<PatientDTO>(patient);
        }

        public async Task<PatientDTO> UpdatePatientAsync(UpdatePatientDTO updatePatientDTO)
        {
            var patient = _mapper.Map<Patient>(updatePatientDTO);
            await _patientRepository.UpdateAsync(patient);
            return _mapper.Map<PatientDTO>(patient);
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            var exists = await _patientRepository.ExistsAsync(id);
            if (!exists) return false;

            await _patientRepository.DeleteAsync(id);
            return true;
        }
    }
}
