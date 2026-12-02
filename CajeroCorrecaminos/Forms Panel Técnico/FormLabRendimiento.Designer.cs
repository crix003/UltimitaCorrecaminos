namespace CajeroCorrecaminos
{
    partial class FormLabRendimiento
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
            lblN = new Label();
            nudN = new NumericUpDown();
            btnMedir = new Button();
            lblEstado = new Label();
            gbInsercion = new GroupBox();
            lblArregloTitulo = new Label();
            lblArregloDatos = new Label();
            lblColaTitulo = new Label();
            lblColaDatos = new Label();
            gbBusqueda = new GroupBox();
            lblListaTitulo = new Label();
            lblListaDatos = new Label();
            lblArbolTitulo = new Label();
            lblArbolDatos = new Label();
            gbPeor = new GroupBox();
            lblPeorDatos = new Label();
            gbConclusion = new GroupBox();
            lblConclusion = new Label();
            lblNota = new Label();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            gbInsercion.SuspendLayout();
            gbBusqueda.SuspendLayout();
            gbPeor.SuspendLayout();
            gbConclusion.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(lblN);
            pnlContenido.Controls.Add(nudN);
            pnlContenido.Controls.Add(btnMedir);
            pnlContenido.Controls.Add(lblEstado);
            pnlContenido.Controls.Add(gbInsercion);
            pnlContenido.Controls.Add(gbBusqueda);
            pnlContenido.Controls.Add(gbPeor);
            pnlContenido.Controls.Add(gbConclusion);
            pnlContenido.Controls.Add(lblNota);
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
            lblEstructura.Text = "Arreglo estático  frente a  Cola, Lista enlazada y Árbol BST";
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
            lblDescripcion.Text = "Mide cuánto trabajo cuesta insertar y buscar con un arreglo ordenado frente a las estructuras dinámicas del proyecto. Es la justificación técnica de por qué se eligió cada estructura.";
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
            lblTitulo.Text = "RENDIMIENTO: ESTÁTICO VS. DINÁMICO";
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
            // lblN
            //
            lblN.AutoSize = false;
            lblN.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblN.ForeColor = Color.Black;
            lblN.Location = new Point(20, 22);
            lblN.Size = new Size(130, 26);
            lblN.Text = "Operaciones (n):";
            lblN.TextAlign = ContentAlignment.MiddleLeft;
            lblN.Name = "lblN";
            //
            // nudN
            //
            nudN.Font = new Font("Segoe UI", 11F);
            nudN.Increment = 5000;
            nudN.Location = new Point(152, 21);
            nudN.Maximum = 200000;
            nudN.Minimum = 1000;
            nudN.Size = new Size(100, 27);
            nudN.Value = 20000;
            nudN.Name = "nudN";
            //
            // btnMedir
            //
            btnMedir.BackColor = Color.SeaGreen;
            btnMedir.Cursor = Cursors.Hand;
            btnMedir.FlatStyle = FlatStyle.Flat;
            btnMedir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMedir.ForeColor = Color.White;
            btnMedir.Location = new Point(268, 12);
            btnMedir.Size = new Size(220, 44);
            btnMedir.Text = "Ejecutar mediciones";
            btnMedir.UseVisualStyleBackColor = false;
            btnMedir.Name = "btnMedir";
            btnMedir.Click += btnMedir_Click;
            //
            // lblEstado
            //
            lblEstado.AutoSize = false;
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(504, 22);
            lblEstado.Size = new Size(576, 26);
            lblEstado.Text = "Pulse «Ejecutar mediciones» para comparar.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Name = "lblEstado";
            //
            // gbInsercion
            //
            gbInsercion.Controls.Add(lblArregloTitulo);
            gbInsercion.Controls.Add(lblArregloDatos);
            gbInsercion.Controls.Add(lblColaTitulo);
            gbInsercion.Controls.Add(lblColaDatos);
            gbInsercion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbInsercion.Location = new Point(20, 70);
            gbInsercion.Size = new Size(520, 200);
            gbInsercion.Text = "1) Llegada de n transacciones";
            gbInsercion.Name = "gbInsercion";
            //
            // lblArregloTitulo
            //
            lblArregloTitulo.AutoSize = false;
            lblArregloTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArregloTitulo.ForeColor = Color.Firebrick;
            lblArregloTitulo.Location = new Point(14, 30);
            lblArregloTitulo.Size = new Size(490, 22);
            lblArregloTitulo.Text = "Arreglo estático que se mantiene ordenado";
            lblArregloTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblArregloTitulo.Name = "lblArregloTitulo";
            //
            // lblArregloDatos
            //
            lblArregloDatos.AutoSize = false;
            lblArregloDatos.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblArregloDatos.ForeColor = Color.Black;
            lblArregloDatos.Location = new Point(14, 54);
            lblArregloDatos.Size = new Size(490, 46);
            lblArregloDatos.Text = "—";
            lblArregloDatos.TextAlign = ContentAlignment.TopLeft;
            lblArregloDatos.Name = "lblArregloDatos";
            //
            // lblColaTitulo
            //
            lblColaTitulo.AutoSize = false;
            lblColaTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblColaTitulo.ForeColor = Color.SeaGreen;
            lblColaTitulo.Location = new Point(14, 108);
            lblColaTitulo.Size = new Size(490, 22);
            lblColaTitulo.Text = "Cola enlazada (Encolar)";
            lblColaTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblColaTitulo.Name = "lblColaTitulo";
            //
            // lblColaDatos
            //
            lblColaDatos.AutoSize = false;
            lblColaDatos.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblColaDatos.ForeColor = Color.Black;
            lblColaDatos.Location = new Point(14, 132);
            lblColaDatos.Size = new Size(490, 46);
            lblColaDatos.Text = "—";
            lblColaDatos.TextAlign = ContentAlignment.TopLeft;
            lblColaDatos.Name = "lblColaDatos";
            //
            // gbBusqueda
            //
            gbBusqueda.Controls.Add(lblListaTitulo);
            gbBusqueda.Controls.Add(lblListaDatos);
            gbBusqueda.Controls.Add(lblArbolTitulo);
            gbBusqueda.Controls.Add(lblArbolDatos);
            gbBusqueda.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbBusqueda.Location = new Point(560, 70);
            gbBusqueda.Size = new Size(520, 200);
            gbBusqueda.Text = "2) Búsqueda por código (1 000 consultas)";
            gbBusqueda.Name = "gbBusqueda";
            //
            // lblListaTitulo
            //
            lblListaTitulo.AutoSize = false;
            lblListaTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblListaTitulo.ForeColor = Color.Firebrick;
            lblListaTitulo.Location = new Point(14, 30);
            lblListaTitulo.Size = new Size(490, 22);
            lblListaTitulo.Text = "Lista enlazada (recorrido lineal)";
            lblListaTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblListaTitulo.Name = "lblListaTitulo";
            //
            // lblListaDatos
            //
            lblListaDatos.AutoSize = false;
            lblListaDatos.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblListaDatos.ForeColor = Color.Black;
            lblListaDatos.Location = new Point(14, 54);
            lblListaDatos.Size = new Size(490, 46);
            lblListaDatos.Text = "—";
            lblListaDatos.TextAlign = ContentAlignment.TopLeft;
            lblListaDatos.Name = "lblListaDatos";
            //
            // lblArbolTitulo
            //
            lblArbolTitulo.AutoSize = false;
            lblArbolTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArbolTitulo.ForeColor = Color.SeaGreen;
            lblArbolTitulo.Location = new Point(14, 108);
            lblArbolTitulo.Size = new Size(490, 22);
            lblArbolTitulo.Text = "Árbol binario de búsqueda";
            lblArbolTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblArbolTitulo.Name = "lblArbolTitulo";
            //
            // lblArbolDatos
            //
            lblArbolDatos.AutoSize = false;
            lblArbolDatos.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblArbolDatos.ForeColor = Color.Black;
            lblArbolDatos.Location = new Point(14, 132);
            lblArbolDatos.Size = new Size(490, 46);
            lblArbolDatos.Text = "—";
            lblArbolDatos.TextAlign = ContentAlignment.TopLeft;
            lblArbolDatos.Name = "lblArbolDatos";
            //
            // gbPeor
            //
            gbPeor.Controls.Add(lblPeorDatos);
            gbPeor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbPeor.Location = new Point(20, 282);
            gbPeor.Size = new Size(520, 170);
            gbPeor.Text = "3) Peor caso del árbol";
            gbPeor.Name = "gbPeor";
            //
            // lblPeorDatos
            //
            lblPeorDatos.AutoSize = false;
            lblPeorDatos.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblPeorDatos.ForeColor = Color.Black;
            lblPeorDatos.Location = new Point(14, 30);
            lblPeorDatos.Size = new Size(490, 130);
            lblPeorDatos.Text = "—";
            lblPeorDatos.TextAlign = ContentAlignment.TopLeft;
            lblPeorDatos.Name = "lblPeorDatos";
            //
            // gbConclusion
            //
            gbConclusion.Controls.Add(lblConclusion);
            gbConclusion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbConclusion.Location = new Point(560, 282);
            gbConclusion.Size = new Size(520, 170);
            gbConclusion.Text = "Conclusión";
            gbConclusion.Name = "gbConclusion";
            //
            // lblConclusion
            //
            lblConclusion.AutoSize = false;
            lblConclusion.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblConclusion.ForeColor = Color.FromArgb(30, 42, 68);
            lblConclusion.Location = new Point(14, 30);
            lblConclusion.Size = new Size(490, 130);
            lblConclusion.Text = "—";
            lblConclusion.TextAlign = ContentAlignment.TopLeft;
            lblConclusion.Name = "lblConclusion";
            //
            // lblNota
            //
            lblNota.AutoSize = false;
            lblNota.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblNota.ForeColor = Color.DimGray;
            lblNota.Location = new Point(20, 464);
            lblNota.Size = new Size(1060, 64);
            lblNota.Text = "Los conteos (desplazamientos, comparaciones y altura) son exactos y salen igual en cualquier computadora; solo los milisegundos dependen del equipo. Capture esta pantalla como evidencia para el informe.";
            lblNota.TextAlign = ContentAlignment.TopLeft;
            lblNota.Name = "lblNota";
            //
            // FormLabRendimiento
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
            Name = "FormLabRendimiento";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Rendimiento";
            gbConclusion.ResumeLayout(false);
            gbPeor.ResumeLayout(false);
            gbBusqueda.ResumeLayout(false);
            gbInsercion.ResumeLayout(false);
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
        private Label lblN;
        private NumericUpDown nudN;
        private Button btnMedir;
        private Label lblEstado;
        private GroupBox gbInsercion;
        private Label lblArregloTitulo;
        private Label lblArregloDatos;
        private Label lblColaTitulo;
        private Label lblColaDatos;
        private GroupBox gbBusqueda;
        private Label lblListaTitulo;
        private Label lblListaDatos;
        private Label lblArbolTitulo;
        private Label lblArbolDatos;
        private GroupBox gbPeor;
        private Label lblPeorDatos;
        private GroupBox gbConclusion;
        private Label lblConclusion;
        private Label lblNota;
    }
}
