namespace Biblioteca3D.Admin
{
    partial class SubirModeloForm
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
            btnElegir = new Button();
            btnGuardar = new Button();
            btnCerrar = new Button();
            lblArchivo = new Label();
            lblZona = new Label();
            lblMedidas = new Label();
            txtNombre = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtDescripcion = new TextBox();
            nudPrecio = new NumericUpDown();
            label3 = new Label();
            pnlVista = new Panel();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            SuspendLayout();
            // 
            // btnElegir
            // 
            btnElegir.Location = new Point(167, 307);
            btnElegir.Name = "btnElegir";
            btnElegir.Size = new Size(159, 29);
            btnElegir.TabIndex = 0;
            btnElegir.Text = "Elegir archivo STL...";
            btnElegir.UseVisualStyleBackColor = true;
            btnElegir.Click += btnElegir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(120, 352);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(128, 29);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Subir Modelo";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(254, 352);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblArchivo
            // 
            lblArchivo.Location = new Point(26, 28);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(300, 23);
            lblArchivo.TabIndex = 3;
            lblArchivo.Text = "label1";
            // 
            // lblZona
            // 
            lblZona.BackColor = SystemColors.ActiveBorder;
            lblZona.BorderStyle = BorderStyle.FixedSingle;
            lblZona.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblZona.Location = new Point(12, 222);
            lblZona.Name = "lblZona";
            lblZona.Size = new Size(470, 70);
            lblZona.TabIndex = 4;
            lblZona.Text = "Arrastra aquí tu archivo STL";
            lblZona.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMedidas
            // 
            lblMedidas.Location = new Point(20, 51);
            lblMedidas.Name = "lblMedidas";
            lblMedidas.Size = new Size(470, 45);
            lblMedidas.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(26, 133);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 107);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 7;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(254, 107);
            label2.Name = "label2";
            label2.Size = new Size(161, 20);
            label2.TabIndex = 8;
            label2.Text = "Descripción (Opcional)";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(254, 130);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(228, 80);
            txtDescripcion.TabIndex = 9;
            // 
            // nudPrecio
            // 
            nudPrecio.Location = new Point(85, 181);
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(92, 27);
            nudPrecio.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 183);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 11;
            label3.Text = "Precio:";
            // 
            // pnlVista
            // 
            pnlVista.BorderStyle = BorderStyle.FixedSingle;
            pnlVista.Location = new Point(520, 41);
            pnlVista.Name = "pnlVista";
            pnlVista.Size = new Size(450, 420);
            pnlVista.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(576, 18);
            label4.Name = "label4";
            label4.Size = new Size(341, 20);
            label4.TabIndex = 13;
            label4.Text = "Vista previa (arrastra para rotar, rueda para zoom)\r\n";
            // 
            // SubirModeloForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 473);
            Controls.Add(label4);
            Controls.Add(pnlVista);
            Controls.Add(label3);
            Controls.Add(nudPrecio);
            Controls.Add(txtDescripcion);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Controls.Add(lblMedidas);
            Controls.Add(lblZona);
            Controls.Add(lblArchivo);
            Controls.Add(btnCerrar);
            Controls.Add(btnGuardar);
            Controls.Add(btnElegir);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SubirModeloForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Subir modelo nuevo";
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnElegir;
        private Button btnGuardar;
        private Button btnCerrar;
        private Label lblArchivo;
        private Label lblZona;
        private Label lblMedidas;
        private TextBox txtNombre;
        private Label label1;
        private Label label2;
        private TextBox txtDescripcion;
        private NumericUpDown nudPrecio;
        private Label label3;
        private Panel pnlVista;
        private Label label4;
    }
}