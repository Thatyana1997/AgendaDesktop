using AgendaDesktop.Models;
using AgendaDesktop.Services;
using AgendaDesktop.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace AgendaDesktop
{
    public partial class Index : Form
    {
        private readonly IContactoService _contactoService;

        public Index()
        {
            InitializeComponent();
            _contactoService = new ContactoService(new HttpClient
            { BaseAddress = new Uri("https://localhost:7048/") });
            CargarContactos();
        }

        private void CargarContactos()
        {
            try
            {
                // Llamada sincrónica para cargar los contactos
                List<Contacto> contactos = Task.Run(async () => await _contactoService.ObtenerContactosAsync()).Result;
                dgvContactos.DataSource = contactos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar contactos: {ex.Message}");
            }
        }

        private void dgvContactos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtenemos el contacto de la fila seleccionada
                Contacto contactoSeleccionado = (Contacto)dgvContactos.Rows[e.RowIndex].DataBoundItem;
                txtID.Text = contactoSeleccionado.Id.ToString();
                txtNombre.Text = contactoSeleccionado.Nombre;
                txtEmail.Text = contactoSeleccionado.Email;
                txtTelefono.Text = contactoSeleccionado.Telefono;
            }
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Length == 0)
            {
                var contacto = new Contacto
                {
                    Nombre = txtNombre.Text,
                    Email = txtEmail.Text,
                    Telefono = txtTelefono.Text,
                    Fecha_Adicion = DateTime.Now,
                    Creado_Por = "Admin"
                };

                try
                {
                    await _contactoService.CrearContactoAsync(contacto);
                    CargarContactos();
                    limpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar contacto: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("El campo identificador contiene informacion, debes limpiar primero");
            }
        }
         
        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Length > 0)
            {
                var contacto = new Contacto
                {
                    Id = Int16.Parse(txtID.Text),
                    Nombre = txtNombre.Text,
                    Email = txtEmail.Text,
                    Telefono = txtTelefono.Text,
                    Fecha_Adicion = DateTime.Now,
                    Creado_Por = "Admin",
                    Fecha_Modificacion = DateTime.Now,
                    Modificado_Por = "AdminEdit"
                };

                try
                {
                    await _contactoService.ModificarContactoAsync(contacto);
                    CargarContactos();
                    limpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar contacto: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("El campo identificador contiene informacion, debes limpiar primero");
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Length > 0)
            {
                var contacto = new Contacto
                {
                    Id = Int16.Parse(txtID.Text), 
                };

                try
                {
                    await _contactoService.EliminarContactoAsync(contacto.Id);
                    CargarContactos();
                    limpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar contacto: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("El campo identificador contiene informacion, debes limpiar primero");
            }
        } 
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        public void limpiarCampos()
        {
            txtID.Text = "";
            txtNombre.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
        }

    }
}
