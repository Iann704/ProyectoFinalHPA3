using Atlas.Carrito;

namespace Atlas.Web.Helpers;

public static class CarritoSesion
{
    private const string Clave = "carrito";
    private const string ClaveColor = "carrito-color";

    public static Dictionary<int, int> Leer(ISession session)
    {
        var map = new Dictionary<int, int>();
        var raw = session.GetString(Clave);
        if (string.IsNullOrEmpty(raw)) return map;

        foreach (var parte in raw.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var p = parte.Split(':');
            if (p.Length == 2
                && int.TryParse(p[0], out int id)
                && int.TryParse(p[1], out int cantidad)
                && cantidad > 0)
                map[id] = cantidad;
        }

        return map;
    }

    public static void Agregar(ISession session, int modeloId, int cantidad)
    {
        var map = Leer(session);
        map.TryGetValue(modeloId, out int actual);
        map[modeloId] = CantidadCarrito.Limitar(actual + cantidad);
        Guardar(session, map);
    }

    public static void Fijar(ISession session, int modeloId, int cantidad)
    {
        var map = Leer(session);
        if (cantidad < CantidadCarrito.Minimo)
            map.Remove(modeloId);
        else
            map[modeloId] = cantidad;
        Guardar(session, map);
    }

    public static string? ColorDe(ISession session, int modeloId)
    {
        var map = LeerColores(session);
        return map.TryGetValue(modeloId, out var color) ? color : null;
    }

    public static void FijarColor(ISession session, int modeloId, string color)
    {
        var map = LeerColores(session);
        map[modeloId] = color;
        GuardarColores(session, map);
    }

    public static void Quitar(ISession session, int modeloId)
    {
        var map = Leer(session);
        map.Remove(modeloId);
        Guardar(session, map);

        var colores = LeerColores(session);
        if (colores.Remove(modeloId))
            GuardarColores(session, colores);
    }

    public static void Vaciar(ISession session)
    {
        session.Remove(Clave);
        session.Remove(ClaveColor);
    }

    private static void Guardar(ISession session, Dictionary<int, int> map)
    {
        session.SetString(Clave, string.Join(',', map.Select(i => $"{i.Key}:{i.Value}")));
    }

    private static Dictionary<int, string> LeerColores(ISession session)
    {
        var map = new Dictionary<int, string>();
        var raw = session.GetString(ClaveColor);
        if (string.IsNullOrEmpty(raw)) return map;

        foreach (var parte in raw.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var p = parte.Split(':', 2);
            if (p.Length == 2 && int.TryParse(p[0], out int id) && p[1].Length == 7)
                map[id] = p[1];
        }

        return map;
    }

    private static void GuardarColores(ISession session, Dictionary<int, string> map)
    {
        if (map.Count == 0)
        {
            session.Remove(ClaveColor);
            return;
        }

        session.SetString(ClaveColor, string.Join(',', map.Select(i => $"{i.Key}:{i.Value}")));
    }
}
