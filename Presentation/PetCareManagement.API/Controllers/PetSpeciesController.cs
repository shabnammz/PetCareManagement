using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Services;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetSpeciesController : ControllerBase
    {
        private readonly IPetSpeciesService _service;

        public PetSpeciesController(IPetSpeciesService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetPetSpeciesItemDto>>> GetAll(int page=1, int take=10)
        {
            if (take < 1 || page < 1)
                return BadRequest();

            return Ok(await _service.GetAllAsync(page, take));
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("archived")]
        public async Task<ActionResult<IEnumerable<GetPetSpeciesItemDto>>> GetArchived(int page=1, int take = 10)
        {
            if (take < 1 || page < 1)
                return BadRequest();

            return Ok(await _service.GetAllArchivedAsync(page, take));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetPetSpeciesDetailDto>> GetById(long id)
        {
            if(id < 1)
                return BadRequest();
            var species = await _service.GetByIdAsync(id);

            if (species is null)
                return NotFound();

            return Ok(species);
        }


        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<GetPetSpeciesItemDto>>> Search([FromQuery] string search, int page = 1, int take = 10)
        {
            var species = await _service.SearchAsync(search, page, take);
            return Ok(species);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<GetPetSpeciesItemDto>> Post([FromForm] PostPetSpeciesDto dto)
        {
            var createdSpecies = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdSpecies.Id }, createdSpecies);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<GetPetSpeciesItemDto>> Put(long id, [FromForm] PutPetSpeciesDto dto)
        {
            if (id < 1)
                return BadRequest();
            var updatedSpecies = await _service.UpdateAsync(id, dto);
            return Ok(updatedSpecies);
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> Delete(long id)
        {
            await _service.DeleteAsync(id);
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
