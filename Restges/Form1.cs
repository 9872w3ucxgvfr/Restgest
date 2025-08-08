using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;

namespace Restges
{
    public partial class Form1 : Form
    {
        private bool dragging = false;
        private Point startPoint = new Point(0, 0);

        // Diccionario con usuarios permitidos
        private Dictionary<string, string> usuariosValidos = new Dictionary<string, string>
        {
            { "admin1@restgest.com.mx", "admin1" },
            { "admin2@restgest.com.mx", "admin2" },
            { "admin3@restgest.com.mx", "admin3" }
        };

        public Form1()
        {
            InitializeComponent();
            txtContraseña.PasswordChar = '*';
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

        // Link para recuperar cuenta (Google)
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://accounts.google.com/signin/v2/usernamerecovery?flowName=GlifWebSignIn&flowEntry=ServiceLogin");
        }

        // Link para recuperar contraseña personalizada
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://myaccount.google.com/signinoptions/password?rapt=AEjHL4OhKeUtBVtheKSSrC5AioMalQycM5eYY3NRHSe5z0KJ-vBufMSK0GnSF-jBXLrtyqJsK6SbUUmh4qxZIfxMOL3zJBJbVAG5EyywCXa0cbZdCPwzbSU",
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el navegador: " + ex.Message);
            }
        }

        

        // Botón de Salir
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        


        // Mostrar / ocultar contraseña
        private void Mostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtContraseña.PasswordChar = Mostrar.Checked ? '\0' : '*';
        }

        private void Recuperar_contraseña_personalizada_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://myaccount.google.com/signinoptions/password?rapt=AEjHL4OhKeUtBVtheKSSrC5AioMalQycM5eYY3NRHSe5z0KJ-vBufMSK0GnSF-jBXLrtyqJsK6SbUUmh4qxZIfxMOL3zJBJbVAG5EyywCXa0cbZdCPwzbSU",
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el navegador: " + ex.Message);
            }
        }

        private void panelNavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        
        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contraseña = txtContraseña.Text;

            // Validar dominio
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contraseña))
            {
                MessageBox.Show("Por favor ingresa tu correo y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!correo.ToLower().EndsWith("@restgest.com.mx"))
            {
                MessageBox.Show("Solo se permiten correos del dominio @restgest.com.mx", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usuariosValidos.TryGetValue(correo, out string contraseñaValida) && contraseña == contraseñaValida)
            {
                Menu_Principal mp = new Menu_Principal();
                mp.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Correo o contraseña incorrectos.", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
