using BibliotecaApp1.Models;
using System;
using System.Collections.Generic;

namespace BibliotecaApp1.Services
{
    internal class Biblioteca
    {
        private List<Libro> libros;
        private List<Lector> lectores;

        public Biblioteca()
        {
            libros = new List<Libro>();
            lectores = new List<Lector>();
        }

        // ================= BUSCAR =================

        private Libro BuscarLibro(string titulo)
        {
            return libros.Find(l => l.Titulo.Equals(titulo));
        }

        private Lector BuscarLector(string dni)
        {
            return lectores.Find(l => l.GetDni().Equals(dni));
        }

        // ================= LIBROS =================

        public bool AgregarLibro(string titulo, string autor, string editorial)
        {
            if (BuscarLibro(titulo) == null)
            {
                libros.Add(new Libro(titulo, autor, editorial));
                return true;
            }
            return false;
        }

        // ================= LECTORES =================

        public bool AltaLector(string nombre, string dni)
        {
            if (BuscarLector(dni) == null)
            {
                lectores.Add(new Lector(nombre, dni));
                return true;
            }
            return false;
        }

        // ================= PRÉSTAMO =================

        public string PrestarLibro(string titulo, string dni)
        {
            Lector lector = BuscarLector(dni);

            if (lector == null)
                return "LECTOR INEXISTENTE";

            if (!lector.PuedePedirLibro())
                return "TOPE DE PRESTAMO ALCAZADO";

            Libro libro = BuscarLibro(titulo);

            if (libro == null)
                return "LIBRO INEXISTENTE";

            // Transferencia
            libros.Remove(libro);
            lector.GetLibrosPrestados().Add(libro);

            return "PRESTAMO EXITOSO";
        }

        // ================= LISTADOS =================

        public void ListarLibros()
        {
            Console.WriteLine("\nLibros disponibles:");
            foreach (var l in libros)
                Console.WriteLine(l);
        }

        public void ListarLectores()
        {
            Console.WriteLine("\nLectores:");
            foreach (var l in lectores)
                Console.WriteLine($"DNI: {l.GetDni()}");
        }

      
    }
}