using InicioSesion.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InicioSesion.Presentation
{
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (frmMenu menu = new frmMenu())
            {
                if (menu.ShowDialog() == DialogResult.OK)
                {
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            SQL sql = new SQL();

            string usuario = txtUsuario.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellidos = txtApellido.Text;
            string telefono = txtTelefono.Text.Trim();
            DateTime fechaNacimiento = dtpFechaNacimiento.Value;
            string contrasena = txtContrasena.Text.Trim();
            string confirmarContrasena = txtConfirmarContrasena.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) || string.IsNullOrWhiteSpace(contrasena) || string.IsNullOrWhiteSpace(confirmarContrasena) || 
                string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Llene todos los datos correspondientes");
            }
            else
            {
                if (contrasena == confirmarContrasena)
                {
                    if(usuario.Length > 20 || nombre.Length > 20 || apellidos.Length > 20)
                    {
                        MessageBox.Show("El tamaño de usuario, nombre o apellido debe ser de maximo 20 caracteres");
                    }
                    else if(telefono.Length > 10)
                    {
                        MessageBox.Show("El numero de telefono debe tener 10 digitos");
                    }
                    else if (sql.RegistrarUsuario(usuario, nombre, apellidos, telefono, correo, contrasena, fechaNacimiento))
                    {
                        MessageBox.Show("Registro completado exitosamente");

                        this.Hide();

                        using (frmMenu menu = new frmMenu())
                        {
                            if (menu.ShowDialog() == DialogResult.OK)
                            {
                                this.Show();
                                txtApellido.Text = "";
                                txtUsuario.Text = "";
                                txtNombre.Text = "";
                                txtTelefono.Text = "";
                                txtCorreo.Text = "";
                                txtContrasena.Text = "";
                                txtConfirmarContrasena.Text = "";
                            }
                            else
                            {
                                this.Close();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("La contraseña debe ser igual a la confirmación de la misma");
                }
            }
        }
    }
}
