using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaBiblioteca_1S2026_202404597
{
    public class LibroDigital : MaterialBiblioteca
    {
        // Atributo propio (Libro Digital)
        private double tamanoMB;

        // Constructor
        public LibroDigital(string titulo, string autor, double tamanoMB)
            : base(titulo, autor)
        {
            this.tamanoMB = tamanoMB;
        }

        // Getters y Setters
        public double GetTamanoMB() { return tamanoMB; }
        public void SetTamanoMB(double valor) { tamanoMB = valor; }

        public override bool Prestar()
        {
            if (GetPrestado())
            {
                Console.WriteLine("\n  Material no disponible, ya ha sido prestado.");
                return false;
            }
            SetPrestado(true);
            Console.WriteLine("\n  El material se ha prestado correctamente.");
            Console.WriteLine("  Debe devolverlo en 3 días. Sea responsable");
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
            Console.WriteLine("\n  Libro digital devuelto correctamente, gracias por su responsabilidad.");
            return true;
        }

        // Muestra toda la información del libro digital, incluyendo sus atributos adicionales
        public override void MostrarInformacion()
        {
            Console.WriteLine("---------- LIBRO DIGITAL ----------");
            Console.WriteLine("Titulo               : " + GetTitulo());
            Console.WriteLine("Autor                : " + GetAutor());
            Console.WriteLine("Codigo único         : " + GetCodigoUnico());
            Console.WriteLine("Tamano del archivo   : " + tamanoMB + " MB");
            Console.WriteLine("Max. de prestamo     : 3 dias");
            Console.WriteLine("Estado del préstamo  : " + (GetPrestado() ? "Prestado" : "Disponible"));
        }
    }
}