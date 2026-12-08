using System.Security.Claims;
using Atlas.Web.Helpers;
using Atlas.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Carrito;
using Atlas.Modelos;
using Atlas.Pedidos;
using Atlas.Usuarios;

namespace Atlas.Web.Controllers;

public class CuentaController : Controller
{
    private readonly IUsuarioRepo _usuarios;
    private readonly ICarritoRepo _carrito;
    private readonly IModeloRepo _modelos;

    public CuentaController(IUsuarioRepo usuarios, ICarritoRepo carrito, IModeloRepo modelos)
    {
        _usuarios = usuarios;
        _carrito = carrito;
        _modelos = modelos;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Modelos");
        }
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        if (string.IsNullOrWhiteSpace(model.Correo) || string.IsNullOrEmpty(model.Password))
        {
            ModelState.AddModelError(string.Empty, "Correo y contraseña son obligatorios.");
            return View(model);
        }

        if (!model.Correo.Contains('@'))
        {
            ModelState.AddModelError(nameof(model.Correo), "El correo debe contener @.");
            return View(model);
        }

        try
        {
            var usuario = _usuarios.Login(model.Correo.Trim(), model.Password);
            if (usuario is null)
            {
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
                return View(model);
            }

            await IniciarSesionAsync(usuario);
            PasarCarritoDeLaSesion(usuario.Id);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Modelos");
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Error de conexión con la base de datos.");
            return View(model);
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Registro(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Modelos");
        ViewBag.ReturnUrl = returnUrl;
        return View(new RegistroViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Registro(RegistroViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        var nombre = model.Nombre.Trim();
        if (string.IsNullOrEmpty(nombre))
        {
            ModelState.AddModelError(nameof(model.Nombre), "El nombre es obligatorio.");
            return View(model);
        }

        if (!model.Correo.Contains('@'))
        {
            ModelState.AddModelError(nameof(model.Correo), "El correo debe contener @.");
            return View(model);
        }

        if (model.Password.Length < 6)
        {
            ModelState.AddModelError(nameof(model.Password), "La contraseña debe tener al menos 6 caracteres.");
            return View(model);
        }

        string? telefono = string.IsNullOrWhiteSpace(model.Telefono) ? null : model.Telefono.Trim();
        string? direccion = string.IsNullOrWhiteSpace(model.Direccion) ? null : model.Direccion.Trim();

        try
        {
            bool ok = _usuarios.Registrar(nombre, model.Correo, model.Password, telefono, direccion);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Ese correo ya está registrado.");
                return View(model);
            }

            TempData["Ok"] = "Cuenta creada. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Error de conexión con la base de datos.");
            return View(model);
        }
    }

    [Authorize]
    [HttpGet]
    public IActionResult Perfil()
    {
        try
        {
            var perfil = CargarPerfil();
            if (perfil is null)
            {
                TempData["Error"] = "No se encontró la cuenta.";
                return RedirectToAction("Index", "Modelos");
            }

            return View(perfil);
        }
        catch
        {
            TempData["Error"] = "Error de conexión con la base de datos.";
            return RedirectToAction("Index", "Modelos");
        }
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarPerfil(string? nombre, string? telefono)
    {
        nombre = nombre?.Trim() ?? "";
        telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();
        string? error = nombre switch
        {
            "" => "El nombre es obligatorio.",
            { Length: > 120 } => "El nombre no puede pasar de 120 caracteres.",
            _ when telefono is { Length: > 50 } => "El teléfono no puede pasar de 50 caracteres.",
            _ => null
        };
        if (error is not null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Perfil));
        }

        try
        {
            var actual = _usuarios.Obtener(UsuarioClaims.ObtenerId(User));
            if (actual is null)
            {
                TempData["Error"] = "No se encontró la cuenta.";
                return RedirectToAction(nameof(Perfil));
            }

            _usuarios.ActualizarPerfil(actual.Id, nombre, telefono);
            actual.Nombre = nombre;
            actual.Telefono = telefono;
            await IniciarSesionAsync(actual);
            TempData["Ok"] = "Perfil actualizado.";
        }
        catch
        {
            TempData["Error"] = "Error de conexión con la base de datos.";
        }

        return RedirectToAction(nameof(Perfil));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AgregarUbicacion(string? etiqueta, string? direccion)
    {
        if (!UbicacionValida(etiqueta, direccion, out var limpia, out var error))
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Perfil));
        }

        try
        {
            _usuarios.AgregarUbicacion(UsuarioClaims.ObtenerId(User), limpia.Etiqueta, limpia.Direccion);
            TempData["Ok"] = "Ubicación agregada.";
        }
        catch
        {
            TempData["Error"] = "Error de conexión con la base de datos.";
        }

        return RedirectToAction(nameof(Perfil));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ActualizarUbicacion(int id, string? etiqueta, string? direccion)
    {
        if (!UbicacionValida(etiqueta, direccion, out var limpia, out var error))
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Perfil));
        }

        try
        {
            bool ok = _usuarios.ActualizarUbicacion(UsuarioClaims.ObtenerId(User), id, limpia.Etiqueta, limpia.Direccion);
            TempData[ok ? "Ok" : "Error"] = ok ? "Ubicación actualizada." : "No se encontró esa ubicación.";
        }
        catch
        {
            TempData["Error"] = "Error de conexión con la base de datos.";
        }

        return RedirectToAction(nameof(Perfil));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EliminarUbicacion(int id)
    {
        try
        {
            bool ok = _usuarios.EliminarUbicacion(UsuarioClaims.ObtenerId(User), id);
            TempData[ok ? "Ok" : "Error"] = ok ? "Ubicación quitada." : "No se encontró esa ubicación.";
        }
        catch
        {
            TempData["Error"] = "Error de conexión con la base de datos.";
        }

        return RedirectToAction(nameof(Perfil));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private PerfilViewModel? CargarPerfil()
    {
        var usuario = _usuarios.Obtener(UsuarioClaims.ObtenerId(User));
        if (usuario is null) return null;

        return new PerfilViewModel
        {
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            Telefono = usuario.Telefono,
            Ubicaciones = _usuarios.ListarUbicaciones(usuario.Id)
        };
    }

    private static bool UbicacionValida(string? etiqueta, string? direccion,
        out Ubicacion limpia, out string? error)
    {
        limpia = new Ubicacion
        {
            Etiqueta = etiqueta?.Trim() ?? "",
            Direccion = direccion?.Trim() ?? ""
        };

        if (string.IsNullOrEmpty(limpia.Etiqueta))
            error = "Ponle un nombre a la ubicación.";
        else if (limpia.Etiqueta.Length > 60)
            error = "El nombre de la ubicación no puede pasar de 60 caracteres.";
        else if (string.IsNullOrEmpty(limpia.Direccion))
            error = "La dirección es obligatoria.";
        else if (limpia.Direccion.Length > 300)
            error = "La dirección no puede pasar de 300 caracteres.";
        else
            error = null;

        return error is null;
    }

    private void PasarCarritoDeLaSesion(int usuarioId)
    {
        foreach (var (modeloId, cantidad) in CarritoSesion.Leer(HttpContext.Session))
        {
            if (_modelos.ObtenerPorId(modeloId) is null) continue;
            _carrito.Agregar(usuarioId, modeloId, cantidad);
            var color = ColorImpresion.Normalizar(CarritoSesion.ColorDe(HttpContext.Session, modeloId));
            if (color is not null)
                _carrito.GuardarColor(usuarioId, modeloId, color);
        }

        CarritoSesion.Vaciar(HttpContext.Session);
    }

    private async Task IniciarSesionAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(UsuarioClaims.Id, usuario.Id.ToString()),
            new(UsuarioClaims.Nombre, usuario.Nombre),
            new(UsuarioClaims.Correo, usuario.Correo),
            new(UsuarioClaims.Rol, usuario.Rol),
            new(UsuarioClaims.Direccion, usuario.Direccion ?? ""),
            new(UsuarioClaims.Telefono, usuario.Telefono ?? "")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });
    }
}
