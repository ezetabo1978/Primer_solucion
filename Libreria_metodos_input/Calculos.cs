using System;
using System.Collections.Generic;
using System.Text;

namespace Libreria_metodos
{
    public static class Calculos
    {
        public static int Sumar(int numero1, int numero2)
        {
            return numero1 + numero2;
        }
        public static int Restar(int numero1, int numero2)
        {
            return numero1 - numero2;
        }
        private static int Multiplicar(int numero1, int numero2)
        {
            return numero1 * numero2;
        }
        private static int Dividir(int numero1, int numero2)
        {
            return numero1 / numero2;
        }
    }
}
