using Atlas.Carrito;
using Atlas.Modelos;
using Atlas.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atlas.Web.Controllers;

public class ModelosController : Controller
{
    private readonly IModeloRepo _modelos;
    private readonly ICarritoRepo _carrito;

    public ModelosController(IModeloRepo modelos, ICarritoRepo carrito)
    {
        _modelos = modelos;
        _carrito = carrito;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Index(string? q = null, string orden = "nombre")
    {
        var modelos = _modelos.ListarActivos(q, orden);
        ViewBag.Busqueda = q ?? "";
        ViewBag.Orden = orden;
        return View(modelos);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Mios(string? q = null, string orden = "nombre")
    {
        var modelos = _modelos.ListarActivos(q, orden, UsuarioClaims.ObtenerId(User));
        ViewBag.Busqueda = q ?? "";
        ViewBag.Orden = orden;
        ViewBag.Mia = true;
        return View("Index", modelos);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Detalle(int id)
    {
        var modelo = _modelos.ObtenerPorId(id);
        if (modelo is null)
            return NotFound();

        Medir(modelo);
        return View(modelo);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Imagen(int id)
    {
        if (_modelos.ObtenerPorId(id) is null)
            return NotFound();

        var bytes = _modelos.ObtenerImagen(id);
        if (bytes is null || bytes.Length == 0)
            return NotFound();
        return File(bytes, "image/png");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Stl(int id)
    {
        var modelo = _modelos.ObtenerPorId(id);
        if (modelo is null)
            return NotFound();

        var bytes = _modelos.ObtenerStl(id);
        if (bytes is null || bytes.Length == 0)
            return NotFound();

        return File(bytes, "model/stl", $"{modelo.Nombre}.stl");
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AgregarCarrito(int id, int cantidad = 1)
    {
        var modelo = _modelos.ObtenerPorId(id);
        if (modelo is null)
            return NotFound();

        cantidad = CantidadCarrito.Limitar(cantidad);

        if (User.Identity?.IsAuthenticated == true)
            _carrito.Agregar(UsuarioClaims.ObtenerId(User), id, cantidad);
        else
            CarritoSesion.Agregar(HttpContext.Session, id, cantidad);

        TempData["Ok"] = $"«{modelo.Nombre}» agregado al carrito.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult GuardarMiniatura(int id, IFormFile imagen)
    {
        var modelo = _modelos.ObtenerPorId(id);
        if (modelo is null)
            return NotFound();

        if (modelo.Imagen != null)
            return Ok();

        if (imagen is null || imagen.Length == 0)
            return BadRequest();

        if (imagen.Length > 2 * 1024 * 1024)
            return BadRequest();

        using var ms = new MemoryStream();
        imagen.CopyTo(ms);
        _modelos.GuardarImagen(id, ms.ToArray());
        return Ok();
    }

    // La semilla guarda el STL sin medidas. El marketplace es público, así que se miden al abrir el detalle.
    private void Medir(Modelo3D modelo)
    {
        var bytes = _modelos.ObtenerStl(modelo.Id);
        if (bytes is null || bytes.Length == 0)
            return;

        MallaStl malla;
        try
        {
            malla = StlReader.Leer(bytes);
        }
        catch
        {
            return;
        }

        if (malla.Triangulos == 0)
            return;

        double escala = Math.Max(malla.Ancho, Math.Max(malla.Profundo, malla.Alto)) < 2f ? 1000d : 1d;
        double alCubo = escala * escala * escala;
        modelo.VolumenMm3 = malla.VolumenMm3 * alCubo;
        modelo.AnchoMm ??= (decimal)Math.Round(malla.Ancho * escala, 2, MidpointRounding.AwayFromZero);
        modelo.ProfundoMm ??= (decimal)Math.Round(malla.Profundo * escala, 2, MidpointRounding.AwayFromZero);
        modelo.AltoMm ??= (decimal)Math.Round(malla.Alto * escala, 2, MidpointRounding.AwayFromZero);
        modelo.Triangulos ??= malla.Triangulos;
    }
}
