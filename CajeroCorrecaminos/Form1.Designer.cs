namespace CajeroCorrecaminos
{
    partial class Form1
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

        // Las 2 pantallas de Form1 (pnlEntrada y pnlMenu) están una sobre otra: para editar una, selecciónala en "Esquema del documento" (Ver > Otras ventanas)
        // y usa "Traer al frente". En tiempo de ejecución Form1.cs muestra solo una a la vez.
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitulo = new Label();
            lblSesion = new Label();
            btnTecnico = new Button();
            pnlContenido = new Panel();
            pnlEntrada = new Panel();
            pnlCardEntrada = new Panel();
            lblEntradaTitulo = new Label();
            lblEntradaSub = new Label();
            txtEntrada = new TextBox();
            teclado = new TecladoNumerico();
            lblEntradaMsg = new Label();
            btnEntradaCancelar = new Button();
            btnEntradaAceptar = new Button();
            pnlMenu = new Panel();
            pnlCardMenu = new Panel();
            lblMenuSaludo = new Label();
            lblMenuSub = new Label();
            btnMenuRetiro = new Button();
            btnMenuDeposito = new Button();
            btnMenuTransferencia = new Button();
            btnMenuSaldo = new Button();
            btnMenuMovimientos = new Button();
            btnMenuSalir = new Button();
            lblTurno = new Label();
            pnlHeader.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlEntrada.SuspendLayout();
            pnlCardEntrada.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlCardMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 42, 68);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSesion);
            pnlHeader.Controls.Add(btnTecnico);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 70);
            pnlHeader.TabIndex = 2;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(303, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "CAJERO CORRECAMINOS";
            // 
            // lblSesion
            // 
            lblSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSesion.Font = new Font("Segoe UI", 11F);
            lblSesion.ForeColor = Color.FromArgb(200, 210, 230);
            lblSesion.Location = new Point(520, 20);
            lblSesion.Name = "lblSesion";
            lblSesion.Size = new Size(420, 30);
            lblSesion.TabIndex = 1;
            lblSesion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnTecnico
            // 
            btnTecnico.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTecnico.BackColor = Color.FromArgb(30, 42, 68);
            btnTecnico.Cursor = Cursors.Hand;
            btnTecnico.FlatStyle = FlatStyle.Flat;
            btnTecnico.Font = new Font("Segoe UI Symbol", 12F);
            btnTecnico.ForeColor = Color.FromArgb(150, 165, 195);
            btnTecnico.Location = new Point(950, 18);
            btnTecnico.Name = "btnTecnico";
            btnTecnico.Size = new Size(36, 34);
            btnTecnico.TabIndex = 2;
            btnTecnico.TabStop = false;
            btnTecnico.Text = "⚙";
            btnTecnico.UseVisualStyleBackColor = false;
            btnTecnico.Click += btnTecnico_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Controls.Add(pnlEntrada);
            pnlContenido.Controls.Add(pnlMenu);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 70);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1000, 556);
            pnlContenido.TabIndex = 0;
            // 
            // pnlEntrada
            // 
            pnlEntrada.BackColor = Color.FromArgb(238, 242, 247);
            pnlEntrada.Controls.Add(pnlCardEntrada);
            pnlEntrada.Dock = DockStyle.Fill;
            pnlEntrada.Location = new Point(0, 0);
            pnlEntrada.Name = "pnlEntrada";
            pnlEntrada.Size = new Size(1000, 556);
            pnlEntrada.TabIndex = 0;
            // 
            // pnlCardEntrada
            // 
            pnlCardEntrada.BackColor = Color.White;
            pnlCardEntrada.BorderStyle = BorderStyle.FixedSingle;
            pnlCardEntrada.Controls.Add(lblEntradaTitulo);
            pnlCardEntrada.Controls.Add(lblEntradaSub);
            pnlCardEntrada.Controls.Add(txtEntrada);
            pnlCardEntrada.Controls.Add(teclado);
            pnlCardEntrada.Controls.Add(lblEntradaMsg);
            pnlCardEntrada.Controls.Add(btnEntradaCancelar);
            pnlCardEntrada.Controls.Add(btnEntradaAceptar);
            pnlCardEntrada.Location = new Point(220, 33);
            pnlCardEntrada.Name = "pnlCardEntrada";
            pnlCardEntrada.Size = new Size(560, 490);
            pnlCardEntrada.TabIndex = 0;
            // 
            // lblEntradaTitulo
            // 
            lblEntradaTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblEntradaTitulo.ForeColor = Color.FromArgb(30, 42, 68);
            lblEntradaTitulo.Location = new Point(20, 12);
            lblEntradaTitulo.Name = "lblEntradaTitulo";
            lblEntradaTitulo.Size = new Size(520, 40);
            lblEntradaTitulo.TabIndex = 0;
            lblEntradaTitulo.Text = "Bienvenido";
            lblEntradaTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEntradaSub
            // 
            lblEntradaSub.Font = new Font("Segoe UI", 11F);
            lblEntradaSub.ForeColor = Color.DimGray;
            lblEntradaSub.Location = new Point(20, 50);
            lblEntradaSub.Name = "lblEntradaSub";
            lblEntradaSub.Size = new Size(520, 40);
            lblEntradaSub.TabIndex = 1;
            lblEntradaSub.Text = "Inserte su tarjeta";
            lblEntradaSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEntrada
            // 
            txtEntrada.BorderStyle = BorderStyle.FixedSingle;
            txtEntrada.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            txtEntrada.Location = new Point(130, 94);
            txtEntrada.Name = "txtEntrada";
            txtEntrada.Size = new Size(300, 47);
            txtEntrada.TabIndex = 2;
            txtEntrada.TextAlign = HorizontalAlignment.Center;
            // 
            // teclado
            // 
            teclado.Location = new Point(150, 202);
            teclado.Name = "teclado";
            teclado.PuntoHabilitado = false;
            teclado.Size = new Size(260, 220);
            teclado.TabIndex = 3;
            // 
            // lblEntradaMsg
            // 
            lblEntradaMsg.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEntradaMsg.ForeColor = Color.Firebrick;
            lblEntradaMsg.Location = new Point(20, 404);
            lblEntradaMsg.Name = "lblEntradaMsg";
            lblEntradaMsg.Size = new Size(520, 28);
            lblEntradaMsg.TabIndex = 4;
            lblEntradaMsg.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEntradaCancelar
            // 
            btnEntradaCancelar.BackColor = Color.Firebrick;
            btnEntradaCancelar.Cursor = Cursors.Hand;
            btnEntradaCancelar.FlatStyle = FlatStyle.Flat;
            btnEntradaCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnEntradaCancelar.ForeColor = Color.White;
            btnEntradaCancelar.Location = new Point(40, 438);
            btnEntradaCancelar.Name = "btnEntradaCancelar";
            btnEntradaCancelar.Size = new Size(220, 42);
            btnEntradaCancelar.TabIndex = 5;
            btnEntradaCancelar.Text = "Cancelar";
            btnEntradaCancelar.UseVisualStyleBackColor = false;
            btnEntradaCancelar.Click += btnEntradaCancelar_Click;
            // 
            // btnEntradaAceptar
            // 
            btnEntradaAceptar.BackColor = Color.SeaGreen;
            btnEntradaAceptar.Cursor = Cursors.Hand;
            btnEntradaAceptar.FlatStyle = FlatStyle.Flat;
            btnEntradaAceptar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnEntradaAceptar.ForeColor = Color.White;
            btnEntradaAceptar.Location = new Point(300, 438);
            btnEntradaAceptar.Name = "btnEntradaAceptar";
            btnEntradaAceptar.Size = new Size(220, 42);
            btnEntradaAceptar.TabIndex = 6;
            btnEntradaAceptar.Text = "Aceptar";
            btnEntradaAceptar.UseVisualStyleBackColor = false;
            btnEntradaAceptar.Click += btnEntradaAceptar_Click;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(238, 242, 247);
            pnlMenu.Controls.Add(pnlCardMenu);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(1000, 556);
            pnlMenu.TabIndex = 1;
            // 
            // pnlCardMenu
            // 
            pnlCardMenu.BackColor = Color.White;
            pnlCardMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlCardMenu.Controls.Add(lblMenuSaludo);
            pnlCardMenu.Controls.Add(lblMenuSub);
            pnlCardMenu.Controls.Add(btnMenuRetiro);
            pnlCardMenu.Controls.Add(btnMenuDeposito);
            pnlCardMenu.Controls.Add(btnMenuTransferencia);
            pnlCardMenu.Controls.Add(btnMenuSaldo);
            pnlCardMenu.Controls.Add(btnMenuMovimientos);
            pnlCardMenu.Controls.Add(btnMenuSalir);
            pnlCardMenu.Location = new Point(180, 83);
            pnlCardMenu.Name = "pnlCardMenu";
            pnlCardMenu.Size = new Size(640, 390);
            pnlCardMenu.TabIndex = 0;
            // 
            // lblMenuSaludo
            // 
            lblMenuSaludo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblMenuSaludo.ForeColor = Color.FromArgb(30, 42, 68);
            lblMenuSaludo.Location = new Point(20, 18);
            lblMenuSaludo.Name = "lblMenuSaludo";
            lblMenuSaludo.Size = new Size(600, 44);
            lblMenuSaludo.TabIndex = 0;
            lblMenuSaludo.Text = "Hola";
            lblMenuSaludo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMenuSub
            // 
            lblMenuSub.Font = new Font("Segoe UI", 12F);
            lblMenuSub.ForeColor = Color.DimGray;
            lblMenuSub.Location = new Point(20, 64);
            lblMenuSub.Name = "lblMenuSub";
            lblMenuSub.Size = new Size(600, 28);
            lblMenuSub.TabIndex = 1;
            lblMenuSub.Text = "¿Qué operación desea realizar?";
            lblMenuSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMenuRetiro
            // 
            btnMenuRetiro.BackColor = Color.FromArgb(70, 100, 160);
            btnMenuRetiro.Cursor = Cursors.Hand;
            btnMenuRetiro.FlatStyle = FlatStyle.Flat;
            btnMenuRetiro.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenuRetiro.ForeColor = Color.White;
            btnMenuRetiro.Location = new Point(30, 110);
            btnMenuRetiro.Name = "btnMenuRetiro";
            btnMenuRetiro.Size = new Size(280, 70);
            btnMenuRetiro.TabIndex = 2;
            btnMenuRetiro.Text = "Retiro de efectivo";
            btnMenuRetiro.UseVisualStyleBackColor = false;
            btnMenuRetiro.Click += btnMenuRetiro_Click;
            // 
            // btnMenuDeposito
            // 
            btnMenuDeposito.BackColor = Color.FromArgb(70, 100, 160);
            btnMenuDeposito.Cursor = Cursors.Hand;
            btnMenuDeposito.FlatStyle = FlatStyle.Flat;
            btnMenuDeposito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenuDeposito.ForeColor = Color.White;
            btnMenuDeposito.Location = new Point(330, 110);
            btnMenuDeposito.Name = "btnMenuDeposito";
            btnMenuDeposito.Size = new Size(280, 70);
            btnMenuDeposito.TabIndex = 3;
            btnMenuDeposito.Text = "Depósito";
            btnMenuDeposito.UseVisualStyleBackColor = false;
            btnMenuDeposito.Click += btnMenuDeposito_Click;
            // 
            // btnMenuTransferencia
            // 
            btnMenuTransferencia.BackColor = Color.FromArgb(70, 100, 160);
            btnMenuTransferencia.Cursor = Cursors.Hand;
            btnMenuTransferencia.FlatStyle = FlatStyle.Flat;
            btnMenuTransferencia.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenuTransferencia.ForeColor = Color.White;
            btnMenuTransferencia.Location = new Point(30, 195);
            btnMenuTransferencia.Name = "btnMenuTransferencia";
            btnMenuTransferencia.Size = new Size(280, 70);
            btnMenuTransferencia.TabIndex = 4;
            btnMenuTransferencia.Text = "Transferencia";
            btnMenuTransferencia.UseVisualStyleBackColor = false;
            btnMenuTransferencia.Click += btnMenuTransferencia_Click;
            // 
            // btnMenuSaldo
            // 
            btnMenuSaldo.BackColor = Color.FromArgb(70, 100, 160);
            btnMenuSaldo.Cursor = Cursors.Hand;
            btnMenuSaldo.FlatStyle = FlatStyle.Flat;
            btnMenuSaldo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenuSaldo.ForeColor = Color.White;
            btnMenuSaldo.Location = new Point(330, 195);
            btnMenuSaldo.Name = "btnMenuSaldo";
            btnMenuSaldo.Size = new Size(280, 70);
            btnMenuSaldo.TabIndex = 5;
            btnMenuSaldo.Text = "Consulta de saldo";
            btnMenuSaldo.UseVisualStyleBackColor = false;
            btnMenuSaldo.Click += btnMenuSaldo_Click;
            // 
            // btnMenuMovimientos
            // 
            btnMenuMovimientos.BackColor = Color.FromArgb(70, 100, 160);
            btnMenuMovimientos.Cursor = Cursors.Hand;
            btnMenuMovimientos.FlatStyle = FlatStyle.Flat;
            btnMenuMovimientos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenuMovimientos.ForeColor = Color.White;
            btnMenuMovimientos.Location = new Point(30, 280);
            btnMenuMovimientos.Name = "btnMenuMovimientos";
            btnMenuMovimientos.Size = new Size(280, 70);
            btnMenuMovimientos.TabIndex = 6;
            btnMenuMovimientos.Text = "Últimos movimientos";
            btnMenuMovimientos.UseVisualStyleBackColor = false;
            btnMenuMovimientos.Click += btnMenuMovimientos_Click;
            // 
            // btnMenuSalir
            // 
            btnMenuSalir.BackColor = Color.Firebrick;
            btnMenuSalir.Cursor = Cursors.Hand;
            btnMenuSalir.FlatStyle = FlatStyle.Flat;
            btnMenuSalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenuSalir.ForeColor = Color.White;
            btnMenuSalir.Location = new Point(330, 280);
            btnMenuSalir.Name = "btnMenuSalir";
            btnMenuSalir.Size = new Size(280, 70);
            btnMenuSalir.TabIndex = 7;
            btnMenuSalir.Text = "Retirar tarjeta";
            btnMenuSalir.UseVisualStyleBackColor = false;
            btnMenuSalir.Click += btnMenuSalir_Click;
            // 
            // lblTurno
            // 
            lblTurno.BackColor = Color.FromArgb(238, 242, 247);
            lblTurno.Dock = DockStyle.Bottom;
            lblTurno.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTurno.ForeColor = Color.DimGray;
            lblTurno.Location = new Point(0, 626);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(1000, 34);
            lblTurno.TabIndex = 1;
            lblTurno.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 660);
            Controls.Add(pnlContenido);
            Controls.Add(lblTurno);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cajero Automático Correcaminos";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlEntrada.ResumeLayout(false);
            pnlCardEntrada.ResumeLayout(false);
            pnlCardEntrada.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlCardMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSesion;
        private Button btnTecnico;
        private Panel pnlContenido;
        private Label lblTurno;
        private Panel pnlEntrada;
        private Panel pnlCardEntrada;
        private Label lblEntradaTitulo;
        private Label lblEntradaSub;
        private TextBox txtEntrada;
        private TecladoNumerico teclado;
        private Label lblEntradaMsg;
        private Button btnEntradaCancelar;
        private Button btnEntradaAceptar;
        private Panel pnlMenu;
        private Panel pnlCardMenu;
        private Label lblMenuSaludo;
        private Label lblMenuSub;
        private Button btnMenuRetiro;
        private Button btnMenuDeposito;
        private Button btnMenuTransferencia;
        private Button btnMenuSaldo;
        private Button btnMenuMovimientos;
        private Button btnMenuSalir;
    }
}