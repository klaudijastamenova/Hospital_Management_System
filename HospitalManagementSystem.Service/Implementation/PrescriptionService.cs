using AutoMapper;
using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Domain.DTOs;
using HospitalManagementSystem.Repository.Interface;
using HospitalManagementSystem.Service.Interface;

namespace HospitalManagementSystem.Service.Implementation
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IPrescriptionRepository _prescriptionRepository;
        private readonly IMapper _mapper;

        public PrescriptionService(IPrescriptionRepository prescriptionRepository, IMapper mapper)
        {
            _prescriptionRepository = prescriptionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PrescriptionDTO>> GetAllPrescriptionsAsync()
        {
            var prescriptions = await _prescriptionRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PrescriptionDTO>>(prescriptions);
        }

        public async Task<PrescriptionDTO?> GetPrescriptionByIdAsync(int id)
        {
            var prescription = await _prescriptionRepository.GetByIdAsync(id);
            return prescription != null ? _mapper.Map<PrescriptionDTO>(prescription) : null;
        }

        public async Task<IEnumerable<PrescriptionDTO>> GetPrescriptionsByPatientAsync(int patientId)
        {
            var prescriptions = await _prescriptionRepository.GetPrescriptionsByPatientAsync(patientId);
            return _mapper.Map<IEnumerable<PrescriptionDTO>>(prescriptions);
        }
        public async Task<IEnumerable<PrescriptionDTO>> GetPrescriptionsByDoctorAsync(int doctorId)
        {
            var prescriptions = await _prescriptionRepository.GetPrescriptionsByDoctorAsync(doctorId);
            return _mapper.Map<IEnumerable<PrescriptionDTO>>(prescriptions);
        }

        public async Task<PrescriptionDTO> CreatePrescriptionAsync(CreatePrescriptionDTO createPrescriptionDTO)
        {
            var prescription = new Prescription
            {
                PatientId = createPrescriptionDTO.PatientId,
                DoctorId = createPrescriptionDTO.DoctorId,
                AppointmentId = createPrescriptionDTO.AppointmentId,
                MedicineName = createPrescriptionDTO.MedicineName,
                Dosage = createPrescriptionDTO.Dosage,
                Duration = createPrescriptionDTO.Duration,
                Instructions = createPrescriptionDTO.Instructions,
                DateIssued = createPrescriptionDTO.PrescriptionDate
            };

            if (prescription.DateIssued == DateTime.MinValue)
            {
                prescription.DateIssued = DateTime.Now;
            }

            await _prescriptionRepository.AddAsync(prescription);
            var created = await _prescriptionRepository.GetByIdAsync(prescription.Id);
            return _mapper.Map<PrescriptionDTO>(created);
        }

        public async Task<PrescriptionDTO> UpdatePrescriptionAsync(UpdatePrescriptionDTO updatePrescriptionDTO)
        {
            var prescription = _mapper.Map<Prescription>(updatePrescriptionDTO);
            await _prescriptionRepository.UpdateAsync(prescription);
            return _mapper.Map<PrescriptionDTO>(prescription);
        }

        public async Task<bool> DeletePrescriptionAsync(int id)
        {
            var exists = await _prescriptionRepository.ExistsAsync(id);
            if (!exists) return false;

            await _prescriptionRepository.DeleteAsync(id);
            return true;
        }
    }
}