namespace Banco_Ver3.Banco3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserController controller = new UserController();
            bool session = true;
            bool iniciarSesion = false;
            bool exit = false;
            bool exit2 = false;

            while (exit != true)
            {
                iniciarSesion = controller.SessionStart(session);
                if (iniciarSesion)
                {
                    exit2 = false;
                    while (exit2 != true)
                    {
                        exit2 = controller.Selectmenu();
                    }
                }
                exit = controller.ExitSession();
            }

        }
    }
}
