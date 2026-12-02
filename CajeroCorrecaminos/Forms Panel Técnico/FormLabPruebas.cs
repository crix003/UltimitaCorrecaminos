using System.Text;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Casos de prueba automáticos con registro fechado (evidencia para el informe).
    public partial class FormLabPruebas : Form
    {
        private List<ResultadoPrueba> ultimasPruebas = new List<ResultadoPrueba>();
        private DateTime fechaPruebas;

        public FormLabPruebas()
        {
            InitializeComponent();
        }

        private void btnEjecutar_Click(object? sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                fechaPruebas = DateTime.Now;
                ultimasPruebas = CasosDePrueba.EjecutarTodos();

                lvPruebas.BeginUpdate();
                lvPruebas.Items.Clear();
                foreach (ResultadoPrueba r in ultimasPruebas)
                {
                    ListViewItem fila = new ListViewItem(r.Id);
                    fila.SubItems.Add(r.Modulo);
                    fila.SubItems.Add(r.Descripcion);
                    fila.SubItems.Add(r.Esperado);
                    fila.SubItems.Add(r.Obtenido);
                    fila.SubItems.Add(r.Aprobada ? "APROBADO" : "FALLÓ");
                    fila.BackColor = r.Aprobada ? Color.Honeydew : Color.MistyRose;
                    lvPruebas.Items.Add(fila);
                }
                lvPruebas.EndUpdate();

                int ok = ultimasPruebas.Count(r => r.Aprobada);
                lblResumen.ForeColor = ok == ultimasPruebas.Count ? Ui.Verde : Ui.Rojo;
                lblResumen.Text = $"{ok} de {ultimasPruebas.Count} casos aprobados  ·  {fechaPruebas:dd/MM/yyyy HH:mm:ss}";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (ultimasPruebas.Count == 0)
            {
                MessageBox.Show("Primero ejecute los casos de prueba.", "Casos de prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("REGISTRO DE CASOS DE PRUEBA — Cajero Correcaminos (Estructuras de Datos, CIIN1190P)");
            sb.AppendLine($"Fecha y hora de ejecución: {fechaPruebas:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Aprobados: {ultimasPruebas.Count(r => r.Aprobada)} de {ultimasPruebas.Count}");
            sb.AppendLine(new string('-', 90));

            foreach (ResultadoPrueba r in ultimasPruebas)
            {
                sb.AppendLine($"[{(r.Aprobada ? "APROBADO" : "FALLÓ   ")}] {r.Id} ({r.Modulo}) {r.Descripcion}");
                sb.AppendLine($"           esperado: {r.Esperado}");
                sb.AppendLine($"           obtenido: {r.Obtenido}");
            }

            try
            {
                string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string ruta = Path.Combine(carpeta, $"CajeroCorrecaminos_pruebas_{fechaPruebas:yyyyMMdd_HHmmss}.txt");
                File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Registro guardado en:\n" + ruta, "Casos de prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el registro: " + ex.Message, "Casos de prueba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();
    }
}
