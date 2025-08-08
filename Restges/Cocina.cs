using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restges
{
    public partial class Cocina : Form
    {
        private bool dragging = false;
        private Point startPoint = new Point(0, 0);
        public Cocina()
        {
            InitializeComponent();
            panelNavBar.MouseDown += PanelNavBar_MouseDown;
            panelNavBar.MouseUp += PanelNavBar_MouseUp;
            panelNavBar.MouseMove += PanelNavBar_MouseMove;
        }

        private void PanelNavBar_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            startPoint = new Point(e.X, e.Y);
        }

        private void PanelNavBar_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void PanelNavBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point p1 = new Point(e.X, e.Y);
                Point p2 = PointToScreen(p1);
                Point p3 = new Point(p2.X - startPoint.X, p2.Y - startPoint.Y);
                Location = p3;
            }
        }

        public void CargarPedidos()
        {
            dataGridView1.Rows.Clear();

            foreach (Pedido pedido in ControlPedidos.ListaPedidos)
            {
                dataGridView1.Rows.Add(pedido.NumMesa, pedido.NumToken, pedido.Platillo, pedido.Especificacion, pedido.Precio);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { }
            public DataGridViewRowCollection PedidosRecibidos { get; set; }

        private void Cocina_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear(); // Limpia el grid por si se abre varias veces

            foreach (Pedido pedido in ControlPedidos.ListaPedidos)
            {
                dataGridView1.Rows.Add(pedido.NumMesa, pedido.NumToken, pedido.Platillo, pedido.Especificacion ,pedido.Precio);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            foreach (Pedido pedido in ControlPedidos.ListaPedidos)
            {
                dataGridView1.Rows.Add(pedido.NumMesa, pedido.NumToken, pedido.Platillo, pedido.Especificacion);
            }
        }

        private void panelNavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

