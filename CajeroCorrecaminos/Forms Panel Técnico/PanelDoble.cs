namespace CajeroCorrecaminos
{
    /// Panel que se dibuja sin parpadeo (doble búfer). Se usa en las zonas de dibujo del panel técnico
    /// (árbol, grafo, pila, fila de clientes y efectivo).
    public class PanelDoble : Panel
    {
        public PanelDoble()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}
