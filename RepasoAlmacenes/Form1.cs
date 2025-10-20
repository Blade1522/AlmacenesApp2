using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogicaNegocio;

namespace RepasoAlmacenes
{
    public partial class Form1 : Form
    {
        private UsuarioManejador _usuarioManejador;
        public Form1()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            var resultado = _usuarioManejador.ValidarLogin(usuario, clave);

            if (resultado.EsValido)
            {
                MenuPrincipal menu = new MenuPrincipal(resultado.UsuarioEncontrado);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
