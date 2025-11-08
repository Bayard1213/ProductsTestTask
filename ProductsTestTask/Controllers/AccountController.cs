using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsTestTask.ViewModels;
using System.Security.Claims;

namespace ProductsTestTask.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IConfiguration configuration, ILogger<AccountController> logger    )
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Отобразить страницу логина
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if(!ModelState.IsValid)
                return View(model);

            try
            {
                var configUsername = _configuration["Auth:Username"];
                var configPassword = _configuration["Auth:Password"];

                if (string.IsNullOrEmpty(model.Username) || model.Username != configUsername || model.Password != configPassword)
                {
                    _logger.LogWarning($"Попытка входа с неверными учетными данными для пользователя: {model.Username}");
                    ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                    return View(model);
                }
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Username),
                    new Claim("IsAdmin", "true")
                };
                var claimsIdentity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe, 
                    ExpiresUtc = model.RememberMe
                        ? DateTimeOffset.UtcNow.AddDays(7) 
                        : DateTimeOffset.UtcNow.AddHours(1) 
                };
                await HttpContext.SignInAsync(
                   CookieAuthenticationDefaults.AuthenticationScheme,
                   new ClaimsPrincipal(claimsIdentity),
                   authProperties);

                _logger.LogInformation($"Пользователь {model.Username} успешно вошел в систему");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Products");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при логине: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Неожиданная ошибка при логине");
                return View(model);
            }
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                _logger.LogInformation($"Пользователь {User?.Identity?.Name} вышел из системы");

                await HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

                return Redirect("/Account/Login");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при выходе: {ex.Message}");
                return Redirect("/Account/Login");
            }
        }



        /// <summary>
        /// Страница доступа запрещено
        /// </summary>
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
