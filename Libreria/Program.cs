
/*
 Requerimientos del programa
1. Mínimo 5 Atributos o Características (De tipo privado)
2. Constructor
3. 5 Métodos distintos
                Uno para mostrar toda la información en consola referente al libro.
                Uno para calcular su antigüedad y mostrar el resultado en consola.
                Uno para calcular precio con un descuento de su elección (el descuento será recibido por parametro).
                Los otros dos métodos restantes quedan a su elección de lo que mostrará en pantalla.
4. En el archivo “Program” de su proyecto deberá crear/instaciar 3 libros distintos y mostrar la información de cada uno de estos
de forma ordenada en consola.
 */

using System.Runtime.CompilerServices;

namespace Libreria;

class Program
{
    static void Main(String[] args)
    {
        int op;
        Libro HarryPotter = new Libro(DateTime.Parse("2022/02/01"), 300, 220, "Harry Potter", "Fantasía");
        Libro JuegosDelHambre = new Libro(DateTime.Parse("2020/06/03"), 600, 400, "Los Juegos del Hambre", "Ciencia Ficción");
        Libro LaMetamorfosis = new Libro(DateTime.Parse("1940/02/03"), 250, 130, "La Metamorfosis", "Fantasía");

        Libro[] Libros = new Libro[3];
        Libros[0] = HarryPotter;
        Libros[1] = JuegosDelHambre;
        Libros[2] = LaMetamorfosis;


        Console.WriteLine("Autor: 20241900213 Angel Gustavo Florentino\n------------------------------------------");

        Console.WriteLine("Operaciones disponibles:\n" +
            "1 - Mostrar libros\n" +
            "2 - Salir");

        op = int.Parse(Console.ReadLine());

        // Primer menú, para operaciones generales o salir.

        switch (op)
        {
            case 1:
                int i = 1;
                foreach (Libro libro in Libros)
                {
                    Console.WriteLine(i.ToString() + " - " + libro.Titulo);
                    i += 1;
                }
                op = Console.Read();
                    
                break;
            case 2:
                Console.WriteLine("Saliendo... Gracias!");
                op = 0;
                break;
        }


    }
}
