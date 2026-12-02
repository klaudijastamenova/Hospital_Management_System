using AutoMapper;
using HospitalManagementSystem.Domain.DomainModels;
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
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync()
        {
            var doctors = await _doctorRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
        }

        public async Task<DoctorDTO?> GetDoctorByIdAsync(int id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            return doctor != null ? _mapper.Map<DoctorDTO>(doctor) : null;
        }

        public async Task<IEnumerable<DoctorDTO>> GetDoctorsBySpecialtyAsync(string specialty)
        {
            var doctors = await _doctorRepository.GetDoctorsBySpecialtyAsync(specialty);
            return _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
        }

        public async Task<IEnumerable<DoctorDTO>> GetDoctorsByDepartmentAsync(int departmentId)
        {
            var doctors = await _doctorRepository.GetDoctorsByDepartmentAsync(departmentId);
            return _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
        }

        public async Task<DoctorDTO> CreateDoctorAsync(CreateDoctorDTO createDoctorDTO)
        {
            var doctor = _mapper.Map<Doctor>(createDoctorDTO);
            await _doctorRepository.AddAsync(doctor);
            return _mapper.Map<DoctorDTO>(doctor);
        }

        public async Task<DoctorDTO> UpdateDoctorAsync(UpdateDoctorDTO updateDoctorDTO)
        {
            var doctor = _mapper.Map<Doctor>(updateDoctorDTO);
            await _doctorRepository.UpdateAsync(doctor);
            return _mapper.Map<DoctorDTO>(doctor);
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            var exists = await _doctorRepository.ExistsAsync(id);
            if (!exists) return false;

            await _doctorRepository.DeleteAsync(id);
            return true;
        }
    }
}
