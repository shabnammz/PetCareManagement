using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Areas.Manage.Controllers
{
    [Area("Manage")]
    //[Authorize(Roles = "Admin")]
    public class TimeSlotController : Controller
    {
        private readonly ITimeSlotClientService _service;

        public TimeSlotController(ITimeSlotClientService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(int page = 1, int take = 10, bool archived = false)
        {
            var timeSlots = archived ? await _service.GetAllArchivedAsync(page, take) : await _service.GetAllAsync(page, take);

            var vm = new TimeSlotIndexVM
            {
                TimeSlots = timeSlots,
                CurrentPage = page,
                Take = take,
                IsArchived = archived,
                HasNextPage = timeSlots.Count == take
            };
            return View(vm);
        }

        public IActionResult Create()
        {
            return View(new TimeSlotCreateVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TimeSlotCreateVM vm)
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
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
            catch (BadRequestException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Edit(long id)
        {
            if (id < 1) 
                return BadRequest();
            var details = await _service.GetByIdAsync(id);
            var vm = new TimeSlotEditVM
            {
                Id = details.Id,
                StartTime = details.StartTime,
                EndTime = details.EndTime
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TimeSlotEditVM vm)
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
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
            catch (BadRequestException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index), new { archived = true });
        }
    }
}
