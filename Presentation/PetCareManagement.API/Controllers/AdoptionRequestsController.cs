using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs.AdoptionRequests;
using PetCareManagement.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdoptionRequestsController : ControllerBase
    {
        private readonly IAdoptionRequestService _service;

        public AdoptionRequestsController(IAdoptionRequestService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

  
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(long id)
        {
            if (id < 1)
                return BadRequest();

            bool isAdmin = User.IsInRole("Admin");
            long customerId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var result = await _service.GetByIdAsync(id, customerId, isAdmin);
            return Ok(result);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PostAdoptionRequestDto dto)
        {
            long customerId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _service.CreateAsync(dto, customerId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/status-changer")]
        public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateAdoptionStatusDto dto)
        {
            if (id < 1)
                return BadRequest();
            await _service.UpdateStatusAsync(id, dto);
            return NoContent();
        }

        [Authorize(Roles = "Customer")]
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(long id)
        {
            if (id < 1)
                return BadRequest();
            long customerId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _service.CancelAsync(id, customerId);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1)
                return BadRequest();
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
