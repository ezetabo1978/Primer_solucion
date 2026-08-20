namespace Libreria_metodos_input
{
    public static class InputsDat
    {
        private static int PedirNumInt()
        {
            Console.WriteLine("Ingrese un número entero:");
            string numero = Console.ReadLine();

            while (!(numero.All(char.IsDigit) ||
                     (numero.StartsWith("-") && numero.Substring(1).All(char.IsDigit))))
            {
                Console.WriteLine("Error. Reingrese un número entero:");
                numero = Console.ReadLine();
            }

            return int.Parse(numero);
        }


        private static double PedirNumDouble()
        {
            Console.WriteLine("Ingrese un número entero:");
            string numero = Console.ReadLine();

            while (!(numero.All(char.IsDigit) ||
                     (numero.StartsWith("-") && numero.Substring(1).All(char.IsDigit))))
            {
                Console.WriteLine("Error. Reingrese un número entero:");
                numero = Console.ReadLine();
            }

            return double.Parse(numero);
        }

        public static string PedirCadena(string msj)
        {
            string cadena;
            do
            {
                Console.WriteLine(msj);
                cadena = Console.ReadLine();
                if (string.IsNullOrEmpty(cadena))
                {
                    Console.WriteLine("Error!!! Debe ingresar un valor");
                }
            }
            while (string.IsNullOrEmpty(cadena));

            return cadena;
        }
    }
}
