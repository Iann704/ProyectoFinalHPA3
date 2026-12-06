using ProyectoFinalHPA3;

namespace Biblioteca3D.Cliente;

public partial class LoginForm : Form
{
    public LoginForm()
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
            Sesion.Actual = usuario;
            DialogResult = DialogResult.OK; // cierra el login
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error de conexión:\n" + ex.Message);
        }
    }

    private void lnkRegistro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var f = new RegistroForm();
        f.ShowDialog(this);
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {

    }
}