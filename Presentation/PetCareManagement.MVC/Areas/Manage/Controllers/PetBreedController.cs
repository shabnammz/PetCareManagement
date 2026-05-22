using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Areas.Manage.Controllers
{
    [Area("Manage")]
    //[Authorize(Roles = "Admin")]
    public class PetBreedController : Controller
    {
        private readonly ISpeciesClientService _speciesService;
        private readonly IBreedClientService _service;

        public PetBreedController(IBreedClientService service, ISpeciesClientService speciesService)
        {
            _service = service;
            _speciesService = speciesService;
        }

        public async Task<IActionResult> Index()
        {
            var breeds = await _service.GetAllAsync();
            var vm = new BreedIndexVM { Breeds = breeds };
            return View(vm);
        }

        public async Task<IActionResult> Details(long id)
        {
            if (id < 1) return BadRequest();
            var vm = await _service.GetByIdAsync(id);
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new BreedCreateVM();
            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BreedCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }
            try
            {
                await _service.CreateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (AlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(vm.Name), ex.Message);
                await PopulateDropdowns(vm);
                return View(vm);
            }
        }

        public async Task<IActionResult> Edit(long id)
        {
            if (id < 1) return BadRequest();
            var details = await _service.GetByIdAsync(id);
            var vm = new BreedEditVM
            {
                Id = details.Id,
                Name = details.Name,
                PetSpeciesId = details.PetSpeciesId
            };
            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BreedEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }
            try
            {
                await _service.UpdateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (AlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(vm.Name), ex.Message);
                await PopulateDropdowns(vm);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1) return BadRequest();
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(BreedCreateVM vm)
        {
            var species = await _speciesService.GetAllAsync();
            vm.Species = species.Select(s => new SelectListItem(s.Name, s.Id.ToString()));
        }

        private async Task PopulateDropdowns(BreedEditVM vm)
        {
            var species = await _speciesService.GetAllAsync();
            vm.Species = species.Select(s => new SelectListItem(s.Name, s.Id.ToString()));
        }
    }
}
