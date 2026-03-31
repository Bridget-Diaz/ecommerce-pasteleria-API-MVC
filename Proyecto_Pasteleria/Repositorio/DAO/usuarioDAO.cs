using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Proyecto_Pasteleria.Repositorio.DAO
{
    public class usuarioDAO : IUsuario
    {
        private readonly string cadena;

        public usuarioDAO()
        {
            cadena = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build()
                        .GetConnectionString("sql");
        }

        public string registro(Usuario reg)
        {
            string mensaje = "";
            reg.rol = "Cliente";
            reg.idusuario = "CLI" + new Random().Next(100, 999);
            reg.activo = true; // ✅ Asegurar que nuevo usuario esté activo

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_insertar_usuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idusuario", reg.idusuario);
                    cmd.Parameters.AddWithValue("@nombre", reg.nombre);
                    cmd.Parameters.AddWithValue("@apellido", reg.apellido);
                    cmd.Parameters.AddWithValue("@email", reg.email);
                    cmd.Parameters.AddWithValue("@password", reg.password);
                    cmd.Parameters.AddWithValue("@rol", reg.rol);

                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"Se registró {i} usuario(s)";
                }
                catch (Exception ex) { mensaje = ex.Message; }
            }
            return mensaje;
        }

        public Usuario login(string email, string password)
        {
            Usuario u = null;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_login_usuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    u = new Usuario
                    {
                        idusuario = dr.GetString(0),
                        nombre = dr.GetString(1),
                        apellido = dr.GetString(2),
                        email = dr.GetString(3),
                        rol = dr.GetString(5)
                    };
                }
                dr.Close();
            }
            return u;
        }

        public IEnumerable<Usuario> getUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_listar_usuarios", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Usuario
                    {
                        idusuario = dr.GetString(0),
                        nombre = dr.GetString(1),
                        apellido = dr.GetString(2),
                        email = dr.GetString(3),
                        rol = dr.GetString(4),
                        activo = dr.GetBoolean(5) // ✅ NUEVO CAMPO
                    });
                }
                dr.Close();
            }
            return lista;
        }

        public string DesactivarUsuario(string idusuario)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_desactivar_usuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    mensaje = "Usuario desactivado correctamente";
                }
                catch (Exception ex) { mensaje = "Error: " + ex.Message; }
            }
            return mensaje;
        }

        // ✅ NUEVO: Activar usuario
        public string ActivarUsuario(string idusuario)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_activar_usuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    mensaje = "Usuario activado correctamente";
                }
                catch (Exception ex) { mensaje = "Error: " + ex.Message; }
            }
            return mensaje;
        }


    }
}
