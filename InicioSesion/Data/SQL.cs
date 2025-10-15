using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InicioSesion.Data
{
    internal class SQL
    {
        
        private readonly string ConnectionString = "Server=localhost;Database=login;Uid=root;Pwd=root;";
        private readonly string login = "select * from users where usuario=@usuario and contrasena=SHA2(@contrasena, 256);";
        private readonly string mostrarTodo = "select * from users;";
        private readonly string agregar = "insert into users (usuario, nombre, apellidos, telefono, correo, contrasena, fechaNacimiento) " +
            "values (@usuario, @nombre, @apellidos, @telefono, @correo, SHA2(@contrasena, 256), @fechaNacimiento);";

        public Usuario InicioSesion(string usuario, string contrasena)
        {
            Usuario user = new Usuario();

            using(MySqlConnection connection = new MySqlConnection(ConnectionString))
            {
                try
                {
                    connection.Open();

                    MySqlCommand command = new MySqlCommand(login, connection);
                    command.Parameters.AddWithValue("@usuario", usuario);
                    command.Parameters.AddWithValue("@contrasena", contrasena);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                user.id = reader.GetInt32("idUsuario");
                                user.usuario = reader.GetString("usuario");
                                user.nombre = reader.GetString("nombre");
                                user.apellido = reader.GetString("apellidos");
                                user.correo = reader.GetString("correo");
                                user.contrasena = reader.GetString("contrasena");
                                user.fechaNacimiento = reader.GetDateTime("fechaNacimiento");
                            }
                        }

                    }
                } 
                
                catch(Exception e)
                {
                    MessageBox.Show("Ocurrió un error al iniciar sesion");
                }
            }
            
            return user;

        }

        public bool RegistrarUsuario(string usuario, string nombre, string apellidos, string telefono, string correo, string contrasena, DateTime fechaNacimiento)
        {
            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(agregar, connection))
                {
                    command.Parameters.Add("@usuario", MySqlDbType.VarChar).Value = usuario;
                    command.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = nombre;
                    command.Parameters.Add("@apellidos", MySqlDbType.VarChar).Value = apellidos;
                    command.Parameters.Add("@telefono", MySqlDbType.VarChar).Value = telefono;
                    command.Parameters.Add("@correo", MySqlDbType.VarChar).Value = correo;
                    command.Parameters.Add("@contrasena", MySqlDbType.VarChar).Value = contrasena;
                    command.Parameters.Add("@fechaNacimiento", MySqlDbType.DateTime).Value = fechaNacimiento;

                    try
                    {
                        int filasAfectadas = command.ExecuteNonQuery();

                        return filasAfectadas > 0;
                    }
                    catch (MySqlException ex)
                    {

                        if (ex.Number == 1062)
                        {
                            MessageBox.Show("El usuario ya existe, agregue otro usuario");
                        }
                        else
                        {
                            MessageBox.Show("Error al registrar el usuario!: " + ex);
                        }
                    }
                }

                return false;
            }
        }

        public List<Usuario> MostrarUsuarios()
        {
            List<Usuario> Lista = new List<Usuario> ();

            using (MySqlConnection connection = new MySqlConnection(ConnectionString))
            {
                connection.Open();
                
                using (MySqlCommand command = new MySqlCommand(mostrarTodo, connection))
                {
                    command.CommandType = CommandType.Text;
                    command.CommandText = mostrarTodo;

                    DataTable resultado;

                    using (MySqlDataReader lector = command.ExecuteReader())
                    using (DataTable tabla = new DataTable())
                    {
                        tabla.Load(lector);
                        resultado = tabla;

                    }

                    if (resultado.Rows.Count == 0)
                    {
                        return new List<Usuario>();
                    }

                    foreach (DataRow fila in resultado.Rows)
                    {
                        Usuario user = new Usuario();

                        user.id = Convert.ToInt32(fila["idUsuario"].ToString());
                        user.usuario = fila["usuario"].ToString();
                        user.nombre = fila["nombre"].ToString();
                        user.apellido = fila["apellidos"].ToString();
                        user.telefono = fila["telefono"].ToString();
                        user.correo = fila["correo"].ToString();
                        user.fechaNacimiento = Convert.ToDateTime(fila["fechaNacimiento"]);
                        user.contrasena = fila["contrasena"].ToString();
                        Lista.Add(user);
                    }
                }

                return Lista;
            }
        }
        
    }
}
