using System;
using BibliotecaApp1.Services;
using System.Collections.Generic;
using System.Text;


namespace BibliotecaApp1.Models
{
    internal class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Editorial { get; set; }

        public Libro(string titulo, string autor, string editorial)
        {
            Titulo = titulo;
            Autor = autor;
            Editorial = editorial;
        }

        public override string ToString()
        {
            return $"{Titulo} - {Autor}";
        }
    }
}