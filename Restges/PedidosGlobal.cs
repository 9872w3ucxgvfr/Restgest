using System.Collections.Generic;

public class Pedido
{
    public string Token { get; set; }
    public string Platillo { get; set; }
    public string Especificacion { get; set; }
    public string PrecioPlatillo { get; set; }
}

public static class PedidosGlobal
{
    public static List<Pedido> ListaPedidos = new List<Pedido>();
}
