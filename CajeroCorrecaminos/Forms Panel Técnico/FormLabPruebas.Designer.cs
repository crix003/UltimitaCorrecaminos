namespace CajeroCorrecaminos
{
    partial class FormLabPruebas
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlContenido = new Panel();
            pnlInfo = new Panel();
            lblInfoCaption = new Label();
            lblEstructura = new Label();
            lblDescripcion = new Label();
            pnlHeader = new Panel();
            lblTitulo = new Label();
            btnVolver = new Button();
            btnEjecutar = new Button();
            btnGuardar = new Button();
            lblResumen = new Label();
            colId = new ColumnHeader();
            colModulo = new ColumnHeader();
            colDescripcion = new ColumnHeader();
            colEsperado = new ColumnHeader();
            colObtenido = new ColumnHeader();
            colResultado = new ColumnHeader();
            lvPruebas = new ListView();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(btnEjecutar);
            pnlContenido.Controls.Add(btnGuardar);
            pnlContenido.Controls.Add(lblResumen);
            pnlContenido.Controls.Add(lvPruebas);
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Name = "pnlContenido";
            //
            // pnlInfo
            //
            pnlInfo.Controls.Add(lblInfoCaption);
            pnlInfo.Controls.Add(lblEstructura);
            pnlInfo.Controls.Add(lblDescripcion);
            pnlInfo.BackColor = Color.FromArgb(225, 233, 246);
            pnlInfo.Dock = DockStyle.Top;
            pnlInfo.Size = new Size(1100, 96);
            pnlInfo.Name = "pnlInfo";
            //
            // lblInfoCaption
            //
            lblInfoCaption.AutoSize = false;
            lblInfoCaption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblInfoCaption.ForeColor = Color.FromArgb(90, 105, 140);
            lblInfoCaption.Location = new Point(24, 8);
            lblInfoCaption.Size = new Size(500, 16);
            lblInfoCaption.Text = "ESTRUCTURA DE DATOS QUE USA";
            lblInfoCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblInfoCaption.Name = "lblInfoCaption";
            //
            // lblEstructura
            //
            lblEstructura.AutoSize = false;
            lblEstructura.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEstructura.ForeColor = Color.FromArgb(30, 42, 68);
            lblEstructura.Location = new Point(24, 24);
            lblEstructura.Size = new Size(1050, 28);
            lblEstructura.Text = "Todas las estructuras del proyecto";
            lblEstructura.TextAlign = ContentAlignment.MiddleLeft;
            lblEstructura.Name = "lblEstructura";
            //
            // lblDescripcion
            //
            lblDescripcion.AutoSize = false;
            lblDescripcion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDescripcion.ForeColor = Color.FromArgb(40, 50, 75);
            lblDescripcion.Location = new Point(24, 54);
            lblDescripcion.Size = new Size(1050, 38);
            lblDescripcion.Text = "Ejecuta los casos de prueba de la cola, la pila, las listas, el árbol, el grafo y el cajero. Al final guarda un registro con fecha y hora, que sirve de evidencia para el informe.";
            lblDescripcion.TextAlign = ContentAlignment.TopLeft;
            lblDescripcion.Name = "lblDescripcion";
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(btnVolver);
            pnlHeader.BackColor = Color.FromArgb(30, 42, 68);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1100, 60);
            pnlHeader.Name = "pnlHeader";
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = false;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 12);
            lblTitulo.Size = new Size(850, 36);
            lblTitulo.Text = "CASOS DE PRUEBA AUTOMÁTICOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Name = "lblTitulo";
            //
            // btnVolver
            //
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.BackColor = Color.FromArgb(70, 100, 160);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(930, 12);
            btnVolver.Size = new Size(150, 36);
            btnVolver.Text = "Volver al panel";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Name = "btnVolver";
            btnVolver.Click += btnVolver_Click;
            //
            // btnEjecutar
            //
            btnEjecutar.BackColor = Color.SeaGreen;
            btnEjecutar.Cursor = Cursors.Hand;
            btnEjecutar.FlatStyle = FlatStyle.Flat;
            btnEjecutar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnEjecutar.ForeColor = Color.White;
            btnEjecutar.Location = new Point(20, 12);
            btnEjecutar.Size = new Size(240, 44);
            btnEjecutar.Text = "Ejecutar todos los casos";
            btnEjecutar.UseVisualStyleBackColor = false;
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Click += btnEjecutar_Click;
            //
            // btnGuardar
            //
            btnGuardar.BackColor = Color.FromArgb(70, 100, 160);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(270, 12);
            btnGuardar.Size = new Size(290, 44);
            btnGuardar.Text = "Guardar registro fechado (.txt)";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Click += btnGuardar_Click;
            //
            // lblResumen
            //
            lblResumen.AutoSize = false;
            lblResumen.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblResumen.ForeColor = Color.DimGray;
            lblResumen.Location = new Point(576, 16);
            lblResumen.Size = new Size(504, 36);
            lblResumen.Text = "Aún no se ejecutaron las pruebas.";
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;
            lblResumen.Name = "lblResumen";
            //
            // colId
            //
            colId.Text = "Id";
            colId.Width = 60;
            colId.Name = "colId";
            //
            // colModulo
            //
            colModulo.Text = "Módulo";
            colModulo.Width = 100;
            colModulo.Name = "colModulo";
            //
            // colDescripcion
            //
            colDescripcion.Text = "Descripción";
            colDescripcion.Width = 420;
            colDescripcion.Name = "colDescripcion";
            //
            // colEsperado
            //
            colEsperado.Text = "Esperado";
            colEsperado.Width = 190;
            colEsperado.Name = "colEsperado";
            //
            // colObtenido
            //
            colObtenido.Text = "Obtenido";
            colObtenido.Width = 190;
            colObtenido.Name = "colObtenido";
            //
            // colResultado
            //
            colResultado.Text = "Resultado";
            colResultado.Width = 90;
            colResultado.Name = "colResultado";
            //
            // lvPruebas
            //
            lvPruebas.Columns.AddRange(new ColumnHeader[] { colId, colModulo, colDescripcion, colEsperado, colObtenido, colResultado });
            lvPruebas.Font = new Font("Segoe UI", 9.5F);
            lvPruebas.FullRowSelect = true;
            lvPruebas.GridLines = true;
            lvPruebas.Location = new Point(20, 68);
            lvPruebas.Size = new Size(1060, 464);
            lvPruebas.View = View.Details;
            lvPruebas.Name = "lvPruebas";
            //
            // FormLabPruebas
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(pnlContenido);
            Controls.Add(pnlInfo);
            Controls.Add(pnlHeader);
            CancelButton = btnVolver;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLabPruebas";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Casos de prueba";
            pnlHeader.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenido;
        private Panel pnlInfo;
        private Label lblInfoCaption;
        private Label lblEstructura;
        private Label lblDescripcion;
        private Panel pnlHeader;
        private Label lblTitulo;
        private Button btnVolver;
        private Button btnEjecutar;
        private Button btnGuardar;
        private Label lblResumen;
        private ColumnHeader colId;
        private ColumnHeader colModulo;
        private ColumnHeader colDescripcion;
        private ColumnHeader colEsperado;
        private ColumnHeader colObtenido;
        private ColumnHeader colResultado;
        private ListView lvPruebas;
    }
}
