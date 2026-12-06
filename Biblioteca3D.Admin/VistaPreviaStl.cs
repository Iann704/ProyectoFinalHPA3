using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using ProyectoFinalHPA3;
using GLPixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;
using GdiPixelFormat = System.Drawing.Imaging.PixelFormat;

namespace Biblioteca3D.Admin;

public class VistaPreviaStl : GLControl
{
    private MallaStl? malla;
    private int vao, vbo, programa, cantidadVertices;
    private bool listo;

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

    public VistaPreviaStl()
        : base(new GLControlSettings { APIVersion = new Version(3, 3), NumberOfSamples = 4 })
    {
        Load += AlCargar;
        Paint += AlPintar;
        Resize += (s, e) => Invalidate();

        MouseEnter += (s, e) => Focus();   // para que la rueda funcione sin hacer clic
        MouseDown += (s, e) =>
        {
            if (e.Button == MouseButtons.Left) ultimo = e.Location;
            Focus();
        };
        MouseUp += (s, e) => ultimo = null;
        MouseMove += (s, e) =>
        {
            if (ultimo == null) return;
            yaw -= (e.X - ultimo.Value.X) * 0.01f;
            pitch += (e.Y - ultimo.Value.Y) * 0.01f;
            pitch = Math.Clamp(pitch, -1.5f, 1.5f);
            ultimo = e.Location;
            Invalidate();
        };
        MouseWheel += (s, e) =>
        {
            distancia *= e.Delta > 0 ? 0.9f : 1.1f;
            distancia = Math.Clamp(distancia, radio * 0.5f, radio * 40f);
            Invalidate();
        };
    }

    // ---------- API pública ----------
    public void CargarMalla(MallaStl m)
    {
        malla = m;

        centro = new Vector3(
            (m.MinX + m.MaxX) / 2,
            (m.MinY + m.MaxY) / 2,
            (m.MinZ + m.MaxZ) / 2);

        radio = 0.5f * MathF.Sqrt(m.Ancho * m.Ancho + m.Profundo * m.Profundo + m.Alto * m.Alto);
        if (radio <= 0) radio = 1f;

        yaw = MathHelper.DegreesToRadians(-50f);
        pitch = MathHelper.DegreesToRadians(25f);
        distancia = radio / MathF.Sin(MathHelper.DegreesToRadians(22.5f)) * 1.15f;

        if (listo) SubirBuffers();
        Invalidate();
    }

    public void Vaciar()
    {
        malla = null;
        cantidadVertices = 0;
        Invalidate();
    }

    // Devuelve la vista actual como PNG cuadrado, o null si no hay modelo
    public byte[]? CapturarPng(int lado = 256)
    {
        if (!listo || malla == null) return null;

        MakeCurrent();
        Dibujar();
        byte[] png = MiniaturaPng(ClientSize.Width, ClientSize.Height, lado);
        SwapBuffers();
        return png;
    }

    // ---------- OpenGL ----------
    private void AlCargar(object? sender, EventArgs e)
    {
        MakeCurrent();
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

        listo = true;
        if (malla != null) SubirBuffers();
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

    private void SubirBuffers()
    {
        MakeCurrent();

        // Si ya había un modelo cargado, se libera antes de subir el nuevo
        if (vao != 0)
        {
            GL.DeleteBuffer(vbo);
            GL.DeleteVertexArray(vao);
        }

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
    }

    private void AlPintar(object? sender, PaintEventArgs e)
    {
        if (!listo) return;
        MakeCurrent();
        Dibujar();
        SwapBuffers();
    }

    // Dibuja la escena (sin intercambiar buffers, para poder capturarla antes)
    private void Dibujar()
    {
        int w = Math.Max(1, ClientSize.Width);
        int h = Math.Max(1, ClientSize.Height);
        GL.Viewport(0, 0, w, h);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        if (malla == null || cantidadVertices == 0) return;

        var ojo = new Vector3(
            distancia * MathF.Cos(pitch) * MathF.Cos(yaw),
            distancia * MathF.Cos(pitch) * MathF.Sin(yaw),
            distancia * MathF.Sin(pitch));

        var vista = Matrix4.LookAt(ojo, Vector3.Zero, Vector3.UnitZ);
        var modelView = Matrix4.CreateTranslation(-centro) * vista;
        var proj = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(45f), w / (float)h, radio * 0.02f, distancia + radio * 10f);

        GL.UseProgram(programa);
        GL.UniformMatrix4(GL.GetUniformLocation(programa, "uModelView"), false, ref modelView);
        GL.UniformMatrix4(GL.GetUniformLocation(programa, "uProj"), false, ref proj);
        GL.Uniform3(GL.GetUniformLocation(programa, "uColor"), 0.35f, 0.55f, 0.85f);

        GL.BindVertexArray(vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, cantidadVertices);
    }

    // Lee lo dibujado, lo recorta al cuadrado central y lo reduce a lado × lado
    private static byte[] MiniaturaPng(int ancho, int alto, int lado)
    {
        using var completa = new Bitmap(ancho, alto, GdiPixelFormat.Format32bppRgb);

        var datos = completa.LockBits(
            new Rectangle(0, 0, ancho, alto),
            ImageLockMode.WriteOnly, GdiPixelFormat.Format32bppRgb);
        try
        {
            GL.PixelStore(PixelStoreParameter.PackAlignment, 1);
            GL.ReadBuffer(ReadBufferMode.Back);
            GL.ReadPixels(0, 0, ancho, alto, GLPixelFormat.Bgra,
                          PixelType.UnsignedByte, datos.Scan0);
        }
        finally
        {
            completa.UnlockBits(datos);
        }

        // OpenGL entrega la imagen al revés
        completa.RotateFlip(RotateFlipType.RotateNoneFlipY);

        int l = Math.Min(ancho, alto);
        var origen = new Rectangle((ancho - l) / 2, (alto - l) / 2, l, l);

        using var mini = new Bitmap(lado, lado);
        using (var g = Graphics.FromImage(mini))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(completa, new Rectangle(0, 0, lado, lado), origen, GraphicsUnit.Pixel);
        }

        using var ms = new MemoryStream();
        mini.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }
}