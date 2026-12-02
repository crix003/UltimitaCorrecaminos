namespace CajeroCorrecaminos
{
    partial class FormLabPila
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
            lblCuenta = new Label();
            cmbCuenta = new ComboBox();
            pnlTileSaldo = new Panel();
            lblNumSaldo = new Label();
            lblCapSaldo = new Label();
            lblMonto = new Label();
            nudMonto = new NumericUpDown();
            btnDepositar = new Button();
            btnRetirar = new Button();
            btnRevertir = new Button();
            lblMensaje = new Label();
            pnlTilePend = new Panel();
            lblNumPend = new Label();
            lblCapPend = new Label();
            pnlPila = new PanelDoble();
            pnlContenido.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlTileSaldo.SuspendLayout();
            pnlTilePend.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.Controls.Add(lblCuenta);
            pnlContenido.Controls.Add(cmbCuenta);
            pnlContenido.Controls.Add(pnlTileSaldo);
            pnlContenido.Controls.Add(lblMonto);
            pnlContenido.Controls.Add(nudMonto);
            pnlContenido.Controls.Add(btnDepositar);
            pnlContenido.Controls.Add(btnRetirar);
            pnlContenido.Controls.Add(btnRevertir);
            pnlContenido.Controls.Add(lblMensaje);
            pnlContenido.Controls.Add(pnlTilePend);
            pnlContenido.Controls.Add(pnlPila);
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
            lblEstructura.Text = "Pila (LIFO)";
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
            lblDescripcion.Text = "Cada depósito, retiro o transferencia se apila. Solo se puede revertir la operación del tope, es decir, la última que se hizo. El cajero usa esta misma pila para el reverso automático cuando el dispensador falla.";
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
            lblTitulo.Text = "PILA DE REVERSAS";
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
            // lblCuenta
            //
            lblCuenta.AutoSize = false;
            lblCuenta.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblCuenta.ForeColor = Color.Black;
            lblCuenta.Location = new Point(20, 22);
            lblCuenta.Size = new Size(80, 26);
            lblCuenta.Text = "Cuenta:";
            lblCuenta.TextAlign = ContentAlignment.MiddleLeft;
            lblCuenta.Name = "lblCuenta";
            //
            // cmbCuenta
            //
            cmbCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuenta.Font = new Font("Segoe UI", 11F);
            cmbCuenta.FormattingEnabled = true;
            cmbCuenta.Location = new Point(104, 20);
            cmbCuenta.Size = new Size(150, 28);
            cmbCuenta.Name = "cmbCuenta";
            cmbCuenta.SelectedIndexChanged += cmbCuenta_SelectedIndexChanged;
            //
            // pnlTileSaldo
            //
            pnlTileSaldo.Controls.Add(lblNumSaldo);
            pnlTileSaldo.Controls.Add(lblCapSaldo);
            pnlTileSaldo.BackColor = Color.White;
            pnlTileSaldo.BorderStyle = BorderStyle.FixedSingle;
            pnlTileSaldo.Location = new Point(20, 64);
            pnlTileSaldo.Size = new Size(360, 84);
            pnlTileSaldo.Name = "pnlTileSaldo";
            //
            // lblNumSaldo
            //
            lblNumSaldo.AutoSize = false;
            lblNumSaldo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumSaldo.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumSaldo.Location = new Point(2, 4);
            lblNumSaldo.Size = new Size(352, 44);
            lblNumSaldo.Text = "—";
            lblNumSaldo.TextAlign = ContentAlignment.MiddleCenter;
            lblNumSaldo.Name = "lblNumSaldo";
            //
            // lblCapSaldo
            //
            lblCapSaldo.AutoSize = false;
            lblCapSaldo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapSaldo.ForeColor = Color.DimGray;
            lblCapSaldo.Location = new Point(2, 48);
            lblCapSaldo.Size = new Size(352, 32);
            lblCapSaldo.Text = "Saldo de la cuenta";
            lblCapSaldo.TextAlign = ContentAlignment.MiddleCenter;
            lblCapSaldo.Name = "lblCapSaldo";
            //
            // lblMonto
            //
            lblMonto.AutoSize = false;
            lblMonto.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblMonto.ForeColor = Color.Black;
            lblMonto.Location = new Point(20, 166);
            lblMonto.Size = new Size(80, 26);
            lblMonto.Text = "Monto S/";
            lblMonto.TextAlign = ContentAlignment.MiddleLeft;
            lblMonto.Name = "lblMonto";
            //
            // nudMonto
            //
            nudMonto.Font = new Font("Segoe UI", 11F);
            nudMonto.DecimalPlaces = 2;
            nudMonto.Increment = 10;
            nudMonto.Location = new Point(104, 164);
            nudMonto.Maximum = 1000;
            nudMonto.Minimum = 1;
            nudMonto.Size = new Size(110, 27);
            nudMonto.Value = 50;
            nudMonto.Name = "nudMonto";
            //
            // btnDepositar
            //
            btnDepositar.BackColor = Color.SeaGreen;
            btnDepositar.Cursor = Cursors.Hand;
            btnDepositar.FlatStyle = FlatStyle.Flat;
            btnDepositar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDepositar.ForeColor = Color.White;
            btnDepositar.Location = new Point(20, 206);
            btnDepositar.Size = new Size(172, 44);
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = false;
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Click += btnDepositar_Click;
            //
            // btnRetirar
            //
            btnRetirar.BackColor = Color.FromArgb(70, 100, 160);
            btnRetirar.Cursor = Cursors.Hand;
            btnRetirar.FlatStyle = FlatStyle.Flat;
            btnRetirar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRetirar.ForeColor = Color.White;
            btnRetirar.Location = new Point(208, 206);
            btnRetirar.Size = new Size(172, 44);
            btnRetirar.Text = "Retirar";
            btnRetirar.UseVisualStyleBackColor = false;
            btnRetirar.Name = "btnRetirar";
            btnRetirar.Click += btnRetirar_Click;
            //
            // btnRevertir
            //
            btnRevertir.BackColor = Color.Firebrick;
            btnRevertir.Cursor = Cursors.Hand;
            btnRevertir.FlatStyle = FlatStyle.Flat;
            btnRevertir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRevertir.ForeColor = Color.White;
            btnRevertir.Location = new Point(20, 262);
            btnRevertir.Size = new Size(360, 52);
            btnRevertir.Text = "Revertir la última operación";
            btnRevertir.UseVisualStyleBackColor = false;
            btnRevertir.Name = "btnRevertir";
            btnRevertir.Click += btnRevertir_Click;
            //
            // lblMensaje
            //
            lblMensaje.AutoSize = false;
            lblMensaje.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMensaje.ForeColor = Color.FromArgb(30, 42, 68);
            lblMensaje.Location = new Point(20, 326);
            lblMensaje.Size = new Size(360, 120);
            lblMensaje.Text = "Haga un depósito o un retiro y luego revierta la última operación.";
            lblMensaje.TextAlign = ContentAlignment.TopLeft;
            lblMensaje.Name = "lblMensaje";
            //
            // pnlTilePend
            //
            pnlTilePend.Controls.Add(lblNumPend);
            pnlTilePend.Controls.Add(lblCapPend);
            pnlTilePend.BackColor = Color.White;
            pnlTilePend.BorderStyle = BorderStyle.FixedSingle;
            pnlTilePend.Location = new Point(20, 456);
            pnlTilePend.Size = new Size(360, 76);
            pnlTilePend.Name = "pnlTilePend";
            //
            // lblNumPend
            //
            lblNumPend.AutoSize = false;
            lblNumPend.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumPend.ForeColor = Color.FromArgb(30, 42, 68);
            lblNumPend.Location = new Point(2, 4);
            lblNumPend.Size = new Size(352, 36);
            lblNumPend.Text = "—";
            lblNumPend.TextAlign = ContentAlignment.MiddleCenter;
            lblNumPend.Name = "lblNumPend";
            //
            // lblCapPend
            //
            lblCapPend.AutoSize = false;
            lblCapPend.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblCapPend.ForeColor = Color.DimGray;
            lblCapPend.Location = new Point(2, 40);
            lblCapPend.Size = new Size(352, 32);
            lblCapPend.Text = "Operaciones que se pueden revertir (altura de la pila)";
            lblCapPend.TextAlign = ContentAlignment.MiddleCenter;
            lblCapPend.Name = "lblCapPend";
            //
            // pnlPila
            //
            pnlPila.BackColor = Color.White;
            pnlPila.BorderStyle = BorderStyle.FixedSingle;
            pnlPila.Location = new Point(400, 12);
            pnlPila.Size = new Size(680, 520);
            pnlPila.Name = "pnlPila";
            pnlPila.Paint += pnlPila_Paint;
            //
            // FormLabPila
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
            Name = "FormLabPila";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pila de reversas";
            pnlTilePend.ResumeLayout(false);
            pnlTileSaldo.ResumeLayout(false);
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
        private Label lblCuenta;
        private ComboBox cmbCuenta;
        private Panel pnlTileSaldo;
        private Label lblNumSaldo;
        private Label lblCapSaldo;
        private Label lblMonto;
        private NumericUpDown nudMonto;
        private Button btnDepositar;
        private Button btnRetirar;
        private Button btnRevertir;
        private Label lblMensaje;
        private Panel pnlTilePend;
        private Label lblNumPend;
        private Label lblCapPend;
        private PanelDoble pnlPila;
    }
}
