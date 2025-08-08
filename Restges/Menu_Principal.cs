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
    public partial class Menu_Principal : Form
    {
        private bool dragging = false;
        private Point startPoint = new Point(0, 0);
        public Menu_Principal()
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

        private void button1_Click(object sender, EventArgs e)
        {
            Tomar_Pedido tp = new Tomar_Pedido();
            tp.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Caja c = new Caja();
            c.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cocina c = new Cocina();
            c.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
