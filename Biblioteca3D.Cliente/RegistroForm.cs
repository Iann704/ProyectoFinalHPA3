using ProyectoFinalHPA3;

namespace Biblioteca3D.Cliente;

public partial class RegistroForm : Form
{
    public RegistroForm()
    {
        InitializeComponent();
    }

    private void btnCrear_Click(object sender, EventArgs e)
    {
        if (txtNombre.Text.Trim() == "")
        {
            MessageBox.Show("Escribe tu nombre.");
            return;
        }
        if (!txtCorreo.Text.Contains('@'))
        {
            MessageBox.Show("Escribe un correo válido.");
            return;
        }
        if (txtPassword.Text.Length < 6)
        {
            MessageBox.Show("La contraseña debe tener al menos 6 caracteres.");
            return;
        }
        if (txtPassword.Text != txtConfirmar.Text)
        {
            MessageBox.Show("Las contraseñas no coinciden.");
            return;
        }

        try
        {
            bool creado = UsuarioRepo.Registrar(
                txtNombre.Text.Trim(),
                txtCorreo.Text,
                txtPassword.Text,
                string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim());

            if (!creado)
            {
                MessageBox.Show("Ese correo ya está registrado.");
                return;
            }

            MessageBox.Show("Cuenta creada. Ya puedes iniciar sesión.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error de conexión:\n" + ex.Message);
        }
    }
}