using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Repository.Data;
using HospitalManagementSystem.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository.Implementation
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public new async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await _dbSet
                .Include(d => d.Department)
                .ToListAsync();
        }

        public new async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsBySpecialtyAsync(string specialty)
        {
            return await _dbSet
                .Include(d => d.Department)
                .Where(d => d.Specialty == specialty)
                .ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsByDepartmentAsync(int departmentId)
        {
            return await _dbSet
                .Include(d => d.Department)
                .Where(d => d.DepartmentId == departmentId)
                .ToListAsync();
        }
    }
}