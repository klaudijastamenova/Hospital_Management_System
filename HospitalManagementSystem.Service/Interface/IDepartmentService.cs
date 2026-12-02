using HospitalManagementSystem.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync();
        Task<DepartmentDTO?> GetDepartmentByIdAsync(int id);
        Task<DepartmentDTO?> GetDepartmentWithDoctorsAsync(int departmentId);
        Task<DepartmentDTO> CreateDepartmentAsync(CreateDepartmentDTO createDepartmentDTO);
        Task<DepartmentDTO> UpdateDepartmentAsync(UpdateDepartmentDTO updateDepartmentDTO);
        Task<bool> DeleteDepartmentAsync(int id);
    }
}
