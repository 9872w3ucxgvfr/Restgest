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
    public partial class Tomar_Pedido : Form
    {
        private bool dragging = false;
        private Point startPoint = new Point(0, 0);
        int tokenCounter = 1;
        List<Pedido>listaPedidos = new List<Pedido>();
        public Tomar_Pedido()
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

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                int numMesa = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value); // Asegúrate que esta columna es NumMesa
                int numToken = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value); // Y esta es NumToken

                // Eliminar de la lista global
                ControlPedidos.ListaPedidos.RemoveAll(p => p.NumMesa == numMesa && p.NumToken == numToken);

                // Eliminar visualmente del DataGridView actual
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);

                // Actualizar los otros formularios
                ActualizarVistas();
            }

        }

        private void ActualizarVistas()
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is Caja cajaForm)
                {
                    cajaForm.CargarPedidos();
                }
                else if (form is Cocina cocinaForm)
                {
                    cocinaForm.CargarPedidos();
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMesa.Text) || cmbPlatillo.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            int numMesa = int.Parse(txtMesa.Text);
            int numToken = tokenCounter++;
            string platillo = cmbPlatillo.SelectedItem.ToString();
            string precio = cmbPrecio.SelectedItem.ToString();
            string especificacion = txtEspecificacion.Text;

            // Crear objeto pedido
            Pedido nuevoPedido = new Pedido(numMesa, numToken, platillo, especificacion,precio);

            // Agregar al DataGridView local
            dataGridView1.Rows.Add(nuevoPedido.NumMesa, nuevoPedido.NumToken, nuevoPedido.Platillo, nuevoPedido.Especificacion, nuevoPedido.Precio);

            // Agregar a la lista compartida
            ControlPedidos.ListaPedidos.Add(nuevoPedido);

            // Limpiar campos
            txtMesa.Clear();
            txtEspecificacion.Clear();
            cmbPlatillo.SelectedIndex = -1;
        }

        private void Tomar_Pedido_Load(object sender, EventArgs e)
        {
            Cocina frmCocina = new Cocina();
            frmCocina.PedidosRecibidos = dataGridView1.Rows; // Pasa las filas directamente
            frmCocina.Show();

        }

        private void panelNavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
