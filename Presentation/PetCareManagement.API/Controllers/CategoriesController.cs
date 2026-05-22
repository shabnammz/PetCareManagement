using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Services;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int take = 10)
        {
            return Ok(await _service.GetAllAsync(page, take));
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("archived")]
        public async Task<IActionResult> GetArchived([FromQuery] int page = 1, [FromQuery] int take = 10)
        {
            return Ok(await _service.GetAllArchivedAsync(page, take));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            if (id < 1) 
                return BadRequest();
            return Ok(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] PostCategoryDto categoryDto)
        {
            await _service.CreateAsync(categoryDto);
            return Created();
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, [FromForm] PutCategoryDto categoryDto)
        {
            if (id < 1) return BadRequest();
            await _service.UpdateAsync(id, categoryDto);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id < 1) return BadRequest();
            await _service.DeleteAsync(id);
            return NoContent();
        }
        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            if (id < 1) return BadRequest();
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id < 1) return BadRequest();
            await _service.RestoreAsync(id);
            return NoContent();
        }
    }
}
