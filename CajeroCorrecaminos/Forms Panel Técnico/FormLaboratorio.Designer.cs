namespace CajeroCorrecaminos
{
    partial class FormLaboratorio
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
            pnlCardCola = new Panel();
            lblNumCola = new Label();
            lblNombreCola = new Label();
            lblEstrCola = new Label();
            lblDescCola = new Label();
            btnAbrirCola = new Button();
            pnlCardPila = new Panel();
            lblNumPila = new Label();
            lblNombrePila = new Label();
            lblEstrPila = new Label();
            lblDescPila = new Label();
            btnAbrirPila = new Button();
            pnlCardArbol = new Panel();
            lblNumArbol = new Label();
            lblNombreArbol = new Label();
            lblEstrArbol = new Label();
            lblDescArbol = new Label();
            btnAbrirArbol = new Button();
            pnlCardGrafo = new Panel();
            lblNumGrafo = new Label();
            lblNombreGrafo = new Label();
            lblEstrGrafo = new Label();
            lblDescGrafo = new Label();
            btnAbrirGrafo = new Button();
            pnlCardRendimiento = new Panel();
            lblNumRendimiento = new Label();
            lblNombreRendimiento = new Label();
            lblEstrRendimiento = new Label();
            lblDescRendimiento = new Label();
            btnAbrirRendimiento = new Button();
            pnlCardPruebas = new Panel();
            lblNumPruebas = new Label();
            lblNombrePruebas = new Label();
            lblEstrPruebas = new Label();
            lblDescPruebas = new Label();
            btnAbrirPruebas = new Button();
            pnlCardCajero = new Panel();
            lblNumCajero = new Label();
            lblNombreCajero = new Label();
            lblEstrCajero = new Label();
            lblDescCajero = new Label();
            btnAbrirCajero = new Button();
            btnCerrar = new Button();
            pnlHeader = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            pnlContenido.SuspendLayout();
            pnlCardCola.SuspendLayout();
            pnlCardPila.SuspendLayout();
            pnlCardArbol.SuspendLayout();
            pnlCardGrafo.SuspendLayout();
            pnlCardRendimiento.SuspendLayout();
            pnlCardPruebas.SuspendLayout();
            pnlCardCajero.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(238, 242, 247);
            pnlContenido.Controls.Add(pnlCardCola);
            pnlContenido.Controls.Add(pnlCardPila);
            pnlContenido.Controls.Add(pnlCardArbol);
            pnlContenido.Controls.Add(pnlCardGrafo);
            pnlContenido.Controls.Add(pnlCardRendimiento);
            pnlContenido.Controls.Add(pnlCardPruebas);
            pnlContenido.Controls.Add(pnlCardCajero);
            pnlContenido.Controls.Add(btnCerrar);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 84);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1100, 616);
            pnlContenido.TabIndex = 0;
            // 
            // pnlCardCola
            // 
            pnlCardCola.BackColor = Color.White;
            pnlCardCola.BorderStyle = BorderStyle.FixedSingle;
            pnlCardCola.Controls.Add(lblNumCola);
            pnlCardCola.Controls.Add(lblNombreCola);
            pnlCardCola.Controls.Add(lblEstrCola);
            pnlCardCola.Controls.Add(lblDescCola);
            pnlCardCola.Controls.Add(btnAbrirCola);
            pnlCardCola.Location = new Point(30, 24);
            pnlCardCola.Name = "pnlCardCola";
            pnlCardCola.Size = new Size(245, 255);
            pnlCardCola.TabIndex = 0;
            // 
            // lblNumCola
            // 
            lblNumCola.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumCola.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumCola.Location = new Point(10, 8);
            lblNumCola.Name = "lblNumCola";
            lblNumCola.Size = new Size(42, 44);
            lblNumCola.TabIndex = 0;
            lblNumCola.Text = "1";
            lblNumCola.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreCola
            // 
            lblNombreCola.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreCola.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombreCola.Location = new Point(54, 8);
            lblNombreCola.Name = "lblNombreCola";
            lblNombreCola.Size = new Size(182, 46);
            lblNombreCola.TabIndex = 1;
            lblNombreCola.Text = "Cola de llegadas y reintentos";
            lblNombreCola.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrCola
            // 
            lblEstrCola.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrCola.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrCola.Location = new Point(12, 58);
            lblEstrCola.Name = "lblEstrCola";
            lblEstrCola.Size = new Size(221, 34);
            lblEstrCola.TabIndex = 2;
            lblEstrCola.Text = "Cola (FIFO) · Lista circular";
            // 
            // lblDescCola
            // 
            lblDescCola.Font = new Font("Segoe UI", 9F);
            lblDescCola.ForeColor = Color.DimGray;
            lblDescCola.Location = new Point(12, 94);
            lblDescCola.Name = "lblDescCola";
            lblDescCola.Size = new Size(221, 100);
            lblDescCola.TabIndex = 3;
            lblDescCola.Text = "Los picos de transacciones se atienden en orden de llegada. Las agencias sin conexión esperan en una cola de reintentos con turnos circulares.";
            // 
            // btnAbrirCola
            // 
            btnAbrirCola.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirCola.Cursor = Cursors.Hand;
            btnAbrirCola.FlatStyle = FlatStyle.Flat;
            btnAbrirCola.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirCola.ForeColor = Color.White;
            btnAbrirCola.Location = new Point(12, 202);
            btnAbrirCola.Name = "btnAbrirCola";
            btnAbrirCola.Size = new Size(221, 40);
            btnAbrirCola.TabIndex = 4;
            btnAbrirCola.Text = "Abrir";
            btnAbrirCola.UseVisualStyleBackColor = false;
            btnAbrirCola.Click += btnAbrirCola_Click;
            // 
            // pnlCardPila
            // 
            pnlCardPila.BackColor = Color.White;
            pnlCardPila.BorderStyle = BorderStyle.FixedSingle;
            pnlCardPila.Controls.Add(lblNumPila);
            pnlCardPila.Controls.Add(lblNombrePila);
            pnlCardPila.Controls.Add(lblEstrPila);
            pnlCardPila.Controls.Add(lblDescPila);
            pnlCardPila.Controls.Add(btnAbrirPila);
            pnlCardPila.Location = new Point(295, 24);
            pnlCardPila.Name = "pnlCardPila";
            pnlCardPila.Size = new Size(245, 255);
            pnlCardPila.TabIndex = 1;
            // 
            // lblNumPila
            // 
            lblNumPila.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumPila.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumPila.Location = new Point(10, 8);
            lblNumPila.Name = "lblNumPila";
            lblNumPila.Size = new Size(42, 44);
            lblNumPila.TabIndex = 0;
            lblNumPila.Text = "2";
            lblNumPila.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombrePila
            // 
            lblNombrePila.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombrePila.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombrePila.Location = new Point(54, 8);
            lblNombrePila.Name = "lblNombrePila";
            lblNombrePila.Size = new Size(182, 46);
            lblNombrePila.TabIndex = 1;
            lblNombrePila.Text = "Pila de reversas";
            lblNombrePila.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrPila
            // 
            lblEstrPila.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrPila.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrPila.Location = new Point(12, 58);
            lblEstrPila.Name = "lblEstrPila";
            lblEstrPila.Size = new Size(221, 34);
            lblEstrPila.TabIndex = 2;
            lblEstrPila.Text = "Pila (LIFO)";
            // 
            // lblDescPila
            // 
            lblDescPila.Font = new Font("Segoe UI", 9F);
            lblDescPila.ForeColor = Color.DimGray;
            lblDescPila.Location = new Point(12, 94);
            lblDescPila.Name = "lblDescPila";
            lblDescPila.Size = new Size(221, 100);
            lblDescPila.TabIndex = 3;
            lblDescPila.Text = "La última operación de una cuenta es la primera que se puede revertir: depósito errado o falla del dispensador.";
            // 
            // btnAbrirPila
            // 
            btnAbrirPila.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirPila.Cursor = Cursors.Hand;
            btnAbrirPila.FlatStyle = FlatStyle.Flat;
            btnAbrirPila.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirPila.ForeColor = Color.White;
            btnAbrirPila.Location = new Point(12, 202);
            btnAbrirPila.Name = "btnAbrirPila";
            btnAbrirPila.Size = new Size(221, 40);
            btnAbrirPila.TabIndex = 4;
            btnAbrirPila.Text = "Abrir";
            btnAbrirPila.UseVisualStyleBackColor = false;
            btnAbrirPila.Click += btnAbrirPila_Click;
            // 
            // pnlCardArbol
            // 
            pnlCardArbol.BackColor = Color.White;
            pnlCardArbol.BorderStyle = BorderStyle.FixedSingle;
            pnlCardArbol.Controls.Add(lblNumArbol);
            pnlCardArbol.Controls.Add(lblNombreArbol);
            pnlCardArbol.Controls.Add(lblEstrArbol);
            pnlCardArbol.Controls.Add(lblDescArbol);
            pnlCardArbol.Controls.Add(btnAbrirArbol);
            pnlCardArbol.Location = new Point(560, 24);
            pnlCardArbol.Name = "pnlCardArbol";
            pnlCardArbol.Size = new Size(245, 255);
            pnlCardArbol.TabIndex = 2;
            // 
            // lblNumArbol
            // 
            lblNumArbol.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumArbol.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumArbol.Location = new Point(10, 8);
            lblNumArbol.Name = "lblNumArbol";
            lblNumArbol.Size = new Size(42, 44);
            lblNumArbol.TabIndex = 0;
            lblNumArbol.Text = "3";
            lblNumArbol.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreArbol
            // 
            lblNombreArbol.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreArbol.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombreArbol.Location = new Point(54, 8);
            lblNombreArbol.Name = "lblNombreArbol";
            lblNombreArbol.Size = new Size(182, 46);
            lblNombreArbol.TabIndex = 1;
            lblNombreArbol.Text = "Consulta por código";
            lblNombreArbol.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrArbol
            // 
            lblEstrArbol.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrArbol.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrArbol.Location = new Point(12, 58);
            lblEstrArbol.Name = "lblEstrArbol";
            lblEstrArbol.Size = new Size(221, 34);
            lblEstrArbol.TabIndex = 2;
            lblEstrArbol.Text = "Árbol binario de búsqueda";
            // 
            // lblDescArbol
            // 
            lblDescArbol.Font = new Font("Segoe UI", 9F);
            lblDescArbol.ForeColor = Color.DimGray;
            lblDescArbol.Location = new Point(12, 94);
            lblDescArbol.Name = "lblDescArbol";
            lblDescArbol.Size = new Size(221, 100);
            lblDescArbol.TabIndex = 3;
            lblDescArbol.Text = "Encuentra una operación por su código sin recorrer todo el registro, y lo compara con la búsqueda lineal en lista.";
            // 
            // btnAbrirArbol
            // 
            btnAbrirArbol.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirArbol.Cursor = Cursors.Hand;
            btnAbrirArbol.FlatStyle = FlatStyle.Flat;
            btnAbrirArbol.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirArbol.ForeColor = Color.White;
            btnAbrirArbol.Location = new Point(12, 202);
            btnAbrirArbol.Name = "btnAbrirArbol";
            btnAbrirArbol.Size = new Size(221, 40);
            btnAbrirArbol.TabIndex = 4;
            btnAbrirArbol.Text = "Abrir";
            btnAbrirArbol.UseVisualStyleBackColor = false;
            btnAbrirArbol.Click += btnAbrirArbol_Click;
            // 
            // pnlCardGrafo
            // 
            pnlCardGrafo.BackColor = Color.White;
            pnlCardGrafo.BorderStyle = BorderStyle.FixedSingle;
            pnlCardGrafo.Controls.Add(lblNumGrafo);
            pnlCardGrafo.Controls.Add(lblNombreGrafo);
            pnlCardGrafo.Controls.Add(lblEstrGrafo);
            pnlCardGrafo.Controls.Add(lblDescGrafo);
            pnlCardGrafo.Controls.Add(btnAbrirGrafo);
            pnlCardGrafo.Location = new Point(825, 24);
            pnlCardGrafo.Name = "pnlCardGrafo";
            pnlCardGrafo.Size = new Size(245, 255);
            pnlCardGrafo.TabIndex = 3;
            // 
            // lblNumGrafo
            // 
            lblNumGrafo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumGrafo.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumGrafo.Location = new Point(10, 8);
            lblNumGrafo.Name = "lblNumGrafo";
            lblNumGrafo.Size = new Size(42, 44);
            lblNumGrafo.TabIndex = 0;
            lblNumGrafo.Text = "4";
            lblNumGrafo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreGrafo
            // 
            lblNombreGrafo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreGrafo.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombreGrafo.Location = new Point(54, 8);
            lblNombreGrafo.Name = "lblNombreGrafo";
            lblNombreGrafo.Size = new Size(182, 46);
            lblNombreGrafo.TabIndex = 1;
            lblNombreGrafo.Text = "Red de agencias";
            lblNombreGrafo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrGrafo
            // 
            lblEstrGrafo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrGrafo.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrGrafo.Location = new Point(12, 58);
            lblEstrGrafo.Name = "lblEstrGrafo";
            lblEstrGrafo.Size = new Size(221, 34);
            lblEstrGrafo.TabIndex = 2;
            lblEstrGrafo.Text = "Grafo ponderado · Dijkstra";
            // 
            // lblDescGrafo
            // 
            lblDescGrafo.Font = new Font("Segoe UI", 9F);
            lblDescGrafo.ForeColor = Color.DimGray;
            lblDescGrafo.Location = new Point(12, 94);
            lblDescGrafo.Name = "lblDescGrafo";
            lblDescGrafo.Size = new Size(221, 100);
            lblDescGrafo.TabIndex = 3;
            lblDescGrafo.Text = "Calcula la ruta mínima de sincronización entre agencias y muestra qué pasa cuando un enlace se cae.";
            // 
            // btnAbrirGrafo
            // 
            btnAbrirGrafo.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirGrafo.Cursor = Cursors.Hand;
            btnAbrirGrafo.FlatStyle = FlatStyle.Flat;
            btnAbrirGrafo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirGrafo.ForeColor = Color.White;
            btnAbrirGrafo.Location = new Point(12, 202);
            btnAbrirGrafo.Name = "btnAbrirGrafo";
            btnAbrirGrafo.Size = new Size(221, 40);
            btnAbrirGrafo.TabIndex = 4;
            btnAbrirGrafo.Text = "Abrir";
            btnAbrirGrafo.UseVisualStyleBackColor = false;
            btnAbrirGrafo.Click += btnAbrirGrafo_Click;
            // 
            // pnlCardRendimiento
            // 
            pnlCardRendimiento.BackColor = Color.White;
            pnlCardRendimiento.BorderStyle = BorderStyle.FixedSingle;
            pnlCardRendimiento.Controls.Add(lblNumRendimiento);
            pnlCardRendimiento.Controls.Add(lblNombreRendimiento);
            pnlCardRendimiento.Controls.Add(lblEstrRendimiento);
            pnlCardRendimiento.Controls.Add(lblDescRendimiento);
            pnlCardRendimiento.Controls.Add(btnAbrirRendimiento);
            pnlCardRendimiento.Location = new Point(30, 299);
            pnlCardRendimiento.Name = "pnlCardRendimiento";
            pnlCardRendimiento.Size = new Size(245, 255);
            pnlCardRendimiento.TabIndex = 4;
            // 
            // lblNumRendimiento
            // 
            lblNumRendimiento.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumRendimiento.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumRendimiento.Location = new Point(10, 8);
            lblNumRendimiento.Name = "lblNumRendimiento";
            lblNumRendimiento.Size = new Size(42, 44);
            lblNumRendimiento.TabIndex = 0;
            lblNumRendimiento.Text = "5";
            lblNumRendimiento.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreRendimiento
            // 
            lblNombreRendimiento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreRendimiento.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombreRendimiento.Location = new Point(54, 8);
            lblNombreRendimiento.Name = "lblNombreRendimiento";
            lblNombreRendimiento.Size = new Size(182, 46);
            lblNombreRendimiento.TabIndex = 1;
            lblNombreRendimiento.Text = "Rendimiento";
            lblNombreRendimiento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrRendimiento
            // 
            lblEstrRendimiento.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrRendimiento.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrRendimiento.Location = new Point(12, 58);
            lblEstrRendimiento.Name = "lblEstrRendimiento";
            lblEstrRendimiento.Size = new Size(221, 34);
            lblEstrRendimiento.TabIndex = 2;
            lblEstrRendimiento.Text = "Arreglo estático vs. dinámicas";
            // 
            // lblDescRendimiento
            // 
            lblDescRendimiento.Font = new Font("Segoe UI", 9F);
            lblDescRendimiento.ForeColor = Color.DimGray;
            lblDescRendimiento.Location = new Point(12, 94);
            lblDescRendimiento.Name = "lblDescRendimiento";
            lblDescRendimiento.Size = new Size(221, 100);
            lblDescRendimiento.TabIndex = 3;
            lblDescRendimiento.Text = "Mide cuántos desplazamientos y comparaciones se ahorran frente a un arreglo ordenado. Justifica cada estructura.";
            // 
            // btnAbrirRendimiento
            // 
            btnAbrirRendimiento.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirRendimiento.Cursor = Cursors.Hand;
            btnAbrirRendimiento.FlatStyle = FlatStyle.Flat;
            btnAbrirRendimiento.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirRendimiento.ForeColor = Color.White;
            btnAbrirRendimiento.Location = new Point(12, 202);
            btnAbrirRendimiento.Name = "btnAbrirRendimiento";
            btnAbrirRendimiento.Size = new Size(221, 40);
            btnAbrirRendimiento.TabIndex = 4;
            btnAbrirRendimiento.Text = "Abrir";
            btnAbrirRendimiento.UseVisualStyleBackColor = false;
            btnAbrirRendimiento.Click += btnAbrirRendimiento_Click;
            // 
            // pnlCardPruebas
            // 
            pnlCardPruebas.BackColor = Color.White;
            pnlCardPruebas.BorderStyle = BorderStyle.FixedSingle;
            pnlCardPruebas.Controls.Add(lblNumPruebas);
            pnlCardPruebas.Controls.Add(lblNombrePruebas);
            pnlCardPruebas.Controls.Add(lblEstrPruebas);
            pnlCardPruebas.Controls.Add(lblDescPruebas);
            pnlCardPruebas.Controls.Add(btnAbrirPruebas);
            pnlCardPruebas.Location = new Point(295, 299);
            pnlCardPruebas.Name = "pnlCardPruebas";
            pnlCardPruebas.Size = new Size(245, 255);
            pnlCardPruebas.TabIndex = 5;
            // 
            // lblNumPruebas
            // 
            lblNumPruebas.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumPruebas.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumPruebas.Location = new Point(10, 8);
            lblNumPruebas.Name = "lblNumPruebas";
            lblNumPruebas.Size = new Size(42, 44);
            lblNumPruebas.TabIndex = 0;
            lblNumPruebas.Text = "6";
            lblNumPruebas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombrePruebas
            // 
            lblNombrePruebas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombrePruebas.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombrePruebas.Location = new Point(54, 8);
            lblNombrePruebas.Name = "lblNombrePruebas";
            lblNombrePruebas.Size = new Size(182, 46);
            lblNombrePruebas.TabIndex = 1;
            lblNombrePruebas.Text = "Casos de prueba";
            lblNombrePruebas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrPruebas
            // 
            lblEstrPruebas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrPruebas.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrPruebas.Location = new Point(12, 58);
            lblEstrPruebas.Name = "lblEstrPruebas";
            lblEstrPruebas.Size = new Size(221, 34);
            lblEstrPruebas.TabIndex = 2;
            lblEstrPruebas.Text = "Todas las estructuras";
            // 
            // lblDescPruebas
            // 
            lblDescPruebas.Font = new Font("Segoe UI", 9F);
            lblDescPruebas.ForeColor = Color.DimGray;
            lblDescPruebas.Location = new Point(12, 94);
            lblDescPruebas.Name = "lblDescPruebas";
            lblDescPruebas.Size = new Size(221, 100);
            lblDescPruebas.TabIndex = 3;
            lblDescPruebas.Text = "Ejecuta los casos automáticos y guarda un registro con fecha y hora como evidencia del informe.";
            // 
            // btnAbrirPruebas
            // 
            btnAbrirPruebas.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirPruebas.Cursor = Cursors.Hand;
            btnAbrirPruebas.FlatStyle = FlatStyle.Flat;
            btnAbrirPruebas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirPruebas.ForeColor = Color.White;
            btnAbrirPruebas.Location = new Point(12, 202);
            btnAbrirPruebas.Name = "btnAbrirPruebas";
            btnAbrirPruebas.Size = new Size(221, 40);
            btnAbrirPruebas.TabIndex = 4;
            btnAbrirPruebas.Text = "Abrir";
            btnAbrirPruebas.UseVisualStyleBackColor = false;
            btnAbrirPruebas.Click += btnAbrirPruebas_Click;
            // 
            // pnlCardCajero
            // 
            pnlCardCajero.BackColor = Color.White;
            pnlCardCajero.BorderStyle = BorderStyle.FixedSingle;
            pnlCardCajero.Controls.Add(lblNumCajero);
            pnlCardCajero.Controls.Add(lblNombreCajero);
            pnlCardCajero.Controls.Add(lblEstrCajero);
            pnlCardCajero.Controls.Add(lblDescCajero);
            pnlCardCajero.Controls.Add(btnAbrirCajero);
            pnlCardCajero.Location = new Point(560, 299);
            pnlCardCajero.Name = "pnlCardCajero";
            pnlCardCajero.Size = new Size(245, 255);
            pnlCardCajero.TabIndex = 6;
            // 
            // lblNumCajero
            // 
            lblNumCajero.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNumCajero.ForeColor = Color.FromArgb(242, 140, 40);
            lblNumCajero.Location = new Point(10, 8);
            lblNumCajero.Name = "lblNumCajero";
            lblNumCajero.Size = new Size(42, 44);
            lblNumCajero.TabIndex = 0;
            lblNumCajero.Text = "7";
            lblNumCajero.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreCajero
            // 
            lblNombreCajero.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombreCajero.ForeColor = Color.FromArgb(30, 42, 68);
            lblNombreCajero.Location = new Point(54, 8);
            lblNombreCajero.Name = "lblNombreCajero";
            lblNombreCajero.Size = new Size(182, 46);
            lblNombreCajero.TabIndex = 1;
            lblNombreCajero.Text = "Fila del cajero y efectivo";
            lblNombreCajero.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstrCajero
            // 
            lblEstrCajero.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstrCajero.ForeColor = Color.FromArgb(70, 100, 160);
            lblEstrCajero.Location = new Point(12, 58);
            lblEstrCajero.Name = "lblEstrCajero";
            lblEstrCajero.Size = new Size(221, 34);
            lblEstrCajero.TabIndex = 2;
            lblEstrCajero.Text = "Cola (FIFO) · Lista enlazada";
            // 
            // lblDescCajero
            // 
            lblDescCajero.Font = new Font("Segoe UI", 9F);
            lblDescCajero.ForeColor = Color.DimGray;
            lblDescCajero.Location = new Point(12, 94);
            lblDescCajero.Name = "lblDescCajero";
            lblDescCajero.Size = new Size(221, 100);
            lblDescCajero.TabIndex = 3;
            lblDescCajero.Text = "Simula la fila de clientes, los billetes del dispensador y la falla con reverso automático.";
            // 
            // btnAbrirCajero
            // 
            btnAbrirCajero.BackColor = Color.FromArgb(70, 100, 160);
            btnAbrirCajero.Cursor = Cursors.Hand;
            btnAbrirCajero.FlatStyle = FlatStyle.Flat;
            btnAbrirCajero.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirCajero.ForeColor = Color.White;
            btnAbrirCajero.Location = new Point(12, 202);
            btnAbrirCajero.Name = "btnAbrirCajero";
            btnAbrirCajero.Size = new Size(221, 40);
            btnAbrirCajero.TabIndex = 4;
            btnAbrirCajero.Text = "Abrir";
            btnAbrirCajero.UseVisualStyleBackColor = false;
            btnAbrirCajero.Click += btnAbrirCajero_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.Firebrick;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(430, 566);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(240, 40);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Cerrar panel técnico";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 42, 68);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSubtitulo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 84);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(800, 38);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "PANEL TÉCNICO";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 10.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 210, 230);
            lblSubtitulo.Location = new Point(24, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(1050, 26);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Demostración en vivo de las estructuras de datos del cajero. Elija una opción para abrirla.";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormLaboratorio
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCerrar;
            ClientSize = new Size(1100, 700);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLaboratorio";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Panel técnico — Cajero Correcaminos";
            pnlContenido.ResumeLayout(false);
            pnlCardCola.ResumeLayout(false);
            pnlCardPila.ResumeLayout(false);
            pnlCardArbol.ResumeLayout(false);
            pnlCardGrafo.ResumeLayout(false);
            pnlCardRendimiento.ResumeLayout(false);
            pnlCardPruebas.ResumeLayout(false);
            pnlCardCajero.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenido;
        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlCardCola;
        private Label lblNumCola;
        private Label lblNombreCola;
        private Label lblEstrCola;
        private Label lblDescCola;
        private Button btnAbrirCola;
        private Panel pnlCardPila;
        private Label lblNumPila;
        private Label lblNombrePila;
        private Label lblEstrPila;
        private Label lblDescPila;
        private Button btnAbrirPila;
        private Panel pnlCardArbol;
        private Label lblNumArbol;
        private Label lblNombreArbol;
        private Label lblEstrArbol;
        private Label lblDescArbol;
        private Button btnAbrirArbol;
        private Panel pnlCardGrafo;
        private Label lblNumGrafo;
        private Label lblNombreGrafo;
        private Label lblEstrGrafo;
        private Label lblDescGrafo;
        private Button btnAbrirGrafo;
        private Panel pnlCardRendimiento;
        private Label lblNumRendimiento;
        private Label lblNombreRendimiento;
        private Label lblEstrRendimiento;
        private Label lblDescRendimiento;
        private Button btnAbrirRendimiento;
        private Panel pnlCardPruebas;
        private Label lblNumPruebas;
        private Label lblNombrePruebas;
        private Label lblEstrPruebas;
        private Label lblDescPruebas;
        private Button btnAbrirPruebas;
        private Panel pnlCardCajero;
        private Label lblNumCajero;
        private Label lblNombreCajero;
        private Label lblEstrCajero;
        private Label lblDescCajero;
        private Button btnAbrirCajero;
        private Button btnCerrar;
    }
}
