using Atlas.Pedidos;
using Atlas.Web.Helpers;
using Atlas.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atlas.Web.Controllers;

[Authorize]
public class PedidosController : Controller
{
    private readonly IPedidoRepo _pedidos;

    public PedidosController(IPedidoRepo pedidos)
    {
        _pedidos = pedidos;
    }

    [HttpGet]
    public IActionResult Index(string tab = "Activos")
    {
        int usuarioId = UsuarioClaims.ObtenerId(User);
        var todos = _pedidos.ObtenerPorUsuario(usuarioId);
        tab = EstadosPedido.NormalizarTab(tab);

        var vm = new PedidosClienteViewModel
        {
            Tab = tab,
            Pedidos = EstadosPedido.Filtrar(tab, todos).Select(p => new PedidoClienteItemViewModel
            {
                Pedido = p,
                Detalle = _pedidos.ObtenerDetalle(p.Id)
            }).ToList()
        };

        return View(vm);
    }
}
