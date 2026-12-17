namespace Proyecto_Final_Menu.V_D
{
    internal class Design
    {
        public static void EscribirCentrado(string texto)
        {
            int anchoConsola = Console.WindowWidth;
            if (texto.Length >= anchoConsola)
            {
                Console.WriteLine(texto);
            }
            else
            {
                int espacios = (anchoConsola - texto.Length) / 2;
                Console.WriteLine(new string(' ', espacios) + texto);
            }
        }
    }
}
