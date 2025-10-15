using InicioSesion.Data;
using InicioSesion.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InicioSesion
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnInicioSesion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContrasena.Text) || string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingrese un usuario y contraseña válidos");
            }
            else
            {
                SQL sql = new SQL();

                Usuario user = sql.InicioSesion(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

                

                if (user.usuario != null)
                {
                    this.Hide();

                    using (frmMenu menu = new frmMenu(user.usuario))
                    {
                        if(menu.ShowDialog() == DialogResult.OK)
                        {
                            this.Show();
                            txtUsuario.Text = "";
                            txtContrasena.Text = "";
                        }
                        else
                        {
                            this.Close();
                        }
                    }

                }
                else
                {
                    MessageBox.Show("Usuario y/o contraseña incorrectos");
                }
            }
        }
    }
}
