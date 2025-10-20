using Entidades;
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
    public partial class MenuPrincipal : Form
    {
        Usuario _usuario;
        public MenuPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = $"Usuario: {_usuario.NombreUsuario}";
            productosToolStripMenuItem.Enabled = false;
            usuariosToolStripMenuItem.Enabled = false;
            salirToolStripMenuItem.Enabled = true;
            foreach (var permiso in _usuario.Permisos)
            {
                if (permiso.Nombre.Equals("productos",StringComparison.OrdinalIgnoreCase))
                {
                    productosToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }
                else if(permiso.Nombre.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                {
                    usuariosToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Aquí se abriría la gestión de productos.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmGestionUsuarios formularioGestion = new FrmGestionUsuarios(_usuario);
            formularioGestion.MdiParent = this;
            formularioGestion.Show();
        }
    }
}
