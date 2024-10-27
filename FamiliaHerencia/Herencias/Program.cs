using Banco_Ver3.Herencias.Clases;
using Banco_Ver3.Herencias.Controlador;

namespace Banco_Ver3.Herencias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;
            ControladorHerency controller = new ControladorHerency();

            while (salir == false)
            {
                Console.Clear();
                Console.WriteLine("Banco");
                Console.WriteLine("1 - Mostrar");
                Console.WriteLine("2 - Modificar");
                Console.WriteLine("3 - Salir");

                try
                {
                    switch (int.Parse(Console.ReadLine()))
                    {
                        case 1:
                            controller.MostrarHijo();
                            break;

                        case 2:
                            controller.CambiarHijo();
                            break;

                        case 3:
                            salir = true;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("El dato introducido no es correcto, por favor, introduzcalo de nuevo.");
                }
            }
            Console.WriteLine("Hasta otra");
        }
    }
}
