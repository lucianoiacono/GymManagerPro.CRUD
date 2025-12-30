using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace GymManagerPro.CRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. La cadena de conexión (La dirección de tu base de datos)
            // Si no te anda con el punto, probá poniendo: Server=.localhost\SQLEXPRESS
            string cadenaConexion = "Server=localhost\\SQLEXPRESS01;Database=GymManagerDB;Integrated Security=True;";

            // 2. La consulta SQL que querés hacer
            string query = "SELECT * FROM Socios";

            // 3. Conectamos y traemos los datos
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open(); // Abrimos la puerta

                    // El adaptador es el "camión" que trae los datos
                    SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                    DataTable tabla = new DataTable(); // Una tabla vacía en memoria

                    adaptador.Fill(tabla); // Llenamos la tabla con lo que trajo el camión

                    // 4. Mostramos la tabla en la pantalla (en el DataGridView)
                    dataGridView1.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                // Si algo explota, mostramos qué pasó
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Validamos que no deje los campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("¡Che! Completá todos los datos.");
                return;
            }

            // 2. Preparamos la conexión (Usá la misma cadena que te funcionó antes)
            string cadenaConexion = "Server=localhost\\SQLEXPRESS01;Database=GymManagerDB;Integrated Security=True;";
            string query = "INSERT INTO Socios (Nombre, Apellido, DNI) VALUES (@nombre, @apellido, @dni)";

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        // 3. Pasamos los valores de las cajas de texto a la consulta de forma segura
                        comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                        comando.Parameters.AddWithValue("@apellido", txtApellido.Text);
                        comando.Parameters.AddWithValue("@dni", txtDNI.Text);

                        // 4. Ejecutamos la orden
                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Socio guardado con éxito!");

                // 5. Limpiamos las cajas para escribir otro
                txtNombre.Clear();
                txtApellido.Clear();
                txtDNI.Clear();

                // Opcional: Si querés que la grilla se actualice sola, podrías llamar al botón de Cargar de nuevo
                // button1.PerformClick(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Preguntamos: ¿Hay alguna fila seleccionada?
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // 2. Preguntamos de nuevo: ¿Seguro que querés borrar? (Esto es MUY importante en UX)
                DialogResult confirmacion = MessageBox.Show(
                    "¿Estás seguro de eliminar a este socio? No hay vuelta atrás.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmacion == DialogResult.Yes)
                {
                    // 3. Capturamos el ID de la fila seleccionada
                    // "Cells[0]" asume que la primera columna es el IdSocio. 
                    // Si tu ID está en otra columna, cambiá el 0 por el nombre: Cells["IdSocio"]
                    int idSocio = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdSocio"].Value);

                    string cadenaConexion = "Server=localhost\\SQLEXPRESS01;Database=GymManagerDB;Integrated Security=True;";
                    string query = "DELETE FROM Socios WHERE IdSocio = @id";

                    try
                    {
                        using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                        {
                            conexion.Open();
                            using (SqlCommand comando = new SqlCommand(query, conexion))
                            {
                                comando.Parameters.AddWithValue("@id", idSocio);
                                comando.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Socio eliminado.");

                        // 4. IMPORTANTE: Recargamos la lista para que desaparezca de la pantalla
                        // (Acá podés copiar el código del botón cargar o hacer un método aparte)
                        button1.PerformClick();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccioná la fila completa del socio que querés borrar.");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Esto pasa cada vez que tocás una celda
            if (e.RowIndex >= 0) // Verificamos que no hayas tocado el título de la columna
            {
                // Agarramos la fila actual
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                // Llenamos las cajas con los datos de esa fila
                // OJO: Asegurate que los nombres "Nombre", "Apellido", etc., sean los de tu Base de Datos o Columnas
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
                txtDNI.Text = fila.Cells["DNI"].Value.ToString();

                // Guardamos el ID en nuestra etiqueta invisible para usarlo después
                lblid.Text = fila.Cells["IdSocio"].Value.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            // 1. Validamos que tengamos un ID seleccionado (que no esté vacío el label oculto)
            if (string.IsNullOrEmpty(lblid.Text))
            {
                MessageBox.Show("Primero seleccioná un socio de la lista para editar.");
                return;
            }

            // 2. Preparamos la consulta UPDATE
            string cadenaConexion = "Server=localhost\\SQLEXPRESS01;Database=GymManagerDB;Integrated Security=True;";
            // Fijate que acá usamos WHERE IdSocio = @id para no cambiarle el nombre a TODOS los socios por error
            string query = "UPDATE Socios SET Nombre = @nombre, Apellido = @apellido, DNI = @dni WHERE IdSocio = @id";

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                        comando.Parameters.AddWithValue("@apellido", txtApellido.Text);
                        comando.Parameters.AddWithValue("@dni", txtDNI.Text);
                        // Acá usamos el ID que guardamos en la etiqueta invisible
                        comando.Parameters.AddWithValue("@id", Convert.ToInt32(lblid.Text));

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Socio modificado correctamente!");

                // Limpiamos todo
                txtNombre.Clear();
                txtApellido.Clear();
                txtDNI.Clear();
                lblid.Text = ""; // Limpiamos el ID también por seguridad

                // Recargamos la lista
                button1.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }
    }
}
