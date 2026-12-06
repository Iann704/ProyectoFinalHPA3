namespace Biblioteca3D.Cliente
{
    partial class VisorForm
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
            pnlVisor = new Panel();
            lblNombre = new Label();
            lblDescripcion = new Label();
            lblDimensiones = new Label();
            lblTriangulos = new Label();
            lblPrecio = new Label();
            label1 = new Label();
            nudCantidad = new NumericUpDown();
            btnAgregar = new Button();
            btnRestablecer = new Button();
            btnVolver = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // pnlVisor
            // 
            pnlVisor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlVisor.Location = new Point(12, 12);
            pnlVisor.Name = "pnlVisor";
            pnlVisor.Size = new Size(660, 590);
            pnlVisor.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNombre.Font = new Font("Segoe UI", 16F);
            lblNombre.Location = new Point(689, 48);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(340, 60);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "label1";
            // 
            // lblDescripcion
            // 
            lblDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDescripcion.Location = new Point(689, 123);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(340, 90);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "label1";
            // 
            // lblDimensiones
            // 
            lblDimensiones.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDimensiones.Location = new Point(689, 230);
            lblDimensiones.Name = "lblDimensiones";
            lblDimensiones.Size = new Size(340, 25);
            lblDimensiones.TabIndex = 3;
            lblDimensiones.Text = "label1";
            // 
            // lblTriangulos
            // 
            lblTriangulos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTriangulos.Location = new Point(689, 283);
            lblTriangulos.Name = "lblTriangulos";
            lblTriangulos.Size = new Size(340, 25);
            lblTriangulos.TabIndex = 4;
            lblTriangulos.Text = "label1";
            // 
            // lblPrecio
            // 
            lblPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 14F);
            lblPrecio.Location = new Point(689, 337);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(78, 32);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "label1";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(689, 406);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 6;
            label1.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudCantidad.Location = new Point(775, 404);
            nudCantidad.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(150, 27);
            nudCantidad.TabIndex = 7;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAgregar.Location = new Point(690, 456);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(135, 29);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar al carrito";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnRestablecer
            // 
            btnRestablecer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRestablecer.Location = new Point(690, 519);
            btnRestablecer.Name = "btnRestablecer";
            btnRestablecer.Size = new Size(141, 29);
            btnRestablecer.TabIndex = 9;
            btnRestablecer.Text = "Restablecer vista";
            btnRestablecer.UseVisualStyleBackColor = true;
            btnRestablecer.Click += btnRestablecer_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.Location = new Point(831, 456);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7F);
            label2.Location = new Point(746, 22);
            label2.Name = "label2";
            label2.Size = new Size(203, 15);
            label2.TabIndex = 11;
            label2.Text = "Arrastra para rotar · Rueda para zoom";
            // 
            // VisorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 603);
            Controls.Add(label2);
            Controls.Add(btnVolver);
            Controls.Add(btnRestablecer);
            Controls.Add(btnAgregar);
            Controls.Add(nudCantidad);
            Controls.Add(label1);
            Controls.Add(lblPrecio);
            Controls.Add(lblTriangulos);
            Controls.Add(lblDimensiones);
            Controls.Add(lblDescripcion);
            Controls.Add(lblNombre);
            Controls.Add(pnlVisor);
            MaximizeBox = false;
            Name = "VisorForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Visor 3D";
            Load += VisorForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlVisor;
        private Label lblNombre;
        private Label lblDescripcion;
        private Label lblDimensiones;
        private Label lblTriangulos;
        private Label lblPrecio;
        private Label label1;
        private NumericUpDown nudCantidad;
        private Button btnAgregar;
        private Button btnRestablecer;
        private Button btnVolver;
        private Label label2;
    }
}