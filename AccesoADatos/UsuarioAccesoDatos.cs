using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoADatos
{
    public class UsuarioAccesoDatos
    {
        private Conexion _conexion;
        private const string ConnectiongStringName = "MySQLConexion";
        public UsuarioAccesoDatos()
        {
            _conexion = new Conexion(ConnectiongStringName);
        }
        public DataSet ValidarCredenciales(string nombreUsuario, string clave)
        {
            string consulta = @"SELECT
                            u.Id AS ID_Usuario,
                            u.NombreUsuario,
                            u.Email,
                            m.nombre AS Nombre_Modulo,
                            up.permiso_escritura AS Permiso_Escritura,
                            up.permiso_leer_abrir AS Permiso_Leer_Abrir
                        FROM
                            usuarios u
                        LEFT JOIN
                            usuarios_permisos up ON u.Id = up.usuario_id
                        LEFT JOIN
                            modulos m ON up.modulo_id = m.id
                        WHERE
                            u.NombreUsuario = @usuario AND u.Clave = @clave
                        ORDER BY
                            u.NombreUsuario, m.nombre;";

            MySqlParameter pUsuario = new MySqlParameter("@usuario", MySqlDbType.VarChar);
            pUsuario.Value = nombreUsuario;

            MySqlParameter pClave = new MySqlParameter("@clave", MySqlDbType.VarChar);
            pClave.Value = clave;

            return _conexion.Consultar(consulta, "usuarios", pUsuario, pClave);
        }
        public DataSet ObtenerTodos()
        {
            string consulta = "SELECT Id, NombreUsuario, Email FROM usuarios ORDER BY NombreUsuario";
            return _conexion.Consultar(consulta, "usuarios");
        }

        public string Insertar(string nombreUsuario, string clave, string email)
        {
            string comando = "INSERT INTO usuarios (NombreUsuario, Clave, Email) VALUES (@usuario, @clave, @email)";

            MySqlParameter pUsuario = new MySqlParameter("@usuario", MySqlDbType.VarChar);
            pUsuario.Value = nombreUsuario;

            MySqlParameter pClave = new MySqlParameter("@clave", MySqlDbType.VarChar);
            pClave.Value = clave; // En un proyecto real, esto debería estar hasheado

            MySqlParameter pEmail = new MySqlParameter("@email", MySqlDbType.VarChar);
            pEmail.Value = email;

            return _conexion.Comando(comando, pUsuario, pClave, pEmail);
        }

        public string Eliminar(int idUsuario)
        {
            string comando = "DELETE FROM usuarios WHERE Id = @id";
            MySqlParameter pId = new MySqlParameter("@id", MySqlDbType.Int32);
            pId.Value = idUsuario;
            return _conexion.Comando(comando, pId);
        }
    }
    
}
