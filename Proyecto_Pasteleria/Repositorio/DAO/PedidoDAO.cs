using System.Data;
using Microsoft.Data.SqlClient;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.Interfaces;

namespace Proyecto_Pasteleria.Repositorio
{
    public class PedidoDAO : IPedido
    {
        private readonly string _cadena;

        public PedidoDAO(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("sql");
        }

        public PedidoDAO()
        {
        }

        public int FinalizarPedido(FinalizarPedidoViewModel model)
        {
            int nuevoIdPedido = 0;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                SqlCommand cmd = new SqlCommand("usp_finalizar_pedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idusuario", model.idusuario);
                cmd.Parameters.AddWithValue("@nombreCliente", model.nombreCliente);
                cmd.Parameters.AddWithValue("@email", model.email);
                cmd.Parameters.AddWithValue("@telefono", model.telefono);
                cmd.Parameters.AddWithValue("@direccion", model.direccion);
                cmd.Parameters.AddWithValue("@distrito", model.distrito);
                cmd.Parameters.AddWithValue("@ciudad", model.ciudad);
                cmd.Parameters.AddWithValue("@metodoPago", model.metodoPago);
                cmd.Parameters.AddWithValue("@notas", model.notas ?? "");

                cn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                    nuevoIdPedido = Convert.ToInt32(result);
            }

            return nuevoIdPedido;
        }

        public Pedido? ObtenerPedido(int idpedido)
        {
            Pedido? pedido = null;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();

                // 1️⃣ Obtener datos del pedido
                SqlCommand cmd = new SqlCommand("SELECT * FROM Pedido WHERE idpedido = @idpedido", cn);
                cmd.Parameters.AddWithValue("@idpedido", idpedido);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        pedido = new Pedido
                        {
                            idpedido = Convert.ToInt32(dr["idpedido"]),
                            idusuario = dr["idusuario"].ToString()!,
                            idcarrito = Convert.ToInt32(dr["idcarrito"]),
                            total = Convert.ToDecimal(dr["total"]),
                            estado = dr["estado"].ToString()!,
                            fecha = Convert.ToDateTime(dr["fecha"]),
                            detalles = new List<PedidoDetalle>() // Inicializamos la lista vacía
                        };
                    }
                }

                if (pedido == null)
                    return null;

                // 2️⃣ Obtener detalles del pedido con imagen
                SqlCommand cmdDetalle = new SqlCommand(@"
            SELECT pd.*, p.nombre, p.imagenUrl 
            FROM PedidoDetalle pd
            INNER JOIN dbo.Productos p ON pd.idproducto = p.idproducto
            WHERE pd.idpedido = @idpedido", cn);

                cmdDetalle.Parameters.AddWithValue("@idpedido", idpedido);

                using (var dr = cmdDetalle.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        pedido.detalles!.Add(new PedidoDetalle
                        {
                            iddetalle = Convert.ToInt32(dr["iddetalle"]),
                            idpedido = Convert.ToInt32(dr["idpedido"]),
                            idproducto = Convert.ToInt32(dr["idproducto"]),
                            cantidad = Convert.ToInt32(dr["cantidad"]),
                            preciounitario = Convert.ToDecimal(dr["preciounitario"]),
                            subtotal = Convert.ToDecimal(dr["subtotal"]),
                            producto = new Producto
                            {
                                idproducto = Convert.ToInt32(dr["idproducto"]),
                                nombre = dr["nombre"].ToString()!,
                                imagenUrl = dr["imagenUrl"].ToString() // <-- Aquí traemos la URL
                            }
                        });
                    }
                }

                // 3️⃣ Obtener facturación
                SqlCommand cmdFact = new SqlCommand("SELECT * FROM Facturacion WHERE idpedido = @idpedido", cn);
                cmdFact.Parameters.AddWithValue("@idpedido", idpedido);

                using (var dr = cmdFact.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        pedido.facturacion = new Facturacion
                        {
                            idfacturacion = Convert.ToInt32(dr["idfacturacion"]),
                            idpedido = Convert.ToInt32(dr["idpedido"]),
                            nombreCliente = dr["nombreCliente"].ToString()!,
                            email = dr["email"].ToString()!,
                            telefono = dr["telefono"].ToString(),
                            direccion = dr["direccion"].ToString()!,
                            distrito = dr["distrito"].ToString(),
                            ciudad = dr["ciudad"].ToString(),
                            metodoPago = dr["metodoPago"].ToString()!,
                            notas = dr["notas"].ToString()
                        };
                    }
                }
            }

            return pedido;
        }





        public List<Pedido> ListarPedidosUsuario(string idUsuario)
        {
            var lista = new List<Pedido>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT * FROM Pedido 
                    WHERE idusuario = @idusuario 
                    ORDER BY fecha DESC", cn);
                cmd.Parameters.AddWithValue("@idusuario", idUsuario);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Pedido
                        {
                            idpedido = Convert.ToInt32(dr["idpedido"]),
                            idusuario = dr["idusuario"].ToString()!,
                            total = Convert.ToDecimal(dr["total"]),
                            estado = dr["estado"].ToString()!,
                            fecha = Convert.ToDateTime(dr["fecha"])
                        });
                    }
                }
            }

            return lista;
        }
        public List<Pedido> ListarPedidosAdmin()
        {
            List<Pedido> lista = new List<Pedido>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT p.idpedido, p.idusuario, p.idcarrito, p.total, p.estado, p.fecha,
                   f.nombreCliente, f.email, f.telefono, f.direccion, f.distrito, f.ciudad, f.metodoPago, f.notas
            FROM Pedido p
            LEFT JOIN Facturacion f ON p.idpedido = f.idpedido
            ORDER BY p.fecha DESC
        ", cn);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Pedido
                        {
                            idpedido = Convert.ToInt32(dr["idpedido"]),
                            idusuario = dr["idusuario"].ToString()!,
                            idcarrito = Convert.ToInt32(dr["idcarrito"]),
                            total = Convert.ToDecimal(dr["total"]),
                            estado = dr["estado"].ToString()!,
                            fecha = Convert.ToDateTime(dr["fecha"]),
                            facturacion = new Facturacion
                            {
                                nombreCliente = dr["nombreCliente"].ToString()!,
                                email = dr["email"].ToString()!,
                                telefono = dr["telefono"].ToString(),
                                direccion = dr["direccion"].ToString()!,
                                distrito = dr["distrito"].ToString(),
                                ciudad = dr["ciudad"].ToString(),
                                metodoPago = dr["metodoPago"].ToString()!,
                                notas = dr["notas"].ToString()
                            },
                            detalles = new List<PedidoDetalle>() // inicializamos vacía
                        });
                    }
                }
            }

            return lista;
        }
        public bool ActualizarEstado(int idpedido, string nuevoEstado)
        {
            bool actualizado = false;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Pedido SET estado=@estado WHERE idpedido=@idpedido", cn);
                cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@idpedido", idpedido);

                cn.Open();
                actualizado = cmd.ExecuteNonQuery() > 0;
            }

            return actualizado;
        }
        public bool EliminarPedido(int idpedido)
        {
            bool eliminado = false;
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                cn.Open();
                using (SqlTransaction tr = cn.BeginTransaction())
                {
                    try
                    {
                        // Eliminar detalles del pedido
                        SqlCommand cmdDetalle = new SqlCommand(
                            "DELETE FROM PedidoDetalle WHERE idpedido=@idpedido", cn, tr);
                        cmdDetalle.Parameters.AddWithValue("@idpedido", idpedido);
                        cmdDetalle.ExecuteNonQuery();

                        // Eliminar facturación asociada
                        SqlCommand cmdFactura = new SqlCommand(
                            "DELETE FROM Facturacion WHERE idpedido=@idpedido", cn, tr);
                        cmdFactura.Parameters.AddWithValue("@idpedido", idpedido);
                        cmdFactura.ExecuteNonQuery();

                        // Finalmente eliminar el pedido
                        SqlCommand cmdPedido = new SqlCommand(
                            "DELETE FROM Pedido WHERE idpedido=@idpedido", cn, tr);
                        cmdPedido.Parameters.AddWithValue("@idpedido", idpedido);
                        eliminado = cmdPedido.ExecuteNonQuery() > 0;

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            return eliminado;
        }

        public List<Pedido> ListarPorFecha(DateTime? inicio, DateTime? fin)
        {
            var lista = new List<Pedido>();
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Pedido WHERE (@inicio IS NULL OR fecha >= @inicio) AND (@fin IS NULL OR fecha <= @fin)", cn);
                cmd.Parameters.AddWithValue("@inicio", (object)inicio ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@fin", (object)fin ?? DBNull.Value);

                cn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Pedido
                    {
                        idpedido = Convert.ToInt32(dr["idpedido"]),
                        fecha = Convert.ToDateTime(dr["fecha"]),
                        estado = dr["estado"].ToString(),
                        total = Convert.ToDecimal(dr["total"])
                    });
                }
            }
            return lista;
        }



    }
}
