using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Administrativo : Empleado
    {
        public int Antiguedad {  get; set; }
        public int SueldoFinal {  get; set; }
        public Administrativo(string nombre, int dni, int sueldobase) : base(nombre, dni, sueldobase)
        { 
        }
        public void SueldofinalAdmin()
        {
            SueldoFinal = SueldoBase + Antiguedad * 1000;     
        }
       
    }
}
