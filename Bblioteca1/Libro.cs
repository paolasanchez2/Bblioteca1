using System;

namespace Bblioteca1
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Fecha { get; set; }

        public Libro(string t, string a, string f)
        {
            Titulo = t; Autor = a; Fecha = f;
        }

        public string ObtenerResumen()
        {
            return $"{Titulo} - {Autor} ({Fecha})";
        }
    }
}