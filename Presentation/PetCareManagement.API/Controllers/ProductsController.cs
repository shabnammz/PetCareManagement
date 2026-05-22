using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Services;

namespace PetCareManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(int page = 1, int take=10)
        {
            return Ok(await _service.GetAllAsync(page, take));
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("archived")]
        public async Task<IActionResult> GetArchivedAsync(int page = 1, int take = 0)
        {
            return Ok(await _service.GetAllArchivedAsync(page, take));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(long id)
        {
            if (id < 1)
                return BadRequest();
            return Ok(await _service.GetByIdAsync(id));
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromForm] PostProductDto productDto)
        {
            await _service.CreateProductAsync(productDto);
            return Created();
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(long id, [FromForm] PutProductDto productDto)
        {
            await _service.UpdateProductAsync(id, productDto);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}/soft")]
        public async Task<IActionResult> SoftDelete(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _service.RestoreAsync(id);
            return NoContent();
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1) return BadRequest();
            await _service.HardDeleteAsync(id);
            return NoContent();
        }
    }
}
