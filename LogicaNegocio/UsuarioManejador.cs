using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoADatos;
using Entidades;

namespace LogicaNegocio
{
    public class UsuarioManejador
    {
        private UsuarioAccesoDatos _usuarioAccesoDatos;
        public UsuarioManejador()
        {
            _usuarioAccesoDatos = new UsuarioAccesoDatos();
        }
        public (bool EsValido, string Mensaje, Usuario UsuarioEncontrado) ValidarLogin(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                return (false, "El nombre de usuario y la clave son obligatorios.", null);
            }

            DataSet ds = _usuarioAccesoDatos.ValidarCredenciales(usuario, clave);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count >= 1)
            {
                DataTable dt = ds.Tables[0];
                Usuario user = new Usuario();

                foreach (DataRow row in dt.Rows)
                {
                    if (user.Id == 0)
                    {
                        user.Id = Convert.ToInt32(row["Id_Usuario"]);
                        user.NombreUsuario = row["NombreUsuario"].ToString();
                        user.Email = row["Email"].ToString();
                    }

                    Permisos permisos = new Permisos
                    {
                        Nombre = row["Nombre_Modulo"].ToString(),
                        PermisoEscritura = Convert.ToBoolean(row["Permiso_Escritura"]),
                        PermisoLeerAbrir = Convert.ToBoolean(row["Permiso_Leer_Abrir"])
                    };

                    user.Permisos.Add(permisos);
                }
                return (true, "Login exitoso.", user);
            }
            else
            {
                return (false, "Credenciales inválidas, verifica usuario y contraseña", null);
            }
        }
    }
}