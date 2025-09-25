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
    public class VehicleController : ControllerBase
    {
        private readonly IVehicleService _service;

        public VehicleController(IVehicleService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(VehicleResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] VehicleFromQueryRequestDto dto)
        {
            var response = await _service.GetAllVehiclesAsync(dto, new CancellationToken());
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(VehicleResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var response = await _service.GetVehicleByIdAsync(id, new CancellationToken());
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(VehicleResponseDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> Post([FromBody] VehicleRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _service.AddVehicleAsync(dto, new CancellationToken());
            return Created("", response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(VehicleResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Put([FromRoute] long id, [FromBody] VehicleRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cancellationToken = new CancellationToken();

            dto.Id = id;

            var response = await _service.UpdateVehicleAsync(dto, cancellationToken);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(VehicleResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var response = await _service.RemoveVehicleAsync(id, new CancellationToken());
            return Ok(response);
        }
    }
}
