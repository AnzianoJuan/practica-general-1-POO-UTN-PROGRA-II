using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_General_POO
{
    internal class Empleado
    {
       
        private string nombre;
        private long cuil;
        private DateTime fecnac;
        private float sueldo;
        private int puesto;

        public string Nombre
        {
            set { this.nombre = value; }
            get { return this.nombre; }
        }

        public long Cuil
        {
            set { this.cuil = value; }
            get { return this.cuil; }
        }

        public DateTime FecNac
        {
            set { this.fecnac = value; }
            get { return this.fecnac;}
        }

        public float Sueldo
        {
            set { this.sueldo = value; }
            get { return this.sueldo; }
        }

        public int Puesto
        {
            set { this.puesto = value; }
            get { return this.puesto;}
        }

        public int Edad
        {
            get
            {
                if(FecNac.Month < DateTime.Now.Month || FecNac.Month == DateTime.Now.Month && FecNac.Day <= DateTime.Now.Day)
                {
                    return DateTime.Now.Year - FecNac.Year;
                }
                else
                {
                    return DateTime.Now.Year - FecNac.Year - 1;
                }
            }
        }

        public void ListadoDeObreros() 
        {
            if(this.Puesto == 1) {
                Console.WriteLine($"NOMBRE COMPLETO : {this.Nombre} - CUIL : {this.Cuil} - EDAD : {Edad} - SUELDO : ${this.Sueldo}");
            }
        }

        public void ListadoDeAdministradores()
        {
            if(this.Puesto == 2)
            {
                Console.WriteLine($"NOMBRE COMPLETO : {this.Nombre} - CUIL : {this.Cuil} - EDAD : {Edad} - SUELDO : ${this.Sueldo}");
            }
        }


    }
}
