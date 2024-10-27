using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Workers.Clases
{
    internal class ItTask
    {
        public int Id { get; set; }
        static int ContadorId = 0;
        public string Description { get; set; }
        public string Technology { get; set; }
        public string Status { get; set; }
        public int IdWorker { get; set; }

        public ItTask(string description, string technology, string status)
        {
            Id = ContadorId++;
            Description = description;
            Technology = technology;
            Status = status;
            IdWorker = -1;
        }

    }
}
