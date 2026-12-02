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
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DepartmentDTO>>(departments);
        }

        public async Task<DepartmentDTO?> GetDepartmentByIdAsync(int id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);
            return department != null ? _mapper.Map<DepartmentDTO>(department) : null;
        }

        public async Task<DepartmentDTO?> GetDepartmentWithDoctorsAsync(int departmentId)
        {
            var department = await _departmentRepository.GetDepartmentWithDoctorsAsync(departmentId);
            return department != null ? _mapper.Map<DepartmentDTO>(department) : null;
        }

        public async Task<DepartmentDTO> CreateDepartmentAsync(CreateDepartmentDTO createDepartmentDTO)
        {
            var department = _mapper.Map<Department>(createDepartmentDTO);
            await _departmentRepository.AddAsync(department);
            return _mapper.Map<DepartmentDTO>(department);
        }

        public async Task<DepartmentDTO> UpdateDepartmentAsync(UpdateDepartmentDTO updateDepartmentDTO)
        {
            var department = _mapper.Map<Department>(updateDepartmentDTO);
            await _departmentRepository.UpdateAsync(department);
            return _mapper.Map<DepartmentDTO>(department);
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var exists = await _departmentRepository.ExistsAsync(id);
            if (!exists) return false;

            await _departmentRepository.DeleteAsync(id);
            return true;
        }
    }
}
