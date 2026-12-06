namespace Biblioteca3D.Admin;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var login = new LoginAdminForm())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        Application.Run(new PedidosForm());
    }
}