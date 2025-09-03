using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Vendedor : Empleado
    {
        public int MontoVentasMensuales { get; set; }

        public int SueldoFinalV { get; set; }
        public Vendedor(string nombre, int dni, int sueldobase) : base(nombre, dni, sueldobase)
        {
        }

        public void Sueldofinalvendedor()
        {
            SueldoFinalV = SueldoBase + (MontoVentasMensuales * 10 / 100); 
        }
   
    }
}
