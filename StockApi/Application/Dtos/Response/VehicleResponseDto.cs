namespace StockApi.Application.Dtos.Response
{
    public class VehicleResponseDto : BaseResponseDto
    {
        public long AccountId { get; set; }

        public long ProductId { get; set; }

        public long EspecieTypeId { get; set; }

        public long FuelId { get; set; }

        public long CategoryId { get; set; }

        public long CityId { get; set; }

        public string RenavNumber { get; set; } = string.Empty;

        public int YearManufacture { get; set; }

        public int YearModel { get; set; }

        public string Plate { get; set; } = string.Empty;

        public string PreviousPlate { get; set; } = string.Empty;

        public string ProvincePreviousPlate { get; set; } = string.Empty;

        public string ChassisNumber { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public string Power { get; set; } = string.Empty;

        public string CylinderCapacity { get; set; } = string.Empty;

        public decimal TotalWeight { get; set; }

        public string ChassisMotor { get; set; } = string.Empty;

        public decimal Cmt { get; set; }

        public int NumberAxles { get; set; }

        public int CapacityQuantity { get; set; }

        public string VehicleBody { get; set; } = string.Empty;
    }
}
