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
    public class PetsController : ControllerBase
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pets = await _petService.GetAllAsync();
            return Ok(pets);
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet("archived")]
        public async Task<IActionResult> GetArchived()
        {
            var pets = await _petService.GetAllArchivedAsync();
            return Ok(pets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var pet = await _petService.GetByIdAsync(id);
            return Ok(pet);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable()
        {
            var pets = await _petService.GetAvailablePetsAsync();
            return Ok(pets);
        }

        [HttpGet("{speciesId}/by-species")]
        public async Task<IActionResult> GetBySpecies(long speciesId)
        {
            var pets = await _petService.GetPetsBySpeciesAsync(speciesId);
            return Ok(pets);
        }

        [HttpGet("{breedId}/by-breed")]
        public async Task<IActionResult> GetByBreed(long breedId)
        {
            var pets = await _petService.GetPetsByBreedAsync(breedId);
            return Ok(pets);
        }

        [HttpGet("{status}/by-status")]
        public async Task<IActionResult> GetByStatus(PetStatus status)
        {
            var pets = await _petService.GetPetsByStatusAsync(status);
            return Ok(pets);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] PostPetDto dto)
        {
            var created = await _petService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromForm] PutPetDto dto)
        {
            var updated = await _petService.UpdateAsync(id, dto);
            return Ok(updated);
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _petService.DeleteAsync(id);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> SoftDelete(long id)
        {
            await _petService.SoftDeleteAsync(id);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(long id)
        {
            await _petService.RestoreAsync(id);
            return NoContent();
        }
    }
}
