using System.Collections.Generic;

namespace BibliotecaApp1.Models
{
        internal class Lector
        {
            private string nombre;
            private string dni;
            private List<Libro> librosPrestados;

            public Lector(string nombre, string dni)
            {
                this.nombre = nombre;
                this.dni = dni;
                librosPrestados = new List<Libro>();
            }

            public string GetDni()
            {
                return dni;
            }

            public List<Libro> GetLibrosPrestados()
            {
                return librosPrestados;
            }

            public bool PuedePedirLibro()
            {
                return librosPrestados.Count < 3;
            }
        }
    }