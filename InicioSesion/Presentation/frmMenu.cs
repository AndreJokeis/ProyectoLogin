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
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        public frmMenu(string user)
        {
            InitializeComponent();
            lblBienvenido.Text+=user;
        }


        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (frmRegistro registro = new frmRegistro())
            {
                if (registro.ShowDialog() == DialogResult.OK)
                {
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (frmLogin registro = new frmLogin())
            {
                if (registro.ShowDialog() == DialogResult.OK)
                {
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            SQL sql = new SQL();
            dgvTablaUsuarios.DataSource = sql.MostrarUsuarios();
            
            if (dgvTablaUsuarios.Columns.Count > 0)
            {
                dgvTablaUsuarios.Columns["id"].HeaderText = "ID";
                dgvTablaUsuarios.Columns["usuario"].HeaderText = "Usuario";
                dgvTablaUsuarios.Columns["nombre"].HeaderText = "Nombre";
                dgvTablaUsuarios.Columns["apellido"].HeaderText = "Apellidos";
                dgvTablaUsuarios.Columns["telefono"].HeaderText = "Teléfono";
                dgvTablaUsuarios.Columns["correo"].HeaderText = "Correo";
                dgvTablaUsuarios.Columns["fechaNacimiento"].HeaderText = "Fecha de Nacimiento";
                dgvTablaUsuarios.Columns["contrasena"].HeaderText = "Contraseña Hasheada";
            }
            
        }
    }
}
