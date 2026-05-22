using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Areas.Manage.Controllers
{
    [Area("Manage")]
    //[Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryClientService _service;

        public CategoryController(ICategoryClientService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(int page = 1, int take = 10, bool archived = false)
        {
            var categories = archived ? await _service.GetAllArchivedAsync(page, take) : await _service.GetAllAsync(page, take);

            var vm = new CategoryIndexVM
            {
                Categories = categories,
                CurrentPage = page,
                Take = take,
                IsArchived = archived,
                HasNextPage = categories.Count == take
            };
            return View(vm);
        }

        public async Task<IActionResult> Details(long id)
        { 
            if (id < 1) 
                return BadRequest();
            var vm = await _service.GetByIdAsync(id);
            return View(vm);
        }
         
        public IActionResult Create()
        {
            return View(new CategoryCreateVM());
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateVM vm)
        {
            if (!ModelState.IsValid) 
                return View(vm);
            try
            {
                await _service.CreateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (AlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(vm.Name), ex.Message);
                return View(vm);
            }
        }
         
        public async Task<IActionResult> Edit(long id)
        {
            if (id < 1) 
                return BadRequest();
            var details = await _service.GetByIdAsync(id);
            var vm = new CategoryEditVM
            {
                Id = details.Id,
                Name = details.Name
            };
            return View(vm);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryEditVM vm)
        {
            if (!ModelState.IsValid) 
                return View(vm);
            try
            {
                await _service.UpdateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (AlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(vm.Name), ex.Message);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _service.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _service.RestoreAsync(id);
            return RedirectToAction(nameof(Index), new { archived = true });
        }
    }
}
