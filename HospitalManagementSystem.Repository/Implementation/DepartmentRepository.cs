using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Repository.Data;
using HospitalManagementSystem.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Repository.Implementation
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<Department?> GetDepartmentWithDoctorsAsync(int departmentId)
        {
            return await _dbSet
                .Include(d => d.Doctors)
                .Include(d => d.HeadDoctor)
                .FirstOrDefaultAsync(d => d.Id == departmentId);
        }
    }
}
