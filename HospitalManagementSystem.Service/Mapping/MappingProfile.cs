using AutoMapper;
using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Domain.DTOs;

namespace HospitalManagementSystem.Service.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Doctor, DoctorDTO>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : null));
            CreateMap<CreateDoctorDTO, Doctor>();
            CreateMap<UpdateDoctorDTO, Doctor>();
            CreateMap<Patient, PatientDTO>()
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => CalculateAge(src.DateOfBirth)));
            CreateMap<CreatePatientDTO, Patient>();
            CreateMap<UpdatePatientDTO, Patient>();

            CreateMap<Appointment, AppointmentDTO>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.Name : string.Empty))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.Name : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<CreateAppointmentDTO, Appointment>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => AppointmentStatus.Scheduled));
            CreateMap<UpdateAppointmentDTO, Appointment>()
                .ForMember(dest => dest.Patient, opt => opt.Ignore()) 
                .ForMember(dest => dest.Doctor, opt => opt.Ignore()) 
                .ForMember(dest => dest.PatientId, opt => opt.Ignore()) 
                .ForMember(dest => dest.DoctorId, opt => opt.Ignore()); 

            CreateMap<Department, DepartmentDTO>()
                .ForMember(dest => dest.HeadDoctorName, opt => opt.MapFrom(src => src.HeadDoctor != null ? src.HeadDoctor.Name : null));
            CreateMap<CreateDepartmentDTO, Department>();
            CreateMap<UpdateDepartmentDTO, Department>();

            CreateMap<Prescription, PrescriptionDTO>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.Name : string.Empty))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.Name : string.Empty));
            CreateMap<CreatePrescriptionDTO, Prescription>()
                .ForMember(dest => dest.DateIssued, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Patient, opt => opt.Ignore()) 
                .ForMember(dest => dest.Doctor, opt => opt.Ignore()) 
                .ForMember(dest => dest.Appointment, opt => opt.Ignore()); 
            CreateMap<UpdatePrescriptionDTO, Prescription>()
                .ForMember(dest => dest.Patient, opt => opt.Ignore()) 
                .ForMember(dest => dest.Doctor, opt => opt.Ignore()) 
                .ForMember(dest => dest.Appointment, opt => opt.Ignore()); 

            CreateMap<MedicalRecord, MedicalRecordDTO>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.Name : string.Empty))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.Name : string.Empty));
            CreateMap<CreateMedicalRecordDTO, MedicalRecord>()
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<UpdateMedicalRecordDTO, MedicalRecord>();
        }

        private int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}