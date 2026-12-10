using System.Security.Claims;

namespace Atlas.Web.Helpers;

public static class UsuarioClaims
{
    public const string Id = ClaimTypes.NameIdentifier;
    public const string Nombre = ClaimTypes.Name;
    public const string Correo = ClaimTypes.Email;
    public const string Rol = ClaimTypes.Role;
    public const string Direccion = "Direccion";
    public const string Telefono = "Telefono";

    public static int ObtenerId(ClaimsPrincipal user)
        => int.Parse(user.FindFirstValue(Id)!);

    public static string ObtenerNombre(ClaimsPrincipal user)
        => user.FindFirstValue(Nombre) ?? "";

    public static string? ObtenerDireccion(ClaimsPrincipal user)
    {
        var d = user.FindFirstValue(Direccion);
        return string.IsNullOrWhiteSpace(d) ? null : d;
    }

    public static string Iniciales(ClaimsPrincipal user)
    {
        var nombre = ObtenerNombre(user).Trim();
        if (string.IsNullOrEmpty(nombre)) return "?";
        var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length == 1) return partes[0][..Math.Min(2, partes[0].Length)].ToUpperInvariant();
        return $"{partes[0][0]}{partes[^1][0]}".ToUpperInvariant();
    }

    public static bool EsAdmin(ClaimsPrincipal user)
        => user.IsInRole("Admin");
}
