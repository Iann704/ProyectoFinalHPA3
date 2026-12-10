namespace Atlas.Carrito;

public static class CantidadCarrito
{
    public const int Minimo = 1;
    public const int Maximo = 99;

    public static int Limitar(int cantidad)
    {
        if (cantidad < Minimo) return Minimo;
        if (cantidad > Maximo) return Maximo;
        return cantidad;
    }

    public static int? Sumar(int actual, int delta)
    {
        int nueva = actual + delta;
        if (nueva < Minimo || nueva > Maximo) return null;
        return nueva;
    }
}
