using System.Drawing.Drawing2D;
using CajeroCorrecaminos.Estructuras;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Grafo de agencias: ruta mínima con Dijkstra sobre los enlaces activos y simulación de cortes.
    public partial class FormLabGrafo : Form
    {
        private const string Sede = EstadoLaboratorio.Sede;

        private readonly Grafo grafo;
        private List<(int A, int B, int Peso, bool Activa)> conexiones = new List<(int A, int B, int Peso, bool Activa)>();
        private ResultadoRuta? rutaActual;
        private bool cargando;

        private static readonly PointF[] PosicionesGrafo =
        {
            new PointF(0.45f, 0.45f), // Sede Arequipa
            new PointF(0.25f, 0.20f), // Cayma
            new PointF(0.58f, 0.17f), // Yanahuara
            new PointF(0.78f, 0.62f), // Characato
            new PointF(0.28f, 0.75f), // Camaná
            new PointF(0.10f, 0.90f), // Mollendo
            new PointF(0.82f, 0.33f), // Chivay
            new PointF(0.92f, 0.10f), // Cabanaconde
            new PointF(0.55f, 0.88f)  // Aplao
        };

        public FormLabGrafo(EstadoLaboratorio estado)
        {
            InitializeComponent();
            grafo = estado.Grafo;

            cargando = true;
            foreach (string nombre in grafo.Nombres)
            {
                cmbOrigen.Items.Add(nombre);
                cmbDestino.Items.Add(nombre);
            }
            cmbOrigen.SelectedIndex = 0;
            cmbDestino.SelectedIndex = Math.Max(0, grafo.IndiceDe("Mollendo"));
            cargando = false;

            RefrescarEnlaces();
        }

        // ---------------- Botones ----------------

        private void btnRuta_Click(object? sender, EventArgs e)
        {
            RecalcularRuta();
            pnlGrafo.Invalidate();
        }

        private void cmbRuta_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cargando) return;
            RecalcularRuta();
            pnlGrafo.Invalidate();
        }

        private void clbEnlaces_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (cargando || e.Index < 0 || e.Index >= conexiones.Count) return;

            var (a, b, _, _) = conexiones[e.Index];
            grafo.CambiarEstado(a, b, e.NewValue == CheckState.Checked);
            RecalcularRuta();
            pnlGrafo.Invalidate();
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        // ---------------- Lógica ----------------

        private void RefrescarEnlaces()
        {
            cargando = true;
            clbEnlaces.Items.Clear();
            conexiones = grafo.Conexiones();
            foreach ((int a, int b, int peso, bool activa) in conexiones)
                clbEnlaces.Items.Add($"{grafo.Nombres[a]} — {grafo.Nombres[b]} ({peso} min)", activa);
            cargando = false;

            RecalcularRuta();
            pnlGrafo.Invalidate();
        }

        private void RecalcularRuta()
        {
            if (cmbOrigen.SelectedIndex < 0 || cmbDestino.SelectedIndex < 0) return;

            rutaActual = grafo.RutaMinima(cmbOrigen.SelectedIndex, cmbDestino.SelectedIndex);
            if (rutaActual == null)
            {
                lblRuta.ForeColor = Ui.Rojo;
                lblRuta.Text = "Sin ruta: la agencia está aislada. Sus operaciones esperan en la cola de reintentos.";
                return;
            }

            List<string> nombres = new List<string>();
            foreach (int v in rutaActual.Ruta) nombres.Add(grafo.Nombres[v]);
            lblRuta.ForeColor = Ui.Azul;
            lblRuta.Text = $"Ruta: {string.Join(" → ", nombres)}\nCosto total: {rutaActual.Costo} min";
        }

        // ---------------- Dibujo del grafo ----------------

        private void pnlGrafo_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float ancho = pnlGrafo.ClientSize.Width;
            float alto = pnlGrafo.ClientSize.Height;

            PointF Punto(int v) => new PointF(PosicionesGrafo[v].X * ancho, PosicionesGrafo[v].Y * alto);

            bool EnRuta(int a, int b)
            {
                if (rutaActual == null) return false;
                for (int i = 0; i + 1 < rutaActual.Ruta.Count; i++)
                {
                    int x = rutaActual.Ruta[i];
                    int y = rutaActual.Ruta[i + 1];
                    if ((x == a && y == b) || (x == b && y == a)) return true;
                }
                return false;
            }

            using Font fuente = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font fuentePeso = new Font("Segoe UI", 8F);
            using Pen activa = new Pen(Color.SeaGreen, 2f);
            using Pen caida = new Pen(Color.Firebrick, 2f) { DashStyle = DashStyle.Dash };
            using Pen ruta = new Pen(LabUi.Naranja, 5f);

            foreach ((int a, int b, int peso, bool estaActiva) in grafo.Conexiones())
            {
                PointF pa = Punto(a);
                PointF pb = Punto(b);

                if (EnRuta(a, b)) g.DrawLine(ruta, pa, pb);
                else g.DrawLine(estaActiva ? activa : caida, pa, pb);

                g.DrawString($"{peso}", fuentePeso, Brushes.Black, (pa.X + pb.X) / 2f, (pa.Y + pb.Y) / 2f - 8f);
            }

            int sede = grafo.IndiceDe(Sede);
            for (int v = 0; v < grafo.CantidadVertices; v++)
            {
                PointF p = Punto(v);
                bool conectada = v == sede || grafo.Alcanzable(sede, v);
                Brush relleno = v == sede ? new SolidBrush(Ui.Azul) : (conectada ? Brushes.SeaGreen : Brushes.Firebrick);

                g.FillEllipse(relleno, p.X - 14, p.Y - 14, 28, 28);
                g.DrawString(grafo.Nombres[v], fuente, Brushes.Black, p.X - 38, p.Y + 16);

                if (v == sede) relleno.Dispose();
            }

            g.DrawString("Verde = enlace activo · Rojo discontinuo = enlace caído · Naranja = ruta mínima · Número = minutos de enlace",
                Font, Brushes.DimGray, 8, alto - 22);
        }
    }
}
