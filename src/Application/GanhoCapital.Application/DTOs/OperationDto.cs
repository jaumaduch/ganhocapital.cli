using System.Text.Json.Serialization;

namespace GanhoCapital.Application.DTOs
{
    public class OperationDto
    {
        [JsonPropertyName("operation")] 
        public string Operation { get; init; } = default!;
        [JsonPropertyName("unit-cost")] 
        public decimal UnitCost { get; init; }
        [JsonPropertyName("quantity")] 
        public long Quantity { get; init; }
    }
}
