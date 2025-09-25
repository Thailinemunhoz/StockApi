namespace StockApi.Application.Dtos.Response
{
    public class BaseResponseDto
    {
        public long Id { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
