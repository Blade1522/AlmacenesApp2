using Entidades;
using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RepasoAlmacenes
{
    public partial class frmUsuarios : Form
    {
        private FrmGestionUsuarios _formPadre;
        private UsuarioManejador _usuarioManejador;
        public frmUsuarios(FrmGestionUsuarios formPadre, UsuarioManejador manejador)
        {
            InitializeComponent();
            _formPadre = formPadre;
            _usuarioManejador = manejador;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario nuevoUsuario = new Usuario
                {
                    NombreUsuario = txtUsuario.Text.Trim(),
                    Clave = txtClave.Text.Trim(), // En un proyecto real, esto debería ir encriptado
                    Email = txtEmail.Text.Trim()
                }; //

                string resultado = _usuarioManejador.CrearUsuario(nuevoUsuario); //

                MessageBox.Show(resultado, "Creación de Usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (resultado.StartsWith("Correcto"))
                {
                    _formPadre.CargarUsuarios();

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
