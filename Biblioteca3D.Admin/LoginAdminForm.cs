using ProyectoFinalHPA3;

namespace Biblioteca3D.Admin;

public partial class LoginAdminForm : Form
{
    public LoginAdminForm()
    {
        InitializeComponent();
    }

    private void btnIngresar_Click(object sender, EventArgs e)
    {
        if (txtCorreo.Text.Trim() == "" || txtPassword.Text == "")
        {
            MessageBox.Show("Completa el correo y la contraseña.");
            return;
        }

        try
        {
            var usuario = UsuarioRepo.Login(txtCorreo.Text, txtPassword.Text);
            if (usuario == null)
            {
                MessageBox.Show("Correo o contraseña incorrectos.");
                return;
            }
            if (usuario.Rol != "Admin")
            {
                MessageBox.Show("Esta cuenta no tiene permisos de administrador.");
                return;
            }

            Sesion.Actual = usuario;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error de conexión:\n" + ex.Message);
        }
    }

    private void LoginAdminForm_Load(object sender, EventArgs e)
    {

    }
}