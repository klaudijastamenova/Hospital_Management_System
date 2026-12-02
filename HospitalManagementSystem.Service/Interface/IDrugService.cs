using HospitalManagementSystem.Domain.DTOs;

namespace HospitalManagementSystem.Service.Interface
{
    public interface IDrugService
    {
        Task<DrugInfoDTO?> SearchDrugAsync(string drugName);
        Task<List<DrugInfoDTO>> SearchDrugsAsync(string searchTerm);
    }
}