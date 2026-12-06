using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using ProyectoFinalHPA3;

namespace Biblioteca3D.Cliente;

public partial class VisorForm : Form
{
    private readonly Modelo3D modelo;
    private GLControl? gl;
    private MallaStl? malla;

    private int vao, vbo, programa, cantidadVertices;
    private bool listo;
    private bool capturarImagen;

    private Vector3 centro;
    private float radio = 1f;
    private float distancia = 1f;
    private float yaw, pitch;
    private Point? ultimo;

    private const string VertexShader = @"#version 330 core
layout(location = 0) in vec3 aPos;
layout(location = 1) in vec3 aNormal;
uniform mat4 uModelView;
uniform mat4 uProj;
out vec3 vNormal;
void main()
{
    vNormal = mat3(uModelView) * aNormal;
    gl_Position = uProj * uModelView * vec4(aPos, 1.0);
}";

    private const string FragmentShader = @"#version 330 core
in vec3 vNormal;
out vec4 FragColor;
uniform vec3 uColor;
void main()
{
    vec3 n = normalize(vNormal);
    vec3 l1 = normalize(vec3(0.4, 0.6, 1.0));
    vec3 l2 = normalize(vec3(-0.6, -0.2, 0.5));
    float d = abs(dot(n, l1)) * 0.75 + abs(dot(n, l2)) * 0.25;
    FragColor = vec4(uColor * (0.25 + 0.75 * d), 1.0);
}";

    public VisorForm(Modelo3D modelo)
    {
        InitializeComponent();
        this.modelo = modelo;

        lblNombre.Text = modelo.Nombre;
        lblDescripcion.Text = modelo.Descripcion ?? "";
        lblPrecio.Text = modelo.Precio.ToString("C2");
        lblDimensiones.Text = "";
        lblTriangulos.Text = "";

        if (CargarMalla())
            CrearVisor();
    }

    // ---------- Lectura del archivo ----------
    private bool CargarMalla()
    {
        try
        {
            byte[]? stl = ModeloRepo.ObtenerStl(modelo.Id);
            if (stl == null)
            {
                lblDimensiones.Text = "El modelo no tiene archivo.";
                return false;
            }
            malla = StlReader.Leer(stl);
        }
        catch (Exception ex)
        {
            lblDimensiones.Text = "No se pudo leer el archivo.";
            MessageBox.Show("Error al leer el STL:\n" + ex.Message);
            return false;
        }

        if (malla.Triangulos == 0)
        {
            lblDimensiones.Text = "El archivo no tiene triángulos.";
            return false;
        }

        centro = new Vector3(
            (malla.MinX + malla.MaxX) / 2,
            (malla.MinY + malla.MaxY) / 2,
            (malla.MinZ + malla.MaxZ) / 2);

        radio = 0.5f * MathF.Sqrt(
            malla.Ancho * malla.Ancho + malla.Profundo * malla.Profundo + malla.Alto * malla.Alto);
        if (radio <= 0) radio = 1f;

        ReiniciarVista();

        lblDimensiones.Text =
            $"Dimensiones: {malla.Ancho:0.##} × {malla.Profundo:0.##} × {malla.Alto:0.##} mm";
        lblTriangulos.Text = $"Triángulos: {malla.Triangulos:N0}";
        return true;
    }

    // ---------- Control OpenGL ----------
    private void CrearVisor()
    {
        gl = new GLControl(new GLControlSettings
        {
            APIVersion = new Version(3, 3),
            NumberOfSamples = 4
        })
        {
            Dock = DockStyle.Fill
        };

        gl.Load += GlLoad;
        gl.Paint += GlPaint;
        gl.Resize += (s, e) => gl.Invalidate();

        gl.MouseDown += (s, e) =>
        {
            if (e.Button == MouseButtons.Left) ultimo = e.Location;
            gl.Focus();
        };
        gl.MouseUp += (s, e) => ultimo = null;
        gl.MouseMove += (s, e) =>
        {
            if (ultimo == null) return;
            yaw -= (e.X - ultimo.Value.X) * 0.01f;
            pitch += (e.Y - ultimo.Value.Y) * 0.01f;
            pitch = Math.Clamp(pitch, -1.5f, 1.5f);
            ultimo = e.Location;
            gl.Invalidate();
        };
        gl.MouseWheel += (s, e) =>
        {
            distancia *= e.Delta > 0 ? 0.9f : 1.1f;
            distancia = Math.Clamp(distancia, radio * 0.5f, radio * 40f);
            gl.Invalidate();
        };

        pnlVisor.Controls.Add(gl);
    }

    private void GlLoad(object? sender, EventArgs e)
    {
        gl!.MakeCurrent();
        GL.ClearColor(0.86f, 0.88f, 0.92f, 1f);
        GL.Enable(EnableCap.DepthTest);

        int vs = Compilar(ShaderType.VertexShader, VertexShader);
        int fs = Compilar(ShaderType.FragmentShader, FragmentShader);
        programa = GL.CreateProgram();
        GL.AttachShader(programa, vs);
        GL.AttachShader(programa, fs);
        GL.LinkProgram(programa);
        GL.GetProgram(programa, GetProgramParameterName.LinkStatus, out int ok);
        if (ok == 0) throw new Exception(GL.GetProgramInfoLog(programa));
        GL.DeleteShader(vs);
        GL.DeleteShader(fs);

        vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);
        vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer,
            malla!.Vertices.Length * sizeof(float), malla.Vertices, BufferUsageHint.StaticDraw);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);

        cantidadVertices = malla.Triangulos * 3;
        listo = true;
    }

    private static int Compilar(ShaderType tipo, string fuente)
    {
        int s = GL.CreateShader(tipo);
        GL.ShaderSource(s, fuente);
        GL.CompileShader(s);
        GL.GetShader(s, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception(GL.GetShaderInfoLog(s));
        return s;
    }

    private void GlPaint(object? sender, PaintEventArgs e)
    {
        if (!listo || gl == null) return;
        gl.MakeCurrent();

        int w = Math.Max(1, gl.ClientSize.Width);
        int h = Math.Max(1, gl.ClientSize.Height);
        GL.Viewport(0, 0, w, h);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        // Cámara orbital (eje Z hacia arriba, como en los STL)
        var ojo = new Vector3(
            distancia * MathF.Cos(pitch) * MathF.Cos(yaw),
            distancia * MathF.Cos(pitch) * MathF.Sin(yaw),
            distancia * MathF.Sin(pitch));

        var vista = Matrix4.LookAt(ojo, Vector3.Zero, Vector3.UnitZ);
        var modeloM = Matrix4.CreateTranslation(-centro);
        var modelView = modeloM * vista;
        var proj = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(45f), w / (float)h, radio * 0.02f, distancia + radio * 10f);

        GL.UseProgram(programa);
        GL.UniformMatrix4(GL.GetUniformLocation(programa, "uModelView"), false, ref modelView);
        GL.UniformMatrix4(GL.GetUniformLocation(programa, "uProj"), false, ref proj);
        GL.Uniform3(GL.GetUniformLocation(programa, "uColor"), 0.35f, 0.55f, 0.85f);

        GL.BindVertexArray(vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, cantidadVertices);
        if (capturarImagen)
        {
            capturarImagen = false;
            try
            {
                byte[] png = CapturaGl.MiniaturaPng(w, h, 256);
                ModeloRepo.GuardarImagen(modelo.Id, png);
                modelo.Imagen = png;
            }
            catch { /* no es crítico para ver el modelo */ }
        }

        gl.SwapBuffers();
    }

    private void ReiniciarVista()
    {
        yaw = MathHelper.DegreesToRadians(-50f);
        pitch = MathHelper.DegreesToRadians(25f);
        // Distancia para que el modelo quepa completo en pantalla
        distancia = radio / MathF.Sin(MathHelper.DegreesToRadians(22.5f)) * 1.15f;
        gl?.Invalidate();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (listo && gl != null)
        {
            gl.MakeCurrent();
            GL.DeleteBuffer(vbo);
            GL.DeleteVertexArray(vao);
            GL.DeleteProgram(programa);
        }
        base.OnFormClosed(e);
    }

    // ---------- Botones ----------
    private void btnAgregar_Click(object sender, EventArgs e)
    {
        if (Sesion.Actual == null) return;
        try
        {
            CarritoRepo.Agregar(Sesion.Actual.Id, modelo.Id, (int)nudCantidad.Value);
            MessageBox.Show($"Se agregó al carrito: {modelo.Nombre} × {(int)nudCantidad.Value}");
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo agregar al carrito:\n" + ex.Message);
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (listo && modelo.Imagen == null)
        {
            capturarImagen = true;
            gl?.Invalidate();
        }
    }

    private void btnRestablecer_Click(object sender, EventArgs e)
    {
        ReiniciarVista();
    }

    private void btnVolver_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void VisorForm_Load(object sender, EventArgs e)
    {

    }
}