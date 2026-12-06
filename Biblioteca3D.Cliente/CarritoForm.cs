using ProyectoFinalHPA3;

namespace Biblioteca3D.Cliente;

public partial class CarritoForm : Form
{
    private List<CarritoItemVista> items = new();

    public CarritoForm()
    {
        InitializeComponent();

        string direccion = Sesion.Actual?.Direccion ?? "";
        lblDireccion.Text = direccion != ""
            ? direccion
            : "No tienes una dirección registrada.";

        Recargar();
    }

    private void Recargar(int? modeloIdASeleccionar = null)
    {
        try
        {
            items = CarritoRepo.Obtener(Sesion.Actual!.Id);
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = items;

            dgvCarrito.Columns["ModeloId"].Visible = false;
            dgvCarrito.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvCarrito.Columns["PrecioUnitario"].HeaderText = "Precio";
            dgvCarrito.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
            dgvCarrito.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            // Volver a seleccionar la fila que se estaba usando
            if (modeloIdASeleccionar != null)
            {
                foreach (DataGridViewRow fila in dgvCarrito.Rows)
                {
                    if (((CarritoItemVista)fila.DataBoundItem).ModeloId == modeloIdASeleccionar)
                    {
                        dgvCarrito.CurrentCell = fila.Cells["Nombre"];
                        break;
                    }
                }
            }

            lblTotal.Text = $"Total: {items.Sum(i => i.Subtotal):C2}";
            btnConfirmar.Enabled = items.Count > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cargar el carrito:\n" + ex.Message);
        }
    }

    private CarritoItemVista? Seleccionado()
    {
        return dgvCarrito.CurrentRow?.DataBoundItem as CarritoItemVista;
    }

    private void CambiarCantidad(int delta)
    {
        var item = Seleccionado();
        if (item == null)
        {
            MessageBox.Show("Selecciona un modelo del carrito.");
            return;
        }

        int nueva = item.Cantidad + delta;
        if (nueva < 1 || nueva > 99) return;

        try
        {
            CarritoRepo.CambiarCantidad(Sesion.Actual!.Id, item.ModeloId, nueva);
            Recargar(item.ModeloId);
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cambiar la cantidad:\n" + ex.Message);
        }
    }

    private void btnMas_Click(object sender, EventArgs e)
    {
        CambiarCantidad(+1);
    }

    private void btnMenos_Click(object sender, EventArgs e)
    {
        CambiarCantidad(-1);
    }

    private void btnQuitar_Click(object sender, EventArgs e)
    {
        var item = Seleccionado();
        if (item == null)
        {
            MessageBox.Show("Selecciona un modelo del carrito.");
            return;
        }

        try
        {
            CarritoRepo.Quitar(Sesion.Actual!.Id, item.ModeloId);
            Recargar();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo quitar el modelo:\n" + ex.Message);
        }
    }

    private void btnConfirmar_Click(object sender, EventArgs e)
    {
        if (items.Count == 0)
        {
            MessageBox.Show("Tu carrito está vacío.");
            return;
        }

        string direccion = Sesion.Actual?.Direccion?.Trim() ?? "";
        if (direccion == "")
        {
            MessageBox.Show("Tu cuenta no tiene una dirección registrada, " +
                            "así que no podemos enviar el pedido.");
            return;
        }

        var respuesta = MessageBox.Show(
            $"¿Confirmar el pedido por {items.Sum(i => i.Subtotal):C2}?\n\n" +
            $"Se enviará a:\n{direccion}",
            "Confirmar pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        try
        {
            int pedidoId = PedidoRepo.Crear(
                Sesion.Actual!.Id,
                direccion,
                string.IsNullOrWhiteSpace(txtNotas.Text) ? null : txtNotas.Text.Trim());

            if (pedidoId == 0)
            {
                MessageBox.Show("Tu carrito está vacío.");
                Recargar();
                return;
            }

            MessageBox.Show($"Pedido #{pedidoId} creado. ¡Gracias!");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo crear el pedido:\n" + ex.Message);
        }
    }

    private void btnCerrar_Click(object sender, EventArgs e)
    {
        Close();
    }
}