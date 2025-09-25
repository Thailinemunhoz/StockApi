namespace StockApi.Application.Dtos.Request
{
    public class BaseFromQueryRequestDto
    {
        public int? Page { get; set; }
        public int? RowsPerPage { get; set; }
        public long? AccountId { get; set; }
    }
}
