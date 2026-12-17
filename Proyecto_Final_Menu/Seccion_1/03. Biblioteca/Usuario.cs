using System;
using System.Collections.Generic;


namespace Proyecto_Final_Menu.Biblioteca
{
    internal class Usuario
    {

        private string nombre;
        private string matricula;

        public Usuario(string nombre, string matricula)
        {
            this.nombre = nombre;
            this.matricula = matricula;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }
        public string GetMatricula() { return matricula; }
        public void SetMatricula(string matricula) { this.matricula = matricula; }



    }
}
