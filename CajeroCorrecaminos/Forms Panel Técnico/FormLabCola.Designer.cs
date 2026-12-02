namespace CajeroCorrecaminos
{
    partial class FormLabCola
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
            lblPico = new Label();
            nudPico = new NumericUpDown();
            btnGenerar = new Button();
            btnAtender1 = new Button();
            btnAtender100 = new Button();
            btnAtenderTodas = new Button();
            lblReintentos = new Label();
            btnTick = new Button();
            btnCiclo = new Button();
            lblAyuda = new Label();
            pnlTileEntrada = new Panel();
            lblNumEntrada = new Label();
            lblCapEntrada = new Label();
            pnlTileReintentos = new Panel();
            lblNumReintentos = new Label();
            lblCapReintentos = new Label();
            pnlTileAtendidas = new Panel();
            lblNumAtendidas = new Label();
            lblCapAtendidas = new Label();
            pnlTileRechazadas = new Panel();
            lblNumRechazadas = new Label();
            lblCapRechazadas = new Label();
            pnlTileDiferidas = new Panel();
            lblNumDiferidas = new Label();
            lblCapDiferidas = new Label();
            pnlTileFifo = new Panel();
            lblNumFifo = new Label();
            lblCapFifo = new Label();
            pnlTileTurno = new Panel();
            lblNumTurno = new Label();
            lblCapTurno = new Label();
            gbEntrada = new GroupBox();
            lstEntrada = new ListBox();
            gbReintentos = new GroupBox();
            lstReintentos = new ListBox();
            gbLog = new GroupBox();
            txtLog = new TextBox();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlTileEntrada.SuspendLayout();
            pnlTileReintentos.SuspendLayout();
            pnlTileAtendidas.SuspendLayout();
            pnlTileRechazadas.SuspendLayout();
            pnlTileDiferidas.SuspendLayout();
            pnlTileFifo.SuspendLayout();
            pnlTileTurno.SuspendLayout();
            gbEntrada.SuspendLayout();
            gbReintentos.SuspendLayout();
            gbLog.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(lblPico);
            pnlContenido.Controls.Add(nudPico);
            pnlContenido.Controls.Add(btnGenerar);
            pnlContenido.Controls.Add(btnAtender1);
            pnlContenido.Controls.Add(btnAtender100);
            pnlContenido.Controls.Add(btnAtenderTodas);
            pnlContenido.Controls.Add(lblReintentos);
            pnlContenido.Controls.Add(btnTick);
            pnlContenido.Controls.Add(btnCiclo);
            pnlContenido.Controls.Add(lblAyuda);
            pnlContenido.Controls.Add(pnlTileEntrada);
            pnlContenido.Controls.Add(pnlTileReintentos);
            pnlContenido.Controls.Add(pnlTileAtendidas);
            pnlContenido.Controls.Add(pnlTileRechazadas);
            pnlContenido.Controls.Add(pnlTileDiferidas);
            pnlContenido.Controls.Add(pnlTileFifo);
            pnlContenido.Controls.Add(pnlTileTurno);
            pnlContenido.Controls.Add(gbEntrada);
            pnlContenido.Controls.Add(gbReintentos);
            pnlContenido.Controls.Add(gbLog);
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
            lblEstructura.Text = "Cola (FIFO)  +  Lista circular";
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
            lblDescripcion.Text = "La cola de entrada atiende las solicitudes en el mismo orden en que llegaron. Las de agencias sin conexión pasan a la cola de reintentos, y una lista circular reparte los turnos entre las agencias.";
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
            lblTitulo.Text = "COLA DE LLEGADAS Y REINTENTOS";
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
            // lblPico
            //
            lblPico.AutoSize = false;
            lblPico.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblPico.ForeColor = Color.Black;
            lblPico.Location = new Point(20, 20);
            lblPico.Size = new Size(130, 26);
            lblPico.Text = "Llegadas del pico:";
            lblPico.TextAlign = ContentAlignment.MiddleLeft;
            lblPico.Name = "lblPico";
            //
            // nudPico
            //
            nudPico.Font = new Font("Segoe UI", 11F);
            nudPico.Increment = 1;
            nudPico.Location = new Point(152, 20);
            nudPico.Maximum = 200000;
            nudPico.Minimum = 1;
            nudPico.Size = new Size(90, 27);
            nudPico.Value = 5000;
            nudPico.Name = "nudPico";
            //
            // btnGenerar
            //
            btnGenerar.BackColor = Color.FromArgb(70, 100, 160);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(256, 12);
            btnGenerar.Size = new Size(230, 42);
            btnGenerar.Text = "1   Generar pico de llegadas";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Click += btnGenerar_Click;
            //
            // btnAtender1
            //
            btnAtender1.BackColor = Color.FromArgb(70, 100, 160);
            btnAtender1.Cursor = Cursors.Hand;
            btnAtender1.FlatStyle = FlatStyle.Flat;
            btnAtender1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAtender1.ForeColor = Color.White;
            btnAtender1.Location = new Point(496, 12);
            btnAtender1.Size = new Size(130, 42);
            btnAtender1.Text = "2   Atender 1";
            btnAtender1.UseVisualStyleBackColor = false;
            btnAtender1.Name = "btnAtender1";
            btnAtender1.Click += btnAtender1_Click;
            //
            // btnAtender100
            //
            btnAtender100.BackColor = Color.FromArgb(70, 100, 160);
            btnAtender100.Cursor = Cursors.Hand;
            btnAtender100.FlatStyle = FlatStyle.Flat;
            btnAtender100.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAtender100.ForeColor = Color.White;
            btnAtender100.Location = new Point(636, 12);
            btnAtender100.Size = new Size(140, 42);
            btnAtender100.Text = "Atender 100";
            btnAtender100.UseVisualStyleBackColor = false;
            btnAtender100.Name = "btnAtender100";
            btnAtender100.Click += btnAtender100_Click;
            //
            // btnAtenderTodas
            //
            btnAtenderTodas.BackColor = Color.SeaGreen;
            btnAtenderTodas.Cursor = Cursors.Hand;
            btnAtenderTodas.FlatStyle = FlatStyle.Flat;
            btnAtenderTodas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAtenderTodas.ForeColor = Color.White;
            btnAtenderTodas.Location = new Point(786, 12);
            btnAtenderTodas.Size = new Size(160, 42);
            btnAtenderTodas.Text = "Atender todas";
            btnAtenderTodas.UseVisualStyleBackColor = false;
            btnAtenderTodas.Name = "btnAtenderTodas";
            btnAtenderTodas.Click += btnAtenderTodas_Click;
            //
            // lblReintentos
            //
            lblReintentos.AutoSize = false;
            lblReintentos.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblReintentos.ForeColor = Color.Black;
            lblReintentos.Location = new Point(20, 72);
            lblReintentos.Size = new Size(130, 26);
            lblReintentos.Text = "Reintentos:";
            lblReintentos.TextAlign = ContentAlignment.MiddleLeft;
            lblReintentos.Name = "lblReintentos";
            //
            // btnTick
            //
            btnTick.BackColor = Color.FromArgb(70, 100, 160);
            btnTick.Cursor = Cursors.Hand;
            btnTick.FlatStyle = FlatStyle.Flat;
            btnTick.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTick.ForeColor = Color.White;
            btnTick.Location = new Point(152, 64);
            btnTick.Size = new Size(190, 42);
            btnTick.Text = "3   Tick de reintentos";
            btnTick.UseVisualStyleBackColor = false;
            btnTick.Name = "btnTick";
            btnTick.Click += btnTick_Click;
            //
            // btnCiclo
            //
            btnCiclo.BackColor = Color.FromArgb(70, 100, 160);
            btnCiclo.Cursor = Cursors.Hand;
            btnCiclo.FlatStyle = FlatStyle.Flat;
            btnCiclo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCiclo.ForeColor = Color.White;
            btnCiclo.Location = new Point(352, 64);
            btnCiclo.Size = new Size(210, 42);
            btnCiclo.Text = "Ciclo completo de reintentos";
            btnCiclo.UseVisualStyleBackColor = false;
            btnCiclo.Name = "btnCiclo";
            btnCiclo.Click += btnCiclo_Click;
            //
            // lblAyuda
            //
            lblAyuda.AutoSize = false;
            lblAyuda.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblAyuda.ForeColor = Color.DimGray;
            lblAyuda.Location = new Point(580, 66);
            lblAyuda.Size = new Size(500, 38);
            lblAyuda.Text = "Para provocar reintentos, corte un enlace en la opción «Red de agencias».";
            lblAyuda.TextAlign = ContentAlignment.MiddleLeft;
            lblAyuda.Name = "lblAyuda";
            //
            // pnlTileEntrada
            //
            pnlTileEntrada.Controls.Add(lblNumEntrada);
            pnlTileEntrada.Controls.Add(lblCapEntrada);
            pnlTileEntrada.BackColor = Color.White;
            pnlTileEntrada.BorderStyle = BorderStyle.FixedSingle;
            pnlTileEntrada.Location = new Point(20, 116);
            pnlTileEntrada.Size = new Size(140, 76);
            pnlTileEntrada.Name = "pnlTileEntrada";
            //
            // lblNumEntrada
            //
            lblNumEntrada.AutoSize = false;
            lblNumEntrada.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumEntrada.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumEntrada.Location = new Point(2, 4);
            lblNumEntrada.Size = new Size(132, 36);
            lblNumEntrada.Text = "—";
            lblNumEntrada.TextAlign = ContentAlignment.MiddleCenter;
            lblNumEntrada.Name = "lblNumEntrada";
            //
            // lblCapEntrada
            //
            lblCapEntrada.AutoSize = false;
            lblCapEntrada.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapEntrada.ForeColor = Color.DimGray;
            lblCapEntrada.Location = new Point(2, 40);
            lblCapEntrada.Size = new Size(132, 32);
            lblCapEntrada.Text = "En la cola de entrada";
            lblCapEntrada.TextAlign = ContentAlignment.MiddleCenter;
            lblCapEntrada.Name = "lblCapEntrada";
            //
            // pnlTileReintentos
            //
            pnlTileReintentos.Controls.Add(lblNumReintentos);
            pnlTileReintentos.Controls.Add(lblCapReintentos);
            pnlTileReintentos.BackColor = Color.White;
            pnlTileReintentos.BorderStyle = BorderStyle.FixedSingle;
            pnlTileReintentos.Location = new Point(168, 116);
            pnlTileReintentos.Size = new Size(140, 76);
            pnlTileReintentos.Name = "pnlTileReintentos";
            //
            // lblNumReintentos
            //
            lblNumReintentos.AutoSize = false;
            lblNumReintentos.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumReintentos.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumReintentos.Location = new Point(2, 4);
            lblNumReintentos.Size = new Size(132, 36);
            lblNumReintentos.Text = "—";
            lblNumReintentos.TextAlign = ContentAlignment.MiddleCenter;
            lblNumReintentos.Name = "lblNumReintentos";
            //
            // lblCapReintentos
            //
            lblCapReintentos.AutoSize = false;
            lblCapReintentos.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapReintentos.ForeColor = Color.DimGray;
            lblCapReintentos.Location = new Point(2, 40);
            lblCapReintentos.Size = new Size(132, 32);
            lblCapReintentos.Text = "En la cola de reintentos";
            lblCapReintentos.TextAlign = ContentAlignment.MiddleCenter;
            lblCapReintentos.Name = "lblCapReintentos";
            //
            // pnlTileAtendidas
            //
            pnlTileAtendidas.Controls.Add(lblNumAtendidas);
            pnlTileAtendidas.Controls.Add(lblCapAtendidas);
            pnlTileAtendidas.BackColor = Color.White;
            pnlTileAtendidas.BorderStyle = BorderStyle.FixedSingle;
            pnlTileAtendidas.Location = new Point(316, 116);
            pnlTileAtendidas.Size = new Size(140, 76);
            pnlTileAtendidas.Name = "pnlTileAtendidas";
            //
            // lblNumAtendidas
            //
            lblNumAtendidas.AutoSize = false;
            lblNumAtendidas.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumAtendidas.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumAtendidas.Location = new Point(2, 4);
            lblNumAtendidas.Size = new Size(132, 36);
            lblNumAtendidas.Text = "—";
            lblNumAtendidas.TextAlign = ContentAlignment.MiddleCenter;
            lblNumAtendidas.Name = "lblNumAtendidas";
            //
            // lblCapAtendidas
            //
            lblCapAtendidas.AutoSize = false;
            lblCapAtendidas.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapAtendidas.ForeColor = Color.DimGray;
            lblCapAtendidas.Location = new Point(2, 40);
            lblCapAtendidas.Size = new Size(132, 32);
            lblCapAtendidas.Text = "Atendidas";
            lblCapAtendidas.TextAlign = ContentAlignment.MiddleCenter;
            lblCapAtendidas.Name = "lblCapAtendidas";
            //
            // pnlTileRechazadas
            //
            pnlTileRechazadas.Controls.Add(lblNumRechazadas);
            pnlTileRechazadas.Controls.Add(lblCapRechazadas);
            pnlTileRechazadas.BackColor = Color.White;
            pnlTileRechazadas.BorderStyle = BorderStyle.FixedSingle;
            pnlTileRechazadas.Location = new Point(464, 116);
            pnlTileRechazadas.Size = new Size(140, 76);
            pnlTileRechazadas.Name = "pnlTileRechazadas";
            //
            // lblNumRechazadas
            //
            lblNumRechazadas.AutoSize = false;
            lblNumRechazadas.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumRechazadas.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumRechazadas.Location = new Point(2, 4);
            lblNumRechazadas.Size = new Size(132, 36);
            lblNumRechazadas.Text = "—";
            lblNumRechazadas.TextAlign = ContentAlignment.MiddleCenter;
            lblNumRechazadas.Name = "lblNumRechazadas";
            //
            // lblCapRechazadas
            //
            lblCapRechazadas.AutoSize = false;
            lblCapRechazadas.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapRechazadas.ForeColor = Color.DimGray;
            lblCapRechazadas.Location = new Point(2, 40);
            lblCapRechazadas.Size = new Size(132, 32);
            lblCapRechazadas.Text = "Rechazadas";
            lblCapRechazadas.TextAlign = ContentAlignment.MiddleCenter;
            lblCapRechazadas.Name = "lblCapRechazadas";
            //
            // pnlTileDiferidas
            //
            pnlTileDiferidas.Controls.Add(lblNumDiferidas);
            pnlTileDiferidas.Controls.Add(lblCapDiferidas);
            pnlTileDiferidas.BackColor = Color.White;
            pnlTileDiferidas.BorderStyle = BorderStyle.FixedSingle;
            pnlTileDiferidas.Location = new Point(612, 116);
            pnlTileDiferidas.Size = new Size(140, 76);
            pnlTileDiferidas.Name = "pnlTileDiferidas";
            //
            // lblNumDiferidas
            //
            lblNumDiferidas.AutoSize = false;
            lblNumDiferidas.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumDiferidas.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumDiferidas.Location = new Point(2, 4);
            lblNumDiferidas.Size = new Size(132, 36);
            lblNumDiferidas.Text = "—";
            lblNumDiferidas.TextAlign = ContentAlignment.MiddleCenter;
            lblNumDiferidas.Name = "lblNumDiferidas";
            //
            // lblCapDiferidas
            //
            lblCapDiferidas.AutoSize = false;
            lblCapDiferidas.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapDiferidas.ForeColor = Color.DimGray;
            lblCapDiferidas.Location = new Point(2, 40);
            lblCapDiferidas.Size = new Size(132, 32);
            lblCapDiferidas.Text = "Diferidas (agencia sin conexión)";
            lblCapDiferidas.TextAlign = ContentAlignment.MiddleCenter;
            lblCapDiferidas.Name = "lblCapDiferidas";
            //
            // pnlTileFifo
            //
            pnlTileFifo.Controls.Add(lblNumFifo);
            pnlTileFifo.Controls.Add(lblCapFifo);
            pnlTileFifo.BackColor = Color.White;
            pnlTileFifo.BorderStyle = BorderStyle.FixedSingle;
            pnlTileFifo.Location = new Point(760, 116);
            pnlTileFifo.Size = new Size(140, 76);
            pnlTileFifo.Name = "pnlTileFifo";
            //
            // lblNumFifo
            //
            lblNumFifo.AutoSize = false;
            lblNumFifo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNumFifo.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumFifo.Location = new Point(2, 4);
            lblNumFifo.Size = new Size(132, 36);
            lblNumFifo.Text = "—";
            lblNumFifo.TextAlign = ContentAlignment.MiddleCenter;
            lblNumFifo.Name = "lblNumFifo";
            //
            // lblCapFifo
            //
            lblCapFifo.AutoSize = false;
            lblCapFifo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapFifo.ForeColor = Color.DimGray;
            lblCapFifo.Location = new Point(2, 40);
            lblCapFifo.Size = new Size(132, 32);
            lblCapFifo.Text = "Violaciones del orden FIFO (debe ser 0)";
            lblCapFifo.TextAlign = ContentAlignment.MiddleCenter;
            lblCapFifo.Name = "lblCapFifo";
            //
            // pnlTileTurno
            //
            pnlTileTurno.Controls.Add(lblNumTurno);
            pnlTileTurno.Controls.Add(lblCapTurno);
            pnlTileTurno.BackColor = Color.White;
            pnlTileTurno.BorderStyle = BorderStyle.FixedSingle;
            pnlTileTurno.Location = new Point(908, 116);
            pnlTileTurno.Size = new Size(140, 76);
            pnlTileTurno.Name = "pnlTileTurno";
            //
            // lblNumTurno
            //
            lblNumTurno.AutoSize = false;
            lblNumTurno.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNumTurno.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumTurno.Location = new Point(2, 4);
            lblNumTurno.Size = new Size(132, 36);
            lblNumTurno.Text = "—";
            lblNumTurno.TextAlign = ContentAlignment.MiddleCenter;
            lblNumTurno.Name = "lblNumTurno";
            //
            // lblCapTurno
            //
            lblCapTurno.AutoSize = false;
            lblCapTurno.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapTurno.ForeColor = Color.DimGray;
            lblCapTurno.Location = new Point(2, 40);
            lblCapTurno.Size = new Size(132, 32);
            lblCapTurno.Text = "Turno circular actual";
            lblCapTurno.TextAlign = ContentAlignment.MiddleCenter;
            lblCapTurno.Name = "lblCapTurno";
            //
            // gbEntrada
            //
            gbEntrada.Controls.Add(lstEntrada);
            gbEntrada.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbEntrada.Location = new Point(20, 202);
            gbEntrada.Size = new Size(530, 226);
            gbEntrada.Text = "Cola de entrada  (frente → final = orden de llegada)";
            gbEntrada.Name = "gbEntrada";
            //
            // lstEntrada
            //
            lstEntrada.BorderStyle = BorderStyle.FixedSingle;
            lstEntrada.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lstEntrada.HorizontalScrollbar = true;
            lstEntrada.IntegralHeight = false;
            lstEntrada.Location = new Point(10, 24);
            lstEntrada.Size = new Size(510, 192);
            lstEntrada.Name = "lstEntrada";
            //
            // gbReintentos
            //
            gbReintentos.Controls.Add(lstReintentos);
            gbReintentos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbReintentos.Location = new Point(560, 202);
            gbReintentos.Size = new Size(520, 226);
            gbReintentos.Text = "Cola de reintentos  (agencias sin conexión)";
            gbReintentos.Name = "gbReintentos";
            //
            // lstReintentos
            //
            lstReintentos.BorderStyle = BorderStyle.FixedSingle;
            lstReintentos.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            lstReintentos.HorizontalScrollbar = true;
            lstReintentos.IntegralHeight = false;
            lstReintentos.Location = new Point(10, 24);
            lstReintentos.Size = new Size(500, 192);
            lstReintentos.Name = "lstReintentos";
            //
            // gbLog
            //
            gbLog.Controls.Add(txtLog);
            gbLog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbLog.Location = new Point(20, 434);
            gbLog.Size = new Size(1060, 104);
            gbLog.Text = "Registro de lo que ocurre";
            gbLog.Name = "gbLog";
            //
            // txtLog
            //
            txtLog.BackColor = Color.White;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.Location = new Point(10, 24);
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(1040, 70);
            txtLog.Name = "txtLog";
            //
            // FormLabCola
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
            Name = "FormLabCola";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cola de llegadas y reintentos";
            gbLog.ResumeLayout(false);
            gbReintentos.ResumeLayout(false);
            gbEntrada.ResumeLayout(false);
            pnlTileTurno.ResumeLayout(false);
            pnlTileFifo.ResumeLayout(false);
            pnlTileDiferidas.ResumeLayout(false);
            pnlTileRechazadas.ResumeLayout(false);
            pnlTileAtendidas.ResumeLayout(false);
            pnlTileReintentos.ResumeLayout(false);
            pnlTileEntrada.ResumeLayout(false);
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
        private Label lblPico;
        private NumericUpDown nudPico;
        private Button btnGenerar;
        private Button btnAtender1;
        private Button btnAtender100;
        private Button btnAtenderTodas;
        private Label lblReintentos;
        private Button btnTick;
        private Button btnCiclo;
        private Label lblAyuda;
        private Panel pnlTileEntrada;
        private Label lblNumEntrada;
        private Label lblCapEntrada;
        private Panel pnlTileReintentos;
        private Label lblNumReintentos;
        private Label lblCapReintentos;
        private Panel pnlTileAtendidas;
        private Label lblNumAtendidas;
        private Label lblCapAtendidas;
        private Panel pnlTileRechazadas;
        private Label lblNumRechazadas;
        private Label lblCapRechazadas;
        private Panel pnlTileDiferidas;
        private Label lblNumDiferidas;
        private Label lblCapDiferidas;
        private Panel pnlTileFifo;
        private Label lblNumFifo;
        private Label lblCapFifo;
        private Panel pnlTileTurno;
        private Label lblNumTurno;
        private Label lblCapTurno;
        private GroupBox gbEntrada;
        private ListBox lstEntrada;
        private GroupBox gbReintentos;
        private ListBox lstReintentos;
        private GroupBox gbLog;
        private TextBox txtLog;
    }
}
