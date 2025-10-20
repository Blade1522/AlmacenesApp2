using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades;
using LogicaNegocio;

namespace RepasoAlmacenes
{
    public partial class FrmGestionUsuarios : Form
    {
        private Usuario _usuarioLogueado;
        private UsuarioManejador _usuarioManejador;
        public FrmGestionUsuarios(Usuario usuarioLogueado)
        {
            InitializeComponent();
            _usuarioLogueado = usuarioLogueado;
            _usuarioManejador = new UsuarioManejador();
        }
        public void CargarUsuarios()
        {
            // Llama a la lógica de negocio para obtener la lista
            //
            List<Usuario> usuarios = _usuarioManejador.ObtenerTodosLosUsuarios();

            // Asigna la lista al DataGridView
            dgvUsuarios.DataSource = usuarios;

            // Ocultar columnas que no queremos ver (como Clave o Permisos)
            if (dgvUsuarios.Columns["Clave"] != null)
                dgvUsuarios.Columns["Clave"].Visible = false;
            if (dgvUsuarios.Columns["Permisos"] != null)
                dgvUsuarios.Columns["Permisos"].Visible = false;
        }

        private void VerificarPermisos()
        {
            Permisos permisoUsuarios = _usuarioLogueado.Permisos.FirstOrDefault(
                p => p.Nombre.Equals("usuarios", StringComparison.OrdinalIgnoreCase)
            );

            // Por defecto, deshabilitamos todo
            BtnNuevo.Enabled = false;
            BtnEliminar.Enabled = false;

            if (permisoUsuarios != null && permisoUsuarios.PermisoEscritura)
            {
                // Si tiene permiso de escritura, habilitamos
                BtnNuevo.Enabled = true;
                BtnEliminar.Enabled = true;
            }
        }
        private void FrmGestionUsuarios_Load(object sender, EventArgs e)
        {
            this.MdiParent = this.MdiParent;
            CargarUsuarios();
            VerificarPermisos();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un usuario para eliminar.");
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["Id"].Value);
            string nombreUsuario = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString();

            var confirmacion = MessageBox.Show($"¿Está seguro de que desea eliminar a '{nombreUsuario}'?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                //
                string resultado = _usuarioManejador.EliminarUsuario(idUsuario, nombreUsuario);
                MessageBox.Show(resultado);
                CargarUsuarios(); // Refrescamos el grid
            }

        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            frmUsuarios formDetalle = new frmUsuarios(this, _usuarioManejador);
            formDetalle.ShowDialog();
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }
    }
}
