using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Proyecto_Pasteleria.Repositorio.DAO
{
    public class categoriaDAO : ICategoria
    {
        private readonly string cadena;

        public categoriaDAO()
        {
            cadena = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build()
                        .GetConnectionString("sql");
        }

        public string addCategoria(Categoria reg)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_insertar_categoria", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", reg.nombre);

                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"Se registró {i} categoría(s)";
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                }
            }
            return mensaje;
        }

        public string deleteCategoria(int id)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_eliminar_categoria", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idcategoria", id);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    mensaje = "Categoría eliminada correctamente";
                }
                catch (Exception ex)
                {
                    mensaje = "Error: " + ex.Message;
                }
            }
            return mensaje;
        }

        public Categoria getCategoriaById(int id)
        {
            Categoria c = null;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_buscar_categoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcategoria", id);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    c = new Categoria
                    {
                        idcategoria = dr.GetInt32(0),
                        nombre = dr.GetString(1)
                    };
                }
                dr.Close();
            }
            return c;
        }

        public IEnumerable<Categoria> getCategorias()
        {
            List<Categoria> lista = new List<Categoria>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_listar_categoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Categoria
                    {
                        idcategoria = dr.GetInt32(0),
                        nombre = dr.GetString(1)
                    });
                }
                dr.Close();
            }
            return lista;
        }

        public string updateCategoria(Categoria reg)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_actualizar_categoria", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idcategoria", reg.idcategoria);
                    cmd.Parameters.AddWithValue("@nombre", reg.nombre);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    mensaje = "Categoría actualizada correctamente";
                }
                catch (Exception ex)
                {
                    mensaje = "Error: " + ex.Message;
                }
            }
            return mensaje;
        }
    }
}