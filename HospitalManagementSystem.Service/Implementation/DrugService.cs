using HospitalManagementSystem.Domain.DTOs;
using HospitalManagementSystem.Service.Interface;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace HospitalManagementSystem.Service.Implementation
{
    public class DrugService : IDrugService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DrugService> _logger;
        private const string FDA_API_BASE_URL = "https://api.fda.gov/drug/label.json";

        public DrugService(HttpClient httpClient, ILogger<DrugService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<DrugInfoDTO?> SearchDrugAsync(string drugName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(drugName))
                    return null;

                var searchTerm = drugName.Trim().Replace(" ", "+");
                var url = $"{FDA_API_BASE_URL}?search=openfda.brand_name:\"{searchTerm}\"+openfda.generic_name:\"{searchTerm}\"&limit=1";

                _logger.LogInformation($"Searching FDA API for: {drugName}");

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"FDA API returned status: {response.StatusCode}");
                    return null;
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var fdaResponse = JsonSerializer.Deserialize<FdaApiResponse>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (fdaResponse?.results == null || !fdaResponse.results.Any())
                {
                    _logger.LogWarning($"No results found for: {drugName}");
                    return null;
                }
                return TransformFdaResult(fdaResponse.results.First());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching for drug: {drugName}");
                return null;
            }
        }

        public async Task<List<DrugInfoDTO>> SearchDrugsAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return new List<DrugInfoDTO>();

                var cleanSearchTerm = searchTerm.Trim().Replace(" ", "+");
                var url = $"{FDA_API_BASE_URL}?search=openfda.brand_name:\"{cleanSearchTerm}\"+openfda.generic_name:\"{cleanSearchTerm}\"&limit=5";

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return new List<DrugInfoDTO>();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var fdaResponse = JsonSerializer.Deserialize<FdaApiResponse>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (fdaResponse?.results == null)
                    return new List<DrugInfoDTO>();

                return fdaResponse.results.Select(TransformFdaResult).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching drugs: {searchTerm}");
                return new List<DrugInfoDTO>();
            }
        }

        private DrugInfoDTO TransformFdaResult(Result fdaResult)
        {
            return new DrugInfoDTO
            {
                DrugName = fdaResult.openfda?.brand_name?.FirstOrDefault() ?? "Unknown",
                GenericName = fdaResult.openfda?.generic_name?.FirstOrDefault() ?? "N/A",
                Purpose = fdaResult.purpose?.FirstOrDefault() ??
                         fdaResult.indications_and_usage?.FirstOrDefault() ??
                         "No purpose information available",
                RecommendedDosage = fdaResult.dosage_and_administration?.FirstOrDefault() ??
                                   "Consult with your doctor for proper dosage",
                Warnings = fdaResult.warnings?.Take(5).ToList() ?? new List<string> { "No warnings available" },
                SideEffects = fdaResult.adverse_reactions?.Take(5).ToList() ?? new List<string> { "No side effects listed" },
                Manufacturer = fdaResult.openfda?.manufacturer_name?.FirstOrDefault() ?? "Unknown manufacturer"
            };
        }
    }
}