using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.DTOs.Appointments;
using PetCareManagement.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetCareManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(IAppointmentService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Customer, ServiceProvider")]
        public async Task<IActionResult> GetById(long id)
        {
            if (id < 1)
                return BadRequest();
            return Ok(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] PostAppointmentDto dto)
        {
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _service.CreateAsync(dto, appUserId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(long id, [FromBody] PutAppointmentDto dto)
        {
            if (id < 1)
                return BadRequest();
            if (id != dto.Id)
                return BadRequest("Route id and body id do not match.");

            await _service.UpdateAsync(dto);
            return NoContent();
        }

        [HttpPatch("{id}/cancel")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Cancel(long id, [FromBody] CancelAppointmentDto dto)
        {
            if (id < 1)
                return BadRequest();
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _service.CancelAsync(id, appUserId, dto.CancellationReason);
            return NoContent();
        }

        [HttpPatch("{id}/noshow")]
        [Authorize(Roles = "ServiceProvider")]
        public async Task<IActionResult> MarkAsNoShow(long id)
        {
            if (id < 1)
                return BadRequest();
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _service.MarkAsNoShowAsync(id, appUserId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1)
                return BadRequest();
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
