using System.Text.Json.Serialization;

namespace StockApi.Application.Dtos.Request
{
    public class BaseRequestDto
    {
        [JsonIgnore]
        public long? Id { get; set; }
    }
}
