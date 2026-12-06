using ProyectoFinalHPA3;

namespace Biblioteca3D.Admin;

public partial class SubirModeloForm : Form
{
    private const int MaxMb = 50;

    private byte[]? stl;
    private MallaStl? malla;
    private string nombreArchivo = "";
    private readonly VistaPreviaStl vista = new() { Dock = DockStyle.Fill };

    public SubirModeloForm()
    {
        InitializeComponent();

        pnlVista.Controls.Add(vista);

        txtNombre.MaxLength = 120;          // igual que la columna Nombre
        txtDescripcion.MaxLength = 500;     // igual que la columna Descripcion
        nudPrecio.DecimalPlaces = 2;
        nudPrecio.Minimum = 0;
        nudPrecio.Maximum = 100000;

        // Arrastrar y soltar: funciona sobre la zona y sobre todo el formulario
        AllowDrop = true;
        lblZona.AllowDrop = true;
        DragEnter += ArchivoEntra;
        DragDrop += ArchivoSuelto;
        lblZona.DragEnter += ArchivoEntra;
        lblZona.DragDrop += ArchivoSuelto;

        Limpiar();
    }

    private void Limpiar()
    {
        stl = null;
        malla = null;
        nombreArchivo = "";
        lblArchivo.Text = "Ningún archivo seleccionado";
        lblMedidas.Text = "";
        lblZona.Text = "Arrastra aquí tu archivo STL";
        txtNombre.Clear();
        txtDescripcion.Clear();
        nudPrecio.Value = 0;
        vista.Vaciar();
    }

    // ---------- Arrastrar y soltar ----------
    private void ArchivoEntra(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private void ArchivoSuelto(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] archivos || archivos.Length == 0)
            return;

        if (archivos.Length > 1)
        {
            MessageBox.Show("Arrastra un solo archivo a la vez.");
            return;
        }

        CargarArchivo(archivos[0]);
    }

    // ---------- Botón (alternativa al arrastre) ----------
    private void btnElegir_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Elegir modelo STL",
            Filter = "Modelos STL (*.stl)|*.stl",
            CheckFileExists = true
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        CargarArchivo(dlg.FileName);
    }

    // ---------- Lógica común: se usa tanto al arrastrar como con el botón ----------
    private void CargarArchivo(string ruta)
    {
        if (!string.Equals(Path.GetExtension(ruta), ".stl", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Solo se aceptan archivos .stl");
            return;
        }

        try
        {
            var info = new FileInfo(ruta);
            if (info.Length > MaxMb * 1024L * 1024L)
            {
                MessageBox.Show($"El archivo pesa más de {MaxMb} MB.");
                return;
            }

            byte[] bytes = File.ReadAllBytes(ruta);
            MallaStl m = StlReader.Leer(bytes);
            if (m.Triangulos == 0)
            {
                MessageBox.Show("El archivo no tiene triángulos o no es un STL válido.");
                return;
            }

            stl = bytes;
            malla = m;
            nombreArchivo = Path.GetFileName(ruta);

            lblArchivo.Text = nombreArchivo;
            lblZona.Text = "Listo: " + nombreArchivo + "\n(arrastra otro archivo para cambiarlo)";
            lblMedidas.Text =
                $"Dimensiones: {m.Ancho:0.##} × {m.Profundo:0.##} × {m.Alto:0.##} mm\n" +
                $"Triángulos: {m.Triangulos:N0}  |  Tamaño: {bytes.Length / 1024.0 / 1024.0:0.0} MB";

            // El nombre del modelo siempre se actualiza con el del archivo cargado
            txtNombre.Text = Path.GetFileNameWithoutExtension(ruta);

            // Muestra el modelo en la vista previa
            vista.CargarMalla(m);
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo leer el archivo:\n" + ex.Message);
        }
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        if (stl == null || malla == null)
        {
            MessageBox.Show("Elige un archivo STL.");
            return;
        }
        if (txtNombre.Text.Trim() == "")
        {
            MessageBox.Show("Escribe el nombre del modelo.");
            return;
        }
        if (nudPrecio.Value <= 0)
        {
            MessageBox.Show("El precio debe ser mayor que 0.");
            return;
        }

        var modelo = new Modelo3D
        {
            Nombre = txtNombre.Text.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                ? null : txtDescripcion.Text.Trim(),
            AnchoMm = Math.Round((decimal)malla.Ancho, 2),
            AltoMm = Math.Round((decimal)malla.Alto, 2),
            ProfundoMm = Math.Round((decimal)malla.Profundo, 2),
            Triangulos = malla.Triangulos,
            Precio = nudPrecio.Value
        };

        try
        {
            // Foto de la vista previa; si falla, el modelo se sube igual sin imagen
            byte[]? imagen = null;
            try { imagen = vista.CapturarPng(); }
            catch { }

            int id = ModeloRepo.Agregar(modelo, stl, imagen);
            MessageBox.Show($"Modelo \"{modelo.Nombre}\" agregado a la biblioteca (Id {id}).");
            Limpiar();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo guardar el modelo:\n" + ex.Message);
        }
    }

    private void btnCerrar_Click(object sender, EventArgs e)
    {
        Close();
    }
}