using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace AccesoADatos
{
    public class Conexion
    {
        private string _connectionString;
        public Conexion(string nombreCadenaConexion)
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[nombreCadenaConexion];
            if (settings == null || string.IsNullOrEmpty(settings.ConnectionString))
            {
                throw new InvalidOperationException("No se encontro la cadena de conexión");
            }
            _connectionString = settings.ConnectionString;
        }
        // Pega este NUEVO método en tu clase 'Conexion.cs'
        // Es una sobrecarga de 'Comando' que SÍ acepta parámetros
        public string Comando(string q, params MySqlParameter[] parametros)
        {
            using (MySqlConnection con = new MySqlConnection(_connectionString))
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand(q, con))
                    {
                        // Añadimos los parámetros de forma segura
                        if (parametros != null)
                        {
                            cmd.Parameters.AddRange(parametros);
                        }

                        con.Open();
                        int filaAfectada = cmd.ExecuteNonQuery();
                        con.Close();
                        return $"Correcto, Filas afectadas: {filaAfectada}";
                    }
                }
                catch (Exception ex)
                {
                    // Devolvemos el error real
                    return $"Error en comando: {ex.Message}";
                }
            }
        }
        // Pega este NUEVO método en tu clase Conexion
        public DataSet Consultar(string q, string tabla, params MySqlParameter[] parametros)
        {
            DataSet dataSet = new DataSet();
            using (MySqlConnection con = new MySqlConnection(_connectionString))
            {
                try
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(q, con))
                    {
                        // Añade los parámetros al comando de forma segura
                        da.SelectCommand.Parameters.AddRange(parametros);

                        con.Open();
                        da.Fill(dataSet, tabla);
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    // Dejamos el error que modificamos antes para ver cualquier problema
                    throw new Exception($"Error real de BD: {ex.Message}", ex);
                }
                return dataSet;
            }
        }
    }
}
