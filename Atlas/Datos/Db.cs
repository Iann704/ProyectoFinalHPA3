using Microsoft.Data.SqlClient;

namespace Atlas.Datos;

public static class Db
{
   
    public static string ConnectionString { get; set; } =
        @"Server=localhost;Database=ProyectoFinal;User ID=atlas_app;Password=Atlas.app#2026;TrustServerCertificate=True;";

    public static SqlConnection Abrir()
    {
        var con = new SqlConnection(ConnectionString);
        con.Open();
        return con;
    }
}