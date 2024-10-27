using System.Data.SqlTypes;

namespace Banco_Ver3.Banco_Ver2
{
    internal class BancoVer2
    {
        static void Main(string[] args)
        {
            List<string> users = new List<string>()
            {
                "Federico", "Tasio", "Raul"
            };
            List<string> pins = new List<string>()
            {
                "1111", "1234", "4444"
            };

            List<float> money = new List<float>()
            {
                1000, 5600, 800
            };

            List<List<string>> listTransactions = new List<List<string>>();

            for (int i = 0; i < users.Count; i++)
            {
                listTransactions.Add(new List<string>());
            }

            bool session = true;
            bool iniciarSesion = false;
            int positionUser = -40;
            int positionPin = -25;

            string selectedUser;
            string selectedPin;

            bool salir = false;
            bool salir2 = false;

            int option;
            string option2;

            float income;
            float outcome;

            int contador;

            while (session)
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

                    foreach (string u in users)
                    {
                        if (u == selectedUser)
                            positionUser = contador;
                        contador++;
                    }
                    contador = 0;
                    foreach (string p in pins)
                    {
                        if (p == selectedPin)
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

                Console.Clear();

                if (iniciarSesion)
                {
                    iniciarSesion = false;
                    salir = false;
                    while (salir == false)
                    {
                        salir2 = false;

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

                        try
                        {
                            option = int.Parse(Console.ReadLine());
                            switch (option)
                            {
                                case 1:
                                    Console.WriteLine("Introduce el dinero a tu cuenta");
                                    income = int.Parse(Console.ReadLine());
                                    if (income <= 0)
                                    {
                                        Console.WriteLine("La cantidad que desea introducir es invalida");
                                    }
                                    money[positionUser] = money[positionUser] + income;
                                    listTransactions[positionUser].Add("Income = " + income);
                                    break;

                                case 2:
                                    Console.WriteLine("Saca dinero de tu cuenta");
                                    outcome = int.Parse(Console.ReadLine());
                                    if (outcome > money[positionUser] || outcome <= 0)
                                        Console.WriteLine("La cantidad que desea sacar no es posible");
                                    else
                                    {
                                        money[positionUser] = money[positionUser] - outcome;
                                        listTransactions[positionUser].Add("Outcome = " + outcome);
                                    }
                                    break;

                                case 3:
                                    foreach (string num in listTransactions[positionUser])
                                    {
                                        Console.WriteLine(num.ToString());
                                    }
                                    break;

                                case 4:
                                    foreach (string num in listTransactions[positionUser])
                                    {
                                        if (num.StartsWith("I"))
                                        {
                                            Console.WriteLine(num.ToString());
                                        }
                                    }
                                    break;

                                case 5:
                                    foreach (string num in listTransactions[positionUser])
                                    {
                                        if (num.StartsWith("O"))
                                        {
                                            Console.WriteLine(num.ToString());
                                        }
                                    }
                                    break;

                                case 6:
                                    Console.WriteLine("Dinero total: " + money[positionUser]);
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
                        Console.WriteLine("Dinero actual: " + money[positionUser]);
                    }
                }
                try
                {
                    Console.WriteLine("1 - Iniciar sesión");
                    Console.WriteLine("2 - Salir");
                    switch (int.Parse(Console.ReadLine()))
                    {
                        case 1:
                            break;
                        case 2:
                            session = false;
                            break;
                    }
                }
                catch
                {
                    Console.WriteLine("No ha introducido el dato correcto, por favor repita");
                }
            }
            Console.WriteLine("Gracias por confiar en nosotros");
        }
    }
}