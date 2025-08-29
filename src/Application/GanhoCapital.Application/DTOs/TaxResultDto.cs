using System.Text.Json.Serialization;

namespace GanhoCapital.Application.DTOs
{
    public class TaxResultDto
    {
        [JsonPropertyName("tax")] 
        public decimal Tax { get; init; }
    }
}
