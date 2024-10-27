using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Ver3.Herencias.Clases
{
    internal class Son : Father
    {
        public string Pais { get; set; }
        public int NumHermanos { get; set; }
        public int DineroAhorrado { get; set; }

        public Son(string nombre, string apellido, string apellido2, int edad, string estado, string ubi ,string pais, int numHerm, int dineroAhorrado) : base(nombre, apellido, apellido2, edad, estado, ubi)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Apellido2 = apellido2;
            this.Edad = edad;
            this.Estado = estado;
            this.Ubicacion = ubi;
            this.Pais = pais;
            this.NumHermanos = numHerm;
            this.DineroAhorrado = dineroAhorrado;
        }

        public override string ToString()
        {
            return Nombre+" "+Apellido+" "+Apellido2+" "+Edad+" "+Estado+" "+Ubicacion+" "+Pais+" "+NumHermanos+" "+DineroAhorrado;
        }

    }
}
