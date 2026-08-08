using CasoPractico1.Abstracciones.ModelosParaUI.Cuenta;
using CasoPractico1.Abstracciones.Seguridad;
using CasoPractico1.AccesoADatos.Identidad;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        public AccountController()
        {
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        private ApplicationSignInManager _signInManager;
        public ApplicationSignInManager SignInManager
        {
            get { return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>(); }
            private set { _signInManager = value; }
        }

        private ApplicationUserManager _userManager;
        public ApplicationUserManager UserManager
        {
            get { return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
            private set { _userManager = value; }
        }

        private ApplicationRoleManager RoleManager => HttpContext.GetOwinContext().Get<ApplicationRoleManager>();

        private IAuthenticationManager AuthenticationManager => HttpContext.GetOwinContext().Authentication;

        // GET: Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                SignInStatus resultado = await SignInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, shouldLockout: true);

                switch (resultado)
                {
                    case SignInStatus.Success:
                        return RedirectToLocal(returnUrl);
                    case SignInStatus.LockedOut:
                        ModelState.AddModelError("", "Esta cuenta fue bloqueada temporalmente por múltiples intentos fallidos. Intente de nuevo más tarde.");
                        return View(model);
                    default:
                        ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                        return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al iniciar sesión. Intente nuevamente.");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(model);
            }
        }

        // GET: Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Rol != RolesDeUsuario.Administrador && model.Rol != RolesDeUsuario.Cliente)
            {
                ModelState.AddModelError("", "El rol seleccionado no es válido.");
                return View(model);
            }

            try
            {
                var nuevoUsuario = new ApplicationUser { UserName = model.Email, Email = model.Email };
                IdentityResult resultado = await UserManager.CreateAsync(nuevoUsuario, model.Password);

                if (resultado.Succeeded)
                {
                    await AsegurarQueElRolExistaAsync(model.Rol);
                    await UserManager.AddToRoleAsync(nuevoUsuario.Id, model.Rol);

                    await SignInManager.SignInAsync(nuevoUsuario, isPersistent: false, rememberBrowser: false);
                    return RedirectToAction("Index", "Home");
                }

                AgregarErroresAlModelState(resultado);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al registrar el usuario. Intente nuevamente.");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(model);
            }
        }

        // POST: Account/LogOff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home");
        }

        private async Task AsegurarQueElRolExistaAsync(string nombreDelRol)
        {
            if (!await RoleManager.RoleExistsAsync(nombreDelRol))
            {
                await RoleManager.CreateAsync(new IdentityRole(nombreDelRol));
            }
        }

        private void AgregarErroresAlModelState(IdentityResult resultado)
        {
            foreach (string error in resultado.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _userManager?.Dispose();
                _userManager = null;
                _signInManager?.Dispose();
                _signInManager = null;
            }
            base.Dispose(disposing);
        }
    }
}
