using System.Drawing.Drawing2D;
using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Pila de reversas de una cuenta (LIFO): se apila cada operación y solo se revierte la del tope.
    public partial class FormLabPila : Form
    {
        private readonly Banco banco;

        public FormLabPila(Banco banco)
        {
            InitializeComponent();
            this.banco = banco;

            foreach (Cuenta c in banco.Cuentas) cmbCuenta.Items.Add(c.Numero);
            cmbCuenta.SelectedIndex = 0;     // dispara Refrescar()
        }

        private Cuenta? CuentaElegida => banco.BuscarCuenta(cmbCuenta.Text);

        // ---------------- Botones ----------------

        private void cmbCuenta_SelectedIndexChanged(object? sender, EventArgs e) => Refrescar();

        private void btnDepositar_Click(object? sender, EventArgs e)
        {
            Cuenta? cuenta = CuentaElegida;
            if (cuenta == null) return;
            Mostrar(banco.Depositar(cuenta, nudMonto.Value));
        }

        private void btnRetirar_Click(object? sender, EventArgs e)
        {
            Cuenta? cuenta = CuentaElegida;
            if (cuenta == null) return;
            Mostrar(banco.Retirar(cuenta, nudMonto.Value));
        }

        private void btnRevertir_Click(object? sender, EventArgs e)
        {
            Cuenta? cuenta = CuentaElegida;
            if (cuenta == null) return;
            Mostrar(banco.RevertirUltima(cuenta));
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        private void Mostrar(Resultado r)
        {
            lblMensaje.ForeColor = r.Exito ? Ui.VerdeOscuro : Ui.Rojo;
            lblMensaje.Text = r.Mensaje;
            Refrescar();
        }

        private void Refrescar()
        {
            Cuenta? cuenta = CuentaElegida;
            if (cuenta == null) return;

            LabUi.Valor(lblNumSaldo, $"S/ {cuenta.Saldo:0.00}");
            LabUi.Valor(lblNumPend, cuenta.PilaReversas.Cantidad.ToString());
            pnlPila.Invalidate();
        }

        private static string NombreTipo(TipoOperacion tipo) => tipo switch
        {
            TipoOperacion.Deposito => "Depósito",
            TipoOperacion.Retiro => "Retiro",
            TipoOperacion.Transferencia => "Transferencia",
            _ => "Operación"
        };

        // ---------------- Dibujo de la pila ----------------

        private void pnlPila_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlPila.ClientSize.Width;
            float alto = pnlPila.ClientSize.Height;

            using Font titulo = new Font("Segoe UI", 10F, FontStyle.Bold);
            using Font fuente = new Font("Segoe UI", 10F, FontStyle.Bold);
            using Font pequena = new Font("Segoe UI", 9F);
            using SolidBrush normal = new SolidBrush(Color.LightSteelBlue);
            using SolidBrush tope = new SolidBrush(LabUi.Naranja);
            using Pen borde = new Pen(Ui.Azul, 1.5f);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.DrawString("Pila de reversas de la cuenta (LIFO): la última operación es la primera en revertirse",
                titulo, Brushes.Black, 12, 10);

            Cuenta? cuenta = CuentaElegida;
            if (cuenta == null) return;

            if (cuenta.PilaReversas.EstaVacia)
            {
                g.DrawString("La pila está vacía. Haga un depósito o un retiro de prueba.", pequena, Brushes.Gray, 12, 44);
                return;
            }

            const float anchoCaja = 440f;
            const float altoCaja = 44f;
            const float separacion = 8f;
            float x = (ancho - anchoCaja) / 2f + 30f;
            float y = 56f;
            int maxCajas = Math.Max(1, (int)((alto - 110f) / (altoCaja + separacion)));

            int dibujadas = 0;
            foreach (Operacion op in cuenta.PilaReversas)
            {
                if (dibujadas >= maxCajas) break;

                RectangleF caja = new RectangleF(x, y + dibujadas * (altoCaja + separacion), anchoCaja, altoCaja);
                g.FillRectangle(dibujadas == 0 ? tope : normal, caja);
                g.DrawRectangle(borde, caja.X, caja.Y, caja.Width, caja.Height);
                g.DrawString($"#{op.Id:000}   {NombreTipo(op.Tipo)}   S/ {op.Monto:0.00}", fuente, Brushes.Black, caja, centrado);

                if (dibujadas == 0)
                    g.DrawString("TOPE ►", fuente, Brushes.Firebrick, x - 78f, caja.Y + 12f);

                dibujadas++;
            }

            float yFinal = y + dibujadas * (altoCaja + separacion);
            if (cuenta.PilaReversas.Cantidad > dibujadas)
                g.DrawString($"... y {cuenta.PilaReversas.Cantidad - dibujadas} más debajo", pequena, Brushes.DimGray, x, yFinal);
            else
                g.DrawString("FONDO de la pila", pequena, Brushes.DimGray, x, yFinal);
        }
    }
}
