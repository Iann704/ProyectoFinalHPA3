using Atlas.Modelos;
using Atlas.Pedidos;
using Atlas.Web.Helpers;
using Atlas.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atlas.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IPedidoRepo _pedidos;
    private readonly IModeloRepo _modelos;
    private readonly CargaModelo _carga;
    private readonly CambioEstadoPedido _cambioEstado;

    public AdminController(
        IPedidoRepo pedidos,
        IModeloRepo modelos,
        CargaModelo carga,
        CambioEstadoPedido cambioEstado)
    {
        _pedidos = pedidos;
        _modelos = modelos;
        _carga = carga;
        _cambioEstado = cambioEstado;
    }

    [HttpGet]
    public IActionResult Index(string? estado = null, int? id = null, int? pieza = null)
    {
        string? filtro = string.IsNullOrWhiteSpace(estado) || estado == "Todos" || !EstadosPedido.EsConocido(estado)
            ? null
            : estado;

        var realizados = _pedidos.ObtenerTodos(null);
        var vm = new AdminPedidosViewModel
        {
            FiltroEstado = filtro,
            Realizados = realizados,
            Pedidos = filtro is null
                ? realizados
                : realizados.Where(p => p.Estado == filtro).ToList()
        };

        if (id is int sid)
        {
            vm.Seleccionado = realizados.FirstOrDefault(p => p.Id == sid);
            if (vm.Seleccionado is not null)
            {
                vm.Detalle = _pedidos.ObtenerDetalle(sid);
                vm.PiezaId = pieza;
            }
        }

        return View(vm);
    }

    [HttpGet]
    public IActionResult PiezaStl(int pedidoId, int modeloId)
    {
        if (!_pedidos.ObtenerDetalle(pedidoId).Any(d => d.ModeloId == modeloId))
            return NotFound();

        var bytes = _modelos.ObtenerStl(modeloId);
        if (bytes is null || bytes.Length == 0)
            return NotFound();

        return File(bytes, "model/stl");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id, string estado, string? filtro = null)
    {
        var resultado = _cambioEstado.Ejecutar(id, estado);
        if (!resultado.Encontrado)
            return NotFound();

        if (resultado.Error is not null)
        {
            TempData["Error"] = resultado.Error;
            return RedirectToAction(nameof(Index), new { estado = filtro, id });
        }

        TempData["Ok"] = $"Pedido #{id} actualizado a «{estado}».";
        return RedirectToAction(nameof(Index), new { estado = filtro, id });
    }

    [HttpGet]
    public IActionResult Subir()
    {
        return View(new SubirModeloViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(CargaModelo.MaxBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = CargaModelo.MaxBytes)]
    public IActionResult Subir(SubirModeloViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.ArchivoStl is null || model.ArchivoStl.Length == 0)
        {
            ModelState.AddModelError(nameof(model.ArchivoStl), "Debes seleccionar un archivo STL.");
            return View(model);
        }

        var archivo = model.ArchivoStl;
        var resultado = _carga.Ejecutar(
            archivo.FileName,
            archivo.Length,
            model.Precio,
            () =>
            {
                using var ms = new MemoryStream();
                archivo.CopyTo(ms);
                return ms.ToArray();
            },
            model.Nombre,
            model.Descripcion,
            UsuarioClaims.ObtenerId(User));

        if (!resultado.Ok)
        {
            ModelState.AddModelError(resultado.Campo!, resultado.Mensaje!);
            return View(model);
        }

        TempData["Ok"] = $"Modelo «{resultado.Nombre}» creado con Id {resultado.Id}.";
        return RedirectToAction(nameof(Subir));
    }

    [HttpGet]
    public IActionResult Editar(int? id = null)
    {
        var modelos = _modelos.ObtenerTodosAdmin(UsuarioClaims.ObtenerId(User));
        var vm = new EditarModelosListaViewModel { Modelos = modelos };

        var seleccionado = id is int sid
            ? modelos.FirstOrDefault(m => m.Id == sid)
            : modelos.FirstOrDefault();

        if (seleccionado is not null)
            vm.Seleccionado = Mapear(seleccionado);

        return View(vm);
    }

    [HttpGet]
    public IActionResult Stl(int id)
    {
        var bytes = _modelos.ObtenerStl(id, UsuarioClaims.ObtenerId(User));
        if (bytes is null || bytes.Length == 0)
            return NotFound();

        return File(bytes, "model/stl");
    }

    [HttpGet]
    public IActionResult Imagen(int id)
    {
        var bytes = _modelos.ObtenerImagen(id, UsuarioClaims.ObtenerId(User));
        if (bytes is null || bytes.Length == 0)
            return NotFound();

        return File(bytes, "image/png");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(EditarModeloViewModel model)
    {
        model.Activo = Request.Form["Activo"].Contains("true");

        int usuarioId = UsuarioClaims.ObtenerId(User);
        var modelos = _modelos.ObtenerTodosAdmin(usuarioId);
        var guardado = modelos.FirstOrDefault(m => m.Id == model.Id);
        if (guardado is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(model.Nombre) || model.Precio <= 0)
        {
            ModelState.AddModelError(string.Empty, "Nombre obligatorio y precio mayor que 0.");
            model.AnchoMm = guardado.AnchoMm;
            model.AltoMm = guardado.AltoMm;
            model.ProfundoMm = guardado.ProfundoMm;
            model.Triangulos = guardado.Triangulos;
            model.Nombre = string.IsNullOrWhiteSpace(model.Nombre) ? guardado.Nombre : model.Nombre;

            Medir(model);
            return View(new EditarModelosListaViewModel
            {
                Modelos = modelos,
                Seleccionado = model
            });
        }

        if (!_modelos.Actualizar(
            model.Id,
            usuarioId,
            model.Nombre.Trim(),
            string.IsNullOrWhiteSpace(model.Descripcion) ? null : model.Descripcion.Trim(),
            Math.Round(model.Precio, 2),
            model.Activo))
            return NotFound();

        TempData["Ok"] = $"Modelo «{model.Nombre.Trim()}» actualizado.";
        return RedirectToAction(nameof(Editar), new { id = model.Id });
    }

    private EditarModeloViewModel Mapear(ModeloAdminVista modelo)
    {
        var vm = new EditarModeloViewModel
        {
            Id = modelo.Id,
            Nombre = modelo.Nombre,
            Descripcion = modelo.Descripcion,
            Precio = modelo.Precio,
            Activo = modelo.Activo,
            AnchoMm = modelo.AnchoMm,
            AltoMm = modelo.AltoMm,
            ProfundoMm = modelo.ProfundoMm,
            Triangulos = modelo.Triangulos
        };
        Medir(vm);
        return vm;
    }

    private void Medir(EditarModeloViewModel model)
    {
        var stl = _modelos.ObtenerStl(model.Id, UsuarioClaims.ObtenerId(User));
        if (stl is null || stl.Length == 0)
            return;

        try
        {
            var malla = StlReader.Leer(stl);
            model.VolumenMm3 = malla.VolumenMm3;
            model.AreaMm2 = malla.AreaMm2;
            model.Desglose = CotizacionImpresion.Calcular(malla.VolumenMm3, malla.AreaMm2);
        }
        catch
        {
            model.Desglose = null;
        }
    }
}
