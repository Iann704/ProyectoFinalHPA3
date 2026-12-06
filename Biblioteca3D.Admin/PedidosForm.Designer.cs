namespace Biblioteca3D.Admin
{
    partial class PedidosForm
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
            cmbFiltro = new ComboBox();
            btnActualizar = new Button();
            btnCambiarEstado = new Button();
            btnSalir = new Button();
            dgvPedidos = new DataGridView();
            label1 = new Label();
            lblResumen = new Label();
            lblCliente = new Label();
            label2 = new Label();
            cmbEstado = new ComboBox();
            dgvDetalle = new DataGridView();
            btnSubirModelo = new Button();
            btnEditarModelos = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            // 
            // cmbFiltro
            // 
            cmbFiltro.FormattingEnabled = true;
            cmbFiltro.Location = new Point(919, 12);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(151, 28);
            cmbFiltro.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(525, 468);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCambiarEstado
            // 
            btnCambiarEstado.Location = new Point(525, 515);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(94, 29);
            btnCambiarEstado.TabIndex = 2;
            btnCambiarEstado.Text = "Guardar estado";
            btnCambiarEstado.UseVisualStyleBackColor = true;
            btnCambiarEstado.Click += btnCambiarEstado_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(525, 569);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Cerrar sesión";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.AllowUserToDeleteRows = false;
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Location = new Point(12, 57);
            dgvPedidos.MultiSelect = false;
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.ReadOnly = true;
            dgvPedidos.RowHeadersVisible = false;
            dgvPedidos.RowHeadersWidth = 51;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(1058, 230);
            dgvPedidos.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(790, 15);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 5;
            label1.Text = "Filtrar por estado";
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(21, 15);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(0, 20);
            lblResumen.TabIndex = 6;
            // 
            // lblCliente
            // 
            lblCliente.Location = new Point(12, 472);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(450, 130);
            lblCliente.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(502, 320);
            label2.Name = "label2";
            label2.Size = new Size(126, 20);
            label2.TabIndex = 8;
            label2.Text = "Cambiar estado a";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(502, 343);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 9;
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(12, 315);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(473, 130);
            dgvDetalle.TabIndex = 10;
            // 
            // btnSubirModelo
            // 
            btnSubirModelo.Location = new Point(790, 341);
            btnSubirModelo.Name = "btnSubirModelo";
            btnSubirModelo.Size = new Size(165, 29);
            btnSubirModelo.TabIndex = 11;
            btnSubirModelo.Text = "Subir modelo nuevo";
            btnSubirModelo.UseVisualStyleBackColor = true;
            btnSubirModelo.Click += btnSubirModelo_Click;
            // 
            // btnEditarModelos
            // 
            btnEditarModelos.Location = new Point(790, 390);
            btnEditarModelos.Name = "btnEditarModelos";
            btnEditarModelos.Size = new Size(148, 29);
            btnEditarModelos.TabIndex = 12;
            btnEditarModelos.Text = "Editar modelos";
            btnEditarModelos.UseVisualStyleBackColor = true;
            btnEditarModelos.Click += btnEditarModelos_Click;
            // 
            // PedidosForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 653);
            Controls.Add(btnEditarModelos);
            Controls.Add(btnSubirModelo);
            Controls.Add(dgvDetalle);
            Controls.Add(cmbEstado);
            Controls.Add(label2);
            Controls.Add(lblCliente);
            Controls.Add(lblResumen);
            Controls.Add(label1);
            Controls.Add(dgvPedidos);
            Controls.Add(btnSalir);
            Controls.Add(btnCambiarEstado);
            Controls.Add(btnActualizar);
            Controls.Add(cmbFiltro);
            Name = "PedidosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pedidos";
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFiltro;
        private Button btnActualizar;
        private Button btnCambiarEstado;
        private Button btnSalir;
        private DataGridView dgvPedidos;
        private Label label1;
        private Label lblResumen;
        private Label lblCliente;
        private Label label2;
        private ComboBox cmbEstado;
        private DataGridView dgvDetalle;
        private Button btnSubirModelo;
        private Button btnEditarModelos;
    }
}