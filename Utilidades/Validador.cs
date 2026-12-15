using System.Text.RegularExpressions;

namespace Utilidades
{
    /// <summary>
    /// Validaciones comunes del sistema. Es una clase estática porque
    /// no guarda estado: solo revisa los datos que recibe.
    /// </summary>
    public static class Validador
    {
        /// <summary>
        /// Revisa que la identificación tenga formato de cédula (10 dígitos,
        /// provincia entre 01 y 24, tercer dígito menor a 6) y que su
        /// dígito verificador sea correcto.
        /// </summary>
        public static bool ValidarIdentificacion(string? identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
                return false;

            if (identificacion.Length != 10 || !identificacion.All(c => c >= '0' && c <= '9'))
                return false;

            int provincia = int.Parse(identificacion.Substring(0, 2));
            if (provincia < 1 || provincia > 24)
                return false;

            int tercerDigito = identificacion[2] - '0';
            if (tercerDigito >= 6)
                return false;

            int suma = 0;
            for (int posicion = 1; posicion <= 9; posicion++)
            {
                int valor = identificacion[posicion - 1] - '0';

                if (posicion % 2 != 0)
                {
                    valor *= 2;
                    if (valor > 9)
                        valor -= 9;
                }

                suma += valor;
            }

            int verificador = (10 - (suma % 10)) % 10;
            return verificador == identificacion[9] - '0';
        }

        /// <summary>
        /// Revisa que el correo tenga formato válido: texto, una arroba,
        /// texto, un punto y texto, sin espacios.
        /// </summary>
        public static bool ValidarCorreo(string? correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            return Regex.IsMatch(correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
