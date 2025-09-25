using System.ComponentModel.DataAnnotations.Schema;

namespace StockApi.Domain.Entities
{
    [Table("products", Schema = "stocks")]

    public class Product : BaseEntity
    {
        [Column("account_id")]
        public long AccountId { get; set; }

        [Column("manufacturer_id")]
        public long ManufacturerId { get; set; }

        [Column("model_id")]
        public long ModelId { get; set; }

        [Column("version_id")]
        public long VersionId { get; set; }

        [Column("color_id")]
        public long ColorId { get; set; }

        [Column("quantity")]
        public long Quantity { get; set; }

        [Column("observation")]
        public string Observation { get; set; } = string.Empty;
    }
}
