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
    public class PetController : Controller
    {
        private readonly IPetClientService _petService;
        private readonly ISpeciesClientService _speciesService;
        private readonly IBreedClientService _breedService;

        public PetController(IPetClientService petService, ISpeciesClientService speciesService, IBreedClientService breedService)
        {
            _petService = petService;
            _speciesService = speciesService;
            _breedService = breedService;
        }

        public async Task<IActionResult> Index(bool archived = false)
        {
            var pets = archived ? await _petService.GetAllArchivedAsync() : await _petService.GetAllAsync();

            var vm = new PetIndexVM
            {
                Pets = pets,
                IsArchived = archived
            };
            return View(vm);
        }

        public async Task<IActionResult> Details(long id)
        {
            if (id < 1) 
                return BadRequest();
            var vm = await _petService.GetByIdAsync(id);
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new PetCreateVM();
            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }
            try
            {
                await _petService.CreateAsync(vm);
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
            if (id < 1) 
                return BadRequest();
            var details = await _petService.GetByIdAsync(id);
            var vm = new PetEditVM
            {
                Id = details.Id,
                Name = details.Name,
                Age = details.Age,
                Gender = details.Gender,
                Description = details.Description,
                CurrentImage = details.Image,
                Weight = details.Weight,
                IsVaccinated = details.IsVaccinated,
                IsNeutered = details.IsNeutered,
                PetStatus = details.PetStatus,
                PetSpeciesId = details.PetSpeciesId,
                PetBreedId = details.PetBreedId,
                CurrentOwnerId = details.CurrentOwnerId
            };
            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PetEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                var details = await _petService.GetByIdAsync(vm.Id);
                vm.CurrentImage = details.Image;
                await PopulateDropdowns(vm);
                return View(vm);
            }
            try
            {
                await _petService.UpdateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (AlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(vm.Name), ex.Message);
                var details = await _petService.GetByIdAsync(vm.Id);
                vm.CurrentImage = details.Image;
                await PopulateDropdowns(vm);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _petService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _petService.RestoreAsync(id);
            return RedirectToAction(nameof(Index), new { archived = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _petService.DeleteAsync(id);
            return RedirectToAction(nameof(Index), new { archived = true });
        }

        //[HttpGet]
        //public async Task<IActionResult> GetBreedsBySpecies(long speciesId)
        //{
        //    var breeds = await _breedService.GetAllAsync();
        //    var filtered = breeds.Where(b => b.PetSpeciesId == speciesId);
        //    return Json(filtered.Select(b => new { id = b.Id, name = b.Name }));
        //}

        private async Task PopulateDropdowns(PetCreateVM vm)
        {
            var species = await _speciesService.GetAllAsync();
            var breeds = await _breedService.GetAllAsync();
            vm.Species = species.Select(s => new SelectListItem(s.Name, s.Id.ToString()));
            vm.Breeds = breeds.Select(b => new SelectListItem(b.Name, b.Id.ToString()));
        }

        private async Task PopulateDropdowns(PetEditVM vm)
        {
            var species = await _speciesService.GetAllAsync();
            var breeds = await _breedService.GetAllAsync();
            vm.Species = species.Select(s => new SelectListItem(s.Name, s.Id.ToString()));
            vm.Breeds = breeds.Select(b => new SelectListItem(b.Name, b.Id.ToString()));
        }

    }
}
