using HospitalManagementSystem.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Repository.Interface
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<Patient?> GetPatientWithAppointmentsAsync(int patientId);
    }
}
