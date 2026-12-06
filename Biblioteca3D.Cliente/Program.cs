using Biblioteca3D.Cliente;

ApplicationConfiguration.Initialize();

using (var login = new LoginForm())
{
    if (login.ShowDialog() != DialogResult.OK)
        return; // cerró el login sin entrar
}

Application.Run(new Form1());