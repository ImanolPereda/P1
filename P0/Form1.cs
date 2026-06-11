using System.Text;
using P1.Funciones;

namespace P0
{
    public partial class Form1 : Form
    {
        private int maxVolcadoLength = 128;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string rutaFichero = textBox3.Text;
            if (string.IsNullOrWhiteSpace(rutaFichero) || !File.Exists(rutaFichero))
            {
                MessageBox.Show("Introduce un nombre de fichero válido.");
                return;
            }
            byte[] datos = File.ReadAllBytes(rutaFichero);
            //string textoEntrada = File.ReadAllText(rutaFichero); ;
            string volcado = generarVolcado(datos);
            if (volcado.Length > maxVolcadoLength)
            {
                volcado = volcado.Substring(0, maxVolcadoLength);
            }
            textBox2.Text = volcado;
            F.EscribirFichero(volcado);
        }

        private string generarVolcado(byte[] data)
        {
            bool decimalOutput = baseSeleccionada == "Decimal";
            switch (formato)
            {
                case "BYTE":
                    return F.VolcadoBYTE(data, decimalOutput);
                case "WORD":
                    return F.VolcadoWORD(data, decimalOutput);
                case "DB_WORD":
                    return F.VolcadoDB_WORD(data, decimalOutput);
                default:
                    return "Seleccione un formato válido (BYTE, WORD o DB_WORD).";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private string formato;
        private string tamaño;
        private string baseSeleccionada = "Hexadecimal"; // Valor por defecto
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            formato = comboBox1.SelectedItem?.ToString() ?? string.Empty;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(comboBox2.SelectedItem?.ToString(), out int nuevoTamaño))
                maxVolcadoLength = nuevoTamaño;
            else
                maxVolcadoLength = 128;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string rutaFichero = textBox3.Text;
            if (string.IsNullOrWhiteSpace(rutaFichero) || !File.Exists(rutaFichero))
            {
                MessageBox.Show("Introduce un nombre de fichero válido.");
                return;
            }

            string input = textBox1.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Introduce una o varias posiciones en textBox1 (ej: 0,4,10-15).");
                return;
            }

            var posiciones = ParsePositions(input);
            if (posiciones.Count == 0)
            {
                MessageBox.Show("No se han podido parsear posiciones válidas. Usa por ejemplo: 0,4,10-15");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("Posiciones solicitadas: " + input);
            sb.AppendLine();

            foreach (int pos in posiciones)
            {
                if (F.TryLeerByte(rutaFichero, pos, out byte valor))
                {
                    sb.AppendLine($"{pos}: {valor} (0x{valor:X2})");
                }
                else
                {
                    sb.AppendLine($"{pos}: Posición fuera de rango o error");
                }
            }

            // Escribimos el resultado en textBox1 tal y como pediste
            textBox1.Text = sb.ToString();
        }

        private List<int> ParsePositions(string input)
        {
            var set = new List<int>();
            var parts = input.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var token = p.Trim();
                if (token.Contains("-"))
                {
                    var range = token.Split('-', StringSplitOptions.RemoveEmptyEntries);
                    if (range.Length == 2 &&
                        int.TryParse(range[0].Trim(), out int start) &&
                        int.TryParse(range[1].Trim(), out int end))
                    {
                        if (end < start) { var tmp = start; start = end; end = tmp; }
                        for (int i = start; i <= end; i++)
                            set.Add(i);
                    }
                }
                else
                {
                    if (int.TryParse(token, out int single))
                        set.Add(single);
                }
            }
            return set;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string rutaFichero = textBox3.Text;
            if (string.IsNullOrWhiteSpace(rutaFichero) || !File.Exists(rutaFichero))
            {
                MessageBox.Show("Introduce un nombre de fichero válido.");
                return;
            }
            if (int.TryParse(textBox1.Text, out int posicion))
            {
                string nuevoValor = textBox2.Text;
                bool ok = F.ModificarPosicionFichero(rutaFichero, posicion, nuevoValor, "AUX.txt");
                if (ok)
                    MessageBox.Show("Modificación realizada y guardada en SALIDA.txt.");
                else
                    MessageBox.Show("Error al modificar el fichero.");
            }
            else
            {
                MessageBox.Show("Introduce una posición válida en textBox1.");
            }

            string textoEntradaPath = "AUX.txt";
            if (File.Exists(textoEntradaPath))
            {
                byte[] datosAux = File.ReadAllBytes(textoEntradaPath);
                string volcado = generarVolcado(datosAux);
                if (volcado.Length > maxVolcadoLength)
                    volcado = volcado.Substring(0, maxVolcadoLength);
                textBox2.Text = volcado;
                F.EscribirFichero(volcado);
            }
            else
            {
                MessageBox.Show("No se ha generado AUX.txt.");
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            baseSeleccionada = comboBox3.SelectedItem?.ToString() ?? "Hexadecimal";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
