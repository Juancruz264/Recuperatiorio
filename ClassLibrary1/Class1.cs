using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Empleado
    {
        public string Nombre {  get; set; }
        public int DNI { get; set; }    
        public int SueldoBase { get; set; }

        public Empleado (string nombre, int dni, int sueldobase)
        {
            this.Nombre = nombre;
            this.DNI = dni;
            this.SueldoBase = sueldobase;
        } 
    }
}
