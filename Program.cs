
using System;
using BibliotecaApp1.Models;
using BibliotecaApp1.Services;

namespace BibliotecaApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblio = new Biblioteca();
            string opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("===== SISTEMA BIBLIOTECA =====");
                Console.WriteLine("1. Agregar libro");
                Console.WriteLine("2. Alta lector");
                Console.WriteLine("3. Prestar libro");
                Console.WriteLine("4. Listar libros");
                Console.WriteLine("5. Listar lectores");
                Console.WriteLine("0. Salir");
                Console.Write("Elegir opción: ");

                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Título: ");
                        string titulo = Console.ReadLine();

                        Console.Write("Autor: ");
                        string autor = Console.ReadLine();

                        Console.Write("Editorial: ");
                        string editorial = Console.ReadLine();

                        bool agregado = biblio.AgregarLibro(titulo, autor, editorial);

                        Console.WriteLine(agregado ? "Libro agregado" : "El libro ya existe");
                        break;

                    case "2":
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        Console.Write("DNI: ");
                        string dni = Console.ReadLine();

                        bool lectorOk = biblio.AltaLector(nombre, dni);

                        Console.WriteLine(lectorOk ? "Lector registrado" : "Lector ya existe");
                        break;

                    case "3":
                        Console.Write("Título del libro: ");
                        string t = Console.ReadLine();

                        Console.Write("DNI del lector: ");
                        string d = Console.ReadLine();

                        Console.WriteLine(biblio.PrestarLibro(t, d));
                        break;

                    case "4":
                        biblio.ListarLibros();
                        break;

                    case "5":
                        biblio.ListarLectores();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opcion invalida, intenta de nuevo");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != "0");
        }
    }
}
