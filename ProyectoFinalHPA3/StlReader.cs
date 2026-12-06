using System.Globalization;
using System.Text;

namespace ProyectoFinalHPA3;

public class MallaStl
{
    // 6 floats por vértice: x, y, z, nx, ny, nz
    public float[] Vertices { get; set; } = Array.Empty<float>();
    public int Triangulos { get; set; }
    public float MinX, MinY, MinZ, MaxX, MaxY, MaxZ;

    public float Ancho => MaxX - MinX;     // eje X
    public float Profundo => MaxY - MinY;  // eje Y
    public float Alto => MaxZ - MinZ;      // eje Z
}

public static class StlReader
{

    // Lee desde bytes (modelos guardados en la base o recién elegidos)
    public static MallaStl Leer(byte[] bytes)
    {
        var pos = new List<float>();

        bool binario = false;
        if (bytes.Length >= 84)
        {
            uint n = BitConverter.ToUInt32(bytes, 80);
            binario = bytes.Length == 84L + 50L * n;
        }

        if (binario)
        {
            uint n = BitConverter.ToUInt32(bytes, 80);
            pos.Capacity = (int)n * 9;
            for (int i = 0; i < n; i++)
            {
                int o = 84 + i * 50 + 12; // se salta la normal del archivo
                for (int k = 0; k < 9; k++)
                    pos.Add(BitConverter.ToSingle(bytes, o + k * 4));
            }
        }
        else
        {
            string texto = Encoding.ASCII.GetString(bytes);
            foreach (var linea in texto.Split('\n'))
            {
                var t = linea.Trim();
                if (!t.StartsWith("vertex", StringComparison.OrdinalIgnoreCase)) continue;
                var p = t.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for (int k = 1; k <= 3; k++)
                    pos.Add(float.Parse(p[k], CultureInfo.InvariantCulture));
            }
        }

        int tris = pos.Count / 9;
        var malla = new MallaStl { Triangulos = tris };
        if (tris == 0) return malla;

        var datos = new float[tris * 18];
        malla.MinX = malla.MinY = malla.MinZ = float.MaxValue;
        malla.MaxX = malla.MaxY = malla.MaxZ = float.MinValue;

        for (int t = 0; t < tris; t++)
        {
            int s = t * 9;
            float ax = pos[s], ay = pos[s + 1], az = pos[s + 2];
            float bx = pos[s + 3], by = pos[s + 4], bz = pos[s + 5];
            float cx = pos[s + 6], cy = pos[s + 7], cz = pos[s + 8];

            // Normal calculada con el producto cruz (más confiable que la del archivo)
            float ux = bx - ax, uy = by - ay, uz = bz - az;
            float vx = cx - ax, vy = cy - ay, vz = cz - az;
            float nx = uy * vz - uz * vy;
            float ny = uz * vx - ux * vz;
            float nz = ux * vy - uy * vx;
            float len = MathF.Sqrt(nx * nx + ny * ny + nz * nz);
            if (len > 0) { nx /= len; ny /= len; nz /= len; }
            else { nx = 0; ny = 0; nz = 1; }

            for (int v = 0; v < 3; v++)
            {
                float x = pos[s + v * 3], y = pos[s + v * 3 + 1], z = pos[s + v * 3 + 2];
                int d = t * 18 + v * 6;
                datos[d] = x; datos[d + 1] = y; datos[d + 2] = z;
                datos[d + 3] = nx; datos[d + 4] = ny; datos[d + 5] = nz;

                if (x < malla.MinX) malla.MinX = x; if (x > malla.MaxX) malla.MaxX = x;
                if (y < malla.MinY) malla.MinY = y; if (y > malla.MaxY) malla.MaxY = y;
                if (z < malla.MinZ) malla.MinZ = z; if (z > malla.MaxZ) malla.MaxZ = z;
            }
        }

        malla.Vertices = datos;
        return malla;
    }
}