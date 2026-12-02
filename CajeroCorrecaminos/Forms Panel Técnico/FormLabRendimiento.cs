using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Rendimiento: arreglo estático ordenado frente a la cola enlazada, la lista y el árbol BST.
    public partial class FormLabRendimiento : Form
    {
        private bool ocupado;

        public FormLabRendimiento()
        {
            InitializeComponent();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (ocupado) e.Cancel = true;   // no se cierra a mitad de una medición
            base.OnFormClosing(e);
        }

        private void EstablecerOcupado(bool valor)
        {
            ocupado = valor;
            pnlContenido.Enabled = !valor;
            btnVolver.Enabled = !valor;
            Cursor = valor ? Cursors.WaitCursor : Cursors.Default;
        }

        private async void btnMedir_Click(object? sender, EventArgs e)
        {
            if (ocupado) return;

            int n = (int)nudN.Value;
            EstablecerOcupado(true);
            lblEstado.Text = "Midiendo... (puede tardar unos segundos con n grande)";

            try
            {
                // Las mediciones no tocan ningún control: corren en otro hilo y la ventana no se congela.
                (MedicionInsercion ins, MedicionBusqueda bus) = await Task.Run(() =>
                    (Medicion.MedirInsercion(n), Medicion.MedirBusqueda(n, 1000)));

                lblEstado.Text = $"Medición realizada: {DateTime.Now:dd/MM/yyyy HH:mm:ss}   (n = {n:N0})";

                lblArregloDatos.Text = $"Elementos desplazados: {ins.DesplazamientosArreglo:N0}\nTiempo: {ins.MsArreglo:N0} ms";
                lblColaDatos.Text = $"Elementos desplazados: 0\nTiempo: {ins.MsCola:N0} ms";

                lblListaDatos.Text = $"Promedio: {bus.PromLineal:N1} comparaciones\nTiempo: {bus.MsLineal:N0} ms";
                lblArbolDatos.Text = $"Promedio: {bus.PromArbol:N1} comparaciones   ·   tiempo: {bus.MsArbol:N0} ms\n" +
                                     $"Altura del árbol: {bus.AlturaArbol}   (ideal: log₂ n ≈ {bus.Log2N:0.0})";

                lblPeorDatos.Text = $"Si las claves llegan ya ordenadas, el árbol degenera en una lista: " +
                                    $"altura {bus.AlturaPeorCaso} y promedio de {bus.PromPeorCaso:N0} comparaciones.\n\n" +
                                    "Por eso los códigos de operación no son secuenciales (Operacion.CodigoDesdeId). " +
                                    "La mejora natural sería un árbol autoequilibrado (AVL o rojo-negro).";

                double mejora = bus.PromLineal / Math.Max(1.0, bus.PromArbol);
                lblConclusion.Text = $"Con n = {n:N0}, el árbol necesita ≈ {mejora:N0} veces menos comparaciones que la lista, " +
                                     $"y la cola evita mover {ins.DesplazamientosArreglo:N0} elementos que el arreglo ordenado sí desplaza.";
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error durante la medición: " + ex.Message;
            }
            finally
            {
                EstablecerOcupado(false);
            }
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();
    }
}
