using MaterialSkin.Controls;
using MongoDB.Bson;
using MongoDB.Driver;
using static MongoDB.MaterialUI;

namespace MongoDB
{
    public partial class Form : MaterialForm
    {
        //Declaracion del repositorio
        private readonly ReferenciaRepository _repo = new ReferenciaRepository();
        public Form()
        {
            InitializeComponent();
            loadMaterial(this);
        }
        //
        private void Form1_Load(object sender, EventArgs e)
        {
            cbx_Status.SelectedIndex = 0;
            cbx_CampoBuscar.SelectedIndex = 0;
            ActualizarGrid();
        }

        string idSeleccionado = null;

        private async void Btn_Guardar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(slt_Referencia.Text) ||
                string.IsNullOrWhiteSpace(slt_Cliente.Text) ||
                string.IsNullOrWhiteSpace(slt_Pedimento.Text))
            {
                MessageBox.Show("Todos los campos (Referencia, Cliente y Pedimento) son obligatorios.",
                                "Campos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detiene la ejecución para que no guarde en Mongo
            }

            if (cbx_Status.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, selecciona un estatus para el documento.",
                                "Estatus Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("TuBaseDeDatosAduana");
            var collection = database.GetCollection<ReferenciaAduanal>("Referencias");

            

            try
            {
                // 2. VALIDACIÓN DE DUPLICADOS (Solo si es un registro NUEVO)
                if (string.IsNullOrEmpty(idSeleccionado))
                {
                    // Buscamos si ya existe la Referencia O el Pedimento en la base de datos
                    var existeDuplicado = await collection.Find(r => r.Referencia == slt_Referencia.Text ||
                                                                    r.Pedimento == slt_Pedimento.Text).FirstOrDefaultAsync();

                    if (existeDuplicado != null)
                    {
                        MessageBox.Show("Ya existe un registro con este número de Referencia o Pedimento. Verifica los datos.",
                                        "Registro Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // Cortamos el flujo aquí para no guardar
                    }
                }

                // 3. Preparar el objeto para Guardar/Actualizar
                var registro = new ReferenciaAduanal
                {
                    Referencia = slt_Referencia.Text,
                    Cliente = slt_Cliente.Text,
                    Pedimento = slt_Pedimento.Text,
                    Estatus = cbx_Status.SelectedItem?.ToString(),
                    FechaRegistro = DateTime.Now
                };

                if (string.IsNullOrEmpty(idSeleccionado))
                {
                    // ES NUEVO: Insertamos
                    await collection.InsertOneAsync(registro);
                    MessageBox.Show("Registro guardado con éxito.");
                }
                else
                {
                    // YA EXISTE: Actualizamos usando el idSeleccionado
                    registro.Id = idSeleccionado;
                    var filtro = Builders<ReferenciaAduanal>.Filter.Eq(r => r.Id, idSeleccionado);
                    await collection.ReplaceOneAsync(filtro, registro);
                    MessageBox.Show("Registro actualizado con éxito.");
                }

                idSeleccionado = null; // Resetear la variable después de la operación
                ActualizarGrid();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            // Limpia el texto de los campos de captura
            slt_Referencia.Clear();
            slt_Cliente.Clear();
            slt_Pedimento.Clear();

            // Reinicia el ComboBox del Status (selecciona el primer elemento o ninguno)
            if (cbx_Status.Items.Count > 0)
            {
                cbx_Status.SelectedIndex = 0; // O -1 si prefieres que quede vacío
            }

            idSeleccionado = null;
            // Opcional: Coloca el cursor de nuevo en el primer campo
            slt_Referencia.Focus();
        }

        private async void ActualizarGrid()
        {
            try
            {
                // 1. Conexión (Asegúrate de usar el mismo nombre de DB que en el botón Guardar)
                var client = new MongoClient("mongodb://localhost:27017");
                var database = client.GetDatabase("TuBaseDeDatosAduana");
                var collection = database.GetCollection<ReferenciaAduanal>("Referencias");

                // 2. Obtener todos los registros
                List<ReferenciaAduanal> lista = await collection.Find(_ => true).ToListAsync();

                // 3. Asignar al DataGridView
                dtg_Busqueda.DataSource = null; // Limpia la fuente anterior
                dtg_Busqueda.DataSource = lista;

                // Opcional: Ocultar columnas internas si no quieres ver el ID largo de Mongo
                // dgvAduana.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void dtg_Busqueda_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida (no en el encabezado)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtg_Busqueda.Rows[e.RowIndex];

                // Guardamos el ID en nuestra variable global
                idSeleccionado = row.Cells["Id"].Value?.ToString();

                // Llenamos los campos de la izquierda con los datos de la fila seleccionada
                // Nota: Asegúrate que los nombres de las columnas coincidan con los de tu clase ReferenciaAduanal
                slt_Referencia.Text = row.Cells["Referencia"].Value?.ToString();
                slt_Cliente.Text = row.Cells["Cliente"].Value?.ToString();
                slt_Pedimento.Text = row.Cells["Pedimento"].Value?.ToString();

                // Para el ComboBox del Status
                string estatusCargado = row.Cells["Estatus"].Value?.ToString();
                if (!string.IsNullOrEmpty(estatusCargado))
                {
                    cbx_Status.SelectedItem = estatusCargado;
                }
            }
        }


        private async void slt_Buscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = slt_Buscar.Text.Trim();

            // Si no hay nada seleccionado en el combo de filtro, no hacemos nada
            if (cbx_CampoBuscar.SelectedIndex == -1) return;

            try
            {
                var client = new MongoClient("mongodb://localhost:27017");
                var database = client.GetDatabase("TuBaseDeDatosAduana");
                var collection = database.GetCollection<ReferenciaAduanal>("Referencias");

                FilterDefinition<ReferenciaAduanal> filtro;

                if (string.IsNullOrEmpty(busqueda))
                {
                    // Si el cuadro está vacío, muestra todo
                    filtro = Builders<ReferenciaAduanal>.Filter.Empty;
                }
                else
                {
                    // Creamos el filtro dinámico basado en el ComboBox
                    string campoSeleccionado = cbx_CampoBuscar.SelectedItem.ToString();

                    // Usamos Regex para que no importe mayúsculas/minúsculas
                    var regex = new BsonRegularExpression(busqueda, "i");

                    switch (campoSeleccionado)
                    {
                        case "Referencia":
                            filtro = Builders<ReferenciaAduanal>.Filter.Regex(r => r.Referencia, regex);
                            break;
                        case "Cliente":
                            filtro = Builders<ReferenciaAduanal>.Filter.Regex(r => r.Cliente, regex);
                            break;
                        case "Pedimento":
                            filtro = Builders<ReferenciaAduanal>.Filter.Regex(r => r.Pedimento, regex);
                            break;
                        default:
                            filtro = Builders<ReferenciaAduanal>.Filter.Empty;
                            break;
                    }
                }

                var resultados = await collection.Find(filtro).ToListAsync();
                dtg_Busqueda.DataSource = resultados;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al filtrar: " + ex.Message);
            }
        }

        private async void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            // 1. Verificar si hay una fila seleccionada
            if (dtg_Busqueda.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona un registro de la tabla primero.");
                return;
            }

            // 2. Obtener el ID del registro seleccionado
            // Asumimos que la columna se llama "Id" en tu DataGridView
            string idSeleccionado = dtg_Busqueda.CurrentRow.Cells["Id"].Value.ToString();
            string referencia = dtg_Busqueda.CurrentRow.Cells["Referencia"].Value.ToString();

            // 3. Confirmación del usuario
            var confirmacion = MessageBox.Show($"¿Estás seguro de que deseas eliminar la referencia {referencia}?",
                                              "Confirmar Eliminación",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    // 4. Conexión a MongoDB
                    var client = new MongoClient("mongodb://localhost:27017");
                    var database = client.GetDatabase("TuBaseDeDatosAduana");
                    var collection = database.GetCollection<ReferenciaAduanal>("Referencias");

                    // 5. Ejecutar la eliminación por ID
                    var filtro = Builders<ReferenciaAduanal>.Filter.Eq(r => r.Id, idSeleccionado);
                    await collection.DeleteOneAsync(filtro);

                    MessageBox.Show("Registro eliminado correctamente.");

                    // 6. Refrescar la interfaz
                    ActualizarGrid();
                    LimpiarFormulario();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void slt_Pedimento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla si no es número
            }
        }
    }
}
