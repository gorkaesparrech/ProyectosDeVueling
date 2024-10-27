using Banco_Ver3.Herencias.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Herencias.Controlador
{
    internal class ControladorHerency
    {
        Son hijo = new Son("Tasio", "Garcia", "Hermita", 72, "Viudo", "Bilbo", "España", 7, 20000000);
        public ControladorHerency()
        {
        }

        public void MostrarHijo()
        {
            Console.WriteLine(hijo.ToString());
            Console.WriteLine("");
            Console.WriteLine("Pulsa enter para volver");
            Console.ReadLine();
        }

        public void CambiarHijo()
        {
            Console.WriteLine("Cambiar nombre:");
            hijo.Nombre = Console.ReadLine();

            Console.WriteLine("Cambiar apellido:");
            hijo.Apellido = Console.ReadLine();

            Console.WriteLine("Cambiar segundo apellido:");
            hijo.Apellido2 = Console.ReadLine();

            Console.WriteLine("Cambiar edad:");
            hijo.Edad = int.Parse(Console.ReadLine());

            Console.WriteLine("Cambiar residencia:");
            hijo.Ubicacion = Console.ReadLine();

            Console.WriteLine("Cambiar pais:");
            hijo.Pais = Console.ReadLine();

            Console.WriteLine("Cambiar num hermanos:");
            hijo.NumHermanos = int.Parse(Console.ReadLine());

            Console.WriteLine("Cambiar dinero ahorrado:");
            hijo.Nombre = Console.ReadLine();
        }
    }
}
