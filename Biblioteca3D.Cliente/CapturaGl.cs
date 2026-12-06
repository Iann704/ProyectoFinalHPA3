using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using OpenTK.Graphics.OpenGL4;
using GLPixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;
using GdiPixelFormat = System.Drawing.Imaging.PixelFormat;

namespace Biblioteca3D.Cliente;

public static class CapturaGl
{
    // Lee lo que OpenGL acaba de dibujar y lo devuelve como PNG cuadrado
    public static byte[] MiniaturaPng(int ancho, int alto, int lado)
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

        // OpenGL devuelve la imagen al revés (la fila 0 es la de abajo)
        completa.RotateFlip(RotateFlipType.RotateNoneFlipY);

        // Cuadrado del centro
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