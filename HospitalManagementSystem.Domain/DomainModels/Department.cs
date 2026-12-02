using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Domain.DomainModels
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Floor { get; set; }
        public int? HeadDoctorId { get; set; }
        public Doctor? HeadDoctor { get; set; }
        public ICollection<Doctor>? Doctors { get; set; }
    }
}
