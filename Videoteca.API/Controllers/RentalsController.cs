using Microsoft.AspNetCore.Mvc;
using Videoteca.Application.DTOs;
using Videoteca.Application.Interfaces;

namespace Videoteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentalsController : ControllerBase
    {
        private readonly IRentalService _rentalService;
        public RentalsController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _rentalService.GetAllAsync());

        [HttpGet("active")]
        public async Task<IActionResult> GetActive() =>
            Ok(await _rentalService.GetActiveAsync());

        [HttpPost]
        public async Task<IActionResult> Create(CreateRentalDto dto)
        {
            try
            {
                var rental = await _rentalService.CreateAsync(dto);
                return Ok(rental);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/return")]
        public async Task<IActionResult> Return(int id)
        {
            try
            {
                var rental = await _rentalService.ReturnMovieAsync(id);
                return Ok(rental);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
