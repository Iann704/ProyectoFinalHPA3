namespace Atlas.Pedidos;

public static class ColorImpresion
{
    public const string Defecto = "#314595";

    public static bool EsHex(string? color)
        => color is { Length: 7 }
           && color[0] == '#'
           && color[1..].All(Uri.IsHexDigit);

    public static string? Normalizar(string? color)
        => EsHex(color) ? "#" + color![1..].ToLowerInvariant() : null;

    public static string Mostrar(string? color) => Normalizar(color) ?? Defecto;
}
