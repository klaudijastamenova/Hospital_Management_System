using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace HospitalManagementSystem.Domain.DTO
{
        public class PatientDTO
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
            public string Gender { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string MedicalHistory { get; set; } = string.Empty;
            public int Age { get; set; }
        }

        public class CreatePatientDTO
        {
            public string Name { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
            public string Gender { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string MedicalHistory { get; set; } = string.Empty;
        }

        public class UpdatePatientDTO
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
            public string Gender { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string MedicalHistory { get; set; } = string.Empty;
        }
    }

