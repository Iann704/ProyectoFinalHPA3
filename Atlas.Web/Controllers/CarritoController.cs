using Atlas.Carrito;
using Atlas.Modelos;
using Atlas.Pedidos;
using Atlas.Usuarios;
using Atlas.Web.Helpers;
using Atlas.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atlas.Web.Controllers;

[AllowAnonymous]
public class CarritoController : Controller
{
    private readonly ICarritoRepo _carrito;
    private readonly IModeloRepo _modelos;
    private readonly IUsuarioRepo _usuarios;
    private readonly ConfirmarPedido _confirmar;

    public CarritoController(ICarritoRepo carrito, IModeloRepo modelos, IUsuarioRepo usuarios, ConfirmarPedido confirmar)
    {
        _carrito = carrito;
        _modelos = modelos;
        _usuarios = usuarios;
        _confirmar = confirmar;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new CarritoViewModel
        {
            Items = ItemsActuales(),
            Ubicaciones = User.Identity?.IsAuthenticated == true
                ? _usuarios.ListarUbicaciones(UsuarioClaims.ObtenerId(User))
                : []
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarCantidad(int modeloId, int delta)
    {
        var item = ItemsActuales().FirstOrDefault(i => i.ModeloId == modeloId);
        if (item is null)
        {
            TempData["Error"] = "Selecciona un modelo del carrito.";
            return RedirectToAction(nameof(Index));
        }

        int? nueva = CantidadCarrito.Sumar(item.Cantidad, delta);
        if (nueva is null)
            return RedirectToAction(nameof(Index));

        if (User.Identity?.IsAuthenticated == true)
            _carrito.CambiarCantidad(UsuarioClaims.ObtenerId(User), modeloId, nueva.Value);
        else
            CarritoSesion.Fijar(HttpContext.Session, modeloId, nueva.Value);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult GuardarColor(int modeloId, string? color)
    {
        var hex = ColorImpresion.Normalizar(color);
        if (hex is null)
        {
            TempData["Error"] = "El color tiene que ser un código hexadecimal de 6 dígitos.";
            return RedirectToAction(nameof(Index));
        }

        if (ItemsActuales().All(i => i.ModeloId != modeloId))
        {
            TempData["Error"] = "Selecciona un modelo del carrito.";
            return RedirectToAction(nameof(Index));
        }

        if (User.Identity?.IsAuthenticated == true)
            _carrito.GuardarColor(UsuarioClaims.ObtenerId(User), modeloId, hex);
        else
            CarritoSesion.FijarColor(HttpContext.Session, modeloId, hex);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Quitar(int modeloId)
    {
        if (User.Identity?.IsAuthenticated == true)
            _carrito.Quitar(UsuarioClaims.ObtenerId(User), modeloId);
        else
            CarritoSesion.Quitar(HttpContext.Session, modeloId);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Confirmar(int ubicacionId, string? notas)
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Login", "Cuenta", new { returnUrl = Url.Action(nameof(Index)) });

        int usuarioId = UsuarioClaims.ObtenerId(User);
        var ubicacion = _usuarios.ListarUbicaciones(usuarioId)
            .FirstOrDefault(u => u.Id == ubicacionId);
        if (ubicacion is null)
        {
            TempData["Error"] = "Elige una ubicación de entrega.";
            return RedirectToAction(nameof(Index));
        }

        var resultado = _confirmar.Ejecutar(usuarioId, ubicacion.Direccion, notas);

        if (!resultado.Ok)
        {
            TempData["Error"] = resultado.Error;
            return RedirectToAction(nameof(Index));
        }

        TempData["Ok"] = $"Pedido #{resultado.PedidoId} creado. ¡Gracias!";
        return RedirectToAction("Index", "Pedidos");
    }

    private List<CarritoItemVista> ItemsActuales()
    {
        if (User.Identity?.IsAuthenticated == true)
            return _carrito.Obtener(UsuarioClaims.ObtenerId(User));

        var items = new List<CarritoItemVista>();
        foreach (var (modeloId, cantidad) in CarritoSesion.Leer(HttpContext.Session))
        {
            var modelo = _modelos.ObtenerPorId(modeloId);
            if (modelo is null) continue;
            items.Add(new CarritoItemVista
            {
                ModeloId = modeloId,
                Nombre = modelo.Nombre,
                PrecioUnitario = modelo.Precio,
                Cantidad = cantidad,
                ColorImpresion = CarritoSesion.ColorDe(HttpContext.Session, modeloId)
            });
        }

        return items;
    }
}
