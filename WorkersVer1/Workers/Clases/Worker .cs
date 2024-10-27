using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Workers.Clases
{
    internal class Worker
    {
        public int Id { get; set; }
        protected static int contadorId = 0;
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime LeavingDate { get; set; }

        public Worker(string name, string surname, DateTime birth, DateTime leave)
        { }

    }
}
