using StockApi.Application.Dtos.Request;
using StockApi.Application.Dtos.Response;
using StockApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace StockApi.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [ProducesResponseType(typeof(ValidationProblemDetailsDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetailsDto), StatusCodes.Status500InternalServerError)]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] ProductFromQueryRequestDto dto)
        {
            var response = await _service.GetAllProductsAsync(dto, new CancellationToken());
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var response = await _service.GetProductByIdAsync(id, new CancellationToken());
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> Post([FromBody] ProductRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _service.AddProductAsync(dto, new CancellationToken());
            return Created("", response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Put([FromRoute] long id, [FromBody] ProductRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cancellationToken = new CancellationToken();

            dto.Id = id;

            var response = await _service.UpdateProductAsync(dto, cancellationToken);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var response = await _service.RemoveProductAsync(id, new CancellationToken());
            return Ok(response);
        }
    }
}
