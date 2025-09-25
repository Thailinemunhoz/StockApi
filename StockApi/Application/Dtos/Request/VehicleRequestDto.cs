using System.ComponentModel.DataAnnotations;

namespace StockApi.Application.Dtos.Request
{
    public class VehicleRequestDto : BaseRequestDto
    {
        [Required(ErrorMessage = "O campo AccountId é obrigatório.")]
        public long AccountId { get; set; }

        [Required(ErrorMessage = "O campo ProductId é obrigatório.")]
        public long ProductId { get; set; }

        [Required(ErrorMessage = "O campo EspecieTypeId é obrigatório.")]
        public long EspecieTypeId { get; set; }

        [Required(ErrorMessage = "O campo FuelId é obrigatório.")]
        public long FuelId { get; set; }

        [Required(ErrorMessage = "O campo CategoryId é obrigatório.")]
        public long CategoryId { get; set; }

        [Required(ErrorMessage = "O campo CityId é obrigatório.")]
        public long CityId { get; set; }

        [StringLength(45)]
        public string RenavNumber { get; set; } = string.Empty;

        public int YearManufacture { get; set; }

        public int YearModel { get; set; }

        [StringLength(20)]
        public string Plate { get; set; } = string.Empty;

        [StringLength(20)]
        public string PreviousPlate { get; set; } = string.Empty;

        [StringLength(2)]
        public string ProvincePreviousPlate { get; set; } = string.Empty;

        [StringLength(255)]
        public string ChassisNumber { get; set; } = string.Empty;

        public int Capacity { get; set; }

        [StringLength(45)]
        public string Power { get; set; } = string.Empty;

        [StringLength(45)]
        public string CylinderCapacity { get; set; } = string.Empty;

        public decimal TotalWeight { get; set; }

        [StringLength(255)]
        public string ChassisMotor { get; set; } = string.Empty;

        public decimal Cmt { get; set; }

        public int NumberAxles { get; set; }

        public int CapacityQuantity { get; set; }

        [StringLength(150)]
        public string VehicleBody { get; set; } = string.Empty;
    }
}
