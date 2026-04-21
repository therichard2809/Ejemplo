using Microsoft.AspNetCore.Mvc;
using Ejemplo_Elara.Models;
using System.Data;
using BCrypt.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace Ejemplo_Elara.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            DataTable dt = EjemploElara_SQL.Buscar_Usuario(email);

            if (dt.Rows.Count > 0)
            {
                string storedHash = dt.Rows[0]["PasswordHash"].ToString() ?? "";

                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, dt.Rows[0]["FullName"].ToString() ?? ""),
                        new Claim(ClaimTypes.Email, dt.Rows[0]["Email"].ToString() ?? ""),
                        new Claim("UserId", dt.Rows[0]["Id"].ToString() ?? "")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                        new ClaimsPrincipal(claimsIdentity), 
                        authProperties);

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Correo o contraseña incorrectos.";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string fullName, string email, string password)
        {
            try
            {
                DataTable dt = EjemploElara_SQL.Buscar_Usuario(email);
                if (dt.Rows.Count > 0)
                {
                    ViewBag.Error = "Este correo ya está registrado.";
                    return View();
                }

                string hash = BCrypt.Net.BCrypt.HashPassword(password);
                EjemploElara_SQL.Insertar_Usuario(fullName, email, hash);
                
                TempData["Success"] = "Cuenta creada correctamente. Ya puedes iniciar sesión.";
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error en la base de datos: " + ex.Message;
                return View();
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            DataTable dt = EjemploElara_SQL.Buscar_Usuario(email);

            if (dt.Rows.Count > 0)
            {
                TempData["UserEmail"] = email;
                return RedirectToAction("ResetPassword");
            }

            ViewBag.Error = "El correo que se ingreso no es correcto y vuelva a intentarlo.";
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (TempData["UserEmail"] == null) return RedirectToAction("ForgotPassword");
            TempData.Keep("UserEmail");
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string newPassword)
        {
            string email = TempData["UserEmail"]?.ToString() ?? "";
            
            if (!string.IsNullOrEmpty(email))
            {
                string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                if (EjemploElara_SQL.Actualizar_Password(email, newHash))
                {
                    TempData["Success"] = "Contraseña actualizada correctamente. Inicie sesión.";
                    return RedirectToAction("Login");
                }
            }

            ViewBag.Error = "Ocurrió un error al actualizar la contraseña.";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}