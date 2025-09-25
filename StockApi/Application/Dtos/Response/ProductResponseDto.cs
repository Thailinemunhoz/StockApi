using System.ComponentModel.DataAnnotations.Schema;

namespace StockApi.Application.Dtos.Response
{
    public class ProductResponseDto : BaseResponseDto
    {
        public long AccountId { get; set; }
        public long ManufacturerId { get; set; }
        public long ModelId { get; set; }
        public long VersionId { get; set; }
        public long ColorId { get; set; }
        public long Quantity { get; set; }
        public string Observation { get; set; } = string.Empty;
    }
}
