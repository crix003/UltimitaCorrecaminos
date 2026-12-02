using System.Diagnostics;
using CajeroCorrecaminos.Modelos;
using CajeroCorrecaminos.Servicios;

namespace CajeroCorrecaminos
{
    /// Cola de llegadas (FIFO), cola de reintentos y turnos circulares (lista circular).
    public partial class FormLabCola : Form
    {
        private const int SemillaPico = 2026;
        private const int MaxMostradas = 300;

        private readonly Banco banco;
        private readonly EstadoLaboratorio estado;
        private readonly ProcesadorCola procesador;

        // Mientras un trabajo pesado corre en otro hilo la ventana queda deshabilitada y no se cierra.
        private bool ocupado;

        public FormLabCola(Banco banco, EstadoLaboratorio estado)
        {
            InitializeComponent();
            this.banco = banco;
            this.estado = estado;
            procesador = estado.Procesador;

            Refrescar();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (ocupado) e.Cancel = true;   // no se cierra a mitad de un procesamiento
            base.OnFormClosing(e);
        }

        private void EstablecerOcupado(bool valor)
        {
            ocupado = valor;
            pnlContenido.Enabled = !valor;
            btnVolver.Enabled = !valor;
            Cursor = valor ? Cursors.WaitCursor : Cursors.Default;
        }

        // ---------------- Botones ----------------

        private void btnGenerar_Click(object? sender, EventArgs e)
        {
            int n = (int)nudPico.Value;

            List<string> agencias = new List<string>();
            foreach (string nombre in estado.Grafo.Nombres)
            {
                if (nombre != EstadoLaboratorio.Sede) agencias.Add(nombre);
            }

            List<string> cuentas = new List<string>();
            foreach (Cuenta c in banco.Cuentas) cuentas.Add(c.Numero);

            List<Solicitud> pico = GeneradorCarga.GenerarPico(n, agencias, cuentas, SemillaPico, estado.SiguienteSolicitud);
            foreach (Solicitud s in pico) procesador.Encolar(s);
            estado.SiguienteSolicitud += n;

            Registrar($"Llegó un pico de {n:N0} solicitudes (semilla {SemillaPico}). En cola: {procesador.Entrada.Cantidad:N0}.");
            Refrescar();
        }

        private void btnAtender1_Click(object? sender, EventArgs e) => Atender(1);
        private void btnAtender100_Click(object? sender, EventArgs e) => Atender(100);
        private void btnAtenderTodas_Click(object? sender, EventArgs e) => Atender(int.MaxValue);

        private async void Atender(int cuantas)
        {
            if (ocupado) return;

            if (procesador.Entrada.EstaVacia)
            {
                Registrar("La cola de entrada está vacía: genere un pico de llegadas.");
                return;
            }

            int atendidasAntes = procesador.Atendidas;
            int rechazadasAntes = procesador.Rechazadas;
            int diferidasAntes = procesador.Diferidas;

            EstablecerOcupado(true);
            try
            {
                // El trabajo pesado corre en otro hilo para que la ventana no se congele. Mientras tanto la
                // interfaz está deshabilitada, así que nadie más toca la cola ni el banco.
                (int hechas, long ms, ResultadoProceso? ultimo) = await Task.Run(() =>
                {
                    Stopwatch reloj = Stopwatch.StartNew();
                    int procesadas = 0;
                    ResultadoProceso? ultimoResultado = null;
                    while (procesadas < cuantas)
                    {
                        ResultadoProceso? r = procesador.ProcesarSiguiente();
                        if (r == null) break;
                        ultimoResultado = r;
                        procesadas++;
                    }
                    reloj.Stop();
                    return (procesadas, reloj.ElapsedMilliseconds, ultimoResultado);
                });

                double segundos = Math.Max(0.001, ms / 1000.0);
                Registrar($"Se procesaron {hechas:N0} solicitudes en {ms} ms ({hechas / segundos:N0} sol/s): " +
                          $"{procesador.Atendidas - atendidasAntes:N0} atendidas, " +
                          $"{procesador.Rechazadas - rechazadasAntes:N0} rechazadas, " +
                          $"{procesador.Diferidas - diferidasAntes:N0} diferidas.");
                if (ultimo != null) Registrar("   última → " + ultimo.Mensaje);
            }
            catch (Exception ex)
            {
                Registrar("Error al procesar: " + ex.Message);
            }
            finally
            {
                EstablecerOcupado(false);
            }

            Refrescar();
        }

        private void btnTick_Click(object? sender, EventArgs e)
        {
            Registrar(procesador.Tick());
            Refrescar();
        }

        // Recorre los turnos circulares con una cota explícita: nunca queda en bucle infinito.
        private void btnCiclo_Click(object? sender, EventArgs e)
        {
            if (procesador.Turnos.EstaVacia) return;

            int maximoTicks = procesador.Turnos.Cantidad * ProcesadorCola.MaxIntentos;
            int ticks = 0;
            while (ticks < maximoTicks && !procesador.Reintentos.EstaVacia)
            {
                Registrar(procesador.Tick());
                ticks++;
            }

            Registrar($"Ciclo terminado tras {ticks} tick(s) (cota = {maximoTicks}). En reintentos: {procesador.Reintentos.Cantidad:N0}.");
            Refrescar();
        }

        private void btnVolver_Click(object? sender, EventArgs e) => Close();

        // ---------------- Presentación ----------------

        private void Registrar(string texto)
        {
            txtLog.AppendText($"{DateTime.Now:HH:mm:ss}  {texto}{Environment.NewLine}");
        }

        private void Refrescar()
        {
            LabUi.Valor(lblNumEntrada, procesador.Entrada.Cantidad.ToString("N0"));
            LabUi.Valor(lblNumReintentos, procesador.Reintentos.Cantidad.ToString("N0"));
            LabUi.Valor(lblNumAtendidas, procesador.Atendidas.ToString("N0"), Ui.VerdeOscuro);
            LabUi.Valor(lblNumRechazadas, procesador.Rechazadas.ToString("N0"), procesador.Rechazadas > 0 ? Ui.Rojo : Ui.Azul);
            LabUi.Valor(lblNumDiferidas, procesador.Diferidas.ToString("N0"));
            LabUi.Valor(lblNumFifo, procesador.ViolacionesDeOrden.ToString(),
                        procesador.ViolacionesDeOrden == 0 ? Ui.VerdeOscuro : Ui.Rojo);
            LabUi.Valor(lblNumTurno, procesador.Turnos.EstaVacia ? "—" : procesador.Turnos.Actual);

            MostrarPrimeros(lstEntrada, procesador.Entrada, procesador.Entrada.Cantidad);
            MostrarPrimeros(lstReintentos, procesador.Reintentos, procesador.Reintentos.Cantidad);
        }

        private static void MostrarPrimeros(ListBox lista, IEnumerable<Solicitud> origen, int total)
        {
            lista.BeginUpdate();
            lista.Items.Clear();

            int mostradas = 0;
            foreach (Solicitud s in origen)
            {
                if (mostradas >= MaxMostradas) break;
                lista.Items.Add(s.ToString());
                mostradas++;
            }

            if (total > mostradas)
                lista.Items.Add($"... y {total - mostradas:N0} más");

            lista.EndUpdate();
        }
    }
}
