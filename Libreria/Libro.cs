using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Libreria
{
    internal class Libro
    {
        private DateTime fechaSalida;
        private double precio;
        private double costo;
        private String titulo;
        private String genero;

        public Libro()
        {
        }

        public Libro(DateTime fechaSalida, double precio, double costo, string titulo, string genero)
        {
            this.fechaSalida = fechaSalida;
            this.precio = precio;
            this.costo = costo;
            this.titulo = titulo;
            this.genero = genero;
        }

        public String FechaSalida
        {
            get {  return fechaSalida.ToString("D"); }
            set { fechaSalida = DateTime.Parse(value); }
        }


        // En el precio, vamos a considerar el caso en el que se quiera dar un precio menor al costo cuando se da descuento, en tal caso, se asignará de forma arbitraria que el precio es el costo * 0.1, salvo se ponga la clave secreta (puede ser que esté en liquidación)
        public double Precio
        {
            get { return precio; }
            set
            {
                if (value < costo * 0.1)
                {
                    Console.Write("Coloque la clave: ");
                    
                    if( Console.ReadLine() == "gatito")
                    {
                        precio = value;
                    } 
                    else
                    {
                        Console.WriteLine("No tiene permiso para dar ese descuento...");
                        precio = costo * 0.1;
                    }
                        
                } 
                else
                {
                    precio = value;
                }
            }
        }

        public double Costo
        { 
            get { return costo; } 
            set { costo = value; } 
        }

        public String Titulo
        { 
            get { return titulo; } 
            set { titulo = value; } 
        }

        public String Genero
        { 
            get { return genero; } 
            set { genero = value; } 
        }

        public String ImprimirInfo()
        {
            return $"Nombre del libro: {Titulo}\n" +
                $"Fecha de salida: {FechaSalida}\n" +
                $"Precio: {Precio}\n" +
                $"Genero: {Genero}\n" +
                $"Costo: {Costo}";
        }


    }
}
