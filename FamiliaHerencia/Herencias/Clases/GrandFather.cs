using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Herencias.Clases
{
    internal class GrandFather
    {
        public string Nombre;
        public string Apellido;
        public string Apellido2;

        public GrandFather(string nombre, string apellido, string apellido2)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Apellido2 = apellido2;
        }

    }
}
