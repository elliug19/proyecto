using RutaCircular.Domain;
using RutaCircular.Infraestructure;
using RutaCircular.Tools;

namespace RutaCircular.Home
{
    /// <summary>
    /// CRUD de puntos de recolección. Toda la interfaz se construye por código: tabla (DataGridView),
    /// campos de captura (TextBox, ComboBox, NumericUpDown), botones y un ErrorProvider para validar.
    /// Los cambios se guardan en el archivo CSV a través del repositorio.
    /// </summary>
    public class ControlPuntos : UserControl
    {
        private static readonly Color ColorFondo = Color.FromArgb(26, 22, 25);
        private static readonly Color ColorPanel = Color.FromArgb(33, 28, 32);
        private static readonly Color ColorTexto = Color.FromArgb(235, 235, 235);
        private static readonly Color ColorTextoTenue = Color.FromArgb(160, 160, 170);

        private static readonly string[] Zonas = { "Acopio", "Pasillos", "Baños", "Comidas", "Parqueadero" };
        private static readonly string[] TiposResiduo = { "Orgánico", "Reciclable", "Ordinario" };

        private readonly RepositoryPuntoRecoleccion _repositorio;
        private readonly ErrorProvider _errores = new ErrorProvider();

        private readonly DataGridView _tabla = new DataGridView();
        private readonly NumericUpDown _numId = new NumericUpDown();
        private readonly ComboBox _cmbNombre = new ComboBox();
        private readonly ComboBox _cmbZona = new ComboBox();
        private readonly ComboBox _cmbTipo = new ComboBox();
        private readonly NumericUpDown _numCapacidad = new NumericUpDown();
        private readonly NumericUpDown _numNivel = new NumericUpDown();
        private readonly NumericUpDown _numX = new NumericUpDown();
        private readonly NumericUpDown _numY = new NumericUpDown();
        private readonly Label _lblEstado = new Label();

        private bool _esNuevo = true;
        private bool _cargandoTabla;

        public ControlPuntos()
        {
            _repositorio = new RepositoryPuntoRecoleccion(Configuracion.RutaPuntos);

            BackColor = ColorFondo;
            Font = new Font("Segoe UI", 9F);

            ConstruirInterfaz();
            RefrescarTabla();
            PrepararNuevo();

            if (_repositorio.LineasInvalidas > 0)
                MostrarEstado($"Se omitieron {_repositorio.LineasInvalidas} línea(s) dañada(s) del archivo.", true);
        }

        // =====================================================================
        // Construcción de la interfaz
        // =====================================================================

        private void ConstruirInterfaz()
        {
            var titulo = new Label
            {
                Text = "GESTIÓN DE PUNTOS DE RECOLECCIÓN",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = ColorTexto,
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(15, 12, 0, 0)
            };

            var panelFormulario = new Panel
            {
                Dock = DockStyle.Right,
                Width = 360,
                BackColor = ColorPanel,
                Padding = new Padding(15)
            };

            ConfigurarTabla();
            ConfigurarCampos();
            AgregarCamposAlPanel(panelFormulario);

            Controls.Add(_tabla);
            Controls.Add(panelFormulario);
            Controls.Add(titulo);
            _tabla.BringToFront();
        }

        private void ConfigurarTabla()
        {
            _tabla.Dock = DockStyle.Fill;
            _tabla.ReadOnly = true;
            _tabla.AllowUserToAddRows = false;
            _tabla.AllowUserToDeleteRows = false;
            _tabla.MultiSelect = false;
            _tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _tabla.RowHeadersVisible = false;
            _tabla.BorderStyle = BorderStyle.None;
            _tabla.BackgroundColor = ColorFondo;
            _tabla.EnableHeadersVisualStyles = false;
            _tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 45, 51);
            _tabla.ColumnHeadersDefaultCellStyle.ForeColor = ColorTexto;
            _tabla.DefaultCellStyle.BackColor = ColorPanel;
            _tabla.DefaultCellStyle.ForeColor = ColorTexto;
            _tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(79, 70, 229);
            _tabla.DefaultCellStyle.SelectionForeColor = Color.White;
            _tabla.GridColor = Color.FromArgb(52, 45, 51);

            _tabla.SelectionChanged += Tabla_SelectionChanged;
        }

        private void ConfigurarCampos()
        {
            _numId.Minimum = 1;
            _numId.Maximum = 9999;

            // Los puntos se ubican en nodos del grafo: el nombre se elige de la lista de nodos.
            _cmbNombre.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbNombre.Items.Add("Cuarto Central");
            foreach (string nodo in GrafoDijkstra.CrearGrafoCentroComercial().ObtenerNodos())
            {
                if (nodo != GrafoDijkstra.NodoOrigen)
                    _cmbNombre.Items.Add(nodo);
            }

            _cmbZona.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbZona.Items.AddRange(Zonas);

            _cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTipo.Items.AddRange(TiposResiduo);

            _numCapacidad.DecimalPlaces = 1;
            _numCapacidad.Minimum = 1;
            _numCapacidad.Maximum = 100000;

            _numNivel.DecimalPlaces = 1;
            _numNivel.Minimum = 0;
            _numNivel.Maximum = 100000;

            _numX.Minimum = 0;
            _numX.Maximum = 600;
            _numY.Minimum = 0;
            _numY.Maximum = 520;

            _lblEstado.ForeColor = ColorTextoTenue;
            _lblEstado.AutoSize = false;
        }

        private void AgregarCamposAlPanel(Panel panel)
        {
            int y = 15;
            const int Paso = 52;

            AgregarCampo(panel, "Id", _numId, ref y, Paso);
            AgregarCampo(panel, "Ubicación en el mapa (nodo)", _cmbNombre, ref y, Paso);
            AgregarCampo(panel, "Zona", _cmbZona, ref y, Paso);
            AgregarCampo(panel, "Tipo de residuo", _cmbTipo, ref y, Paso);
            AgregarCampo(panel, "Capacidad (litros)", _numCapacidad, ref y, Paso);
            AgregarCampo(panel, "Nivel actual (litros)", _numNivel, ref y, Paso);
            AgregarCampo(panel, "Posición X de la tarjeta", _numX, ref y, Paso);
            AgregarCampo(panel, "Posición Y de la tarjeta", _numY, ref y, Paso);

            y += 5;
            AgregarBoton(panel, "Nuevo", Color.FromArgb(51, 65, 85), 15, y, 100, BtnNuevo_Click);
            AgregarBoton(panel, "Guardar", Color.FromArgb(5, 150, 105), 125, y, 100, BtnGuardar_Click);
            AgregarBoton(panel, "Eliminar", Color.FromArgb(220, 38, 38), 235, y, 100, BtnEliminar_Click);

            _lblEstado.Location = new Point(15, y + 45);
            _lblEstado.Size = new Size(320, 60);
            panel.Controls.Add(_lblEstado);
        }

        private static void AgregarCampo(Panel panel, string etiqueta, Control campo, ref int y, int paso)
        {
            var label = new Label
            {
                Text = etiqueta,
                ForeColor = ColorTextoTenue,
                Location = new Point(15, y),
                AutoSize = true
            };

            campo.Location = new Point(15, y + 18);
            campo.Size = new Size(320, 25);

            panel.Controls.Add(label);
            panel.Controls.Add(campo);
            y += paso;
        }

        private static void AgregarBoton(Panel panel, string texto, Color color, int x, int y, int ancho, EventHandler alHacerClic)
        {
            var boton = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(ancho, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            boton.FlatAppearance.BorderSize = 0;
            boton.Click += alHacerClic;
            panel.Controls.Add(boton);
        }

        // =====================================================================
        // Tabla y formulario
        // =====================================================================

        private void RefrescarTabla()
        {
            int? idSeleccionado = ObtenerIdSeleccionado();
            _cargandoTabla = true;

            _tabla.DataSource = _repositorio.GetAll()
                .OrderBy(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Zona,
                    Residuo = p.TipoResiduo,
                    Capacidad = p.CapacidadLitros,
                    Nivel = p.NivelActualLitros,
                    Llenado = p.PorcentajeLlenado,
                    Estado = p.EstadoCriticidad
                })
                .ToList();

            if (_tabla.Columns["Llenado"] != null)
                _tabla.Columns["Llenado"]!.HeaderText = "Llenado (%)";

            _cargandoTabla = false;

            if (idSeleccionado.HasValue)
                SeleccionarFila(idSeleccionado.Value);
        }

        private int? ObtenerIdSeleccionado()
        {
            if (_tabla.CurrentRow?.Cells["Id"]?.Value is int id)
                return id;

            return null;
        }

        private void SeleccionarFila(int id)
        {
            foreach (DataGridViewRow fila in _tabla.Rows)
            {
                if (fila.Cells["Id"].Value is int valor && valor == id)
                {
                    fila.Selected = true;
                    _tabla.CurrentCell = fila.Cells[0];
                    return;
                }
            }
        }

        private void Tabla_SelectionChanged(object? sender, EventArgs e)
        {
            // Solo se carga el formulario cuando el usuario mueve la selección (la tabla tiene el foco);
            // así el enlace inicial de datos no deja el formulario en modo edición por accidente.
            if (_cargandoTabla || !_tabla.Focused)
                return;

            int? id = ObtenerIdSeleccionado();
            if (id.HasValue && _repositorio.Exist(id.Value))
                CargarEnFormulario(_repositorio.GetById(id.Value));
        }

        private void CargarEnFormulario(PuntoRecoleccion punto)
        {
            _esNuevo = false;
            _errores.Clear();

            _numId.Value = Math.Clamp(punto.Id, (int)_numId.Minimum, (int)_numId.Maximum);
            _numId.Enabled = false; // el Id no se cambia al editar

            SeleccionarTexto(_cmbNombre, punto.Nombre);
            SeleccionarTexto(_cmbZona, punto.Zona);
            SeleccionarTexto(_cmbTipo, punto.TipoResiduo);

            _numCapacidad.Value = LimitarA(_numCapacidad, punto.CapacidadLitros);
            _numNivel.Value = LimitarA(_numNivel, punto.NivelActualLitros);
            _numX.Value = LimitarA(_numX, punto.CoordX);
            _numY.Value = LimitarA(_numY, punto.CoordY);

            MostrarEstado($"Editando el punto {punto.Id}.", false);
        }

        private void PrepararNuevo()
        {
            _esNuevo = true;
            _errores.Clear();

            int siguienteId = _repositorio.GetAll().Any() ? _repositorio.GetAll().Max(p => p.Id) + 1 : 1;
            _numId.Enabled = true;
            _numId.Value = Math.Clamp(siguienteId, (int)_numId.Minimum, (int)_numId.Maximum);

            _cmbNombre.SelectedIndex = -1;
            _cmbZona.SelectedIndex = -1;
            _cmbTipo.SelectedIndex = 2; // Ordinario
            _numCapacidad.Value = 100;
            _numNivel.Value = 0;
            _numX.Value = 50;
            _numY.Value = 50;

            MostrarEstado("Completa los datos del nuevo punto y pulsa Guardar.", false);
        }

        private static void SeleccionarTexto(ComboBox combo, string texto)
        {
            int indice = combo.FindStringExact(texto);
            combo.SelectedIndex = indice;
        }

        private static decimal LimitarA(NumericUpDown campo, double valor)
        {
            return Math.Clamp((decimal)valor, campo.Minimum, campo.Maximum);
        }

        // =====================================================================
        // Acciones del CRUD
        // =====================================================================

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            _tabla.ClearSelection();
            PrepararNuevo();
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            PuntoRecoleccion punto = LeerFormulario();

            string? errorNegocio = punto.Validar() ?? ValidarNodoUnico(punto);
            if (errorNegocio != null)
            {
                MostrarEstado(errorNegocio, true);
                return;
            }

            try
            {
                if (_esNuevo)
                    _repositorio.Add(punto);
                else
                    _repositorio.Update(punto);

                _repositorio.Commit();
            }
            catch (InvalidOperationException ex)
            {
                MostrarEstado(ex.Message, true);
                return;
            }
            catch (IOException ex)
            {
                MostrarEstado("No se pudo guardar el archivo: " + ex.Message, true);
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarEstado("Sin permiso para guardar el archivo: " + ex.Message, true);
                return;
            }

            string accion = _esNuevo ? "creado" : "actualizado";
            RefrescarTabla();
            SeleccionarFila(punto.Id);
            CargarEnFormulario(punto);
            MostrarEstado($"Punto {punto.Id} {accion} correctamente.", false);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            int? id = ObtenerIdSeleccionado();
            if (_esNuevo || !id.HasValue)
            {
                MostrarEstado("Selecciona un punto de la tabla para eliminarlo.", true);
                return;
            }

            PuntoRecoleccion punto = _repositorio.GetById(id.Value);
            DialogResult respuesta = MessageBox.Show(
                $"¿Eliminar el punto \"{punto.Nombre}\"? Esta acción no se puede deshacer.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                _repositorio.Delete(id.Value);
                _repositorio.Commit();
            }
            catch (IOException ex)
            {
                MostrarEstado("No se pudo guardar el archivo: " + ex.Message, true);
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarEstado("Sin permiso para guardar el archivo: " + ex.Message, true);
                return;
            }

            RefrescarTabla();
            PrepararNuevo();
            MostrarEstado($"Punto {id.Value} eliminado.", false);
        }

        // =====================================================================
        // Validación
        // =====================================================================

        /// <summary>Marca con el ErrorProvider los campos obligatorios que faltan.</summary>
        private bool ValidarFormulario()
        {
            _errores.Clear();
            bool valido = true;

            valido &= ExigirSeleccion(_cmbNombre, "Elige la ubicación del punto.");
            valido &= ExigirSeleccion(_cmbZona, "Elige la zona.");
            valido &= ExigirSeleccion(_cmbTipo, "Elige el tipo de residuo.");

            if (_numNivel.Value > _numCapacidad.Value)
            {
                _errores.SetError(_numNivel, "El nivel no puede superar la capacidad.");
                valido = false;
            }

            if (!valido)
                MostrarEstado("Revisa los campos marcados.", true);

            return valido;
        }

        private bool ExigirSeleccion(ComboBox combo, string mensaje)
        {
            if (combo.SelectedIndex >= 0)
                return true;

            _errores.SetError(combo, mensaje);
            return false;
        }

        /// <summary>Un nodo del mapa admite un solo punto; así cada ruta tiene un destino claro.</summary>
        private string? ValidarNodoUnico(PuntoRecoleccion punto)
        {
            bool esCuarto = punto.Nombre == "Cuarto Central";
            bool zonaAcopio = punto.Zona == PuntoRecoleccion.ZonaAcopio;
            if (esCuarto != zonaAcopio)
                return "El Cuarto Central debe tener la zona Acopio, y ninguna otra ubicación puede usar esa zona.";

            bool repetido = _repositorio.GetAll().Any(p => p.Id != punto.Id && p.NodoGrafo == punto.NodoGrafo);
            return repetido ? $"Ya existe otro punto en \"{punto.NodoGrafo}\"." : null;
        }

        private PuntoRecoleccion LeerFormulario()
        {
            return PuntoRecoleccion.CrearPunto(
                (int)_numId.Value,
                _cmbNombre.SelectedItem?.ToString() ?? string.Empty,
                _cmbZona.SelectedItem?.ToString() ?? string.Empty,
                _cmbTipo.SelectedItem?.ToString() ?? "Ordinario",
                (double)_numCapacidad.Value,
                (double)_numNivel.Value,
                (int)_numX.Value,
                (int)_numY.Value);
        }

        private void MostrarEstado(string mensaje, bool esError)
        {
            _lblEstado.ForeColor = esError ? Color.FromArgb(248, 113, 113) : Color.FromArgb(52, 211, 153);
            _lblEstado.Text = mensaje;
        }
    }
}
