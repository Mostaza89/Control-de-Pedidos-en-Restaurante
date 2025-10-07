using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Control_de_Pedidos_en_Restaurante.Clases.ClasePlatillo;

namespace Control_de_Pedidos_en_Restaurante.Clases
{
    internal class Clasepedidos
    {
        public class Pedido
        {
            public int Numero { get; set; }
            public string Mesero { get; set; }
            public List<Platillo> Platillos { get; set; } = new List<Platillo>();
            public DateTime Fecha { get; set; } = DateTime.Now;

            public decimal Subtotal() => Platillos.Sum(p => p.Precio);
            public decimal IVA() => Subtotal() * 0.16m;
            public decimal Total() => Subtotal() + IVA();

            public override string ToString()
            {
                return $"Pedido #{Numero} - Mesero: {Mesero} - Total: ${Total():0.00}";
            }
        }

    }
}
