namespace CajeroCorrecaminos
{
    partial class FormLabArbol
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
            lblCod = new Label();
            txtCodigo = new TextBox();
            btnArbol = new Button();
            btnLista = new Button();
            btnComparar = new Button();
            btnGenerar = new Button();
            pnlTileNodos = new Panel();
            lblNumNodos = new Label();
            lblCapNodos = new Label();
            pnlTileAltura = new Panel();
            lblNumAltura = new Label();
            lblCapAltura = new Label();
            pnlTileLog = new Panel();
            lblNumLog = new Label();
            lblCapLog = new Label();
            pnlTileMin = new Panel();
            lblNumMin = new Label();
            lblCapMin = new Label();
            pnlTileMax = new Panel();
            lblNumMax = new Label();
            lblCapMax = new Label();
            lblResArbol = new Label();
            lblResLista = new Label();
            pnlArbol = new PanelDoble();
            gbCodigos = new GroupBox();
            lstCodigos = new ListBox();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlTileNodos.SuspendLayout();
            pnlTileAltura.SuspendLayout();
            pnlTileLog.SuspendLayout();
            pnlTileMin.SuspendLayout();
            pnlTileMax.SuspendLayout();
            gbCodigos.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(lblCod);
            pnlContenido.Controls.Add(txtCodigo);
            pnlContenido.Controls.Add(btnArbol);
            pnlContenido.Controls.Add(btnLista);
            pnlContenido.Controls.Add(btnComparar);
            pnlContenido.Controls.Add(btnGenerar);
            pnlContenido.Controls.Add(pnlTileNodos);
            pnlContenido.Controls.Add(pnlTileAltura);
            pnlContenido.Controls.Add(pnlTileLog);
            pnlContenido.Controls.Add(pnlTileMin);
            pnlContenido.Controls.Add(pnlTileMax);
            pnlContenido.Controls.Add(lblResArbol);
            pnlContenido.Controls.Add(lblResLista);
            pnlContenido.Controls.Add(pnlArbol);
            pnlContenido.Controls.Add(gbCodigos);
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
            lblEstructura.Text = "Árbol binario de búsqueda (BST)  +  Lista enlazada";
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
            lblDescripcion.Text = "Cada operación se indexa por su código. Buscar en el árbol visita pocos nodos; la lista enlazada, en cambio, recorre el registro uno por uno. Compare cuántas comparaciones hace cada una.";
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
            lblTitulo.Text = "CONSULTA POR CÓDIGO DE OPERACIÓN";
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
            // lblCod
            //
            lblCod.AutoSize = false;
            lblCod.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblCod.ForeColor = Color.Black;
            lblCod.Location = new Point(20, 20);
            lblCod.Size = new Size(150, 26);
            lblCod.Text = "Código de operación:";
            lblCod.TextAlign = ContentAlignment.MiddleLeft;
            lblCod.Name = "lblCod";
            //
            // txtCodigo
            //
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Font = new Font("Segoe UI", 11F);
            txtCodigo.Location = new Point(176, 19);
            txtCodigo.Size = new Size(130, 27);
            txtCodigo.Name = "txtCodigo";
            //
            // btnArbol
            //
            btnArbol.BackColor = Color.FromArgb(70, 100, 160);
            btnArbol.Cursor = Cursors.Hand;
            btnArbol.FlatStyle = FlatStyle.Flat;
            btnArbol.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnArbol.ForeColor = Color.White;
            btnArbol.Location = new Point(320, 12);
            btnArbol.Size = new Size(170, 42);
            btnArbol.Text = "Buscar en el árbol";
            btnArbol.UseVisualStyleBackColor = false;
            btnArbol.Name = "btnArbol";
            btnArbol.Click += btnArbol_Click;
            //
            // btnLista
            //
            btnLista.BackColor = Color.FromArgb(70, 100, 160);
            btnLista.Cursor = Cursors.Hand;
            btnLista.FlatStyle = FlatStyle.Flat;
            btnLista.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLista.ForeColor = Color.White;
            btnLista.Location = new Point(500, 12);
            btnLista.Size = new Size(170, 42);
            btnLista.Text = "Buscar en la lista";
            btnLista.UseVisualStyleBackColor = false;
            btnLista.Name = "btnLista";
            btnLista.Click += btnLista_Click;
            //
            // btnComparar
            //
            btnComparar.BackColor = Color.SeaGreen;
            btnComparar.Cursor = Cursors.Hand;
            btnComparar.FlatStyle = FlatStyle.Flat;
            btnComparar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnComparar.ForeColor = Color.White;
            btnComparar.Location = new Point(680, 12);
            btnComparar.Size = new Size(160, 42);
            btnComparar.Text = "Comparar ambas";
            btnComparar.UseVisualStyleBackColor = false;
            btnComparar.Name = "btnComparar";
            btnComparar.Click += btnComparar_Click;
            //
            // btnGenerar
            //
            btnGenerar.BackColor = Color.FromArgb(70, 100, 160);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(850, 12);
            btnGenerar.Size = new Size(230, 42);
            btnGenerar.Text = "Generar 1 000 operaciones";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Click += btnGenerar_Click;
            //
            // pnlTileNodos
            //
            pnlTileNodos.Controls.Add(lblNumNodos);
            pnlTileNodos.Controls.Add(lblCapNodos);
            pnlTileNodos.BackColor = Color.White;
            pnlTileNodos.BorderStyle = BorderStyle.FixedSingle;
            pnlTileNodos.Location = new Point(20, 64);
            pnlTileNodos.Size = new Size(200, 66);
            pnlTileNodos.Name = "pnlTileNodos";
            //
            // lblNumNodos
            //
            lblNumNodos.AutoSize = false;
            lblNumNodos.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumNodos.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumNodos.Location = new Point(2, 4);
            lblNumNodos.Size = new Size(192, 26);
            lblNumNodos.Text = "—";
            lblNumNodos.TextAlign = ContentAlignment.MiddleCenter;
            lblNumNodos.Name = "lblNumNodos";
            //
            // lblCapNodos
            //
            lblCapNodos.AutoSize = false;
            lblCapNodos.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapNodos.ForeColor = Color.DimGray;
            lblCapNodos.Location = new Point(2, 30);
            lblCapNodos.Size = new Size(192, 32);
            lblCapNodos.Text = "Nodos en el árbol";
            lblCapNodos.TextAlign = ContentAlignment.MiddleCenter;
            lblCapNodos.Name = "lblCapNodos";
            //
            // pnlTileAltura
            //
            pnlTileAltura.Controls.Add(lblNumAltura);
            pnlTileAltura.Controls.Add(lblCapAltura);
            pnlTileAltura.BackColor = Color.White;
            pnlTileAltura.BorderStyle = BorderStyle.FixedSingle;
            pnlTileAltura.Location = new Point(228, 64);
            pnlTileAltura.Size = new Size(200, 66);
            pnlTileAltura.Name = "pnlTileAltura";
            //
            // lblNumAltura
            //
            lblNumAltura.AutoSize = false;
            lblNumAltura.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumAltura.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumAltura.Location = new Point(2, 4);
            lblNumAltura.Size = new Size(192, 26);
            lblNumAltura.Text = "—";
            lblNumAltura.TextAlign = ContentAlignment.MiddleCenter;
            lblNumAltura.Name = "lblNumAltura";
            //
            // lblCapAltura
            //
            lblCapAltura.AutoSize = false;
            lblCapAltura.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapAltura.ForeColor = Color.DimGray;
            lblCapAltura.Location = new Point(2, 30);
            lblCapAltura.Size = new Size(192, 32);
            lblCapAltura.Text = "Altura (niveles)";
            lblCapAltura.TextAlign = ContentAlignment.MiddleCenter;
            lblCapAltura.Name = "lblCapAltura";
            //
            // pnlTileLog
            //
            pnlTileLog.Controls.Add(lblNumLog);
            pnlTileLog.Controls.Add(lblCapLog);
            pnlTileLog.BackColor = Color.White;
            pnlTileLog.BorderStyle = BorderStyle.FixedSingle;
            pnlTileLog.Location = new Point(436, 64);
            pnlTileLog.Size = new Size(200, 66);
            pnlTileLog.Name = "pnlTileLog";
            //
            // lblNumLog
            //
            lblNumLog.AutoSize = false;
            lblNumLog.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumLog.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumLog.Location = new Point(2, 4);
            lblNumLog.Size = new Size(192, 26);
            lblNumLog.Text = "—";
            lblNumLog.TextAlign = ContentAlignment.MiddleCenter;
            lblNumLog.Name = "lblNumLog";
            //
            // lblCapLog
            //
            lblCapLog.AutoSize = false;
            lblCapLog.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapLog.ForeColor = Color.DimGray;
            lblCapLog.Location = new Point(2, 30);
            lblCapLog.Size = new Size(192, 32);
            lblCapLog.Text = "log₂(n): altura ideal";
            lblCapLog.TextAlign = ContentAlignment.MiddleCenter;
            lblCapLog.Name = "lblCapLog";
            //
            // pnlTileMin
            //
            pnlTileMin.Controls.Add(lblNumMin);
            pnlTileMin.Controls.Add(lblCapMin);
            pnlTileMin.BackColor = Color.White;
            pnlTileMin.BorderStyle = BorderStyle.FixedSingle;
            pnlTileMin.Location = new Point(644, 64);
            pnlTileMin.Size = new Size(200, 66);
            pnlTileMin.Name = "pnlTileMin";
            //
            // lblNumMin
            //
            lblNumMin.AutoSize = false;
            lblNumMin.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblNumMin.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumMin.Location = new Point(2, 4);
            lblNumMin.Size = new Size(192, 26);
            lblNumMin.Text = "—";
            lblNumMin.TextAlign = ContentAlignment.MiddleCenter;
            lblNumMin.Name = "lblNumMin";
            //
            // lblCapMin
            //
            lblCapMin.AutoSize = false;
            lblCapMin.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapMin.ForeColor = Color.DimGray;
            lblCapMin.Location = new Point(2, 30);
            lblCapMin.Size = new Size(192, 32);
            lblCapMin.Text = "Código mínimo";
            lblCapMin.TextAlign = ContentAlignment.MiddleCenter;
            lblCapMin.Name = "lblCapMin";
            //
            // pnlTileMax
            //
            pnlTileMax.Controls.Add(lblNumMax);
            pnlTileMax.Controls.Add(lblCapMax);
            pnlTileMax.BackColor = Color.White;
            pnlTileMax.BorderStyle = BorderStyle.FixedSingle;
            pnlTileMax.Location = new Point(852, 64);
            pnlTileMax.Size = new Size(200, 66);
            pnlTileMax.Name = "pnlTileMax";
            //
            // lblNumMax
            //
            lblNumMax.AutoSize = false;
            lblNumMax.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblNumMax.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumMax.Location = new Point(2, 4);
            lblNumMax.Size = new Size(192, 26);
            lblNumMax.Text = "—";
            lblNumMax.TextAlign = ContentAlignment.MiddleCenter;
            lblNumMax.Name = "lblNumMax";
            //
            // lblCapMax
            //
            lblCapMax.AutoSize = false;
            lblCapMax.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapMax.ForeColor = Color.DimGray;
            lblCapMax.Location = new Point(2, 30);
            lblCapMax.Size = new Size(192, 32);
            lblCapMax.Text = "Código máximo";
            lblCapMax.TextAlign = ContentAlignment.MiddleCenter;
            lblCapMax.Name = "lblCapMax";
            //
            // lblResArbol
            //
            lblResArbol.AutoSize = false;
            lblResArbol.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResArbol.ForeColor = Color.FromArgb(30, 42, 68);
            lblResArbol.Location = new Point(20, 140);
            lblResArbol.Size = new Size(520, 66);
            lblResArbol.Text = "Árbol: escriba un código y pulse «Buscar en el árbol».";
            lblResArbol.TextAlign = ContentAlignment.MiddleLeft;
            lblResArbol.BorderStyle = BorderStyle.FixedSingle;
            lblResArbol.BackColor = Color.White;
            lblResArbol.Name = "lblResArbol";
            //
            // lblResLista
            //
            lblResLista.AutoSize = false;
            lblResLista.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResLista.ForeColor = Color.FromArgb(30, 42, 68);
            lblResLista.Location = new Point(560, 140);
            lblResLista.Size = new Size(520, 66);
            lblResLista.Text = "Lista: escriba un código y pulse «Buscar en la lista».";
            lblResLista.TextAlign = ContentAlignment.MiddleLeft;
            lblResLista.BorderStyle = BorderStyle.FixedSingle;
            lblResLista.BackColor = Color.White;
            lblResLista.Name = "lblResLista";
            //
            // pnlArbol
            //
            pnlArbol.BackColor = Color.White;
            pnlArbol.BorderStyle = BorderStyle.FixedSingle;
            pnlArbol.Location = new Point(20, 216);
            pnlArbol.Size = new Size(740, 316);
            pnlArbol.Name = "pnlArbol";
            pnlArbol.Paint += pnlArbol_Paint;
            //
            // gbCodigos
            //
            gbCodigos.Controls.Add(lstCodigos);
            gbCodigos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbCodigos.Location = new Point(770, 216);
            gbCodigos.Size = new Size(310, 316);
            gbCodigos.Text = "Códigos en orden (clic para elegir)";
            gbCodigos.Name = "gbCodigos";
            //
            // lstCodigos
            //
            lstCodigos.BorderStyle = BorderStyle.FixedSingle;
            lstCodigos.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lstCodigos.HorizontalScrollbar = true;
            lstCodigos.IntegralHeight = false;
            lstCodigos.Location = new Point(10, 24);
            lstCodigos.Size = new Size(290, 282);
            lstCodigos.Name = "lstCodigos";
            lstCodigos.SelectedIndexChanged += lstCodigos_SelectedIndexChanged;
            //
            // FormLabArbol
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
            Name = "FormLabArbol";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Consulta por código";
            gbCodigos.ResumeLayout(false);
            pnlTileMax.ResumeLayout(false);
            pnlTileMin.ResumeLayout(false);
            pnlTileLog.ResumeLayout(false);
            pnlTileAltura.ResumeLayout(false);
            pnlTileNodos.ResumeLayout(false);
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
        private Label lblCod;
        private TextBox txtCodigo;
        private Button btnArbol;
        private Button btnLista;
        private Button btnComparar;
        private Button btnGenerar;
        private Panel pnlTileNodos;
        private Label lblNumNodos;
        private Label lblCapNodos;
        private Panel pnlTileAltura;
        private Label lblNumAltura;
        private Label lblCapAltura;
        private Panel pnlTileLog;
        private Label lblNumLog;
        private Label lblCapLog;
        private Panel pnlTileMin;
        private Label lblNumMin;
        private Label lblCapMin;
        private Panel pnlTileMax;
        private Label lblNumMax;
        private Label lblCapMax;
        private Label lblResArbol;
        private Label lblResLista;
        private PanelDoble pnlArbol;
        private GroupBox gbCodigos;
        private ListBox lstCodigos;
    }
}
