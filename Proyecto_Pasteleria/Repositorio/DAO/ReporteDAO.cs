using Proyecto_Pasteleria.Repositorio.Interfaces;
using System.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Proyecto_Pasteleria_MVC.Repositorio
{
    public class ReporteDAO : IReporte
    {
        private readonly string _cadena;

        public ReporteDAO(IConfiguration configuration)
        {
            _cadena = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .Build()
                        .GetConnectionString("sql");
        }

        public List<object> TopProductos()
        {
            var lista = new List<object>();
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                SqlCommand cmd = new SqlCommand("SELECT nombre, SUM(cantidad) cantidad FROM detallepedido GROUP BY nombre ORDER BY cantidad DESC", cn);
                cmd.CommandType = CommandType.Text;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new { nombre = dr["nombre"].ToString(), cantidad = Convert.ToInt32(dr["cantidad"]) });
                }
            }
            return lista;
        }

        public object CanceladosVsEntregados()
        {
            int cancelados = 0, entregados = 0;
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                SqlCommand cmd = new SqlCommand("SELECT estado, COUNT(*) cantidad FROM pedido WHERE estado IN ('Cancelado','Entregado') GROUP BY estado", cn);
                cmd.CommandType = CommandType.Text;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (dr["estado"].ToString() == "Cancelado") cancelados = Convert.ToInt32(dr["cantidad"]);
                    if (dr["estado"].ToString() == "Entregado") entregados = Convert.ToInt32(dr["cantidad"]);
                }
            }
            return new { cancelados, entregados };
        }

        public Dictionary<string, int> PedidosPorEstado()
        {
            var dict = new Dictionary<string, int>();
            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                SqlCommand cmd = new SqlCommand("SELECT estado, COUNT(*) cantidad FROM pedido GROUP BY estado", cn);
                cmd.CommandType = CommandType.Text;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    dict.Add(dr["estado"].ToString(), Convert.ToInt32(dr["cantidad"]));
                }
            }
            return dict;
        }
    }
}
