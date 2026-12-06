using ProyectoFinalHPA3;

namespace Biblioteca3D.Cliente;

public partial class Form1 : Form
{
    private List<Modelo3D> modelos = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        lblBienvenida.Text = $"Hola, {Sesion.Actual?.Nombre}";
        CargarModelos();
    }

    private void CargarModelos()
    {
        try
        {
            modelos = ModeloRepo.ObtenerActivos();
            dgvModelos.RowTemplate.Height = 90;
            dgvModelos.DataSource = modelos;

            // Ocultar lo que el cliente no necesita ver en la lista
            dgvModelos.Columns["Id"].Visible = false;
            dgvModelos.Columns["AnchoMm"].Visible = false;
            dgvModelos.Columns["AltoMm"].Visible = false;
            dgvModelos.Columns["ProfundoMm"].Visible = false;
            dgvModelos.Columns["Triangulos"].Visible = false;
            if (dgvModelos.Columns["Imagen"] is DataGridViewImageColumn colImg)
            {
                colImg.HeaderText = "";
                colImg.Width = 110;
                colImg.ImageLayout = DataGridViewImageCellLayout.Zoom;
                colImg.DefaultCellStyle.NullValue = null;   // sin imagen: celda vacía, no una X roja
                colImg.DisplayIndex = 0;                    // que sea la primera columna
            }

            dgvModelos.Columns["Nombre"].Width = 220;
            dgvModelos.Columns["Descripcion"].HeaderText = "Descripción";
            dgvModelos.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvModelos.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dgvModelos.Columns["Precio"].Width = 100;

            lblInfo.Text = $"{modelos.Count} modelos disponibles";
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudieron cargar los modelos:\n" + ex.Message);
        }
    }

    private Modelo3D? ModeloSeleccionado()
    {
        if (dgvModelos.CurrentRow?.DataBoundItem is Modelo3D m)
            return m;
        return null;
    }

    private void AbrirModelo()
    {

        var modelo = ModeloSeleccionado();
        if (modelo == null)
        {
            MessageBox.Show("Selecciona un modelo de la lista.");
            return;
        }

        using var visor = new VisorForm(modelo);
        visor.ShowDialog(this);
        CargarModelos();
    }

    private void btnVer_Click(object sender, EventArgs e)
    {
        AbrirModelo();
    }

    private void dgvModelos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            AbrirModelo();
    }

    private void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        Sesion.Actual = null;
        Application.Restart(); // vuelve a mostrar el login
    }

    private void btnCarrito_Click(object sender, EventArgs e)
    {
        using var f = new CarritoForm();
        f.ShowDialog(this);
    }
}