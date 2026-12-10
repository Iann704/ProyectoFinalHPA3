using System.Data;
using Microsoft.Data.SqlClient;

namespace Atlas.Datos;

public static class Procedimiento
{
    public static void Ejecutar(string nombre, Action<SqlCommand>? parametros = null)
    {
        using var con = Db.Abrir();
        using var cmd = Comando(con, nombre, parametros);
        cmd.ExecuteNonQuery();
    }

    public static object? Escalar(string nombre, Action<SqlCommand>? parametros = null)
    {
        using var con = Db.Abrir();
        using var cmd = Comando(con, nombre, parametros);
        return cmd.ExecuteScalar();
    }

    public static List<T> Leer<T>(string nombre, Func<SqlDataReader, T> mapear, Action<SqlCommand>? parametros = null)
    {
        var lista = new List<T>();
        using var con = Db.Abrir();
        using var cmd = Comando(con, nombre, parametros);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(mapear(r));
        return lista;
    }

    public static T? LeerUno<T>(string nombre, Func<SqlDataReader, T?> mapear, Action<SqlCommand>? parametros = null)
        where T : class
    {
        using var con = Db.Abrir();
        using var cmd = Comando(con, nombre, parametros);
        using var r = cmd.ExecuteReader();
        return r.Read() ? mapear(r) : null;
    }

    private static SqlCommand Comando(SqlConnection con, string nombre, Action<SqlCommand>? parametros)
    {
        var cmd = new SqlCommand(nombre, con) { CommandType = CommandType.StoredProcedure };
        parametros?.Invoke(cmd);
        return cmd;
    }
}
