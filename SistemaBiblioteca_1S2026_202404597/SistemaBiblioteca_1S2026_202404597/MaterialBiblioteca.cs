using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaBiblioteca_1S2026_202404597
{
    public abstract class MaterialBiblioteca
    {
        // Atributos privados (Encapsulamiento)
        private string titulo;
        private string autor;
        private string codigoUnico;
        private bool prestado;

        // Constructor
        public MaterialBiblioteca(string titulo, string autor)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.codigoUnico = GenerarCodigo();
            this.prestado = false;
        }

        // Getters y Setters (Encapsulamiento)
        public string GetTitulo() { return titulo; }
        public string GetAutor() { return autor; }
        public string GetCodigoUnico() { return codigoUnico; }
        public bool GetPrestado() { return prestado; }

        public void SetTitulo(string titulo)
        {
            if (titulo != "")
                this.titulo = titulo;
        }
        public void SetAutor(string autor)
        {
            if (autor != "")
                this.autor = autor;
        }
        public void SetPrestado(bool prestado)
        {
            this.prestado = prestado;
        }

        // Genera códigos únicos alfanuméricos de 8 caracteres para cada material
        private string GenerarCodigo()
        {
            string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            string codigo = "";
            for (int i = 0; i < 8; i++)
                codigo += caracteres[random.Next(caracteres.Length)];
            return codigo;
        }

        // Si hay material disponible, lo presta
        public virtual bool Prestar()
        {
            if (prestado)
            {
                Console.WriteLine("\n  '" + titulo + "' ya se encuentra prestado.");
                return false;
            }
            prestado = true;
            return true;
        }

        // Si se prestó un material, lo devuelve
        public virtual bool Devolver()
        {
            if (!prestado)
            {
                Console.WriteLine("\n  '" + titulo + "' no estaba prestado.");
                return false;
            }
            prestado = false;
            return true;
        }

        // Método abstracto (Polimorfismo)
        public abstract void MostrarInformacion();

        protected void MostrarInfoBase()
        {
            Console.WriteLine("  Código único        : " + codigoUnico);
            Console.WriteLine("  Título              : " + titulo);
            Console.WriteLine("  Autor               : " + autor);
            Console.WriteLine("  Estado del préstamo : " + (prestado ? "Prestado" : "Disponible"));
        }
    }
}