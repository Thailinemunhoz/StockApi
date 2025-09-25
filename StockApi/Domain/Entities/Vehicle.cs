using System.ComponentModel.DataAnnotations.Schema;

namespace StockApi.Domain.Entities
{
    [Table("vehicles", Schema = "stocks")]

    public class Vehicle : BaseEntity
    {
        [Column("account_id")]
        public long AccountId { get; set; }

        [Column("product_id")]
        public long ProductId { get; set; }

        [Column("especie_type_id")]
        public long EspecieTypeId { get; set; }

        [Column("fuel_id")]
        public long FuelId { get; set; }

        [Column("category_id")]
        public long CategoryId { get; set; }

        [Column("city_id")]
        public long CityId { get; set; }

        [Column("renav_number")]
        public string RenavNumber { get; set; } = string.Empty;

        [Column("year_manufacture")]
        public int YearManufacture { get; set; }

        [Column("year_model")]
        public int YearModel { get; set; }

        [Column("plate")]
        public string Plate { get; set; } = string.Empty;

        [Column("previous_plate")]
        public string PreviousPlate { get; set; } = string.Empty;

        [Column("province_previous_plate")]
        public string ProvincePreviousPlate { get; set; } = string.Empty;

        [Column("chassis_number")]
        public string ChassisNumber { get; set; } = string.Empty;

        [Column("capacity")]
        public int Capacity { get; set; }

        [Column("power")]
        public string Power { get; set; } = string.Empty;

        [Column("cylinder_capacity")]
        public string CylinderCapacity { get; set; } = string.Empty;

        [Column("total_weight")]
        public decimal TotalWeight { get; set; }

        [Column("chassis_motor")]
        public string ChassisMotor { get; set; } = string.Empty;

        [Column("cmt")]
        public decimal Cmt { get; set; }

        [Column("number_axles")]
        public int NumberAxles { get; set; }

        [Column("capacity_quantity")]
        public int CapacityQuantity { get; set; }

        [Column("vehicle_body")]
        public string VehicleBody { get; set; } = string.Empty;
    }
}
