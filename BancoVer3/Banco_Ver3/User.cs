using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Banco3
{
    internal class User
    {
        public string Name { get; set; }
        public string Pin { get; set; }
        public float Money { get; set; }
        public List<string> Transaction { get; set; } = new List<string>();

        public User(string name, string pins, float money)
        {
            Name = name;
            Pin = pins;
            Money = money;
            Transaction.Add("Income = " + money);
        }


        public void Select1()
        {
            float income = 0;
            Console.WriteLine("Introduce el dinero a tu cuenta");
            income = int.Parse(Console.ReadLine());
            if (income <= 0)
            {
                Console.WriteLine("La cantidad que desea introducir es invalida");
            }
            Money = Money + income;
            Transaction.Add("Income = " + income);
        }

        public void Select2()
        {
            float outcome;
            Console.WriteLine("Saca dinero de tu cuenta");
            outcome = int.Parse(Console.ReadLine());
            if (outcome > Money || outcome <= 0)
                Console.WriteLine("La cantidad que desea sacar no es posible");
            else
            {
                Money = Money - outcome;
                Transaction.Add("Outcome = " + outcome);
            }
        }

        public void Select3()
        {
            foreach (string num in Transaction)
            {
                Console.WriteLine(num.ToString());
            }
        }

        public void Select4()
        {
            foreach (string num in Transaction)
            {
                if (num.StartsWith("I"))
                {
                    Console.WriteLine(num.ToString());
                }
            }
        }

        public void Select5()
        {
            foreach (string num in Transaction)
            {
                if (num.StartsWith("O"))
                {
                    Console.WriteLine(num.ToString());
                }
            }
        }
        public void Select6()
        {
            Console.WriteLine("Dinero total: " + Money);
        }
    }
}
