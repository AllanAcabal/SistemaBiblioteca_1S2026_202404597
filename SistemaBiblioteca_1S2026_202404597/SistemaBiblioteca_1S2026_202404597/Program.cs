using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaBiblioteca_1S2026_202404597
{
    class Program
    {
        // Toma los materiales registrados y los almacena en una lista para su gestion
        static List<MaterialBiblioteca> materiales = new List<MaterialBiblioteca>();

        static void Main(string[] args)
        {
            Console.Title = "Sistema Biblioteca";
            int opcion;

            do
            {
                Console.WriteLine("\n----- SISTEMA DE BIBLIOTECA -----");
                Console.WriteLine("1. Registrar - Libro Fisico");
                Console.WriteLine("2. Registrar - Libro Digital");
                Console.WriteLine("3. Gestión de Materiales");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: RegistrarLibroFisico(); break;
                    case 2: RegistrarLibroDigital(); break;
                    case 3: GestionarMateriales(); break;
                    case 4: Console.WriteLine("Saliendo del programa, ten un feliz día"); break;
                    default: Console.WriteLine("Opcion no valida. Intente de nuevo"); break;
                }

            } while (opcion != 4);
        }

        // Forma en la cual se registra un libro fisico
        static void RegistrarLibroFisico()
        {
            Console.Write("Ingresa el titulo: ");
            string titulo = Console.ReadLine();

            Console.Write("Ingresa el autor: ");
            string autor = Console.ReadLine();

            Console.Write("Ingresa el numero de ejemplar: ");
            int ejemplar = int.Parse(Console.ReadLine());

            LibroFisico libro = new LibroFisico(titulo, autor, ejemplar);
            materiales.Add(libro);
            Console.WriteLine("El libro fisico se ha registrado y su código único es: " + libro.GetCodigoUnico());
        }

        // Forma en la cual se registra un libro digital
        static void RegistrarLibroDigital()
        {
            Console.Write("Ingresa el titulo: ");
            string titulo = Console.ReadLine();

            Console.Write("Ingresa el autor: ");
            string autor = Console.ReadLine();

            Console.Write("Ingresa el tamano en Megabyte (MB): ");
            double tamano = double.Parse(Console.ReadLine());

            LibroDigital libro = new LibroDigital(titulo, autor, tamano);
            materiales.Add(libro);
            Console.WriteLine("El libro digital se ha registrado y su código único es: " + libro.GetCodigoUnico());
        }

        // Metodo para gestionar materiales registrados
        static void GestionarMateriales()
        {
            if (materiales.Count == 0)
            {
                Console.WriteLine("No hay materiales registrados.");
                return;
            }

            Console.WriteLine("\n----- MATERIALES REGISTRADOS -----");

            Console.WriteLine("\n-- Libros Fisicos --");
            bool hayFisicos = false;
            int contadorFisico = 1;
            for (int i = 0; i < materiales.Count; i++)
            {
                if (materiales[i] is LibroFisico)
                {
                    string estado = materiales[i].GetPrestado() ? "Prestado" : "Disponible";
                    Console.WriteLine(contadorFisico + ". " + materiales[i].GetTitulo() + " - " + materiales[i].GetCodigoUnico() + " - " + estado);
                    contadorFisico++;
                    hayFisicos = true;
                }
            }
            if (!hayFisicos) Console.WriteLine("No hay libros fisicos registrados.");

            Console.WriteLine("\n-- Libros Digitales --");
            bool hayDigitales = false;
            int contadorDigital = 1;
            for (int i = 0; i < materiales.Count; i++)
            {
                if (materiales[i] is LibroDigital)
                {
                    string estado = materiales[i].GetPrestado() ? "Prestado" : "Disponible";
                    Console.WriteLine(contadorDigital + ". " + materiales[i].GetTitulo() + " - " + materiales[i].GetCodigoUnico() + " - " + estado);
                    contadorDigital++;
                    hayDigitales = true;
                }
            }
            if (!hayDigitales) Console.WriteLine("No hay libros digitales registrados.");

            Console.WriteLine("\nTipo de material a gestionar:");
            Console.WriteLine("1. Libro Fisico");
            Console.WriteLine("2. Libro Digital");
            Console.Write("Elige el tipo: ");
            int tipo = int.Parse(Console.ReadLine());

            if (tipo != 1 && tipo != 2)
            {
                Console.WriteLine("Opcion no valida.");
                return;
            }

            List<MaterialBiblioteca> filtrados = new List<MaterialBiblioteca>();
            for (int i = 0; i < materiales.Count; i++)
            {
                if (tipo == 1 && materiales[i] is LibroFisico)
                    filtrados.Add(materiales[i]);
                else if (tipo == 2 && materiales[i] is LibroDigital)
                    filtrados.Add(materiales[i]);
            }

            if (filtrados.Count == 0)
            {
                Console.WriteLine("No hay materiales de ese tipo registrados.");
                return;
            }

            Console.Write("Elige el numero del material: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            if (indice < 0 || indice >= filtrados.Count)
            {
                Console.WriteLine("Opcion no valida.");
                return;
            }

            MaterialBiblioteca material = filtrados[indice];

            Console.WriteLine("\n1. Prestar");
            Console.WriteLine("2. Devolver");
            Console.WriteLine("3. Ver informacion");
            Console.Write("Elige una opcion: ");
            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: material.Prestar(); break;
                case 2: material.Devolver(); break;
                case 3: material.MostrarInformacion(); break;
                default: Console.WriteLine("Opcion no valida."); break;
            }
        }
    }
}