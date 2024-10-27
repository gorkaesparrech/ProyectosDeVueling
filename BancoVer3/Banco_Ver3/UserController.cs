using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Banco3
{
    internal class UserController
    {
        List<User> users = new List<User>();

        User users1 = new User("Federico", "1111", 1000);
        User users2 = new User("Tasio", "1234", 2500);
        User users3 = new User("Raul", "4444", 11);

        int positionUser = -40;
        int positionPin = -25;

        string selectedUser;
        string selectedPin;

        bool salir = false;
        bool salir2 = false;
        bool session = false;

        int option;
        string option2;

        float income;
        float outcome;

        int contador;

        public UserController()
        {
            users.Add(users1);
            users.Add(users2);
            users.Add(users3);
        }

        public bool SessionStart(bool iniciarSesion)
        {
            try
            {
                positionUser = -1;
                positionPin = -2;

                Console.WriteLine("Introduce el usuario");
                selectedUser = Console.ReadLine();

                Console.WriteLine("Introduce el pin");
                selectedPin = Console.ReadLine();
                contador = 0;

                foreach (User u in users)
                {
                    if (u.Name == selectedUser)
                        positionUser = contador;
                    if (u.Pin == selectedPin)
                        positionPin = contador;
                    contador++;
                }


                if (positionPin == positionUser)
                {
                    iniciarSesion = true;
                }
                else
                {
                    Console.WriteLine("El usuario o la contraseña son incorectos");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Ha habido un error: " + ex);
            }
            return iniciarSesion;
        }

        //Menu
        public void ShowMenu()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("Banco");
            Console.WriteLine("1 - Income");
            Console.WriteLine("2 - Outcome");
            Console.WriteLine("3 - Mostrar outcome e income");
            Console.WriteLine("4 - Mostrar income");
            Console.WriteLine("5 - Mostrar outcome");
            Console.WriteLine("6 - Mostrar dinero actual");
            Console.WriteLine("7 - Exit");
            Console.WriteLine("=============================");
        }

        //Switch
        public bool Selectmenu()
        {
            salir = false;
            while (salir == false)
            {
                ShowMenu();
                salir2 = false;
                try
                {
                    option = int.Parse(Console.ReadLine());
                    switch (option)
                    {
                        case 1:
                            users[positionUser].Select1();
                            break;

                        case 2:
                            users[positionUser].Select2();
                            break;

                        case 3:
                            users[positionUser].Select3();
                            break;

                        case 4:
                            users[positionUser].Select4();
                            break;

                        case 5:
                            users[positionUser].Select5();
                            break;

                        case 6:
                            users[positionUser].Select6();
                            break;

                        case 7:
                            salir = true;
                            salir2 = true;
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.Clear();
                    Console.WriteLine("El dato introducido no es correcto, por favor, introduzcalo de nuevo.");
                }


                while (salir2 == false)
                {
                    Console.WriteLine("Quieres continuar con las operaciones? Si/No");
                    option2 = Console.ReadLine();
                    try
                    {
                        if (option2 == "Si" || option2 == "si")
                        {
                            salir2 = true;
                        }
                        else if (option2 == "No" || option2 == "no")
                        {
                            salir2 = true;
                            salir = true;
                        }
                        else
                        {
                            Console.WriteLine("");
                            Console.WriteLine("Por favor, introduce Si o No");
                        }

                    }
                    catch
                    {
                        Console.WriteLine("");
                        Console.WriteLine("Por favor, introduce Si o No");
                    }
                }
                Console.Clear();
            }
            Console.WriteLine("Dinero actual: " + users[positionUser].Money);
            return salir;
        }

        //Salir de sessión
        public bool ExitSession()
        {
            try
            {
                Console.WriteLine("1 - Iniciar sesión");
                Console.WriteLine("2 - Salir");
                switch (int.Parse(Console.ReadLine()))
                {
                    case 1:
                        break;
                    case 2:
                        session = true;
                        break;
                }
            }
            catch
            {
                Console.WriteLine("No ha introducido el dato correcto, por favor repita");
            }
            return session;
        }
    }
}



