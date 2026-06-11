using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1.Funciones
{
    public static class F
    {
        static public bool EscribirFichero(string contenido)
        {
            try
            {
                File.WriteAllText("SALIDA.txt", contenido);
                return true;    
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al escribir el fichero: " + e.Message);
                return false;
            }
        }

        static public string VolcadoBYTE(byte[] bytes, bool decimalOutput)
        {
            //byte[] bytes = Encoding.UTF8.GetBytes(str);
            StringBuilder sb = new StringBuilder();
            int bytesPorLinea = 16;

            // Línea de posiciones en hexadecimal
            sb.Append("      ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append($"{i:X2} ");
            sb.Append("   ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append($"{i:X1}");
            sb.AppendLine();

            // Línea separadora
            sb.Append("      ");
            for (int i = 0; i < bytesPorLinea * 3; i++)
                sb.Append("-");
            sb.Append("   ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append("-");
            sb.AppendLine();

            for (int i = 0; i < bytes.Length; i += bytesPorLinea)
            {
                // Dirección de memoria simulada
                sb.Append($"{i:X4}: ");
                // Hexadecimal
                for (int j = 0; j < bytesPorLinea; j++)
                {
                    if (i + j < bytes.Length)
                    {
                        if (decimalOutput)
                            sb.Append($"{bytes[i + j],3} "); // Decimal, ancho fijo
                        else
                            sb.Append($"{bytes[i + j]:X2} ");
                    }
                    else
                        sb.Append("   ");
                }
                // ASCII
                sb.Append(" | ");
                for (int j = 0; j < bytesPorLinea; j++)
                {
                    if (i + j < bytes.Length)
                    {
                        char c = (char)bytes[i + j];
                        sb.Append(char.IsControl(c) ? '.' : c);
                    }
                    else
                    {
                        sb.Append(' ');
                    }
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        static public string VolcadoWORD(byte[] bytes, bool decimalOutput)
        {

           // byte[] bytes = Encoding.UTF8.GetBytes(str);
            StringBuilder sb = new StringBuilder();
            int bytesPorLinea = 16;

            // Línea de posiciones en hexadecimal
            sb.Append("      ");
            for (int i = 0; i < 8; i++)
                sb.Append($"{i:X4} ");
            sb.Append("   ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append($"{i:X1}");
            sb.AppendLine();

            // Línea separadora
            sb.Append("      ");
            for (int i = 0; i < 13 * 3; i++)
                sb.Append("-");
            sb.Append("    ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append("-");
            sb.AppendLine();

            for (int i = 0; i < bytes.Length; i += bytesPorLinea)
            {
                sb.Append($"{i:X4}: ");
                for (int j = 0; j < bytesPorLinea; j += 2)
                {
                    if (i + j < bytes.Length)
                    {
                        ushort word = 0;
                        if (i + j + 1 < bytes.Length)
                            word = (ushort)((bytes[i + j + 1] << 8) | bytes[i + j]);
                        else
                            word = (ushort)(bytes[i + j]);
                        if (decimalOutput)
                            sb.Append($"{word,5} "); // Decimal, ancho fijo
                        else
                            sb.Append($"{word:X4} "); // Hexadecimal
                    }
                    else
                    {
                        sb.Append(decimalOutput ? "      " : "     ");
                    }
                }
                // ASCII
                sb.Append(" | ");
                for (int j = 0; j < bytesPorLinea; j++)
                {
                    if (i + j < bytes.Length)
                    {
                        char c = (char)bytes[i + j];
                        sb.Append(char.IsControl(c) ? '.' : c);
                    }
                    else
                    {
                        sb.Append(' ');
                    }
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        static public string VolcadoDB_WORD(byte[] bytes, bool decimalOutput)
        {
            //byte[] bytes = Encoding.UTF8.GetBytes(str);
            StringBuilder sb = new StringBuilder();
            int bytesPorLinea = 16;

            // Línea de posiciones en hexadecimal
            sb.Append("      ");
            for (int i = 0; i < 4; i++)
                sb.Append($"{i:X8} ");
            sb.Append("   ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append($"{i:X1}");
            sb.AppendLine();

            // Línea separadora
            sb.Append("      ");
            for (int i = 0; i < 35; i++)
                sb.Append("-");
            sb.Append("    ");
            for (int i = 0; i < bytesPorLinea; i++)
                sb.Append("-");
            sb.AppendLine();

            for (int i = 0; i < bytes.Length; i += bytesPorLinea)
            {
                sb.Append($"{i:X4}: ");
                for (int j = 0; j < bytesPorLinea; j += 4)
                {
                    uint dword = 0;
                    if (i + j < bytes.Length)
                    {
                        if (i + j + 3 < bytes.Length)
                            dword = (uint)((bytes[i + j + 3] << 24) | (bytes[i + j + 2] << 16) | (bytes[i + j + 1] << 8) | bytes[i + j]);
                        else
                        {
                            for (int k = 0; k < 4; k++)
                            {
                                if (i + j + k < bytes.Length)
                                    dword |= (uint)(bytes[i + j + k] << (8 * k));
                            }
                        }
                        if (decimalOutput)
                            sb.Append($"{dword,10} "); // Decimal, ancho fijo
                        else
                            sb.Append($"{dword:X8} "); // Hexadecimal
                    }
                    else
                    {
                        sb.Append(decimalOutput ? "           " : "         ");
                    }
                }
                // ASCII
                sb.Append(" | ");
                for (int j = 0; j < bytesPorLinea; j++)
                {
                    if (i + j < bytes.Length)
                    {
                        char c = (char)bytes[i + j];
                        sb.Append(char.IsControl(c) ? '.' : c);
                    }
                    else
                    {
                        sb.Append(' ');
                    }
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        static public string LeerPosicionFichero(string ruta, int posicion)
        {
            try
            {
                byte[] datos = File.ReadAllBytes(ruta);
                if (posicion >= 0 && posicion < datos.Length)
                    return datos[posicion].ToString();
                else
                    return "Posición fuera de rango";
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al leer el fichero: " + e.Message);
                return "";
            }
        }
        static public bool TryLeerByte(string ruta, int posicion, out byte valor)
        {
            valor = 0;
            try
            {
                if (!File.Exists(ruta))
                    return false;
                byte[] datos = File.ReadAllBytes(ruta);
                if (posicion >= 0 && posicion < datos.Length)
                {
                    valor = datos[posicion];
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                valor = 0;
                return false;
            }
        }

        static public bool ModificarPosicionFichero(string ruta, int posicion, string nuevoValor, string salida)
        {
            try
            {
                byte[] datos = File.ReadAllBytes(ruta);
                if (posicion >= 0 && posicion < datos.Length && byte.TryParse(nuevoValor, out byte valorByte))
                {
                    datos[posicion] = valorByte;
                    File.WriteAllBytes(salida, datos);
                    return true;
                }
                else
                {
                    MessageBox.Show("Posición fuera de rango o valor no válido.");
                    return false;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al modificar el fichero: " + e.Message);
                return false;
            }
        }

    }
}
