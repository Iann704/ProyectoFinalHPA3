namespace Biblioteca3D.Cliente
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvModelos = new DataGridView();
            btnVer = new Button();
            btnCerrarSesion = new Button();
            lblBienvenida = new Label();
            lblInfo = new Label();
            btnCarrito = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvModelos).BeginInit();
            SuspendLayout();
            // 
            // dgvModelos
            // 
            dgvModelos.AllowUserToAddRows = false;
            dgvModelos.AllowUserToDeleteRows = false;
            dgvModelos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModelos.Location = new Point(12, 32);
            dgvModelos.MultiSelect = false;
            dgvModelos.Name = "dgvModelos";
            dgvModelos.ReadOnly = true;
            dgvModelos.RowHeadersVisible = false;
            dgvModelos.RowHeadersWidth = 51;
            dgvModelos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModelos.Size = new Size(858, 418);
            dgvModelos.TabIndex = 0;
            // 
            // btnVer
            // 
            btnVer.Location = new Point(536, 462);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(151, 29);
            btnVer.TabIndex = 1;
            btnVer.Text = "Ver modelo 3D";
            btnVer.UseVisualStyleBackColor = true;
            btnVer.Click += btnVer_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(693, 462);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(156, 29);
            btnCerrarSesion.TabIndex = 2;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Location = new Point(12, 9);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(41, 20);
            lblBienvenida.TabIndex = 3;
            lblBienvenida.Text = "Hola";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(12, 462);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(0, 20);
            lblInfo.TabIndex = 4;
            // 
            // btnCarrito
            // 
            btnCarrito.Location = new Point(776, 0);
            btnCarrito.Name = "btnCarrito";
            btnCarrito.Size = new Size(94, 29);
            btnCarrito.TabIndex = 5;
            btnCarrito.Text = "Ver Carrito";
            btnCarrito.UseVisualStyleBackColor = true;
            btnCarrito.Click += btnCarrito_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);
            Controls.Add(btnCarrito);
            Controls.Add(lblInfo);
            Controls.Add(lblBienvenida);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnVer);
            Controls.Add(dgvModelos);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Biblioteca 3D";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvModelos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvModelos;
        private Button btnVer;
        private Button btnCerrarSesion;
        private Label lblBienvenida;
        private Label lblInfo;
        private Button btnCarrito;
    }
}
