using Microsoft.Data.SqlClient;

namespace ProyectoFinalHPA3;

public static class Db
{
   
    public static string ConnectionString { get; set; } =
        @"Server=localhost;Database=ProyectoFinal;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection Abrir()
    {
        var con = new SqlConnection(ConnectionString);
        con.Open();
        return con;
    }
}