using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Domain.DTOs
{
        public class DoctorDTO
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Specialty { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string LicenseNumber { get; set; } = string.Empty;
            public int YearsOfExperience { get; set; }
            public int DepartmentId { get; set; }
            public string? DepartmentName { get; set; }
        }

        public class CreateDoctorDTO
        {
            public string Name { get; set; } = string.Empty;
            public string Specialty { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string LicenseNumber { get; set; } = string.Empty;
            public int YearsOfExperience { get; set; }
            public int DepartmentId { get; set; }
        }

        public class UpdateDoctorDTO
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Specialty { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string LicenseNumber { get; set; } = string.Empty;
            public int YearsOfExperience { get; set; }
            public int DepartmentId { get; set; }
        }
    
}
