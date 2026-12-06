using ProyectoFinalHPA3;

namespace Biblioteca3D.Admin;

public partial class PedidosForm : Form
{
    // Deben escribirse igual que en el CHECK de la tabla Pedidos
    private static readonly string[] Estados =
        { "Pendiente", "En impresion", "Listo", "Entregado", "Cancelado" };

    private List<PedidoVista> pedidos = new();
    private bool cargando;

    public PedidosForm()
    {
        InitializeComponent();

        cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;

        cmbFiltro.Items.Add("Todos");
        cmbFiltro.Items.AddRange(Estados);
        cmbFiltro.SelectedIndex = 0;
        cmbEstado.Items.AddRange(Estados);

        // Eventos conectados por código
        cmbFiltro.SelectedIndexChanged += (s, e) => CargarPedidos();
        dgvPedidos.SelectionChanged += (s, e) => MostrarSeleccion();

        Text = $"Administración - {Sesion.Actual?.Nombre}";
        CargarPedidos();
    }

    private PedidoVista? Seleccionado()
    {
        return dgvPedidos.CurrentRow?.DataBoundItem as PedidoVista;
    }

    private void CargarPedidos(int? pedidoIdASeleccionar = null)
    {
        try
        {
            string? filtro = cmbFiltro.SelectedIndex > 0
                ? cmbFiltro.SelectedItem!.ToString()
                : null;

            pedidos = PedidoRepo.ObtenerTodos(filtro);

            cargando = true;
            dgvPedidos.DataSource = null;
            dgvPedidos.DataSource = pedidos;

            dgvPedidos.Columns["Correo"].Visible = false;
            dgvPedidos.Columns["Telefono"].Visible = false;
            dgvPedidos.Columns["Direccion"].Visible = false;
            dgvPedidos.Columns["Notas"].Visible = false;

            dgvPedidos.Columns["Id"].HeaderText = "N°";
            dgvPedidos.Columns["Id"].Width = 60;
            dgvPedidos.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvPedidos.Columns["Fecha"].Width = 140;
            dgvPedidos.Columns["Cliente"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvPedidos.Columns["Estado"].Width = 120;
            dgvPedidos.Columns["Total"].DefaultCellStyle.Format = "C2";
            dgvPedidos.Columns["Total"].Width = 100;

            if (pedidoIdASeleccionar != null)
            {
                foreach (DataGridViewRow fila in dgvPedidos.Rows)
                {
                    if (((PedidoVista)fila.DataBoundItem).Id == pedidoIdASeleccionar)
                    {
                        dgvPedidos.CurrentCell = fila.Cells["Cliente"];
                        break;
                    }
                }
            }
            cargando = false;

            // El total no cuenta los pedidos cancelados
            decimal total = pedidos.Where(p => p.Estado != "Cancelado").Sum(p => p.Total);
            lblResumen.Text = $"{pedidos.Count} pedidos  |  Total (sin cancelados): {total:C2}";

            MostrarSeleccion();
        }
        catch (Exception ex)
        {
            cargando = false;
            MessageBox.Show("No se pudieron cargar los pedidos:\n" + ex.Message);
        }
    }

    private void MostrarSeleccion()
    {
        if (cargando) return;

        var p = Seleccionado();
        if (p == null)
        {
            lblCliente.Text = "";
            dgvDetalle.DataSource = null;
            cmbEstado.SelectedIndex = -1;
            return;
        }

        lblCliente.Text =
            $"Cliente: {p.Cliente}\n" +
            $"Correo: {p.Correo}\n" +
            $"Teléfono: {p.Telefono}\n" +
            $"Dirección: {p.Direccion}\n" +
            $"Notas: {p.Notas}";

        cmbEstado.SelectedItem = p.Estado;

        try
        {
            dgvDetalle.DataSource = PedidoRepo.ObtenerDetalle(p.Id);
            dgvDetalle.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvDetalle.Columns["PrecioUnitario"].HeaderText = "Precio";
            dgvDetalle.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cargar el detalle:\n" + ex.Message);
        }
    }

    private void btnActualizar_Click(object sender, EventArgs e)
    {
        CargarPedidos(Seleccionado()?.Id);
    }

    private void btnCambiarEstado_Click(object sender, EventArgs e)
    {
        var p = Seleccionado();
        if (p == null)
        {
            MessageBox.Show("Selecciona un pedido.");
            return;
        }
        if (cmbEstado.SelectedItem == null)
        {
            MessageBox.Show("Elige el nuevo estado.");
            return;
        }

        string nuevo = cmbEstado.SelectedItem.ToString()!;
        if (nuevo == p.Estado)
        {
            MessageBox.Show("El pedido ya tiene ese estado.");
            return;
        }

        if (nuevo == "Cancelado")
        {
            var r = MessageBox.Show($"¿Cancelar el pedido #{p.Id}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;
        }

        try
        {
            PedidoRepo.CambiarEstado(p.Id, nuevo);
            CargarPedidos(p.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cambiar el estado:\n" + ex.Message);
        }
    }

    private void btnSalir_Click(object sender, EventArgs e)
    {
        Sesion.Actual = null;
        Close();
    }

    private void btnSubirModelo_Click(object sender, EventArgs e)
    {
        try
        {
            using var f = new SubirModeloForm();
            f.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString());
        }
    }

    private void btnEditarModelos_Click(object sender, EventArgs e)
    {
        using var f = new EditarModelosForm();
        f.ShowDialog(this);
    }
}