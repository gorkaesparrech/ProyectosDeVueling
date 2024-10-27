using System.Timers;

namespace Familia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dame un booleano");
            bool valorBooleano = bool.Parse(Console.ReadLine());
            Console.WriteLine("Dame un integer");
            int valorEntero = int.Parse(Console.ReadLine());
            Console.WriteLine("Dame un decimal");
            decimal valorDecimal = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Dame un caracter");
            char valorCaracter = char.Parse(Console.ReadLine());
            Console.WriteLine("Dame un texto");
            string valorTexto = Console.ReadLine();
            Console.WriteLine("Dame una fecha");
            DateTime valorFecha = DateTime.Parse(Console.ReadLine());
            DateTime ultimoDiaDelMes = new DateTime(valorFecha.Year, valorFecha.Month, DateTime.DaysInMonth(valorFecha.Year, valorFecha.Month));
            DateTime ultimoSegundo = ultimoDiaDelMes.AddHours(23).AddMinutes(59).AddSeconds(59);
            Console.WriteLine();

            Console.WriteLine("Valor booleano invertido: " + !valorBooleano);
            Console.WriteLine("El resultado de: " + valorEntero + " entre: " + valorDecimal + " es: " + (valorEntero - valorDecimal));
            Console.WriteLine(valorCaracter + "(" + valorTexto + ")" + valorCaracter);
            Console.WriteLine("El ultimo segundo del ultimo del día del mes es: " + ultimoSegundo);

            Console.WriteLine();
        }
    }
}
