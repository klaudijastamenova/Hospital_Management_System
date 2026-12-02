using AutoMapper;
using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Repository.Interface;
using HospitalManagementSystem.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Implementation
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IMedicalRecordRepository _medicalRecordRepository;
        private readonly IMapper _mapper;

        public MedicalRecordService(IMedicalRecordRepository medicalRecordRepository, IMapper mapper)
        {
            _medicalRecordRepository = medicalRecordRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MedicalRecordDTO>> GetAllMedicalRecordsAsync()
        {
            var records = await _medicalRecordRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<MedicalRecordDTO>>(records);
        }

        public async Task<MedicalRecordDTO?> GetMedicalRecordByIdAsync(int id)
        {
            var record = await _medicalRecordRepository.GetByIdAsync(id);
            return record != null ? _mapper.Map<MedicalRecordDTO>(record) : null;
        }

        public async Task<IEnumerable<MedicalRecordDTO>> GetRecordsByPatientAsync(int patientId)
        {
            var records = await _medicalRecordRepository.GetRecordsByPatientAsync(patientId);
            return _mapper.Map<IEnumerable<MedicalRecordDTO>>(records);
        }

        public async Task<MedicalRecordDTO> CreateMedicalRecordAsync(CreateMedicalRecordDTO createMedicalRecordDTO)
        {
            var record = _mapper.Map<MedicalRecord>(createMedicalRecordDTO);
            await _medicalRecordRepository.AddAsync(record);
            return _mapper.Map<MedicalRecordDTO>(record);
        }

        public async Task<MedicalRecordDTO> UpdateMedicalRecordAsync(UpdateMedicalRecordDTO updateMedicalRecordDTO)
        {
            var record = await _medicalRecordRepository.GetByIdAsync(updateMedicalRecordDTO.Id);

            if (record == null)
            {
                throw new Exception("Medical record not found");
            }

            _mapper.Map(updateMedicalRecordDTO, record);
            await _medicalRecordRepository.UpdateAsync(record);

            return _mapper.Map<MedicalRecordDTO>(record);
        }

        public async Task<bool> DeleteMedicalRecordAsync(int id)
        {
            var exists = await _medicalRecordRepository.ExistsAsync(id);
            if (!exists) return false;

            await _medicalRecordRepository.DeleteAsync(id);
            return true;
        }
    }
}
