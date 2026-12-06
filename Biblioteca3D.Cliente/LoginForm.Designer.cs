namespace Biblioteca3D.Cliente
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCorreo = new TextBox();
            label1 = new Label();
            btnIngresar = new Button();
            label2 = new Label();
            txtPassword = new TextBox();
            lnkRegistro = new LinkLabel();
            SuspendLayout();
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(316, 146);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(125, 27);
            txtCorreo.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(177, 153);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 1;
            label1.Text = "Correo";
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(177, 328);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(94, 29);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(177, 243);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 5;
            label2.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(316, 236);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(125, 27);
            txtPassword.TabIndex = 4;
            // 
            // lnkRegistro
            // 
            lnkRegistro.AutoSize = true;
            lnkRegistro.Location = new Point(316, 328);
            lnkRegistro.Name = "lnkRegistro";
            lnkRegistro.Size = new Size(201, 20);
            lnkRegistro.TabIndex = 6;
            lnkRegistro.TabStop = true;
            lnkRegistro.Text = "¿No tienes cuenta? Crear una";
            lnkRegistro.LinkClicked += lnkRegistro_LinkClicked;
            // 
            // LoginForm
            // 
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(569, 450);
            Controls.Add(lnkRegistro);
            Controls.Add(label2);
            Controls.Add(txtPassword);
            Controls.Add(btnIngresar);
            Controls.Add(label1);
            Controls.Add(txtCorreo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Iniciar  Sesión";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCorreo;
        private Label label1;
        private Button btnIngresar;
        private Label label2;
        private TextBox txtPassword;
        private LinkLabel lnkRegistro;
    }
}