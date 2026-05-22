using Microsoft.AspNetCore.Mvc;
using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels.Auth;

namespace PetCareManagement.MVC.Controllers
{
    [Route("[controller]")]
    public class AuthController : Controller
    {
        private readonly IAuthClientService _authClient;
        private const string AuthCookie = "auth_token";

        public AuthController(IAuthClientService authClient)
        {
            _authClient = authClient;
        }

       [HttpGet("")]
        public IActionResult Index()
        {
            return View(new AuthPageVM());
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            [Bind(Prefix = "LoginVM")] LoginVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ActiveTab"] = "login";
                return View("Index", new AuthPageVM { LoginVM = model });
            }

            try
            {
                var token = await _authClient.LoginAsync(model);

                Response.Cookies.Append(AuthCookie, token.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = model.RememberMe ? token.Expires : null  // null → session cookie
                });

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex) when (IsHandledHere(ex))
            {
                ViewBag.LoginError = ex.Message;
                TempData["ActiveTab"] = "login";
                return View("Index", new AuthPageVM { LoginVM = model });
            }
        }

        [HttpPost("register-customer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCustomer(
            [Bind(Prefix = "RegisterCustomerVM")] RegisterCustomerVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ActiveTab"] = "register";
                TempData["ActiveRegType"] = "customer";
                return View("Index", new AuthPageVM { RegisterCustomerVM = model });
            }

            try
            {
                await _authClient.RegisterCustomerAsync(model);
                TempData["SuccessMessage"] = "Registration successful! Please check your email to confirm your account.";
                TempData["ConfirmEmail"] = model.Email;
                return RedirectToAction(nameof(ConfirmEmail));
            }
            catch (Exception ex) when (IsHandledHere(ex))
            {
                ViewBag.RegisterCustomerError = ex.Message;
                TempData["ActiveTab"] = "register";
                TempData["ActiveRegType"] = "customer";
                return View("Index", new AuthPageVM { RegisterCustomerVM = model });
            }
        }

        [HttpPost("register-provider")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterServiceProvider(
            [Bind(Prefix = "RegisterServiceProviderVM")] RegisterServiceProviderVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ActiveTab"] = "register";
                TempData["ActiveRegType"] = "provider";
                return View("Index", new AuthPageVM { RegisterServiceProviderVM = model });
            }

            try
            {
                await _authClient.RegisterServiceProviderAsync(model);
                TempData["SuccessMessage"] = "Registration successful! Please check your email to confirm your account.";
                TempData["ConfirmEmail"] = model.Email;
                return RedirectToAction(nameof(ConfirmEmail));
            }
            catch (Exception ex) when (IsHandledHere(ex))
            {
                ViewBag.RegisterProviderError = ex.Message;
                TempData["ActiveTab"] = "register";
                TempData["ActiveRegType"] = "provider";
                return View("Index", new AuthPageVM { RegisterServiceProviderVM = model });
            }
        }

        [HttpGet("confirm-email")]
        public IActionResult ConfirmEmail() => View(new ConfirmEmailVM
        {
            Email = TempData["ConfirmEmail"]?.ToString() ?? string.Empty
        });

        [HttpPost("confirm-email")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _authClient.ConfirmEmailAsync(model);
                TempData["SuccessMessage"] = "Email confirmed successfully. You can now log in.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) when (IsHandledHere(ex))
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet("forgot-password")]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordVM());
        }

        [HttpPost("forgot-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _authClient.ForgotPasswordAsync(model);
                TempData["SuccessMessage"] = "Password reset instructions have been sent to your email.";
                return RedirectToAction(nameof(ResetPassword), new { email = model.Email });
            }
            catch (Exception ex) when (IsHandledHere(ex))
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet("reset-password")]
        public IActionResult ResetPassword(string email, string? token) => View(new ResetPasswordVM
        {
            Email = email,
            Token = token ?? string.Empty
        });

        [HttpPost("reset-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _authClient.ResetPasswordAsync(model);
                TempData["SuccessMessage"] = "Password reset successfully. You can now log in.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) when (IsHandledHere(ex))
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost("logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try { await _authClient.LogoutAsync(); }
            catch {  }

            Response.Cookies.Delete(AuthCookie);
            return RedirectToAction(nameof(Index));
        }
         
        private static bool IsHandledHere(Exception ex) =>
            ex is BadRequestException
              or AlreadyExistsException
              or NotFoundException
              or ForbiddenException
              or UnauthorizedAccessException
              or InvalidOperationException;
    }
}
