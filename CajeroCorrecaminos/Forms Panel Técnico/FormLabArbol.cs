using System.Diagnostics;
using System.Drawing.Drawing2D;
using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Árbol binario de búsqueda (índice de operaciones por código) comparado con la lista enlazada.
    public partial class FormLabArbol : Form
    {
        private readonly Banco banco;
        private List<int> caminoResaltado = new List<int>();

        public FormLabArbol(Banco banco)
        {
            InitializeComponent();
            this.banco = banco;
            Refrescar();
        }

        // ---------------- Botones ----------------

        private void btnArbol_Click(object? sender, EventArgs e) => Consultar(true, false);
        private void btnLista_Click(object? sender, EventArgs e) => Consultar(false, true);
        private void btnComparar_Click(object? sender, EventArgs e) => Consultar(true, true);

        private void btnGenerar_Click(object? sender, EventArgs e)
        {
            Cuenta? cuenta = banco.BuscarCuenta("1001");
            if (cuenta == null) return;

            const int cantidad = 1000;
            for (int i = 0; i < cantidad; i++)
                banco.Depositar(cuenta, 1m);

            Refrescar();
            lblResArbol.Text = $"Se registraron {cantidad:N0} depósitos de S/ 1.00 en la cuenta 1001 (cada uno entra a la lista, a la pila y al árbol).";
            lblResLista.Text = "";
        }

        private void lstCodigos_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string texto = lstCodigos.SelectedItem?.ToString() ?? "";
            if (texto.StartsWith("OP-") && texto.Length >= 10) txtCodigo.Text = texto.Substring(0, 10);
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        // ---------------- Búsqueda ----------------

        private static double Microsegundos(long inicio, long fin) =>
            (fin - inicio) * 1_000_000.0 / Stopwatch.Frequency;

        private void Consultar(bool usarArbol, bool usarLista)
        {
            if (!LabUi.LeerCodigo(txtCodigo.Text, out int codigo))
            {
                lblResArbol.Text = "Escriba un código válido (por ejemplo OP-6285070) o elija uno de la lista de la derecha.";
                lblResLista.Text = "";
                return;
            }

            if (usarArbol)
            {
                long t0 = Stopwatch.GetTimestamp();
                Operacion? op = banco.BuscarPorCodigo(codigo, out int comparaciones);
                long t1 = Stopwatch.GetTimestamp();

                caminoResaltado = banco.Indice.CaminoDeBusqueda(codigo);
                lblResArbol.Text = op != null
                    ? $"ÁRBOL: encontrada (#{op.Id:000} {op.Tipo}) con {comparaciones} comparaciones, {Microsegundos(t0, t1):0.0} µs."
                    : $"ÁRBOL: el código OP-{codigo:0000000} no existe ({comparaciones} comparaciones, {Microsegundos(t0, t1):0.0} µs).";
            }

            if (usarLista)
            {
                long t0 = Stopwatch.GetTimestamp();
                Operacion? op = banco.BuscarPorCodigoLineal(codigo, out int comparaciones);
                long t1 = Stopwatch.GetTimestamp();

                lblResLista.Text = op != null
                    ? $"LISTA: encontrada con {comparaciones:N0} comparaciones, {Microsegundos(t0, t1):0.0} µs."
                    : $"LISTA: el código no existe ({comparaciones:N0} comparaciones, {Microsegundos(t0, t1):0.0} µs).";
            }

            pnlArbol.Invalidate();
        }

        private void Refrescar()
        {
            int n = banco.Indice.Cantidad;
            LabUi.Valor(lblNumNodos, n.ToString("N0"));
            LabUi.Valor(lblNumAltura, banco.Indice.Altura().ToString());
            LabUi.Valor(lblNumLog, n > 0 ? Math.Log2(n).ToString("0.0") : "—");
            LabUi.Valor(lblNumMin, LabUi.FormatoCodigo(banco.Indice.Minimo()));
            LabUi.Valor(lblNumMax, LabUi.FormatoCodigo(banco.Indice.Maximo()));

            lstCodigos.BeginUpdate();
            lstCodigos.Items.Clear();
            foreach (KeyValuePair<int, Operacion> par in banco.Indice.EnOrden(200))
                lstCodigos.Items.Add($"{par.Value.CodigoTexto}  (#{par.Value.Id:000} {par.Value.Tipo})");
            lstCodigos.EndUpdate();

            pnlArbol.Invalidate();
        }

        // ---------------- Dibujo del árbol ----------------

        private void pnlArbol_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            const int maxNivel = 4;
            List<(int Clave, int Nivel, int Indice)> nodos = banco.Indice.NodosParaDibujo(maxNivel);

            if (nodos.Count == 0)
            {
                g.DrawString("El índice está vacío. Haga operaciones en el cajero o genere 1 000 operaciones.", Font, Brushes.Gray, 10, 10);
                return;
            }

            float ancho = pnlArbol.ClientSize.Width;
            float alto = pnlArbol.ClientSize.Height;
            float anchoNodo = Math.Max(34f, Math.Min(64f, ancho / 17f));
            const float altoNodo = 22f;

            PointF Posicion(int nivel, int indice)
            {
                int primeroDelNivel = 1 << nivel;
                int posicionEnNivel = indice - primeroDelNivel;
                float x = (posicionEnNivel + 0.5f) / primeroDelNivel * ancho;
                float y = 30f + nivel * ((alto - 80f) / maxNivel);
                return new PointF(x, y);
            }

            // Se guarda la posición de cada nodo dibujado para poder trazar las líneas hacia sus padres.
            Dictionary<int, PointF> posiciones = new Dictionary<int, PointF>();
            foreach ((int clave, int nivel, int indice) in nodos)
                posiciones[indice] = Posicion(nivel, indice);

            using Pen lineaPadre = new Pen(Color.Gray, 1.5f);
            foreach ((int clave, int nivel, int indice) in nodos)
            {
                if (indice > 1 && posiciones.TryGetValue(indice / 2, out PointF padre))
                    g.DrawLine(lineaPadre, padre, posiciones[indice]);
            }

            using Font fuente = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using SolidBrush normal = new SolidBrush(Color.LightSteelBlue);
            using SolidBrush resaltado = new SolidBrush(LabUi.Naranja);
            using Pen borde = new Pen(Ui.Azul, 1f);

            foreach ((int clave, int nivel, int indice) in nodos)
            {
                PointF p = posiciones[indice];
                RectangleF caja = new RectangleF(p.X - anchoNodo / 2, p.Y - altoNodo / 2, anchoNodo, altoNodo);
                g.FillRectangle(caminoResaltado.Contains(clave) ? resaltado : normal, caja);
                g.DrawRectangle(borde, caja.X, caja.Y, caja.Width, caja.Height);
                g.DrawString(clave.ToString("0000000"), fuente, Brushes.Black, caja, centrado);
            }

            g.DrawString("Se dibujan los primeros 5 niveles. Naranja = camino recorrido por la última búsqueda.",
                Font, Brushes.DimGray, 8, alto - 22);
        }
    }
}
