using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Proyecto_Pasteleria.Repositorio.DAO
{
    public class productoDAO : IProducto
    {
        private readonly string cadena;

        public productoDAO()
        {
            cadena = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build()
                        .GetConnectionString("sql");
        }

        // ✅ Listar todos los productos con categoría
        // ✅ Listar todos los productos con categoría
        public IEnumerable<Producto> getProductos()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_listar_productos", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Producto
                    {
                        idproducto = dr.GetInt32(0),
                        nombre = dr.GetString(1),
                        descripcion = dr.GetString(2),
                        precio = dr.GetDecimal(3),
                        stock = dr.GetInt32(4),
                        imagenUrl = dr.IsDBNull(5) ? null : dr.GetString(5), // NUEVA COLUMNA
                        idcategoria = dr.GetInt32(6),
                        categoria = new Categoria
                        {
                            idcategoria = dr.GetInt32(6),
                            nombre = dr.GetString(7)
                        }
                    });
                }
                dr.Close();
            }
            return lista;
        }

        // ✅ Buscar un producto por ID con categoría
        public Producto? getProductoById(int id)
        {
            Producto? p = null;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_buscar_producto_por_id", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idproducto", id);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    p = new Producto
                    {
                        idproducto = dr.GetInt32(0),
                        nombre = dr.GetString(1),
                        descripcion = dr.GetString(2),
                        precio = dr.GetDecimal(3),
                        stock = dr.GetInt32(4),
                        imagenUrl = dr.IsDBNull(5) ? null : dr.GetString(5), // NUEVA COLUMNA
                        idcategoria = dr.GetInt32(6),
                        categoria = new Categoria
                        {
                            idcategoria = dr.GetInt32(6),
                            nombre = dr.GetString(7)
                        }
                    };
                }
                dr.Close();
            }
            return p;
        }

        // ✅ Insertar producto
        public string addProducto(Producto reg)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_insertar_producto", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", reg.nombre);
                    cmd.Parameters.AddWithValue("@descripcion", reg.descripcion);
                    cmd.Parameters.AddWithValue("@precio", reg.precio);
                    cmd.Parameters.AddWithValue("@stock", reg.stock);
                    cmd.Parameters.AddWithValue("@idcategoria", reg.idcategoria);
                    cmd.Parameters.AddWithValue("@imagenUrl", (object)reg.imagenUrl ?? DBNull.Value); // NUEVO PARÁMETRO

                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"Se insertó {i} producto(s)";
                }
                catch (Exception ex) { mensaje = ex.Message; }
            }
            return mensaje;
        }

        // ✅ Actualizar producto
        public string updateProducto(Producto reg)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_actualizar_producto", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idproducto", reg.idproducto);
                    cmd.Parameters.AddWithValue("@nombre", reg.nombre);
                    cmd.Parameters.AddWithValue("@descripcion", reg.descripcion);
                    cmd.Parameters.AddWithValue("@precio", reg.precio);
                    cmd.Parameters.AddWithValue("@stock", reg.stock);
                    cmd.Parameters.AddWithValue("@idcategoria", reg.idcategoria);
                    cmd.Parameters.AddWithValue("@imagenUrl", (object)reg.imagenUrl ?? DBNull.Value); // NUEVO PARÁMETRO

                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"Se actualizó {i} producto(s)";
                }
                catch (Exception ex) { mensaje = ex.Message; }
            }
            return mensaje;
        }

        // ✅ Eliminar producto
        public string deleteProducto(int id)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_eliminar_producto", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idproducto", id);

                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"Se eliminó {i} producto(s)";
                }
                catch (Exception ex) { mensaje = ex.Message; }
            }
            return mensaje;
        }
        // Proyecto_Pasteleria/Repositorio/DAO/productoDAO.cs (AGREGAR este método)
        public int verificarStock(int idproducto)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT stock FROM Productos WHERE idproducto = @idproducto", cn);
                cmd.Parameters.AddWithValue("@idproducto", idproducto);

                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
        public IEnumerable<Producto> getProductosPorCategoria(int idcategoria)
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_obtener_productos_por_categoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcategoria", idcategoria);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Producto
                    {
                        idproducto = dr.GetInt32(0),
                        nombre = dr.GetString(1),
                        descripcion = dr.GetString(2),
                        precio = dr.GetDecimal(3),
                        stock = dr.GetInt32(4),
                        imagenUrl = dr.IsDBNull(5) ? null : dr.GetString(5),
                        idcategoria = dr.GetInt32(6),
                        categoria = new Categoria
                        {
                            idcategoria = dr.GetInt32(6),
                            nombre = dr.GetString(7)
                        }
                    });
                }
                dr.Close();
            }
            return lista;
        }
    }
}
