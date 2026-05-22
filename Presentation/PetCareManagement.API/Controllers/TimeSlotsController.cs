using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSlotsController : ControllerBase
    {
        private readonly ITimeSlotService _service;

        public TimeSlotsController(ITimeSlotService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetTimeSlotItemDto>>> Get(int page = 1, int take = 10)
        {
            if (take < 1 || page < 1)
                return BadRequest();

            return Ok(await _service.GetAllActiveAsync(page, take));
        }
        //[Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("archived")]
        public async Task<ActionResult<IEnumerable<GetTimeSlotItemDto>>> GetArchived(int page = 1, int take = 10)
        {
            if (take < 1 || page < 1)
                return BadRequest();

            return Ok(await _service.GetAllArchivedAsync(page, take));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetTimeSlotItemDto>> GetById(long id)
        {
            if (id < 1)
                return BadRequest();

            GetTimeSlotItemDto timeSlot = await _service.GetByIdAsync(id);
            if (timeSlot is null)
                return NotFound();

            return Ok(timeSlot);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<GetTimeSlotItemDto>> Post([FromForm] PostTimeSlotDto timeSlotDto)
        {
            var createdTime = await _service.CreateAsync(timeSlotDto);
            return CreatedAtAction(nameof(GetById), new { id = createdTime.Id }, createdTime);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<GetTimeSlotItemDto>> Put(long id, [FromForm] PutTimeSlotDto timeSlotDto)
        {
            if (id < 1)
                return BadRequest();

            await _service.UpdateAsync(id, timeSlotDto);
            return NoContent();
        }
        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1)
                return BadRequest();
            await _service.DeleteAsync(id);
            return NoContent();
        }
        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> SoftDelete(long id)
        {
            if (id < 1) return BadRequest();
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }
        //[Authorize(Roles = "Admin")]
        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(long id)
        {
            if (id < 1) return BadRequest();
            await _service.RestoreAsync(id);
            return NoContent();
        }
    }
}
