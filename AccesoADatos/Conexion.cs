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
        public string Comando(string q)
        {
            using (MySqlConnection con = new MySqlConnection(_connectionString))
            {
                try
                {
                    using (MySqlCommand i = new MySqlCommand(q, con))
                    {
                        con.Open();
                        int filaAfectada = i.ExecuteNonQuery();
                        con.Close();
                        return $"Correcto, Filas afectadas: {filaAfectada}";
                    }
                }
                catch (Exception ex)
                {
                    return $"Error en comando: {ex.Message}";
                }
            }
        }
        public DataSet Consultar(string q, string tabla)
        {
            DataSet dataSet = new DataSet();
            using (MySqlConnection con = new MySqlConnection(_connectionString))
            {
                try
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(q,con))
                    {
                        con.Open();
                        da.Fill(dataSet, tabla);
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en consulta: {ex.Message}");
                }
                return dataSet;
            }
        }
    }
}
