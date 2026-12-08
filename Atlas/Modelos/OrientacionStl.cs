using System.Text;

namespace Atlas.Modelos;

public static class OrientacionStl
{
    public const string Marca = "Atlas Z-up mm";

    // Deja el archivo en milímetros con Z hacia arriba, que es como lo espera el visor.
    public static byte[] Normalizar(byte[] stl)
    {
        if (YaEstaNormalizado(stl))
        {
            var actual = StlReader.Leer(stl);
            // Un perfil largo (el rifle) quedó con la altura en Y. El visor usa Z.
            if (actual.Triangulos == 0 || !PerfilAcostado(actual)) return stl;
            return ReescribirGirando(actual);
        }

        var malla = StlReader.Leer(stl);
        if (malla.Triangulos == 0) return stl;

        float sx = malla.Ancho, sy = malla.Profundo, sz = malla.Alto;
        float escala = MathF.Max(sx, MathF.Max(sy, sz)) < 2f ? 1000f : 1f;
        bool zArriba = YaTieneZArriba(stl, sx, sy, sz);

        int n = malla.Triangulos * 3;
        var puntos = new float[n * 3];
        for (int i = 0; i < n; i++)
        {
            float x = malla.Vertices[i * 6] * escala;
            float y = malla.Vertices[i * 6 + 1] * escala;
            float z = malla.Vertices[i * 6 + 2] * escala;
            if (!zArriba)
                (y, z) = (-z, y);
            puntos[i * 3] = x;
            puntos[i * 3 + 1] = y;
            puntos[i * 3 + 2] = z;
        }

        return Escribir(puntos, malla.Triangulos);
    }

    public static bool YaEstaNormalizado(byte[] stl)
    {
        if (stl.Length < Marca.Length) return false;
        return Encoding.ASCII.GetString(stl, 0, Marca.Length) == Marca;
    }

    private static bool PerfilAcostado(MallaStl m)
        => m.Ancho > m.Profundo && m.Ancho > m.Alto
           && m.Profundo < 0.65f * m.Ancho
           && m.Alto < 0.35f * m.Profundo;

    private static byte[] ReescribirGirando(MallaStl malla)
    {
        int n = malla.Triangulos * 3;
        var puntos = new float[n * 3];
        for (int i = 0; i < n; i++)
        {
            float x = malla.Vertices[i * 6];
            float y = malla.Vertices[i * 6 + 1];
            float z = malla.Vertices[i * 6 + 2];
            puntos[i * 3] = x;
            puntos[i * 3 + 1] = -z;
            puntos[i * 3 + 2] = y;
        }
        return Escribir(puntos, malla.Triangulos);
    }

    private static bool YaTieneZArriba(byte[] stl, float sx, float sy, float sz)
    {
        int n = Math.Min(80, stl.Length);
        if (Encoding.ASCII.GetString(stl, 0, n).Contains("ATF", StringComparison.Ordinal))
            return true;
        if (sz > sx && sz > sy)
            return true;

        float menor = MathF.Min(sx, sy);
        float mayorCara = MathF.Max(sx, sy);
        return sz < sx && sz < sy
            && menor > 0
            && sz < 0.25f * menor
            && mayorCara / menor < 1.5f;
    }

    private static byte[] Escribir(float[] puntos, int triangulos)
    {
        var bytes = new byte[84 + triangulos * 50];
        Encoding.ASCII.GetBytes(Marca).CopyTo(bytes, 0);
        BitConverter.GetBytes(triangulos).CopyTo(bytes, 80);

        for (int t = 0; t < triangulos; t++)
        {
            int s = t * 9;
            float ax = puntos[s], ay = puntos[s + 1], az = puntos[s + 2];
            float bx = puntos[s + 3], by = puntos[s + 4], bz = puntos[s + 5];
            float cx = puntos[s + 6], cy = puntos[s + 7], cz = puntos[s + 8];
            float ux = bx - ax, uy = by - ay, uz = bz - az;
            float vx = cx - ax, vy = cy - ay, vz = cz - az;
            float nx = uy * vz - uz * vy;
            float ny = uz * vx - ux * vz;
            float nz = ux * vy - uy * vx;
            float len = MathF.Sqrt(nx * nx + ny * ny + nz * nz);
            if (len > 0) { nx /= len; ny /= len; nz /= len; }
            else { nx = 0; ny = 0; nz = 1; }

            int o = 84 + t * 50;
            EscribirFloat(bytes, o, nx);
            EscribirFloat(bytes, o + 4, ny);
            EscribirFloat(bytes, o + 8, nz);
            EscribirFloat(bytes, o + 12, ax);
            EscribirFloat(bytes, o + 16, ay);
            EscribirFloat(bytes, o + 20, az);
            EscribirFloat(bytes, o + 24, bx);
            EscribirFloat(bytes, o + 28, by);
            EscribirFloat(bytes, o + 32, bz);
            EscribirFloat(bytes, o + 36, cx);
            EscribirFloat(bytes, o + 40, cy);
            EscribirFloat(bytes, o + 44, cz);
        }

        return bytes;
    }

    private static void EscribirFloat(byte[] bytes, int offset, float valor)
        => BitConverter.GetBytes(valor).CopyTo(bytes, offset);
}
