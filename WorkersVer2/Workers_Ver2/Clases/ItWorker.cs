using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Workers.Clases
{
    internal class ItWorker : Worker
    {
        public int YearsOfExperience { get; set; }
        public List<string> TechKnowledge { get; set; } = new List<string>();
        public string Level { get; set; }
        public ItWorker(string name, string surname, DateTime birth, DateTime leaving, int yearsExp, List<string> techknown, string level) : base(name, surname, birth, leaving)
        {
            {
                Id = contadorId++;
                Name = name;
                Surname = surname;
                Level = level;
                BirthDate = birth;
                LeavingDate = leaving;
                YearsOfExperience = yearsExp;
                foreach (var tech in techknown)
                {
                    TechKnowledge.Add(tech);
                }
                Level = level;
            }
        }
    }
}
