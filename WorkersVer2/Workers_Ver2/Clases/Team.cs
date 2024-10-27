using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Workers.Clases
{
    internal class Team
    {
        public string Name { get; set; }
        public ItWorker Manager { get; set; }
        public List<ItWorker> Technicians { get; set; } = new List<ItWorker>();

        public Team()
        {
        }
        public Team(string name, ItWorker manager)
        {
            Name = name;
            Manager = manager;
        }


    }
}
