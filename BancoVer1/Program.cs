namespace Banco_Ver3.Banco_Ver1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> listTransactions = new List<string>();

            bool salir = false;
            bool salir2 = false;
            int option;
            float money = 1000;
            float income;
            float outcome;
            string option2;


            while (salir == false)
            {
                salir2 = false;

                Console.WriteLine("Banco");
                Console.WriteLine("1 - Income");
                Console.WriteLine("2 - Outcome");
                Console.WriteLine("3 - Mostrar outcome e income");
                Console.WriteLine("4 - Mostrar income");
                Console.WriteLine("5 - Mostrar outcome");
                Console.WriteLine("6 - Mostrar dinero actual");
                Console.WriteLine("7 - Exit");

                try
                {
                    option = int.Parse(Console.ReadLine());
                    switch (option)
                    {
                        case 1:
                            Console.WriteLine("Introduce el dinero a tu cuenta");
                            income = int.Parse(Console.ReadLine());
                            money = +income;
                            listTransactions.Add("Income, " + income);
                            break;

                        case 2:
                            Console.WriteLine("Saca dinero de tu cuenta");
                            outcome = int.Parse(Console.ReadLine());
                            money = -outcome;
                            listTransactions.Add("Outcome, " + outcome);
                            break;

                        case 3:
                            foreach (string num in listTransactions)
                            {
                                Console.WriteLine(num.ToString());
                            }
                            break;

                        case 4:
                            foreach (string num in listTransactions)
                            {
                                if (num.StartsWith("I"))
                                {
                                    Console.WriteLine(num.ToString());
                                }
                            }
                            break;

                        case 5:
                            foreach (string num in listTransactions)
                            {
                                if (num.StartsWith("O"))
                                {
                                    Console.WriteLine(num.ToString());
                                }
                            }
                            break;

                        case 6:
                            Console.WriteLine("Dinero total: " + money);
                            break;

                        case 7:
                            salir = true;
                            break;
                    }
                }
                catch (Exception e)
                {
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
                            Console.WriteLine("Por favor, introduce Si o No");
                        }

                    }
                    catch
                    {
                        Console.WriteLine("Por favor, introduce Si o No");
                    }
                }
            }
            Console.WriteLine("Gracias por confiar en nosotros");
        }
    }
}
