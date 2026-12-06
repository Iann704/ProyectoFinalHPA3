namespace Biblioteca3D.Cliente
{
    partial class CarritoForm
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
            dgvCarrito = new DataGridView();
            btnMenos = new Button();
            btnMas = new Button();
            btnQuitar = new Button();
            btnConfirmar = new Button();
            btnCerrar = new Button();
            txtNotas = new TextBox();
            label1 = new Label();
            lblTotal = new Label();
            label2 = new Label();
            lblDireccion = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // dgvCarrito
            // 
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Location = new Point(12, 12);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.Size = new Size(758, 318);
            dgvCarrito.TabIndex = 0;
            // 
            // btnMenos
            // 
            btnMenos.Location = new Point(15, 336);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(28, 29);
            btnMenos.TabIndex = 1;
            btnMenos.Text = "-";
            btnMenos.UseVisualStyleBackColor = true;
            btnMenos.Click += btnMenos_Click;
            // 
            // btnMas
            // 
            btnMas.Location = new Point(49, 336);
            btnMas.Name = "btnMas";
            btnMas.Size = new Size(28, 29);
            btnMas.TabIndex = 2;
            btnMas.Text = "+";
            btnMas.UseVisualStyleBackColor = true;
            btnMas.Click += btnMas_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(83, 336);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(94, 29);
            btnQuitar.TabIndex = 3;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(576, 512);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(94, 29);
            btnConfirmar.TabIndex = 4;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(676, 512);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // txtNotas
            // 
            txtNotas.Location = new Point(486, 386);
            txtNotas.Multiline = true;
            txtNotas.Name = "txtNotas";
            txtNotas.Size = new Size(272, 100);
            txtNotas.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(499, 351);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 7;
            label1.Text = "Notas";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(15, 386);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(49, 20);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "Total: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(206, 389);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 9;
            label2.Text = "Dirección:";
            // 
            // lblDireccion
            // 
            lblDireccion.Location = new Point(206, 431);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(252, 40);
            lblDireccion.TabIndex = 10;
            
            // 
            // CarritoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(lblDireccion);
            Controls.Add(label2);
            Controls.Add(lblTotal);
            Controls.Add(label1);
            Controls.Add(txtNotas);
            Controls.Add(btnCerrar);
            Controls.Add(btnConfirmar);
            Controls.Add(btnQuitar);
            Controls.Add(btnMas);
            Controls.Add(btnMenos);
            Controls.Add(dgvCarrito);
            MaximizeBox = false;
            Name = "CarritoForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mi Carrito";
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCarrito;
        private Button btnMenos;
        private Button btnMas;
        private Button btnQuitar;
        private Button btnConfirmar;
        private Button btnCerrar;
        private TextBox txtNotas;
        private Label label1;
        private Label lblTotal;
        private Label label2;
        private Label lblDireccion;
    }
}