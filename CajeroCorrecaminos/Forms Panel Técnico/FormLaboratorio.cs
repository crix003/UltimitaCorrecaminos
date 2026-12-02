using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Panel técnico: menú con una tarjeta por opción. Cada opción abre su propio formulario
    /// (FormLabCola, FormLabPila, FormLabArbol, FormLabGrafo, FormLabRendimiento, FormLabPruebas
    /// y FormLabCajero) sobre el MISMO Banco que usa el cajero.
    public partial class FormLaboratorio : Form
    {
        private readonly Banco banco;
        private readonly EstadoLaboratorio estado;     // red y colas: sobreviven al cierre de esta ventana

        public FormLaboratorio(Banco banco, EstadoLaboratorio estado)
        {
            InitializeComponent();
            this.banco = banco;
            this.estado = estado;
        }

        private void Abrir(Form ventana)
        {
            using (ventana)
            {
                ventana.ShowDialog(this);
            }
        }

        private void btnAbrirCola_Click(object? sender, EventArgs e) => Abrir(new FormLabCola(banco, estado));
        private void btnAbrirPila_Click(object? sender, EventArgs e) => Abrir(new FormLabPila(banco));
        private void btnAbrirArbol_Click(object? sender, EventArgs e) => Abrir(new FormLabArbol(banco));
        private void btnAbrirGrafo_Click(object? sender, EventArgs e) => Abrir(new FormLabGrafo(estado));
        private void btnAbrirRendimiento_Click(object? sender, EventArgs e) => Abrir(new FormLabRendimiento());
        private void btnAbrirPruebas_Click(object? sender, EventArgs e) => Abrir(new FormLabPruebas());
        private void btnAbrirCajero_Click(object? sender, EventArgs e) => Abrir(new FormLabCajero(banco));

        private void btnCerrar_Click(object? sender, EventArgs e) => Close();
    }
}
