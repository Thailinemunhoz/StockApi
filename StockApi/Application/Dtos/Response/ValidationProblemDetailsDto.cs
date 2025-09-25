namespace StockApi.Application.Dtos.Response
{
    /// <summary>
    /// Representa o padrão de resposta de erro de validação conforme RFC 7807.
    /// </summary>
    public class ValidationProblemDetailsDto
    {
        /// <summary>
        /// Um identificador de tipo de problema.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Um título resumido do problema.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// O código de status HTTP.
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Detalhes dos erros de validação.
        /// </summary>
        public IDictionary<string, string[]> Errors { get; set; } = default!;

        /// <summary>
        /// Identificador de rastreamento da requisição.
        /// </summary>
        public string TraceId { get; set; } = string.Empty;
    }
}
