using Banco_Ver3.Workers.Controlador;

namespace Banco_Ver3.Workers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WorkerController controller = new WorkerController();
            bool session = true; //Iniciar programa
            bool iniciarSesion = false; //Iniciar operaciones
            bool exit = false;

            /*while(exit != true)
            {*/
            controller.Selectmenu();

            //}
        }
    }
}
