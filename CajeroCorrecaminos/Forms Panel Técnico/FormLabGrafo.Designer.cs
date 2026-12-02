namespace CajeroCorrecaminos
{
    partial class FormLabGrafo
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
            pnlGrafo = new PanelDoble();
            lblOrigen = new Label();
            cmbOrigen = new ComboBox();
            lblDestino = new Label();
            cmbDestino = new ComboBox();
            btnRuta = new Button();
            lblRuta = new Label();
            lblEnlaces = new Label();
            clbEnlaces = new CheckedListBox();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(pnlGrafo);
            pnlContenido.Controls.Add(lblOrigen);
            pnlContenido.Controls.Add(cmbOrigen);
            pnlContenido.Controls.Add(lblDestino);
            pnlContenido.Controls.Add(cmbDestino);
            pnlContenido.Controls.Add(btnRuta);
            pnlContenido.Controls.Add(lblRuta);
            pnlContenido.Controls.Add(lblEnlaces);
            pnlContenido.Controls.Add(clbEnlaces);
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
            lblEstructura.Text = "Grafo ponderado (listas de adyacencia)  +  Algoritmo de Dijkstra";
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
            lblDescripcion.Text = "Cada agencia es un nodo y cada enlace tiene un costo en minutos. Si un enlace se cae, la ruta mínima se recalcula y las agencias que quedan aisladas esperan en la cola de reintentos.";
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
            lblTitulo.Text = "RED DE AGENCIAS Y RUTAS DE SINCRONIZACIÓN";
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
            // pnlGrafo
            //
            pnlGrafo.BackColor = Color.White;
            pnlGrafo.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafo.Location = new Point(20, 12);
            pnlGrafo.Size = new Size(720, 520);
            pnlGrafo.Name = "pnlGrafo";
            pnlGrafo.Paint += pnlGrafo_Paint;
            //
            // lblOrigen
            //
            lblOrigen.AutoSize = false;
            lblOrigen.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblOrigen.ForeColor = Color.Black;
            lblOrigen.Location = new Point(760, 12);
            lblOrigen.Size = new Size(320, 24);
            lblOrigen.Text = "Origen:";
            lblOrigen.TextAlign = ContentAlignment.MiddleLeft;
            lblOrigen.Name = "lblOrigen";
            //
            // cmbOrigen
            //
            cmbOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigen.Font = new Font("Segoe UI", 11F);
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Location = new Point(760, 38);
            cmbOrigen.Size = new Size(320, 28);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.SelectedIndexChanged += cmbRuta_SelectedIndexChanged;
            //
            // lblDestino
            //
            lblDestino.AutoSize = false;
            lblDestino.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblDestino.ForeColor = Color.Black;
            lblDestino.Location = new Point(760, 76);
            lblDestino.Size = new Size(320, 24);
            lblDestino.Text = "Destino:";
            lblDestino.TextAlign = ContentAlignment.MiddleLeft;
            lblDestino.Name = "lblDestino";
            //
            // cmbDestino
            //
            cmbDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestino.Font = new Font("Segoe UI", 11F);
            cmbDestino.FormattingEnabled = true;
            cmbDestino.Location = new Point(760, 102);
            cmbDestino.Size = new Size(320, 28);
            cmbDestino.Name = "cmbDestino";
            cmbDestino.SelectedIndexChanged += cmbRuta_SelectedIndexChanged;
            //
            // btnRuta
            //
            btnRuta.BackColor = Color.FromArgb(70, 100, 160);
            btnRuta.Cursor = Cursors.Hand;
            btnRuta.FlatStyle = FlatStyle.Flat;
            btnRuta.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRuta.ForeColor = Color.White;
            btnRuta.Location = new Point(760, 142);
            btnRuta.Size = new Size(320, 42);
            btnRuta.Text = "Calcular ruta mínima (Dijkstra)";
            btnRuta.UseVisualStyleBackColor = false;
            btnRuta.Name = "btnRuta";
            btnRuta.Click += btnRuta_Click;
            //
            // lblRuta
            //
            lblRuta.AutoSize = false;
            lblRuta.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblRuta.ForeColor = Color.FromArgb(30, 42, 68);
            lblRuta.Location = new Point(760, 194);
            lblRuta.Size = new Size(320, 86);
            lblRuta.Text = "";
            lblRuta.TextAlign = ContentAlignment.TopLeft;
            lblRuta.BorderStyle = BorderStyle.FixedSingle;
            lblRuta.BackColor = Color.White;
            lblRuta.Name = "lblRuta";
            //
            // lblEnlaces
            //
            lblEnlaces.AutoSize = false;
            lblEnlaces.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblEnlaces.ForeColor = Color.DimGray;
            lblEnlaces.Location = new Point(760, 290);
            lblEnlaces.Size = new Size(320, 40);
            lblEnlaces.Text = "Enlaces: desmarque uno para simular un corte de conexión.";
            lblEnlaces.TextAlign = ContentAlignment.MiddleLeft;
            lblEnlaces.Name = "lblEnlaces";
            //
            // clbEnlaces
            //
            clbEnlaces.BorderStyle = BorderStyle.FixedSingle;
            clbEnlaces.CheckOnClick = true;
            clbEnlaces.Font = new Font("Segoe UI", 9.5F);
            clbEnlaces.FormattingEnabled = true;
            clbEnlaces.Location = new Point(760, 334);
            clbEnlaces.Size = new Size(320, 198);
            clbEnlaces.Name = "clbEnlaces";
            clbEnlaces.ItemCheck += clbEnlaces_ItemCheck;
            //
            // FormLabGrafo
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
            Name = "FormLabGrafo";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Red de agencias";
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
        private PanelDoble pnlGrafo;
        private Label lblOrigen;
        private ComboBox cmbOrigen;
        private Label lblDestino;
        private ComboBox cmbDestino;
        private Button btnRuta;
        private Label lblRuta;
        private Label lblEnlaces;
        private CheckedListBox clbEnlaces;
    }
}
