namespace HospitalManagementSystem.Domain.DTOs
{
    public class DrugInfoDTO
    {
        public string DrugName { get; set; } = string.Empty;
        public string GenericName { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public string RecommendedDosage { get; set; } = string.Empty;
        public List<string> Warnings { get; set; } = new();
        public List<string> SideEffects { get; set; } = new();
        public string Manufacturer { get; set; } = string.Empty;
    }
    public class FdaApiResponse
    {
        public Meta? meta { get; set; }
        public List<Result>? results { get; set; }
    }

    public class Meta
    {
        public string? disclaimer { get; set; }
        public string? terms { get; set; }
        public string? license { get; set; }
    }

    public class Result
    {
        public List<string>? purpose { get; set; }
        public List<string>? warnings { get; set; }
        public List<string>? adverse_reactions { get; set; }
        public List<string>? dosage_and_administration { get; set; }
        public List<string>? indications_and_usage { get; set; }
        public Openfda? openfda { get; set; }
    }

    public class Openfda
    {
        public List<string>? brand_name { get; set; }
        public List<string>? generic_name { get; set; }
        public List<string>? manufacturer_name { get; set; }
    }
}