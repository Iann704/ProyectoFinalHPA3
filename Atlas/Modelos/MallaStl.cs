namespace Atlas.Modelos;

public class MallaStl
{
    // 6 floats por vértice: x, y, z, nx, ny, nz
    public float[] Vertices { get; set; } = Array.Empty<float>();
    public int Triangulos { get; set; }
    public double VolumenMm3 { get; set; }
    public double AreaMm2 { get; set; }
    public float MinX, MinY, MinZ, MaxX, MaxY, MaxZ;

    public float Ancho => MaxX - MinX;     // eje X
    public float Profundo => MaxY - MinY;  // eje Y
    public float Alto => MaxZ - MinZ;      // eje Z
}
