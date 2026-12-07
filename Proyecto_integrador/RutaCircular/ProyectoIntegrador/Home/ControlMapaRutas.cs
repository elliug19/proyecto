using RutaCircular.Domain;
using RutaCircular.Infraestructure;
using RutaCircular.Tools;
using System.Drawing.Drawing2D;

namespace RutaCircular.Home
{
    /// <summary>
    /// Mapa interactivo del centro comercial. Las tarjetas de cada punto de recolección se crean en
    /// tiempo de ejecución (controles dinámicos), se actualizan con un temporizador que aplica el modelo
    /// G(a, t) = k·a·t, y el mapa dibuja el grafo y la ruta calculada con Dijkstra.
    /// </summary>
    public partial class ControlMapaRutas : UserControl
    {
        // ---- Medidas y colores del mapa ----
        private const int AnchoTarjeta = 140;
        private const int AltoTarjeta = 98;
        private const int IntervaloTimerMs = 1500;
        private const int MaximoLineasLog = 200;

        private static readonly Color ColorTarjeta = Color.FromArgb(38, 33, 37);
        private static readonly Color ColorTarjetaSeleccionada = Color.FromArgb(58, 50, 57);
        private static readonly Color ColorTextoClaro = Color.FromArgb(240, 240, 240);
        private static readonly Color ColorTextoTenue = Color.FromArgb(160, 160, 170);
        private static readonly Color ColorVerde = Color.FromArgb(16, 185, 129);
        private static readonly Color ColorAmarillo = Color.FromArgb(245, 158, 11);
        private static readonly Color ColorRojo = Color.FromArgb(239, 68, 68);
        private static readonly Color ColorRuta = Color.FromArgb(52, 211, 153);

        private static readonly Font FuenteNombre = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        private static readonly Font FuenteSecundaria = new Font("Segoe UI", 7.5F);
        private static readonly Font FuenteZona = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
        private static readonly Font FuenteDistancia = new Font("Segoe UI", 6.5F, FontStyle.Bold);

        /// <summary>Posición (en píxeles del lienzo) de cada nodo del grafo.</summary>
        private static readonly Dictionary<string, Point> PosicionNodos =
            new Dictionary<string, Point>(StringComparer.OrdinalIgnoreCase)
            {
                { GrafoDijkstra.NodoOrigen, new Point(115, 240) },
                { "Pasillo Central", new Point(310, 130) },
                { "Sanitarios", new Point(310, 360) },
                { "Plazoleta de Comidas", new Point(530, 240) },
                { "Parqueadero N1", new Point(115, 450) },
                { "Pasillo Sur", new Point(400, 450) }
            };

        
        private static readonly (string Nombre, Rectangle Area, Color Fondo, Color Borde)[] ZonasDecorativas =
        {
            ("ÁREA DE PASILLOS NORTE", new Rectangle(215, 45, 200, 160), Color.FromArgb(36, 32, 52), Color.FromArgb(88, 78, 140)),
            ("BATERÍAS SANITARIAS", new Rectangle(215, 275, 200, 150), Color.FromArgb(24, 40, 52), Color.FromArgb(56, 100, 130)),
            ("PLAZOLETA DE COMIDAS", new Rectangle(435, 130, 200, 200), Color.FromArgb(52, 42, 22), Color.FromArgb(140, 110, 40)),
            ("CUARTO CENTRAL DE ACOPIO", new Rectangle(25, 140, 175, 160), Color.FromArgb(22, 48, 40), Color.FromArgb(46, 120, 95)),
            ("PARQUEADERO Y PASILLO SUR", new Rectangle(25, 360, 480, 150), Color.FromArgb(32, 28, 32), Color.FromArgb(70, 63, 70))
        };

        
        private readonly RepositoryPuntoRecoleccion _repositorio;
        private readonly GrafoDijkstra _grafo;
        private readonly PlanificadorRutas _planificador;
        private readonly HistorialRecolecciones _historial = HistorialRecolecciones.Compartido;
        private readonly Dictionary<int, TarjetaPunto> _tarjetas = new Dictionary<int, TarjetaPunto>();
        private readonly Random _aleatorio = new Random();
        private readonly System.Windows.Forms.Timer _timerSimulacion;

        private HashSet<string> _tramosResaltados = new HashSet<string>();
        private PuntoRecoleccion? _seleccionado;
        private double _tiempoSimuladoHoras;
        private bool _hayCambiosSinGuardar;
        private Button _btnExportar = null!;

        
        private sealed class TarjetaPunto
        {
            public PuntoRecoleccion Punto { get; }
            public Panel Contenedor { get; }
            public Panel BarraEstado { get; }
            public ProgressBar Progreso { get; }
            public Label Detalle { get; }

            public TarjetaPunto(PuntoRecoleccion punto, Panel contenedor, Panel barraEstado, ProgressBar progreso, Label detalle)
            {
                Punto = punto;
                Contenedor = contenedor;
                BarraEstado = barraEstado;
                Progreso = progreso;
                Detalle = detalle;
            }
        }

        public ControlMapaRutas()
        {
            InitializeComponent();

            _repositorio = new RepositoryPuntoRecoleccion(Configuracion.RutaPuntos);
            _grafo = GrafoDijkstra.CrearGrafoCentroComercial();
            _planificador = new PlanificadorRutas(_grafo);

            _timerSimulacion = new System.Windows.Forms.Timer { Interval = IntervaloTimerMs };
            _timerSimulacion.Tick += TimerSimulacion_Tick;

            CrearBotonExportar();

            if (_repositorio.LineasInvalidas > 0)
                AgregarLog($"Aviso: se omitieron {_repositorio.LineasInvalidas} línea(s) dañada(s) del archivo de puntos.");

            if (!_repositorio.GetAll().Any())
                CargarPuntosPorDefecto();

            ConstruirMapaDinamico();
            ActualizarIndicadores();

            Disposed += (s, e) => AlLiberarControl();
        }

        private void CargarPuntosPorDefecto()
        {
            foreach (int id in _repositorio.GetAll().Select(p => p.Id).ToList())
                _repositorio.Delete(id);

            var iniciales = new[]
            {
                PuntoRecoleccion.CrearPunto(1, "Cuarto Central", PuntoRecoleccion.ZonaAcopio, "Ordinario", 1000.0, 120.0, 45, 190),
                PuntoRecoleccion.CrearPunto(2, "Pasillo Central", "Pasillos", "Reciclable", 120.0, 35.0, 240, 80),
                PuntoRecoleccion.CrearPunto(3, "Sanitarios", "Baños", "Ordinario", 150.0, 95.0, 240, 310),
                PuntoRecoleccion.CrearPunto(4, "Plazoleta de Comidas", "Comidas", "Orgánico", 250.0, 215.0, 460, 190),
                PuntoRecoleccion.CrearPunto(5, "Pasillo Sur", "Pasillos", "Reciclable", 120.0, 80.0, 330, 400),
                PuntoRecoleccion.CrearPunto(6, "Parqueadero N1", "Parqueadero", "Ordinario", 200.0, 45.0, 45, 400)
            };

            foreach (PuntoRecoleccion punto in iniciales)
                _repositorio.Add(punto);

            _hayCambiosSinGuardar = true;
            GuardarCambios();
        }

       
        private void ConstruirMapaDinamico()
        {
            foreach (TarjetaPunto tarjeta in _tarjetas.Values)
            {
                pnlLienzoMapa.Controls.Remove(tarjeta.Contenedor);
                tarjeta.Contenedor.Dispose();
            }
            _tarjetas.Clear();

            foreach (PuntoRecoleccion punto in _repositorio.GetAll())
                _tarjetas[punto.Id] = CrearTarjeta(punto);

            ActualizarTarjetas();
            pnlLienzoMapa.Invalidate();
        }

        private TarjetaPunto CrearTarjeta(PuntoRecoleccion punto)
        {
            var contenedor = new Panel
            {
                Size = new Size(AnchoTarjeta, AltoTarjeta),
                Location = new Point(punto.CoordX, punto.CoordY),
                BackColor = ColorTarjeta,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Tag = punto
            };

            var barraEstado = new Panel { Dock = DockStyle.Left, Width = 5, Tag = punto };

            var nombre = new Label
            {
                Text = punto.Nombre,
                Font = FuenteNombre,
                ForeColor = ColorTextoClaro,
                Location = new Point(12, 6),
                Size = new Size(AnchoTarjeta - 18, 20),
                AutoEllipsis = true,
                Tag = punto
            };

            var zona = new Label
            {
                Text = $"{punto.Zona} · {punto.TipoResiduo}",
                Font = FuenteSecundaria,
                ForeColor = ColorTextoTenue,
                Location = new Point(12, 26),
                Size = new Size(AnchoTarjeta - 18, 16),
                AutoEllipsis = true,
                Tag = punto
            };

            var progreso = new ProgressBar
            {
                Location = new Point(12, 48),
                Size = new Size(AnchoTarjeta - 24, 12),
                Maximum = 100,
                Tag = punto
            };

            var detalle = new Label
            {
                Font = FuenteSecundaria,
                Location = new Point(12, 64),
                Size = new Size(AnchoTarjeta - 18, 28),
                Tag = punto
            };

            contenedor.Controls.AddRange(new Control[] { barraEstado, nombre, zona, progreso, detalle });

            contenedor.Click += Tarjeta_Click;
            foreach (Control hijo in contenedor.Controls)
                hijo.Click += Tarjeta_Click;

            pnlLienzoMapa.Controls.Add(contenedor);
            return new TarjetaPunto(punto, contenedor, barraEstado, progreso, detalle);
        }

        
        private void ActualizarTarjetas()
        {
            foreach (TarjetaPunto tarjeta in _tarjetas.Values)
            {
                PuntoRecoleccion punto = tarjeta.Punto;
                Color color = ColorPorNivel(punto.PorcentajeLlenado);

                tarjeta.BarraEstado.BackColor = color;
                tarjeta.Progreso.Value = (int)Math.Clamp(Math.Round(punto.PorcentajeLlenado), 0, 100);
                tarjeta.Detalle.ForeColor = color;
                tarjeta.Detalle.Text =
                    $"{punto.NivelActualLitros:0} / {punto.CapacidadLitros:0} L  ({punto.PorcentajeLlenado:0.0}%){Environment.NewLine}{punto.EstadoCriticidad}";
                tarjeta.Contenedor.BackColor = punto == _seleccionado ? ColorTarjetaSeleccionada : ColorTarjeta;
            }
        }

        private static Color ColorPorNivel(double porcentaje)
        {
            if (porcentaje >= PuntoRecoleccion.UmbralCritico) return ColorRojo;
            if (porcentaje >= PuntoRecoleccion.UmbralAlerta) return ColorAmarillo;
            return ColorVerde;
        }

        private void Tarjeta_Click(object? sender, EventArgs e)
        {
            if (sender is Control control && control.Tag is PuntoRecoleccion punto)
            {
                _seleccionado = punto;
                ActualizarTarjetas();
                MostrarFichaSeleccion();
            }
        }

        private void MostrarFichaSeleccion()
        {
            if (_seleccionado == null)
            {
                lblDetallePunto.ForeColor = ColorTextoTenue;
                lblDetallePunto.Text = "Haz clic en un contenedor del mapa para inspeccionar su nivel y calcular su ruta.";
                return;
            }

            lblDetallePunto.ForeColor = ColorPorNivel(_seleccionado.PorcentajeLlenado);
            lblDetallePunto.Text =
                $"{_seleccionado.Nombre} ({_seleccionado.Zona}){Environment.NewLine}" +
                $"Residuo: {_seleccionado.TipoResiduo} · {_seleccionado.NivelActualLitros:0.0} / {_seleccionado.CapacidadLitros:0.0} L{Environment.NewLine}" +
                $"Estado: {_seleccionado.EstadoCriticidad} ({_seleccionado.PorcentajeLlenado:0.0}%)";
        }

        

        private void BtnIniciarSimulacion_Click(object? sender, EventArgs e)
        {
            if (_timerSimulacion.Enabled)
            {
                _timerSimulacion.Stop();
                btnIniciarSimulacion.Text = "▶  Iniciar Simulación [Timer G(a,t)]";
                btnIniciarSimulacion.BackColor = Color.FromArgb(5, 150, 105);
                GuardarCambios();
            }
            else
            {
                _timerSimulacion.Start();
                btnIniciarSimulacion.Text = "⏸  Pausar Simulación";
                btnIniciarSimulacion.BackColor = Color.FromArgb(220, 38, 38);
            }

            ActualizarEstadoSimulacion();
        }

        private void TimerSimulacion_Tick(object? sender, EventArgs e)
        {
            _tiempoSimuladoHoras += ParametrosSimulacion.PasoHoras;

   
            foreach (PuntoRecoleccion punto in _repositorio.GetAll().ToList())
            {
                double afluencia = ParametrosSimulacion.AfluenciaSimulada(punto.Zona, _aleatorio);
                double k = ParametrosSimulacion.TasaLitrosPorPersona(punto.Zona);
                double generado = ModeloMatematico.GeneracionResiduos(afluencia, ParametrosSimulacion.PasoHoras, k);

                punto.NivelActualLitros = Math.Min(punto.CapacidadLitros, punto.NivelActualLitros + generado);
                _repositorio.Update(punto);
            }

            _hayCambiosSinGuardar = true;
            ActualizarTarjetas();
            ActualizarIndicadores();
            MostrarFichaSeleccion();
            ActualizarEstadoSimulacion();
        }

        private void ActualizarEstadoSimulacion()
        {
            string estado = _timerSimulacion.Enabled ? "Simulando" : "En espera";
            lblEstadoSimulacion.Text = $"Estado: {estado} (t = {_tiempoSimuladoHoras:0.0} h transcurrido)";
        }

        
        private void BtnCalcularDijkstra_Click(object? sender, EventArgs e)
        {
            lstLogRuta.Items.Clear();

            if (_seleccionado != null && _seleccionado.NodoGrafo != GrafoDijkstra.NodoOrigen)
                MostrarRutaHaciaSeleccionado();
            else
                MostrarRutaPriorizada();
        }

        private void MostrarRutaHaciaSeleccionado()
        {
            ResultadoRuta resultado = _grafo.CalcularRutaMasCorta(GrafoDijkstra.NodoOrigen, _seleccionado!.NodoGrafo);

            foreach (string linea in resultado.DetallePasos.Split(Environment.NewLine))
                AgregarLog(linea);

            ResaltarRuta(resultado.NodosRuta);
        }

        private void MostrarRutaPriorizada()
        {
            List<PuntoRecoleccion> puntos = _repositorio.GetAll().ToList();
            PlanRuta priorizada = _planificador.RutaPriorizada(puntos, PuntoRecoleccion.UmbralCritico);
            PlanRuta fija = _planificador.RutaFija(puntos);

            if (priorizada.OrdenVisita.Count == 0)
            {
                AgregarLog("No hay contenedores críticos (>= 80%). No se requiere recorrido.");
                ResaltarRuta(Array.Empty<string>());
                return;
            }

            AgregarLog("Ruta priorizada (cola de prioridad + Dijkstra):");
            AgregarLog("Orden de atención: " + string.Join(" > ", priorizada.OrdenVisita));
            foreach (string tramo in priorizada.Tramos)
                AgregarLog(tramo);

            double ahorro = ModeloMatematico.CalcularEficienciaRecorrido(priorizada.DistanciaMetros, fija.DistanciaMetros);
            AgregarLog($"Recorrido priorizado: {priorizada.DistanciaMetros:0.#} m");
            AgregarLog($"Recorrido fijo tradicional: {fija.DistanciaMetros:0.#} m");
            AgregarLog($"Ahorro de recorrido: {ahorro:0.0}%");

            ResaltarRuta(priorizada.Nodos);
        }

        private void ResaltarRuta(IEnumerable<string> nodosRuta)
        {
            _tramosResaltados = new HashSet<string>();
            string? anterior = null;

            foreach (string nodo in nodosRuta)
            {
                if (anterior != null)
                    _tramosResaltados.Add(ClaveTramo(anterior, nodo));
                anterior = nodo;
            }

            pnlLienzoMapa.Invalidate();
        }

        private static string ClaveTramo(string a, string b)
        {
            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase) < 0 ? $"{a}|{b}" : $"{b}|{a}";
        }

       
        private void BtnVaciarPunto_Click(object? sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                MessageBox.Show("Primero selecciona un contenedor en el mapa.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double litros = _seleccionado.NivelActualLitros;
            if (litros <= 0)
            {
                AgregarLog($"{_seleccionado.Nombre} ya está vacío.");
                return;
            }

            bool historialGuardado = _historial.Registrar(new RegistroRecoleccion(
                DateTime.Now, _seleccionado.Id, _seleccionado.Nombre, litros, _tiempoSimuladoHoras));

            _seleccionado.NivelActualLitros = 0;
            _repositorio.Update(_seleccionado);
            _hayCambiosSinGuardar = true;
            GuardarCambios();

            AgregarLog($"Recolección registrada: {_seleccionado.Nombre}, {litros:0.0} L.");
            if (!historialGuardado)
                AgregarLog("Aviso: no se pudo escribir el archivo del historial.");

            ActualizarTarjetas();
            ActualizarIndicadores();
            MostrarFichaSeleccion();
        }

        private void BtnCargarDefectos_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "Se reemplazarán los puntos actuales por el escenario base. ¿Continuar?",
                "Restablecer datos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            _timerSimulacion.Stop();
            btnIniciarSimulacion.Text = "▶  Iniciar Simulación [Timer G(a,t)]";
            btnIniciarSimulacion.BackColor = Color.FromArgb(5, 150, 105);

            CargarPuntosPorDefecto();
            _tiempoSimuladoHoras = 0;
            _seleccionado = null;
            ResaltarRuta(Array.Empty<string>());
            ConstruirMapaDinamico();
            ActualizarIndicadores();
            MostrarFichaSeleccion();
            ActualizarEstadoSimulacion();
            AgregarLog("Escenario base restablecido.");
        }

        

        private void ActualizarIndicadores()
        {
            List<PuntoRecoleccion> puntos = _repositorio.GetAll().ToList();

            int criticos = puntos.Count(p => p.PorcentajeLlenado >= PuntoRecoleccion.UmbralCritico);
            double porcentajeCriticos = puntos.Count == 0 ? 0 : 100.0 * criticos / puntos.Count;
            lblKpiCriticoValor.Text = $"{porcentajeCriticos:0.0}%";

            PlanRuta priorizada = _planificador.RutaPriorizada(puntos, PuntoRecoleccion.UmbralCritico);
            PlanRuta fija = _planificador.RutaFija(puntos);

            lblKpiAhorroValor.Text = priorizada.OrdenVisita.Count == 0
                ? "—"
                : $"{ModeloMatematico.CalcularEficienciaRecorrido(priorizada.DistanciaMetros, fija.DistanciaMetros):0.0}%";
        }

        
        private void PnlLienzoMapa_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DibujarCuadricula(g);

            foreach (var zona in ZonasDecorativas)
                DibujarZonaDecorativa(g, zona.Nombre, zona.Area, zona.Fondo, zona.Borde);

            DibujarGrafo(g);
        }

        private void DibujarCuadricula(Graphics g)
        {
            using var lapiz = new Pen(Color.FromArgb(36, 31, 36), 1);

            for (int x = 0; x < pnlLienzoMapa.Width; x += 35)
                g.DrawLine(lapiz, x, 0, x, pnlLienzoMapa.Height);

            for (int y = 0; y < pnlLienzoMapa.Height; y += 35)
                g.DrawLine(lapiz, 0, y, pnlLienzoMapa.Width, y);
        }

        private static void DibujarZonaDecorativa(Graphics g, string nombre, Rectangle area, Color fondo, Color borde)
        {
            using var pincelFondo = new SolidBrush(fondo);
            using var lapizBorde = new Pen(borde, 1.5f);
            using var pincelTexto = new SolidBrush(Color.FromArgb(150, 150, 160));

            g.FillRectangle(pincelFondo, area);
            g.DrawRectangle(lapizBorde, area);
            g.DrawString(nombre, FuenteZona, pincelTexto, area.X + 6, area.Y + 5);
        }

        
        private void DibujarGrafo(Graphics g)
        {
            using var lapizNormal = new Pen(Color.FromArgb(129, 140, 248), 3) { DashStyle = DashStyle.Dash };
            using var lapizRuta = new Pen(ColorRuta, 5);

            foreach (var (origen, destino, metros) in _grafo.ObtenerAristas())
            {
                if (!PosicionNodos.TryGetValue(origen, out Point a) || !PosicionNodos.TryGetValue(destino, out Point b))
                    continue;

                bool enRuta = _tramosResaltados.Contains(ClaveTramo(origen, destino));
                DibujarArista(g, enRuta ? lapizRuta : lapizNormal, a, b, $"{metros:0} m");
            }

            using var pincelNodo = new SolidBrush(Color.FromArgb(230, 230, 235));
            foreach (var par in PosicionNodos)
            {
                int diametro = par.Key == GrafoDijkstra.NodoOrigen ? 14 : 10;
                g.FillEllipse(pincelNodo, par.Value.X - diametro / 2, par.Value.Y - diametro / 2, diametro, diametro);
            }
        }

        private static void DibujarArista(Graphics g, Pen lapiz, Point a, Point b, string etiqueta)
        {
            g.DrawLine(lapiz, a, b);

            int medioX = (a.X + b.X) / 2;
            int medioY = (a.Y + b.Y) / 2;

            using var pincelFondo = new SolidBrush(Color.FromArgb(33, 28, 32));
            using var lapizBorde = new Pen(Color.FromArgb(79, 70, 150), 1);
            using var pincelTexto = new SolidBrush(Color.FromArgb(165, 180, 252));

            g.FillRectangle(pincelFondo, medioX - 15, medioY - 8, 30, 16);
            g.DrawRectangle(lapizBorde, medioX - 15, medioY - 8, 30, 16);
            g.DrawString(etiqueta, FuenteDistancia, pincelTexto, medioX - 12, medioY - 6);
        }

        

        private void CrearBotonExportar()
        {
            lstLogRuta.Height = 200;

            _btnExportar = new Button
            {
                Text = "💾  Exportar historial (CSV)",
                Location = new Point(15, 576),
                Size = new Size(356, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnExportar.FlatAppearance.BorderSize = 0;
            _btnExportar.Click += BtnExportar_Click;

            pnlControlLateral.Controls.Add(_btnExportar);
        }

        private async void BtnExportar_Click(object? sender, EventArgs e)
        {
            using var dialogo = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"historial_recolecciones_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dialogo.ShowDialog() != DialogResult.OK)
                return;

            _btnExportar.Enabled = false;
            AgregarLog("Exportando historial...");

            try
            {
                int cantidad = await _historial.ExportarAsync(dialogo.FileName);
                AgregarLog($"Historial exportado: {cantidad} registro(s).");
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudo escribir el archivo: " + ex.Message, "Error al exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("No tienes permiso para escribir en esa ubicación: " + ex.Message, "Error al exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnExportar.Enabled = true;
            }
        }

        

        private void AgregarLog(string linea)
        {
            lstLogRuta.Items.Add(linea);

            while (lstLogRuta.Items.Count > MaximoLineasLog)
                lstLogRuta.Items.RemoveAt(0);

            lstLogRuta.TopIndex = Math.Max(0, lstLogRuta.Items.Count - 1);
        }

        
        private void GuardarCambios()
        {
            if (!_hayCambiosSinGuardar)
                return;

            try
            {
                _repositorio.Commit();
                _hayCambiosSinGuardar = false;
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudo guardar el archivo de puntos: " + ex.Message, "Error al guardar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("No hay permiso para guardar el archivo de puntos: " + ex.Message, "Error al guardar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AlLiberarControl()
        {
            _timerSimulacion.Stop();
            _timerSimulacion.Dispose();
            GuardarCambios();
        }
    }
}
