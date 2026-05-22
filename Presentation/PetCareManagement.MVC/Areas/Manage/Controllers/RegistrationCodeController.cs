using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Areas.Manage.Controllers
{
    [Area("Manage")]
    //[Authorize(Roles = "Admin")]
    public class RegistrationCodeController : Controller
    {
        private readonly IRegistrationCodeClientService _service;

        public RegistrationCodeController(IRegistrationCodeClientService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(int page = 1, int take = 10, bool? isUsed = null)
        {
            var codes = await _service.GetAllAsync(isUsed, page, take);
            var vm = new RegistrationCodeIndexVM
            {
                Codes = codes,
                CurrentPage = page,
                Take = take,
                IsUsed = isUsed,
                HasNextPage = codes.Count == take
            };
            return View(vm);
        }

        public IActionResult Create()
        {
            return View(new RegistrationCodeCreateVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistrationCodeCreateVM vm)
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
                ModelState.AddModelError(nameof(vm.Code), ex.Message);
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
    }
}
