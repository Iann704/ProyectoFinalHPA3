namespace Biblioteca3D.Admin
{
    partial class EditarModelosForm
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
            dgvModelos = new DataGridView();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            nudPrecio = new NumericUpDown();
            chkActivo = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblMedidas = new Label();
            btnGuardar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvModelos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            SuspendLayout();
            // 
            // dgvModelos
            // 
            dgvModelos.AllowUserToAddRows = false;
            dgvModelos.AllowUserToDeleteRows = false;
            dgvModelos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvModelos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModelos.Location = new Point(12, 12);
            dgvModelos.MultiSelect = false;
            dgvModelos.Name = "dgvModelos";
            dgvModelos.ReadOnly = true;
            dgvModelos.RowHeadersVisible = false;
            dgvModelos.RowHeadersWidth = 51;
            dgvModelos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModelos.Size = new Size(570, 550);
            dgvModelos.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(640, 100);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(340, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(608, 201);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(340, 110);
            txtDescripcion.TabIndex = 2;
            // 
            // nudPrecio
            // 
            nudPrecio.Location = new Point(629, 367);
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(120, 27);
            nudPrecio.TabIndex = 3;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(608, 426);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(182, 24);
            chkActivo.TabIndex = 4;
            chkActivo.Text = "Visible en la biblioteca";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(646, 65);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 5;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(643, 161);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 6;
            label2.Text = "Descripción";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(630, 325);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 7;
            label3.Text = "Precio";
            // 
            // lblMedidas
            // 
            lblMedidas.Location = new Point(620, 470);
            lblMedidas.Name = "lblMedidas";
            lblMedidas.Size = new Size(340, 50);
            lblMedidas.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(721, 533);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 29);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar cambios";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(872, 533);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 10;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // EditarModelosForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 573);
            Controls.Add(btnCerrar);
            Controls.Add(btnGuardar);
            Controls.Add(lblMedidas);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(chkActivo);
            Controls.Add(nudPrecio);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(dgvModelos);
            Name = "EditarModelosForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar modelos";
            ((System.ComponentModel.ISupportInitialize)dgvModelos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvModelos;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private NumericUpDown nudPrecio;
        private CheckBox chkActivo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblMedidas;
        private Button btnGuardar;
        private Button btnCerrar;
    }
}