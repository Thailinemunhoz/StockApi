using System.ComponentModel.DataAnnotations.Schema;

namespace StockApi.Application.Dtos.Request
{
    public class ProductFromQueryRequestDto : BaseFromQueryRequestDto
    {
        public long? ManufacturerId { get; set; }
        public long? ModelId { get; set; }
        public long? VersionId { get; set; }
        public long? ColorId { get; set; }
    }
}
