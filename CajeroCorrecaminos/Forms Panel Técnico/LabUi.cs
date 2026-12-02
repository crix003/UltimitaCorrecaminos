namespace CajeroCorrecaminos
{
    /// Utilidades compartidas por los formularios del panel técnico.
    internal static class LabUi
    {
        public static readonly Color Naranja = Color.FromArgb(242, 140, 40);

        /// Pone el número grande de una "tarjeta de dato" (y su color).
        public static void Valor(Label etiqueta, string texto, Color? color = null)
        {
            etiqueta.Text = texto;
            etiqueta.ForeColor = color ?? Ui.Azul;
        }

        public static string FormatoCodigo(int? codigo) => codigo.HasValue ? $"OP-{codigo.Value:0000000}" : "—";

        public static bool LeerCodigo(string texto, out int codigo)
        {
            string digitos = new string(texto.Where(char.IsDigit).ToArray());
            return int.TryParse(digitos, out codigo);
        }
    }
}
