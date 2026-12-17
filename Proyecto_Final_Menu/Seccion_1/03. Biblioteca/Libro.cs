using System;
using System.Collections.Generic;
namespace Proyecto_Final_Menu.Biblioteca
{
    internal class Libro
    {
        private string titulo;
        private string autor;
        private bool disponible;

        public Libro(string titulo, string autor)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.disponible = true; // Por defecto inicia disponible
        }

        public string GetTitulo() { return titulo; }
        public void SetTitulo(string titulo) { this.titulo = titulo; }
        public string GetAutor() { return autor; }
        public void SetAutor(string autor) { this.autor = autor; }
        public bool IsDisponible() { return disponible; }
        public void SetDisponible(bool disponible) { this.disponible = disponible; }

        public string GetInfo()
        {
            string estado = disponible ? "Disponible" : "Prestado";
            return $"Libro: '{titulo}' | Autor: {autor} | Estado: {estado}";
        }

    }
}
