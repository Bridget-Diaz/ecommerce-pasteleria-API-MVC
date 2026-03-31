using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.Interfaces;

namespace Proyecto_Pasteleria.Repositorio
{
    public class CarritoDAO : ICarrito
    {
        private readonly string _cadena;

        public CarritoDAO(IConfiguration configuration)
        {
            _cadena = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build()
                        .GetConnectionString("sql");
        }


        // 1. Obtener carrito activo de un usuario
        public Carrito? ObtenerCarritoUsuario(string idusuario)
        {
            Carrito? carrito = null;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_obtener_o_crear_carrito", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idusuario", idusuario);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        carrito = new Carrito
                        {
                            idcarrito = Convert.ToInt32(dr["idcarrito"]),
                            idusuario = dr["idusuario"].ToString()!,
                            estado = dr["estado"].ToString()!,
                            fechacreacion = Convert.ToDateTime(dr["fechacreacion"])
                        };
                    }
                }
            }

            // Siempre traer detalles aunque no tenga productos aún
            carrito!.detalles = ObtenerDetallesCarrito(carrito.idcarrito);

            return carrito;
        }




        // 2. Crear nuevo carrito
        public int CrearCarrito(string idusuario)
        {
            int idcarrito = 0;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_crear_carrito", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idusuario", idusuario);

                idcarrito = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return idcarrito;
        }

        // 3. Agregar producto
        public string AgregarProducto(int idcarrito, CarritoDetalle detalle)
        {
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("usp_agregar_producto_carrito", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcarrito", idcarrito);
                cmd.Parameters.AddWithValue("@idproducto", detalle.idproducto);
                cmd.Parameters.AddWithValue("@cantidad", detalle.cantidad);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0 ? "Producto agregado al carrito" : "Error al agregar producto";
            }
        }




        // 4. Actualizar cantidad
        public string ActualizarCantidad(int iddetalle, int cantidad)
        {
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_actualizar_cantidad", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@iddetalle", iddetalle);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0 ? "Cantidad actualizada" : "No se encontró el producto";
            }
        }

        // 5. Eliminar producto
        public string EliminarProducto(int iddetalle)
        {
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_eliminar_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@iddetalle", iddetalle);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0 ? "Producto eliminado" : "No se encontró el producto";
            }
        }

        // 6. Checkout
        public string Checkout(int idcarrito)
        {
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("usp_checkout_carrito", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcarrito", idcarrito);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0 ? "Compra confirmada" : "Error al procesar el carrito";
            }
        }

        // 🔹 Método auxiliar: obtener detalles del carrito
        private List<CarritoDetalle> ObtenerDetallesCarrito(int idcarrito)
        {
            var lista = new List<CarritoDetalle>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT cd.iddetalle, cd.idcarrito, cd.idproducto, cd.cantidad, cd.preciounitario, cd.subtotal,
                   p.nombre, p.descripcion, p.precio, p.imagenUrl, p.stock
            FROM CarritoDetalle cd
            INNER JOIN Productos p ON cd.idproducto = p.idproducto
            WHERE cd.idcarrito = @idcarrito", cn);

                cmd.Parameters.AddWithValue("@idcarrito", idcarrito);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new CarritoDetalle
                        {
                            iddetalle = Convert.ToInt32(dr["iddetalle"]),
                            idcarrito = Convert.ToInt32(dr["idcarrito"]),
                            idproducto = Convert.ToInt32(dr["idproducto"]),
                            cantidad = Convert.ToInt32(dr["cantidad"]),
                            preciounitario = dr["preciounitario"] != DBNull.Value ? Convert.ToDecimal(dr["preciounitario"]) : 0m,
                            subtotal = dr["subtotal"] != DBNull.Value ? Convert.ToDecimal(dr["subtotal"]) : 0m, // 👈 importante
                            producto = new Producto
                            {
                                idproducto = Convert.ToInt32(dr["idproducto"]),
                                nombre = dr["nombre"]?.ToString(),
                                descripcion = dr["descripcion"]?.ToString(),
                                precio = dr["precio"] != DBNull.Value ? Convert.ToDecimal(dr["precio"]) : 0m,
                                imagenUrl = dr["imagenUrl"]?.ToString(),
                                stock = dr["stock"] != DBNull.Value ? Convert.ToInt32(dr["stock"]) : 0
                            }
                        });

                    }
                }
            }

            return lista;
        }


    }
}
