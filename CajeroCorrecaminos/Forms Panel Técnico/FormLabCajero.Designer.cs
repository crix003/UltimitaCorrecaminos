namespace CajeroCorrecaminos
{
    partial class FormLabCajero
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
            btnLlega = new Button();
            btnTerminar = new Button();
            chkAtasco = new CheckBox();
            btnRecargar = new Button();
            btnDesbloquear = new Button();
            lblProbar = new Label();
            cmbCuenta = new ComboBox();
            lblMontoRetiro = new Label();
            nudRetiro = new NumericUpDown();
            btnProbar = new Button();
            lblResultado = new Label();
            pnlTileEfectivo = new Panel();
            lblNumEfectivo = new Label();
            lblCapEfectivo = new Label();
            pnlTileDispensador = new Panel();
            lblNumDispensador = new Label();
            lblCapDispensador = new Label();
            pnlTileFila = new Panel();
            lblNumFila = new Label();
            lblCapFila = new Label();
            pnlTileAtendidos = new Panel();
            lblNumAtendidos = new Label();
            lblCapAtendidos = new Label();
            pnlTileBloqueadas = new Panel();
            lblNumBloqueadas = new Label();
            lblCapBloqueadas = new Label();
            pnlFila = new PanelDoble();
            pnlEfectivo = new PanelDoble();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlTileEfectivo.SuspendLayout();
            pnlTileDispensador.SuspendLayout();
            pnlTileFila.SuspendLayout();
            pnlTileAtendidos.SuspendLayout();
            pnlTileBloqueadas.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(btnLlega);
            pnlContenido.Controls.Add(btnTerminar);
            pnlContenido.Controls.Add(chkAtasco);
            pnlContenido.Controls.Add(btnRecargar);
            pnlContenido.Controls.Add(btnDesbloquear);
            pnlContenido.Controls.Add(lblProbar);
            pnlContenido.Controls.Add(cmbCuenta);
            pnlContenido.Controls.Add(lblMontoRetiro);
            pnlContenido.Controls.Add(nudRetiro);
            pnlContenido.Controls.Add(btnProbar);
            pnlContenido.Controls.Add(lblResultado);
            pnlContenido.Controls.Add(pnlTileEfectivo);
            pnlContenido.Controls.Add(pnlTileDispensador);
            pnlContenido.Controls.Add(pnlTileFila);
            pnlContenido.Controls.Add(pnlTileAtendidos);
            pnlContenido.Controls.Add(pnlTileBloqueadas);
            pnlContenido.Controls.Add(pnlFila);
            pnlContenido.Controls.Add(pnlEfectivo);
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
            lblEstructura.Text = "Cola (FIFO)  +  Lista enlazada";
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
            lblDescripcion.Text = "La fila de clientes es una cola: se atiende primero al que llegó primero. Los casetes de billetes del dispensador viven en una lista enlazada; si el dispensador falla, el retiro se revierte con la pila.";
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
            lblTitulo.Text = "FILA DEL CAJERO Y EFECTIVO";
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
            // btnLlega
            //
            btnLlega.BackColor = Color.FromArgb(70, 100, 160);
            btnLlega.Cursor = Cursors.Hand;
            btnLlega.FlatStyle = FlatStyle.Flat;
            btnLlega.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLlega.ForeColor = Color.White;
            btnLlega.Location = new Point(20, 12);
            btnLlega.Size = new Size(170, 42);
            btnLlega.Text = "Llega un cliente";
            btnLlega.UseVisualStyleBackColor = false;
            btnLlega.Name = "btnLlega";
            btnLlega.Click += btnLlega_Click;
            //
            // btnTerminar
            //
            btnTerminar.BackColor = Color.FromArgb(70, 100, 160);
            btnTerminar.Cursor = Cursors.Hand;
            btnTerminar.FlatStyle = FlatStyle.Flat;
            btnTerminar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTerminar.ForeColor = Color.White;
            btnTerminar.Location = new Point(200, 12);
            btnTerminar.Size = new Size(190, 42);
            btnTerminar.Text = "Terminar turno actual";
            btnTerminar.UseVisualStyleBackColor = false;
            btnTerminar.Name = "btnTerminar";
            btnTerminar.Click += btnTerminar_Click;
            //
            // chkAtasco
            //
            chkAtasco.AutoSize = true;
            chkAtasco.Font = new Font("Segoe UI", 10F);
            chkAtasco.Location = new Point(406, 22);
            chkAtasco.Text = "Simular atasco del dispensador";
            chkAtasco.Name = "chkAtasco";
            chkAtasco.CheckedChanged += chkAtasco_CheckedChanged;
            //
            // btnRecargar
            //
            btnRecargar.BackColor = Color.FromArgb(70, 100, 160);
            btnRecargar.Cursor = Cursors.Hand;
            btnRecargar.FlatStyle = FlatStyle.Flat;
            btnRecargar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRecargar.ForeColor = Color.White;
            btnRecargar.Location = new Point(660, 12);
            btnRecargar.Size = new Size(180, 42);
            btnRecargar.Text = "Recargar efectivo";
            btnRecargar.UseVisualStyleBackColor = false;
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Click += btnRecargar_Click;
            //
            // btnDesbloquear
            //
            btnDesbloquear.BackColor = Color.FromArgb(70, 100, 160);
            btnDesbloquear.Cursor = Cursors.Hand;
            btnDesbloquear.FlatStyle = FlatStyle.Flat;
            btnDesbloquear.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDesbloquear.ForeColor = Color.White;
            btnDesbloquear.Location = new Point(850, 12);
            btnDesbloquear.Size = new Size(230, 42);
            btnDesbloquear.Text = "Desbloquear tarjetas";
            btnDesbloquear.UseVisualStyleBackColor = false;
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Click += btnDesbloquear_Click;
            //
            // lblProbar
            //
            lblProbar.AutoSize = false;
            lblProbar.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblProbar.ForeColor = Color.Black;
            lblProbar.Location = new Point(20, 70);
            lblProbar.Size = new Size(190, 26);
            lblProbar.Text = "Probar retiro — cuenta:";
            lblProbar.TextAlign = ContentAlignment.MiddleLeft;
            lblProbar.Name = "lblProbar";
            //
            // cmbCuenta
            //
            cmbCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuenta.Font = new Font("Segoe UI", 11F);
            cmbCuenta.FormattingEnabled = true;
            cmbCuenta.Location = new Point(214, 68);
            cmbCuenta.Size = new Size(100, 28);
            cmbCuenta.Name = "cmbCuenta";
            //
            // lblMontoRetiro
            //
            lblMontoRetiro.AutoSize = false;
            lblMontoRetiro.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblMontoRetiro.ForeColor = Color.Black;
            lblMontoRetiro.Location = new Point(326, 70);
            lblMontoRetiro.Size = new Size(70, 26);
            lblMontoRetiro.Text = "monto S/";
            lblMontoRetiro.TextAlign = ContentAlignment.MiddleLeft;
            lblMontoRetiro.Name = "lblMontoRetiro";
            //
            // nudRetiro
            //
            nudRetiro.Font = new Font("Segoe UI", 11F);
            nudRetiro.Increment = 10;
            nudRetiro.Location = new Point(400, 68);
            nudRetiro.Maximum = 1000;
            nudRetiro.Minimum = 10;
            nudRetiro.Size = new Size(90, 27);
            nudRetiro.Value = 370;
            nudRetiro.Name = "nudRetiro";
            //
            // btnProbar
            //
            btnProbar.BackColor = Color.SeaGreen;
            btnProbar.Cursor = Cursors.Hand;
            btnProbar.FlatStyle = FlatStyle.Flat;
            btnProbar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnProbar.ForeColor = Color.White;
            btnProbar.Location = new Point(504, 62);
            btnProbar.Size = new Size(190, 40);
            btnProbar.Text = "Retirar en el cajero";
            btnProbar.UseVisualStyleBackColor = false;
            btnProbar.Name = "btnProbar";
            btnProbar.Click += btnProbar_Click;
            //
            // lblResultado
            //
            lblResultado.AutoSize = false;
            lblResultado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResultado.ForeColor = Color.FromArgb(30, 42, 68);
            lblResultado.Location = new Point(706, 62);
            lblResultado.Size = new Size(374, 40);
            lblResultado.Text = "";
            lblResultado.TextAlign = ContentAlignment.MiddleLeft;
            lblResultado.Name = "lblResultado";
            //
            // pnlTileEfectivo
            //
            pnlTileEfectivo.Controls.Add(lblNumEfectivo);
            pnlTileEfectivo.Controls.Add(lblCapEfectivo);
            pnlTileEfectivo.BackColor = Color.White;
            pnlTileEfectivo.BorderStyle = BorderStyle.FixedSingle;
            pnlTileEfectivo.Location = new Point(20, 112);
            pnlTileEfectivo.Size = new Size(200, 66);
            pnlTileEfectivo.Name = "pnlTileEfectivo";
            //
            // lblNumEfectivo
            //
            lblNumEfectivo.AutoSize = false;
            lblNumEfectivo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumEfectivo.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumEfectivo.Location = new Point(2, 4);
            lblNumEfectivo.Size = new Size(192, 26);
            lblNumEfectivo.Text = "—";
            lblNumEfectivo.TextAlign = ContentAlignment.MiddleCenter;
            lblNumEfectivo.Name = "lblNumEfectivo";
            //
            // lblCapEfectivo
            //
            lblCapEfectivo.AutoSize = false;
            lblCapEfectivo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapEfectivo.ForeColor = Color.DimGray;
            lblCapEfectivo.Location = new Point(2, 30);
            lblCapEfectivo.Size = new Size(192, 32);
            lblCapEfectivo.Text = "Efectivo en el cajero";
            lblCapEfectivo.TextAlign = ContentAlignment.MiddleCenter;
            lblCapEfectivo.Name = "lblCapEfectivo";
            //
            // pnlTileDispensador
            //
            pnlTileDispensador.Controls.Add(lblNumDispensador);
            pnlTileDispensador.Controls.Add(lblCapDispensador);
            pnlTileDispensador.BackColor = Color.White;
            pnlTileDispensador.BorderStyle = BorderStyle.FixedSingle;
            pnlTileDispensador.Location = new Point(230, 112);
            pnlTileDispensador.Size = new Size(200, 66);
            pnlTileDispensador.Name = "pnlTileDispensador";
            //
            // lblNumDispensador
            //
            lblNumDispensador.AutoSize = false;
            lblNumDispensador.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblNumDispensador.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumDispensador.Location = new Point(2, 4);
            lblNumDispensador.Size = new Size(192, 26);
            lblNumDispensador.Text = "—";
            lblNumDispensador.TextAlign = ContentAlignment.MiddleCenter;
            lblNumDispensador.Name = "lblNumDispensador";
            //
            // lblCapDispensador
            //
            lblCapDispensador.AutoSize = false;
            lblCapDispensador.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapDispensador.ForeColor = Color.DimGray;
            lblCapDispensador.Location = new Point(2, 30);
            lblCapDispensador.Size = new Size(192, 32);
            lblCapDispensador.Text = "Estado del dispensador";
            lblCapDispensador.TextAlign = ContentAlignment.MiddleCenter;
            lblCapDispensador.Name = "lblCapDispensador";
            //
            // pnlTileFila
            //
            pnlTileFila.Controls.Add(lblNumFila);
            pnlTileFila.Controls.Add(lblCapFila);
            pnlTileFila.BackColor = Color.White;
            pnlTileFila.BorderStyle = BorderStyle.FixedSingle;
            pnlTileFila.Location = new Point(440, 112);
            pnlTileFila.Size = new Size(200, 66);
            pnlTileFila.Name = "pnlTileFila";
            //
            // lblNumFila
            //
            lblNumFila.AutoSize = false;
            lblNumFila.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumFila.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumFila.Location = new Point(2, 4);
            lblNumFila.Size = new Size(192, 26);
            lblNumFila.Text = "—";
            lblNumFila.TextAlign = ContentAlignment.MiddleCenter;
            lblNumFila.Name = "lblNumFila";
            //
            // lblCapFila
            //
            lblCapFila.AutoSize = false;
            lblCapFila.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapFila.ForeColor = Color.DimGray;
            lblCapFila.Location = new Point(2, 30);
            lblCapFila.Size = new Size(192, 32);
            lblCapFila.Text = "Clientes en la fila";
            lblCapFila.TextAlign = ContentAlignment.MiddleCenter;
            lblCapFila.Name = "lblCapFila";
            //
            // pnlTileAtendidos
            //
            pnlTileAtendidos.Controls.Add(lblNumAtendidos);
            pnlTileAtendidos.Controls.Add(lblCapAtendidos);
            pnlTileAtendidos.BackColor = Color.White;
            pnlTileAtendidos.BorderStyle = BorderStyle.FixedSingle;
            pnlTileAtendidos.Location = new Point(650, 112);
            pnlTileAtendidos.Size = new Size(200, 66);
            pnlTileAtendidos.Name = "pnlTileAtendidos";
            //
            // lblNumAtendidos
            //
            lblNumAtendidos.AutoSize = false;
            lblNumAtendidos.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumAtendidos.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumAtendidos.Location = new Point(2, 4);
            lblNumAtendidos.Size = new Size(192, 26);
            lblNumAtendidos.Text = "—";
            lblNumAtendidos.TextAlign = ContentAlignment.MiddleCenter;
            lblNumAtendidos.Name = "lblNumAtendidos";
            //
            // lblCapAtendidos
            //
            lblCapAtendidos.AutoSize = false;
            lblCapAtendidos.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapAtendidos.ForeColor = Color.DimGray;
            lblCapAtendidos.Location = new Point(2, 30);
            lblCapAtendidos.Size = new Size(192, 32);
            lblCapAtendidos.Text = "Clientes ya atendidos";
            lblCapAtendidos.TextAlign = ContentAlignment.MiddleCenter;
            lblCapAtendidos.Name = "lblCapAtendidos";
            //
            // pnlTileBloqueadas
            //
            pnlTileBloqueadas.Controls.Add(lblNumBloqueadas);
            pnlTileBloqueadas.Controls.Add(lblCapBloqueadas);
            pnlTileBloqueadas.BackColor = Color.White;
            pnlTileBloqueadas.BorderStyle = BorderStyle.FixedSingle;
            pnlTileBloqueadas.Location = new Point(860, 112);
            pnlTileBloqueadas.Size = new Size(200, 66);
            pnlTileBloqueadas.Name = "pnlTileBloqueadas";
            //
            // lblNumBloqueadas
            //
            lblNumBloqueadas.AutoSize = false;
            lblNumBloqueadas.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblNumBloqueadas.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumBloqueadas.Location = new Point(2, 4);
            lblNumBloqueadas.Size = new Size(192, 26);
            lblNumBloqueadas.Text = "—";
            lblNumBloqueadas.TextAlign = ContentAlignment.MiddleCenter;
            lblNumBloqueadas.Name = "lblNumBloqueadas";
            //
            // lblCapBloqueadas
            //
            lblCapBloqueadas.AutoSize = false;
            lblCapBloqueadas.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapBloqueadas.ForeColor = Color.DimGray;
            lblCapBloqueadas.Location = new Point(2, 30);
            lblCapBloqueadas.Size = new Size(192, 32);
            lblCapBloqueadas.Text = "Tarjetas bloqueadas";
            lblCapBloqueadas.TextAlign = ContentAlignment.MiddleCenter;
            lblCapBloqueadas.Name = "lblCapBloqueadas";
            //
            // pnlFila
            //
            pnlFila.BackColor = Color.White;
            pnlFila.BorderStyle = BorderStyle.FixedSingle;
            pnlFila.Location = new Point(20, 188);
            pnlFila.Size = new Size(1060, 168);
            pnlFila.Name = "pnlFila";
            pnlFila.Paint += pnlFila_Paint;
            //
            // pnlEfectivo
            //
            pnlEfectivo.BackColor = Color.White;
            pnlEfectivo.BorderStyle = BorderStyle.FixedSingle;
            pnlEfectivo.Location = new Point(20, 364);
            pnlEfectivo.Size = new Size(1060, 168);
            pnlEfectivo.Name = "pnlEfectivo";
            pnlEfectivo.Paint += pnlEfectivo_Paint;
            //
            // FormLabCajero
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
            Name = "FormLabCajero";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Fila del cajero y efectivo";
            pnlTileBloqueadas.ResumeLayout(false);
            pnlTileAtendidos.ResumeLayout(false);
            pnlTileFila.ResumeLayout(false);
            pnlTileDispensador.ResumeLayout(false);
            pnlTileEfectivo.ResumeLayout(false);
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
        private Button btnLlega;
        private Button btnTerminar;
        private CheckBox chkAtasco;
        private Button btnRecargar;
        private Button btnDesbloquear;
        private Label lblProbar;
        private ComboBox cmbCuenta;
        private Label lblMontoRetiro;
        private NumericUpDown nudRetiro;
        private Button btnProbar;
        private Label lblResultado;
        private Panel pnlTileEfectivo;
        private Label lblNumEfectivo;
        private Label lblCapEfectivo;
        private Panel pnlTileDispensador;
        private Label lblNumDispensador;
        private Label lblCapDispensador;
        private Panel pnlTileFila;
        private Label lblNumFila;
        private Label lblCapFila;
        private Panel pnlTileAtendidos;
        private Label lblNumAtendidos;
        private Label lblCapAtendidos;
        private Panel pnlTileBloqueadas;
        private Label lblNumBloqueadas;
        private Label lblCapBloqueadas;
        private PanelDoble pnlFila;
        private PanelDoble pnlEfectivo;
    }
}
