using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities.Enums;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetBreedsController : ControllerBase
    {
        private readonly IPetBreedService _petBreedService;

        public PetBreedsController(IPetBreedService petBreedService)
        {
            _petBreedService = petBreedService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetPetBreedListDto>>> GetAll()
        {
            return Ok(await _petBreedService.GetAllAsync());
        }

        [HttpGet("species/{speciesId}")]
        public async Task<ActionResult<IEnumerable<GetPetBreedListDto>>> GetBySpeciesId(long speciesId)
        {

            if (speciesId < 1) return BadRequest();
            return Ok(await _petBreedService.GetBySpeciesIdAsync(speciesId));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetPetBreedDto>> GetById(long id)
        {
            if (id < 1) return BadRequest();
            return Ok(await _petBreedService.GetByIdAsync(id));
        }

        //[Authorize(Roles = nameof(Role.Admin))]
        [HttpPost]
        public async Task<ActionResult<GetPetBreedDto>> Create(PostPetBreedDto dto)
        {
            GetPetBreedDto result = await _petBreedService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        //[Authorize(Roles = nameof(Role.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult<GetPetBreedDto>> Update(long id, PutPetBreedDto dto)
        {
            if (id < 1) return BadRequest();
            GetPetBreedDto result = await _petBreedService.UpdateAsync(id, dto);
            return Ok(result);
        }

        //[Authorize(Roles = nameof(Role.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(long id)
        {
            if (id < 1) return BadRequest();
            await _petBreedService.DeleteAsync(id);
            return NoContent();
        }
    }
}
