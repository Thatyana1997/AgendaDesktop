using AgendaDesktop.Models;
using AgendaDesktop.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaDesktop
{
    public partial class Index : Form
    {
        private readonly IContactoService _contactoService;
        private string vvCreadoPor;
        private DateTime vvFechaAdicion;

        public Index()
        {
            InitializeComponent();

            // Inicialización del servicio con un timeout para evitar esperas infinitas
            _contactoService = new ContactoService(new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7048/"),
                Timeout = TimeSpan.FromSeconds(10)
            });

            // Usamos el evento Load del formulario para cargar datos, es mejor práctica que el constructor
            this.Load += Index_Load;
        }

        private void Index_Load(object sender, EventArgs e)
        {
            CargarContactos();
        }

        private void CargarContactos()
        {
            try
            {
                // Usamos Task.Run para no bloquear el hilo de la UI, pero manejamos la excepción correctamente
                var task = Task.Run(async () => await _contactoService.ObtenerContactosAsync());
                List<Contacto> contactos = task.Result;

                dgvContactos.DataSource = null; // Limpiar antes de asignar
                dgvContactos.DataSource = contactos;
            }
            catch (AggregateException aggEx)
            {
                // Extraer la excepción real de la tarea asíncrona
                var innerEx = aggEx.Flatten().InnerExceptions.FirstOrDefault();
                ManejarErrorComunicacion(innerEx ?? aggEx, "cargar los contactos");
            }
            catch (Exception ex)
            {
                ManejarErrorComunicacion(ex, "cargar los contactos");
            }
        }

        private void ManejarErrorComunicacion(Exception ex, string accion)
        {
            string mensaje;

            // Detectar si es un error de conexión (API caído o sin red)
            if (ex is HttpRequestException || ex.InnerException is System.Net.Sockets.SocketException)
            {
                mensaje = $"No se pudo establecer conexión con el servidor al intentar {accion}.\n\n" +
                          "Verifique que el servicio API esté ejecutándose y tenga acceso a la base de datos.";
            }
            else
            {
                mensaje = $"Ocurrió un error inesperado al {accion}: {ex.Message}";
            }

            MessageBox.Show(mensaje, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es obligatorio.");
                    return;
                }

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
                    btnCreate.Enabled = false; // Evitar doble clic
                    await _contactoService.CrearContactoAsync(contacto);
                    CargarContactos();
                    limpiarCampos();
                }
                catch (Exception ex)
                {
                    ManejarErrorComunicacion(ex, "guardar el contacto");
                }
                finally
                {
                    btnCreate.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show("El campo identificador contiene información, debes limpiar primero.");
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        { 
            if (!string.IsNullOrWhiteSpace(txtID.Text))
            {
                try
                { 
                    var contacto = new Contacto
                    { 
                        Id = int.Parse(txtID.Text),
                        Nombre = txtNombre.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Fecha_Adicion = DateTime.Now,
                        Creado_Por = "Admin",
                        Fecha_Modificacion = DateTime.Now,
                        Modificado_Por = "AdminEdit"
                    };
                     
                    await _contactoService.ModificarContactoAsync(contacto);
                     
                    MessageBox.Show("Contacto actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarContactos();
                    limpiarCampos();
                }
                catch (HttpRequestException httpEx)
                {
                    MessageBox.Show($"Error de comunicación con el API: {httpEx.Message}", "Error de Red");
                }
                catch (Exception ex)
                { 
                    MessageBox.Show($"No se pudo editar: {ex.Message}", "Error");
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un contacto de la lista primero.", "Aviso");
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtID.Text))
            {
                if (MessageBox.Show("¿Está seguro de eliminar este contacto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        int id = int.Parse(txtID.Text);
                        await _contactoService.EliminarContactoAsync(id);
                        CargarContactos();
                        limpiarCampos();
                    }
                    catch (Exception ex)
                    {
                        ManejarErrorComunicacion(ex, "eliminar el contacto");
                    }
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un contacto para eliminar.");
            }
        }

        private void dgvContactos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var contactoSeleccionado = (Contacto)dgvContactos.Rows[e.RowIndex].DataBoundItem;
                if (contactoSeleccionado != null)
                {
                    txtID.Text = contactoSeleccionado.Id.ToString();
                    txtNombre.Text = contactoSeleccionado.Nombre;
                    txtEmail.Text = contactoSeleccionado.Email;
                    txtTelefono.Text = contactoSeleccionado.Telefono;
                    vvCreadoPor = contactoSeleccionado.Creado_Por;
                    vvFechaAdicion = contactoSeleccionado.Fecha_Adicion;
                }
            }
        } 

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        public void limpiarCampos()
        {
            vvCreadoPor = null;
            vvFechaAdicion =DateTime.Now;
            txtID.Clear();
            txtNombre.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
        }
    }
}