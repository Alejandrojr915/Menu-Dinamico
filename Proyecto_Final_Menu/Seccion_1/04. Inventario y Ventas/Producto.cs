using System;



namespace Proyecto_Final_Menu._4._Inventario_y_Ventas
{
    internal class Producto
    {
        private string nombre;
        private double precio;
        private int stock;

        public Producto(string nombre, double precio, int stock)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.stock = stock;
        }

        // Getters y Setters
        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }
        public double GetPrecio() { return precio; }
        public void SetPrecio(double precio) { this.precio = precio; }
        public int GetStock() { return stock; }
        public void SetStock(int stock) { this.stock = stock; }

      
        public void ReducirStock(int cantidad)
        {
            this.stock -= cantidad;
        }

        public string GetInfo()
        {
            return $"Producto: {nombre} | Precio: ${precio:F2} | Stock Disponible: {stock}";
        }
    }
}
