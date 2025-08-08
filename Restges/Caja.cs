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
    public partial class Caja : Form
    {
        private bool dragging = false;
        private Point startPoint = new Point(0, 0);
        public Caja()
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

        private void Caja_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            foreach (Pedido pedido in ControlPedidos.ListaPedidos)
            {
                dataGridView1.Rows.Add(pedido.NumMesa, pedido.NumToken, pedido.Platillo, pedido.Especificacion, pedido.Precio);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

     
        {
            decimal total = 0;

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (!fila.IsNewRow && fila.Cells[4].Value != null)
                {
                    string valorCelda = fila.Cells[4].Value.ToString();

                    // Separar usando el signo '-' y luego '$'
                    string[] partes = valorCelda.Split('-');

                    if (partes.Length > 1)
                    {
                        string partePrecio = partes[1].Replace("$", "").Trim();

                        if (decimal.TryParse(partePrecio, out decimal precio))
                        {
                            total += precio;
                        }
                    }
                }
            }

            txtTotal.Text = total.ToString("0.00");
        }

    }







        private void button2_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTotal.Text, out decimal total) &&
           decimal.TryParse(txtMontoRecibido.Text, out decimal montoRecibido))
            {
                decimal cambio = montoRecibido - total;
                txtCambio.Text = cambio.ToString("0.00");
            }
            else
            {
                MessageBox.Show("Por favor, asegúrate de que el total y el monto recibido sean válidos.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelNavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

