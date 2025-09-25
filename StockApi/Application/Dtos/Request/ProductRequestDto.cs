using System.ComponentModel.DataAnnotations;

namespace StockApi.Application.Dtos.Request
{
    public class ProductRequestDto : BaseRequestDto
    {
        public long AccountId { get; set; }

        [Required(ErrorMessage = "O campo ManufacturerId é obrigatório.")]
        public long ManufacturerId { get; set; }

        [Required(ErrorMessage = "O campo ModelId é obrigatório.")]
        public long ModelId { get; set; }

        [Required(ErrorMessage = "O campo VersionId é obrigatório.")]
        public long VersionId { get; set; }

        [Required(ErrorMessage = "O campo ColorId é obrigatório.")]
        public long ColorId { get; set; }

        [Required(ErrorMessage = "O campo Quantity é obrigatório.")]
        public long Quantity { get; set; }

        public string Observation { get; set; } = string.Empty;
    }
}
