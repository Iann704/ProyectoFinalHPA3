using ProyectoFinalHPA3;

namespace Biblioteca3D.Admin;

public partial class EditarModelosForm : Form
{
    private List<ModeloAdminVista> modelos = new();
    private bool cargando;

    public EditarModelosForm()
    {
        InitializeComponent();

        txtNombre.MaxLength = 120;        // igual que la columna Nombre
        txtDescripcion.MaxLength = 500;   // igual que la columna Descripcion
        nudPrecio.DecimalPlaces = 2;
        nudPrecio.Minimum = 0;
        nudPrecio.Maximum = 100000;

        dgvModelos.SelectionChanged += (s, e) => MostrarSeleccion();

        CargarLista();
    }

    private ModeloAdminVista? Seleccionado()
    {
        return dgvModelos.CurrentRow?.DataBoundItem as ModeloAdminVista;
    }

    private void CargarLista(int? idASeleccionar = null)
    {
        try
        {
            modelos = ModeloRepo.ObtenerTodosAdmin();

            cargando = true;
            dgvModelos.DataSource = null;
            dgvModelos.DataSource = modelos;

            // Ocultar lo que no se muestra en la lista
            dgvModelos.Columns["Id"].Visible = false;
            dgvModelos.Columns["AnchoMm"].Visible = false;
            dgvModelos.Columns["AltoMm"].Visible = false;
            dgvModelos.Columns["ProfundoMm"].Visible = false;
            dgvModelos.Columns["Triangulos"].Visible = false;

            // Mismo aspecto que la lista de la biblioteca
            dgvModelos.Columns["Nombre"].Width = 180;
            dgvModelos.Columns["Descripcion"].HeaderText = "Descripción";
            dgvModelos.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvModelos.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dgvModelos.Columns["Precio"].Width = 90;
            dgvModelos.Columns["Activo"].HeaderText = "Visible";
            dgvModelos.Columns["Activo"].Width = 60;

            if (idASeleccionar != null)
            {
                foreach (DataGridViewRow fila in dgvModelos.Rows)
                {
                    if (((ModeloAdminVista)fila.DataBoundItem).Id == idASeleccionar)
                    {
                        dgvModelos.CurrentCell = fila.Cells["Nombre"];
                        break;
                    }
                }
            }
            cargando = false;

            MostrarSeleccion();
        }
        catch (Exception ex)
        {
            cargando = false;
            MessageBox.Show("No se pudieron cargar los modelos:\n" + ex.Message);
        }
    }

    private void MostrarSeleccion()
    {
        if (cargando) return;

        var m = Seleccionado();
        if (m == null)
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            nudPrecio.Value = 0;
            chkActivo.Checked = false;
            lblMedidas.Text = "";
            return;
        }

        txtNombre.Text = m.Nombre;
        txtDescripcion.Text = m.Descripcion ?? "";
        nudPrecio.Value = Math.Min(m.Precio, nudPrecio.Maximum);
        chkActivo.Checked = m.Activo;

        lblMedidas.Text = m.AnchoMm == null
            ? "Sin medidas registradas"
            : $"Dimensiones: {m.AnchoMm:0.##} × {m.ProfundoMm:0.##} × {m.AltoMm:0.##} mm\n" +
              $"Triángulos: {m.Triangulos:N0}";
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        var m = Seleccionado();
        if (m == null)
        {
            MessageBox.Show("Selecciona un modelo de la lista.");
            return;
        }
        if (txtNombre.Text.Trim() == "")
        {
            MessageBox.Show("El nombre no puede estar vacío.");
            return;
        }
        if (nudPrecio.Value <= 0)
        {
            MessageBox.Show("El precio debe ser mayor que 0.");
            return;
        }

        try
        {
            ModeloRepo.Actualizar(
                m.Id,
                txtNombre.Text.Trim(),
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                nudPrecio.Value,
                chkActivo.Checked);

            CargarLista(m.Id);   // refresca la lista y deja seleccionado el mismo modelo
            MessageBox.Show("Cambios guardados.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudieron guardar los cambios:\n" + ex.Message);
        }
    }

    private void btnCerrar_Click(object sender, EventArgs e)
    {
        Close();
    }
}