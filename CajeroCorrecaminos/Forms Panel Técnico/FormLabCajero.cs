using System.Drawing.Drawing2D;
using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Fila de clientes frente al cajero (cola FIFO) y efectivo del dispensador (lista enlazada de casetes).
    public partial class FormLabCajero : Form
    {
        private readonly Banco banco;

        public FormLabCajero(Banco banco)
        {
            InitializeComponent();
            this.banco = banco;

            foreach (Cuenta c in banco.Cuentas) cmbCuenta.Items.Add(c.Numero);
            cmbCuenta.SelectedIndex = 0;
            chkAtasco.Checked = banco.Cajero.Atascado;

            Refrescar();
        }

        // ---------------- Botones ----------------

        private void btnLlega_Click(object? sender, EventArgs e)
        {
            banco.LlegaCliente();
            Refrescar();
        }

        private void btnTerminar_Click(object? sender, EventArgs e)
        {
            banco.Fila.Terminar();
            Refrescar();
        }

        private void chkAtasco_CheckedChanged(object? sender, EventArgs e)
        {
            banco.Cajero.Atascado = chkAtasco.Checked;
            Refrescar();
        }

        private void btnRecargar_Click(object? sender, EventArgs e)
        {
            banco.Cajero.Recargar();
            Refrescar();
        }

        private void btnDesbloquear_Click(object? sender, EventArgs e)
        {
            foreach (Cuenta c in banco.Cuentas) banco.Desbloquear(c);
            Refrescar();
        }

        private void btnProbar_Click(object? sender, EventArgs e)
        {
            Cuenta? cuenta = banco.BuscarCuenta(cmbCuenta.Text);
            if (cuenta == null) return;

            Resultado r = banco.RetirarEnCajero(cuenta, nudRetiro.Value);
            lblResultado.ForeColor = r.Exito ? Ui.VerdeOscuro : Ui.Rojo;
            lblResultado.Text = r.Mensaje;
            Refrescar();
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        // ---------------- Presentación ----------------

        private void Refrescar()
        {
            Dispensador cajero = banco.Cajero;

            List<string> bloqueadas = new List<string>();
            foreach (Cuenta c in banco.Cuentas)
            {
                if (c.Bloqueada) bloqueadas.Add(c.Numero);
            }

            LabUi.Valor(lblNumEfectivo, $"S/ {cajero.EfectivoTotal:N0}");
            LabUi.Valor(lblNumDispensador, cajero.Atascado ? "ATASCADO" : "Operativo", cajero.Atascado ? Ui.Rojo : Ui.VerdeOscuro);
            LabUi.Valor(lblNumFila, banco.Fila.Cantidad.ToString());
            LabUi.Valor(lblNumAtendidos, banco.Fila.Atendidos.ToString());
            LabUi.Valor(lblNumBloqueadas, bloqueadas.Count == 0 ? "Ninguna" : string.Join(", ", bloqueadas),
                        bloqueadas.Count == 0 ? Ui.Azul : Ui.Rojo);

            pnlFila.Invalidate();
            pnlEfectivo.Invalidate();
        }

        // Cola de clientes: el frente (naranja) es el turno que se está atendiendo.
        private void pnlFila_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlFila.ClientSize.Width;
            float alto = pnlFila.ClientSize.Height;

            using Font titulo = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font pequena = new Font("Segoe UI", 8F);
            using SolidBrush normal = new SolidBrush(Color.LightSteelBlue);
            using SolidBrush atendiendo = new SolidBrush(LabUi.Naranja);
            using SolidBrush fondoCajero = new SolidBrush(Ui.Azul);
            using Pen borde = new Pen(Ui.Azul, 1f);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.DrawString("Fila de clientes frente al cajero (cola FIFO: el que llegó primero se atiende primero)",
                titulo, Brushes.Black, 8, 6);

            float altoCajero = Math.Max(50f, Math.Min(alto - 60f, 120f));
            RectangleF cajero = new RectangleF(14, 34, 90, altoCajero);
            g.FillRectangle(fondoCajero, cajero);
            g.DrawString("CAJERO", fuente, Brushes.White, cajero, centrado);

            const float anchoCaja = 72f;
            const float altoCaja = 54f;
            const float separacion = 14f;
            float xInicio = cajero.Right + 28f;
            float y = cajero.Y + (cajero.Height - altoCaja) / 2f;
            int maxCajas = Math.Max(1, (int)((ancho - xInicio - 70f) / (anchoCaja + separacion)));

            int dibujadas = 0;
            foreach (TurnoCliente turno in banco.Fila.Turnos)
            {
                if (dibujadas >= maxCajas) break;

                float x = xInicio + dibujadas * (anchoCaja + separacion);
                RectangleF caja = new RectangleF(x, y, anchoCaja, altoCaja);
                g.FillRectangle(dibujadas == 0 ? atendiendo : normal, caja);
                g.DrawRectangle(borde, caja.X, caja.Y, caja.Width, caja.Height);
                g.DrawString($"{turno.Texto}\n{turno.Cuenta}", fuente, Brushes.Black, caja, centrado);

                if (dibujadas == 0) g.DrawString("atendiendo", pequena, Brushes.DimGray, x, y + altoCaja + 4);
                else if (dibujadas == 1) g.DrawString("siguiente", pequena, Brushes.DimGray, x, y + altoCaja + 4);

                if (dibujadas > 0)
                    g.DrawLine(borde, x - separacion, y + altoCaja / 2f, x, y + altoCaja / 2f);

                dibujadas++;
            }

            int total = banco.Fila.Cantidad;
            if (total > dibujadas)
                g.DrawString($"+{total - dibujadas} más", fuente, Brushes.Black,
                    xInicio + dibujadas * (anchoCaja + separacion), y + altoCaja / 2f - 8f);

            if (total == 0)
                g.DrawString("No hay clientes en la fila. Pulse «Llega un cliente».", Font, Brushes.Gray, xInicio, y + 16f);

            g.DrawString("frente → final.  Naranja = turno que se atiende; al terminar su sesión sale de la fila y pasa el siguiente.",
                pequena, Brushes.DimGray, 8, alto - 20f);
        }

        // Efectivo del dispensador: una barra por casete (billetes que quedan / con los que se cargó).
        private void pnlEfectivo_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlEfectivo.ClientSize.Width;
            float alto = pnlEfectivo.ClientSize.Height;
            Dispensador cajero = banco.Cajero;

            using Font titulo = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font pequena = new Font("Segoe UI", 8F);
            using SolidBrush fondoBarra = new SolidBrush(Color.Gainsboro);
            using Pen borde = new Pen(Ui.Azul, 1f);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString($"Efectivo del cajero: S/ {cajero.EfectivoTotal:N0}   (billetes que quedan en cada casete)",
                titulo, Brushes.Black, 8, 6);

            if (cajero.Atascado)
            {
                RectangleF aviso = new RectangleF(Math.Max(8f, ancho - 430f), 4, 420f, 22f);
                g.FillRectangle(Brushes.Firebrick, aviso);
                using StringFormat centradoAviso = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("DISPENSADOR ATASCADO: los retiros se revierten solos", fuente, Brushes.White, aviso, centradoAviso);
            }

            List<Casete> casetes = new List<Casete>(cajero.Casetes);
            if (casetes.Count == 0) return;

            float margen = 40f;
            float paso = (ancho - 2f * margen) / casetes.Count;
            float anchoBarra = Math.Max(20f, Math.Min(80f, paso * 0.6f));
            float baseY = alto - 46f;
            float altoMax = Math.Max(20f, baseY - 56f);

            for (int i = 0; i < casetes.Count; i++)
            {
                Casete c = casetes[i];
                float centroX = margen + paso * (i + 0.5f);
                float izquierda = centroX - anchoBarra / 2f;
                float proporcion = c.Capacidad > 0 ? (float)c.Billetes / c.Capacidad : 0f;
                float altoRelleno = altoMax * proporcion;

                Color color = proporcion < 0.10f ? Color.Firebrick : (proporcion < 0.30f ? LabUi.Naranja : Color.SeaGreen);
                using SolidBrush relleno = new SolidBrush(color);

                g.FillRectangle(fondoBarra, izquierda, baseY - altoMax, anchoBarra, altoMax);
                g.FillRectangle(relleno, izquierda, baseY - altoRelleno, anchoBarra, altoRelleno);
                g.DrawRectangle(borde, izquierda, baseY - altoMax, anchoBarra, altoMax);

                RectangleF zonaArriba = new RectangleF(centroX - paso / 2f, baseY - altoMax - 20f, paso, 18f);
                g.DrawString($"{c.Billetes} / {c.Capacidad}", fuente, Brushes.Black, zonaArriba, centrado);

                RectangleF zonaAbajo = new RectangleF(centroX - paso / 2f, baseY + 4f, paso, 18f);
                g.DrawString($"S/ {c.Denominacion}", fuente, Brushes.Black, zonaAbajo, centrado);

                RectangleF zonaSubtotal = new RectangleF(centroX - paso / 2f, baseY + 22f, paso, 18f);
                g.DrawString($"S/ {c.Denominacion * c.Billetes:N0}", pequena, Brushes.DimGray, zonaSubtotal, centrado);
            }
        }
    }
}
