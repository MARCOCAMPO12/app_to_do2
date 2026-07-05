using Microsoft.AspNetCore.Mvc;
using app_to_do.Models;
using app_to_do.Services;

namespace app_to_do.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;
        private readonly DogWcfClientService _dogService;  

        //  AHORA RECIBE DOS SERVICIOS
        public AccountController(
            AuthService authService,
            DogWcfClientService dogService)
        {
            _authService = authService;
            _dogService = dogService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool valido = _authService.ValidarUsuario(
                model.Usuario ?? "",
                model.Password ?? "");

            if (valido)
            {
                //  GUARDAR EL USUARIO PARA MOSTRARLO EN WELCOME
                TempData["Usuario"] = model.Usuario;
                return RedirectToAction("Welcome");
            }

            return RedirectToAction("Error");
        }

        //  AHORA WELCOME ES ASÍNCRONO Y OBTIENE EL PERRITO
        public async Task<IActionResult> Welcome()
        {
            ViewBag.Usuario = TempData["Usuario"];

            var dogModel = await _dogService.ObtenerPerritoDelDia();

            ViewBag.ImagenPerrito = dogModel.ImagenUrl;
            ViewBag.MensajePerrito = dogModel.Mensaje;

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}