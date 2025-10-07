using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Control_de_Pedidos_en_Restaurante.Clases.Clasepedidos;
using static Control_de_Pedidos_en_Restaurante.Clases.ClasePlatillo;

namespace Control_de_Pedidos_en_Restaurante
{
    public partial class Form1 : Form
    {

        List<Platillo> menu = new List<Platillo>
        {
            new Platillo { Nombre = "Tacos", Precio = 60 },
            new Platillo { Nombre = "Enchiladas", Precio = 80 },
            new Platillo { Nombre = "Pozole", Precio = 90 },
            new Platillo { Nombre = "Agua Fresca", Precio = 25 }
        };
        List<string> meseros = new List<string> { "Juan", "Luis", "Ana", "Maria" };
        Pedido pedidoActual = new Pedido();
        List<Pedido> pedidosCerrados = new List<Pedido>();

        public Form1()
        {
            InitializeComponent();

            comboBoxmesero.DataSource = meseros;
            listBoxplatillosdisponibles.SelectionMode = SelectionMode.MultiExtended;
            listBoxplatillosdisponibles.DataSource = menu.ToList();
            listBoxpedidoactual.SelectionMode = SelectionMode.MultiExtended;
            ActualizaPedido();

        }

        private void textBoxMesero_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPedido_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBoxplatillosdisponibles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void ActualizaPedido()
        {
            listBoxpedidoactual.DataSource = null;
            listBoxpedidoactual.DataSource = pedidoActual.Platillos.ToList();
            textBox1.Text = pedidoActual.Subtotal().ToString("0.00");
            textBoxIVA.Text = pedidoActual.IVA().ToString("0.00");
            textBoxTotal.Text = pedidoActual.Total().ToString("0.00");
        }

        private void buttonagregar_Click(object sender, EventArgs e)
        {
            if (pedidoActual == null) return;
            foreach (Platillo p in listBoxplatillosdisponibles.SelectedItems)
            {
                pedidoActual.Platillos.Add(p);
            }
            ActualizaPedido();
        }

        private void buttonQuitar_Click(object sender, EventArgs e)
        {
            if (pedidoActual == null) return;
            foreach (Platillo p in listBoxpedidoactual.SelectedItems.Cast<Platillo>().ToList())
            {
                pedidoActual.Platillos.Remove(p);
            }
            ActualizaPedido();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxIVA_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonCerrarpedidoGenerarcuenta_Click(object sender, EventArgs e)
        {
            if (pedidoActual.Platillos.Count == 0)
            {
                MessageBox.Show("No puedes cerrar un pedido sin platillos.");
                return;
            }

            if (int.TryParse(textBoxPedido.Text, out int numPedido))
            {
                pedidoActual.Numero = numPedido;
            }
            else
            {
                MessageBox.Show("Ingresa un número de pedido válido.");
                return;
            }

            if (pedidosCerrados.Any(p => p.Numero == pedidoActual.Numero))
            {
                MessageBox.Show("Ya existe un pedido con ese número.");
                return;
            }

            pedidoActual.Mesero = comboBoxmesero.SelectedItem?.ToString() ?? "Sin asignar";
            pedidoActual.Fecha = DateTime.Now; 

            pedidosCerrados.Add(pedidoActual);

            listBoxCuentas.DataSource = null;
            listBoxCuentas.DataSource = pedidosCerrados.Select(p => p.ToString()).ToList();

            MessageBox.Show(
                $"Pedido #{pedidoActual.Numero}\nMesero: {pedidoActual.Mesero}\nFecha: {pedidoActual.Fecha}\n" +
                "Platillos:\n" +
                string.Join("\n", pedidoActual.Platillos.Select(p => $"- {p.Nombre} (${p.Precio:0.00})")) +
                $"\n\nSubtotal: ${pedidoActual.Subtotal():0.00}\nIVA: ${pedidoActual.IVA():0.00}\nTotal: ${pedidoActual.Total():0.00}",
                "Cuenta Generada");

            pedidoActual = new Pedido();
            ActualizaPedido();
            textBoxPedido.Clear();
        }

        private void listBoxCuentas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBoxpedidoactual_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxmesero_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonReportes_Click(object sender, EventArgs e)
        {
            if (pedidosCerrados.Count == 0)
            {
                MessageBox.Show("No hay pedidos cerrados aún.", "Reporte de Ventas");
                return;
            }

            decimal totalVentas = pedidosCerrados.Sum(p => p.Total());
            int totalPedidos = pedidosCerrados.Count;
            var pedidosPorMesero = pedidosCerrados
                .GroupBy(p => p.Mesero)
                .Select(g => $"{g.Key}: {g.Count()} pedidos, ${g.Sum(x => x.Total()):0.00}")
                .ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== REPORTE DE VENTAS ===");
            sb.AppendLine($"Total de ventas: ${totalVentas:0.00}");
            sb.AppendLine($"Total de pedidos cerrados: {totalPedidos}");
            sb.AppendLine();
            sb.AppendLine("Pedidos por mesero:");
            sb.AppendLine(string.Join("\n", pedidosPorMesero));
            MessageBox.Show(sb.ToString(), "Reporte de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void uttonEliminarCuenta_Click(object sender, EventArgs e)
        {
            int idx = listBoxCuentas.SelectedIndex;
            if (idx >= 0)
            {
                pedidosCerrados.RemoveAt(idx);
                listBoxCuentas.DataSource = null;
                listBoxCuentas.DataSource = pedidosCerrados.Select(p => p.ToString()).ToList();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
