using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Practica_General_POO
{
    internal class Program
    {
        const int MAX = 5;
        static Empleado[] Listaempleados = new Empleado[MAX];
        static int contadorEmpleados = 0;
        static string cadena;
        static void Main(string[] args)
        {
            int opcion = Menu();

            while(opcion != 5)
            {
                if (opcion == 1) 
                {
                    CargaEmpleados();                            
                }else if(opcion == 2)
                {
                    ListadoObreros();
                }else if(opcion == 3)
                {
                    ListadoDeAdmins();
                }else if(opcion == 4)
                {
                    ListadoDeSueldos();
                }


                opcion = Menu();

            }

            Console.WriteLine("saliste del programa.....");

        }

        static int Menu() 
        {

            Console.WriteLine();

            Console.WriteLine("1.Cargar datos empleados");
            Console.WriteLine("2.Listado de Obreros");
            Console.WriteLine("3.Listado de Administrativos");
            Console.WriteLine("4.Total de sueldos");
            Console.WriteLine("5.Salir");
            Console.Write("OPCION : ");
            string cadena = Console.ReadLine();
            int opcion;

            TryPar(cadena, out opcion);
            Console.Clear();

            
            return opcion;

            
        }

        static void CargaEmpleados()
        {
            long cuil;
            DateTime fechaNacimiento;
            float sueldo;
            string continua = "S";

            while (continua.ToUpper() == "S" && contadorEmpleados < MAX)
            {

                Console.WriteLine();

                Empleado empleado = new Empleado();
                Console.Write("INGRESA NOMBRE COMPLETO : ");
                cadena = Console.ReadLine();
                empleado.Nombre = cadena;

                Console.Write("INGRESE CUIL : ");
                cadena = Console.ReadLine();

                TryPar(cadena, out cuil);
                empleado.Cuil = cuil;

                Console.Write("INGRESE FECHA DE NACIMIENTO : ");
                cadena = Console.ReadLine();

                TryPar(cadena, out fechaNacimiento);
                empleado.FecNac = fechaNacimiento;

                Console.Write("INGRESA SUELDO MENSUAL : ");
                cadena = Console.ReadLine();

                TryPar(cadena, out sueldo);
                empleado.Sueldo = sueldo;

                Console.Write("INGRESA PUESTO 1 (OBRERO) 2 (ADMINISTRATIVO) : ");
                cadena = Console.ReadLine();

                empleado.Puesto = ValidacionPuesto(cadena);

                Console.Write("DESEA CONTINUAR (S/N) : ");
                cadena = Console.ReadLine();

                while (cadena.ToUpper() != "S" && cadena.ToUpper() != "N")
                {
                    Console.Write("INGRESA NUEVAMENTE : ");
                    cadena = Console.ReadLine();
                }

                continua = cadena.ToUpper();
                Listaempleados[contadorEmpleados] = empleado;
                contadorEmpleados++;

                Console.WriteLine();
            }
        }

        static void TryPar(string cadena , out int numero)
        {
            while (!int.TryParse(cadena, out numero) || numero < 1 || numero > 5)
            {
                Console.Write("INGRESA DE FORMA CORRECTA : ");
                cadena = Console.ReadLine();
            }
        }

        static void TryPar(string cadena ,out long cuil)
        {
            while(!long.TryParse(cadena , out cuil))
            {
                Console.Write("INGRESA DE FORMA CORRECTA : ");
                cadena = Console.ReadLine();
            }
        }

        static void TryPar(string cadena , out DateTime fecha)
        {
            while(!DateTime.TryParse(cadena , out fecha))
            {
                Console.Write("INGRESA DE FORMA CORRECTA : ");
                cadena = Console.ReadLine();
            }
        }

        static void TryPar(string cadena, out float sueldo)
        {
            while(!float.TryParse(cadena,out sueldo))
            {
                Console.Write("INGRESA DE FORMA CORRECTA : ");
                cadena = Console.ReadLine();
            }
        }

        static int ValidacionPuesto(string cadena)
        {
            int puesto;

            while(!int.TryParse(cadena,out puesto) || puesto < 1 || puesto > 2)
            {
                Console.Write("INGRESE DE FORMA CORRECTA : ");
                cadena = Console.ReadLine();
            }

            return puesto;

        }

        static void ListadoObreros()
        {

            Console.WriteLine();

            Console.WriteLine("LISTADO DE OBREROS : ");

            for (int i = 0; i < contadorEmpleados; i++)
            {
                Listaempleados[i].ListadoDeObreros();
            }

            Console.WriteLine();    
        }

        static void ListadoDeAdmins()
        {
            Console.WriteLine();

            Console.WriteLine("LISTADO DE ADMINISTRADORES : ");

            for(int i = 0; i < contadorEmpleados; i++)
            {
                Listaempleados[i].ListadoDeAdministradores();
            }

        }

        static void ListadoDeSueldos()
        {
            Console.WriteLine();

            float acumulador = 0;
            
            for(int i = 0; i < contadorEmpleados; i++)
            {
                acumulador += Listaempleados[i].Sueldo;
            }

            Console.Write($"SUELDOS $ : {acumulador}");

            Console.WriteLine();
        }

    }
}
