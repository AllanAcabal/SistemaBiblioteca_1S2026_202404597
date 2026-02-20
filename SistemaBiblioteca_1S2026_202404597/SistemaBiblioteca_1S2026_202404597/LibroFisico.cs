using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaBiblioteca_1S2026_202404597
{
    public class LibroFisico : MaterialBiblioteca
    {
        // Atributo propio (Libro Fisico)
        private int numeroEjemplar;

        // Constructor
        public LibroFisico(string titulo, string autor, int numeroEjemplar)
            : base(titulo, autor)
        {
            this.numeroEjemplar = numeroEjemplar;
        }

        // Getters y Setters
        public int GetNumeroEjemplar() { return numeroEjemplar; }
        public void SetNumeroEjemplar(int valor) { numeroEjemplar = valor; }

        public override bool Prestar()
        {
            if (GetPrestado())
            {
                Console.WriteLine("\n Material no disponible, ya ha sido prestado.");
                return false;
            }
            SetPrestado(true);
            Console.WriteLine("\n  El material se ha prestado correctamente.");
            Console.WriteLine("  Debe devolverlo en 7 días. Sea respondable");
            return true;
        }

        public override bool Devolver()
        {
            if (!GetPrestado())
            {
                Console.WriteLine("\n  El material no se ha prestado");
                return false;
            }
            SetPrestado(false);
            Console.WriteLine("\n  Libro fisico devuelto correctamente, gracias por su responsabilidad.");
            return true;
        }

        // Muestra toda la información del libro físico, incluyendo sus atributos adicionales
        public override void MostrarInformacion()
        {
            Console.WriteLine("---------- LIBRO FISICO ----------");
            Console.WriteLine("Titulo               : " + GetTitulo());
            Console.WriteLine("Autor                : " + GetAutor());
            Console.WriteLine("Codigo único         : " + GetCodigoUnico());
            Console.WriteLine("Numero de ejemplar   : " + numeroEjemplar);
            Console.WriteLine("Max. de préstamo     : 7 dias");
            Console.WriteLine("Estado del préstamo  : " + (GetPrestado() ? "Prestado" : "Disponible"));
        }
    }
}