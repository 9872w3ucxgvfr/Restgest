namespace Restges
{
    public class Pedido
    {
        public int NumMesa { get; set; }
        public int NumToken { get; set; }
        public string Platillo { get; set; }
        public string Especificacion { get; set; }
        public string Precio { get; set; }

        public Pedido(int mesa, int token, string platillo, string especificacion, string precio)
        {
            NumMesa = mesa;
            NumToken = token;
            Platillo = platillo;
            Especificacion = especificacion;
            Precio = precio;
        }
    }
}
