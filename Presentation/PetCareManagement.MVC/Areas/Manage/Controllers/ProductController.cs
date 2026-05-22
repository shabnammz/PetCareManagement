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
    public class ProductController : Controller
    {
        private readonly IProductClientService _productService;
        private readonly ICategoryClientService _categoryService;
        private readonly ISpeciesClientService _speciesService;

        public ProductController(IProductClientService productService, ICategoryClientService categoryService, ISpeciesClientService speciesService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _speciesService = speciesService;
        }

        public async Task<IActionResult> Index(int page = 1, int take = 10, bool archived = false)
        {
            var products = archived ? await _productService.GetAllArchivedAsync(page, take) : await _productService.GetAllAsync(page, take);

            var vm = new ProductIndexVM
            {
                Products = products,
                CurrentPage = page,
                Take = take,
                IsArchived = archived,
                HasNextPage = products.Count == take
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(long id)
        {
            if (id < 1) 
                return BadRequest();
            var vm = await _productService.GetByIdAsync(id);
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new CreateProductVM();
            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }
            try
            {
                await _productService.CreateAsync(vm);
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
            var details = await _productService.GetByIdAsync(id);
            var vm = new EditProductVM
            {
                Id = details.Id,
                Name = details.Name,
                Price = details.Price,
                Description = details.Description,
                Stock = details.Stock,
                SKU = details.SKU,
                CategoryId = details.CategoryId,
                SpeciesId = details.SpeciesId,
                CurrentMainImage = details.MainImage,
                CurrentOtherImages = details.OtherImages
            };
            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProductVM vm)
        {
            if (!ModelState.IsValid)
            {
                var details = await _productService.GetByIdAsync(vm.Id);
                vm.CurrentMainImage = details.MainImage;
                vm.CurrentOtherImages = details.OtherImages;
                await PopulateDropdowns(vm);
                return View(vm);
            }
            try
            {
                await _productService.UpdateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (AlreadyExistsException ex)
            {
                ModelState.AddModelError(nameof(vm.Name), ex.Message);
                var details = await _productService.GetByIdAsync(vm.Id);
                vm.CurrentMainImage = details.MainImage;
                vm.CurrentOtherImages = details.OtherImages;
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
            await _productService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(long id)
        {
            if (id < 1) 
                return BadRequest();
            await _productService.RestoreAsync(id);
            return RedirectToAction(nameof(Index), new { archived = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(long id)
        {
            if (id < 1) return BadRequest();
            await _productService.DeleteAsync(id);
            return RedirectToAction(nameof(Index), new { archived = true });
        }

        private async Task PopulateDropdowns(CreateProductVM vm)
        {
            var categories = await _categoryService.GetAllAsync();
            var species = await _speciesService.GetAllAsync();

            vm.Categories = categories.Select(c => new SelectListItem(c.Name, c.Id.ToString()));
            vm.Species = species.Select(s => new SelectListItem(s.Name, s.Id.ToString()));
        }

        private async Task PopulateDropdowns(EditProductVM vm)
        {
            var categories = await _categoryService.GetAllAsync();
            var species = await _speciesService.GetAllAsync();

            vm.Categories = categories.Select(c => new SelectListItem(c.Name, c.Id.ToString()));
            vm.Species = species.Select(s => new SelectListItem(s.Name, s.Id.ToString()));
        }
    } 
}
