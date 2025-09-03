using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using ClassLibrary1;

namespace Recuperatiorio
{
    internal class Program
    {

        static void Main(string[] args)
        {
            List<Empleado> listaempleados = new List<Empleado>();
            List<Administrativo> empleadoadmin = new List<Administrativo>();
            List<Vendedor> empleadovendedor = new List<Vendedor>();

            bool Salida = false;

            while (!Salida)
            {
                Console.WriteLine("MENÚ DE EMPLEADOS\n\r 1. Registrar empleado \n\r 2. Mostrar información de un empleado \n\r 3.Mostrar los empleados y estadísticas\n\r 4.Salir");
                int opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        RegistrarEmpleado(listaempleados, empleadoadmin, empleadovendedor);
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 2:
                        Console.Clear();
                        MostrarInfoempleados(listaempleados);
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 3:
                        Console.Clear();
                        MostrarTodosEmpleados(listaempleados);
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 4:
                        Salida = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida");
                        Console.WriteLine("Presione algún botón");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                }
            }
            
        }
        static void RegistrarEmpleado(List<Empleado> listaempleados, List<Administrativo> empleadoadmin, List<Vendedor> empleadovendedor)
        {
            Console.WriteLine("Ingrese Nombre del empleado");
            string nombre = Console.ReadLine();
            Console.WriteLine("ingrese Dni del Empleado");
            int dni = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el sueldo base de su empleado");
            int sueldobase = int.Parse(Console.ReadLine());
            foreach (Empleado N in listaempleados)
            {
                if (N.DNI == dni)
                {
                    Console.WriteLine("Ya existe un empleado con el mismo DNI, ingrese otro");
                    return;
                }
            }
            Console.WriteLine("¿Es su empleado administrativo o vendedor? (presione 1 para adminsitrativo, 2 para vendedor)");
            int tipoempleado = int.Parse(Console.ReadLine());
            if (tipoempleado == 1)
            {
                Console.WriteLine("Ingrese los años de antiguedad de su empleado");
                int antiguedad = int.Parse(Console.ReadLine());
                Administrativo nuevoadmin = new Administrativo(nombre, dni, sueldobase);
                nuevoadmin.Antiguedad = antiguedad;
                nuevoadmin.SueldofinalAdmin();
                empleadoadmin.Add(nuevoadmin);
                listaempleados.Add(nuevoadmin);
                Console.WriteLine("Administrativo cargado con éxito");
            }
            else if (tipoempleado == 2)
            {
                Console.WriteLine("Ingrese monto de ventas mensuales");
                int Monto = int.Parse(Console.ReadLine());
                Vendedor nuevovendedor = new Vendedor(nombre, dni, sueldobase);
                nuevovendedor.MontoVentasMensuales = Monto;
                nuevovendedor.Sueldofinalvendedor();
                empleadovendedor.Add(nuevovendedor);
                listaempleados.Add(nuevovendedor);
                Console.WriteLine("Vendedor cargado con éxito");
            }
            else
            {
                Console.WriteLine("numero inválido");
                return;
            }
        }
        static void MostrarInfoempleados(List<Empleado> listaempleados)
        {
            Console.WriteLine("Ingrese el DNI del empleado que necesita consultar");
            int Dnic = int.Parse(Console.ReadLine());
            foreach (Empleado e in listaempleados)
            {
                if (e.DNI == Dnic)
                {
                    if (e is Administrativo r)
                    {
                        Console.WriteLine($"Nombre del Empleado: {e.Nombre}, tipo de empleado: Administrativo, Sueldo final {r.SueldoFinal}");
                    }
                    else if (e is Vendedor n)
                    {
                        Console.WriteLine($"Nombre del Empleado: {e.Nombre}, tipo de empleado: Vendedor, Sueldo final {n.SueldoFinalV}");
                    }
                    return;
                }
            }
            Console.WriteLine("El DNI no coincide, ingrese otro");
        }
        static void MostrarTodosEmpleados(List<Empleado> listaempleados)
        {
            int Cantidadempleados = 0;
            int Totalsueldos = 0;
            foreach (Empleado k in listaempleados)
            {
                Cantidadempleados++;
                if (k is Administrativo r)
                {
                    Console.WriteLine($"Nombre del Empleado: {k.Nombre}, tipo de empleado: Administrativo, Sueldo final {r.SueldoFinal}");
                    Totalsueldos += r.SueldoFinal;
                }
                if (k is Vendedor n)
                {
                    Console.WriteLine($"Nombre del Empleado: {k.Nombre}, tipo de empleado: Administrativo, Sueldo final {n.SueldoFinalV}");
                    Totalsueldos += n.SueldoFinalV;
                }
            }
            Console.WriteLine($"La cantidad total de empleados es{Cantidadempleados}");
            Console.WriteLine($"El total de los sueldos es de{Totalsueldos}");
        }
    }
}