using RutaCircular.Domain;
using RutaCircular.Infraestructure;
using RutaCircular.Tools;

namespace RutaCircular.Home
{
    /// <summary>
    /// Tablero de indicadores: tarjetas con los KPI, barras de llenado en orden de prioridad (cola de
    /// prioridad), comparación de recorridos, historial de recolecciones (lista doble) y verificación
    /// numérica de las integrales del modelo matemático. Se construye por código.
    /// </summary>
    public class ControlDashboard : UserControl
    {
        private static readonly Color ColorFondo = Color.FromArgb(26, 22, 25);
        private static readonly Color ColorPanel = Color.FromArgb(33, 28, 32);
        private static readonly Color ColorTexto = Color.FromArgb(235, 235, 235);
        private static readonly Color ColorTextoTenue = Color.FromArgb(160, 160, 170);
        private static readonly Color ColorVerde = Color.FromArgb(16, 185, 129);
        private static readonly Color ColorAmarillo = Color.FromArgb(245, 158, 11);
        private static readonly Color ColorRojo = Color.FromArgb(239, 68, 68);

        private const int AlturaFilaBarra = 34;

        private readonly RepositoryPuntoRecoleccion _repositorio;
        private readonly PlanificadorRutas _planificador = new PlanificadorRutas(GrafoDijkstra.CrearGrafoCentroComercial());
        private readonly HistorialRecolecciones _historial = HistorialRecolecciones.Compartido;

        private readonly FlowLayoutPanel _panelKpi = new FlowLayoutPanel();
        private readonly Panel _panelBarras = new Panel();
        private readonly DataGridView _tablaHistorial = new DataGridView();
        private readonly Label _lblMatematica = new Label();

        private List<PuntoRecoleccion> _enOrdenDePrioridad = new List<PuntoRecoleccion>();

        public ControlDashboard()
        {
            _repositorio = new RepositoryPuntoRecoleccion(Configuracion.RutaPuntos);

            BackColor = ColorFondo;
            Font = new Font("Segoe UI", 9F);

            ConstruirInterfaz();
            Actualizar();
        }

        // =====================================================================
        // Construcción de la interfaz
        // =====================================================================

        private void ConstruirInterfaz()
        {
            var titulo = new Label
            {
                Text = "DASHBOARD DE INDICADORES",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = ColorTexto,
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(15, 12, 0, 0)
            };

            _panelKpi.Dock = DockStyle.Top;
            _panelKpi.Height = 110;
            _panelKpi.Padding = new Padding(10, 5, 10, 5);

            var panelInferior = ConstruirPanelInferior();

            _panelBarras.Dock = DockStyle.Fill;
            _panelBarras.BackColor = ColorFondo;
            _panelBarras.Paint += PanelBarras_Paint;

            Controls.Add(_panelBarras);
            Controls.Add(panelInferior);
            Controls.Add(_panelKpi);
            Controls.Add(titulo);
            _panelBarras.BringToFront();
        }

        private Panel ConstruirPanelInferior()
        {
            var panel = new Panel { Dock = DockStyle.Bottom, Height = 230, BackColor = ColorPanel, Padding = new Padding(10) };

            var panelMatematica = new Panel { Dock = DockStyle.Right, Width = 430, BackColor = ColorPanel };
            var tituloMatematica = new Label
            {
                Text = "VERIFICACIÓN NUMÉRICA (CÁLCULO MULTIVARIABLE)",
                ForeColor = ColorTextoTenue,
                Dock = DockStyle.Top,
                Height = 22
            };
            _lblMatematica.Dock = DockStyle.Fill;
            _lblMatematica.ForeColor = ColorTexto;
            _lblMatematica.Font = new Font("Consolas", 8.5F);
            panelMatematica.Controls.Add(_lblMatematica);
            panelMatematica.Controls.Add(tituloMatematica);

            var tituloHistorial = new Label
            {
                Text = "HISTORIAL DE RECOLECCIONES (LISTA DOBLE)",
                ForeColor = ColorTextoTenue,
                Dock = DockStyle.Top,
                Height = 22
            };

            ConfigurarTablaHistorial();

            panel.Controls.Add(_tablaHistorial);
            panel.Controls.Add(tituloHistorial);
            panel.Controls.Add(panelMatematica);
            _tablaHistorial.BringToFront();

            return panel;
        }

        private void ConfigurarTablaHistorial()
        {
            _tablaHistorial.Dock = DockStyle.Fill;
            _tablaHistorial.ReadOnly = true;
            _tablaHistorial.AllowUserToAddRows = false;
            _tablaHistorial.RowHeadersVisible = false;
            _tablaHistorial.BorderStyle = BorderStyle.None;
            _tablaHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _tablaHistorial.BackgroundColor = ColorPanel;
            _tablaHistorial.EnableHeadersVisualStyles = false;
            _tablaHistorial.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 45, 51);
            _tablaHistorial.ColumnHeadersDefaultCellStyle.ForeColor = ColorTexto;
            _tablaHistorial.DefaultCellStyle.BackColor = ColorPanel;
            _tablaHistorial.DefaultCellStyle.ForeColor = ColorTexto;
            _tablaHistorial.GridColor = Color.FromArgb(52, 45, 51);
        }

        // =====================================================================
        // Datos
        // =====================================================================

        private void Actualizar()
        {
            List<PuntoRecoleccion> puntos = _repositorio.GetAll().ToList();

            // La cola de prioridad entrega los puntos del más lleno al menos lleno.
            var cola = new ColaPrioridadPuntos();
            foreach (PuntoRecoleccion punto in puntos)
                cola.Encolar(punto);
            _enOrdenDePrioridad = cola.ObtenerTodosPriorizados().ToList();

            ActualizarKpi(puntos);
            ActualizarHistorial();
            ActualizarVerificacionMatematica();
            _panelBarras.Invalidate();
        }

        private void ActualizarKpi(List<PuntoRecoleccion> puntos)
        {
            _panelKpi.Controls.Clear();

            int criticos = puntos.Count(p => p.PorcentajeLlenado >= PuntoRecoleccion.UmbralCritico);
            double porcentajeCriticos = puntos.Count == 0 ? 0 : 100.0 * criticos / puntos.Count;
            double litros = puntos.Sum(p => p.NivelActualLitros);
            double capacidad = puntos.Sum(p => p.CapacidadLitros);

            PlanRuta fija = _planificador.RutaFija(puntos);
            PlanRuta priorizada = _planificador.RutaPriorizada(puntos, PuntoRecoleccion.UmbralCritico);

            string ahorro = priorizada.OrdenVisita.Count == 0
                ? "—"
                : $"{ModeloMatematico.CalcularEficienciaRecorrido(priorizada.DistanciaMetros, fija.DistanciaMetros):0.0}%";

            AgregarKpi("PUNTOS REGISTRADOS", puntos.Count.ToString(), ColorTexto);
            AgregarKpi("CONTENEDORES CRÍTICOS", $"{criticos}  ({porcentajeCriticos:0.0}%)", criticos > 0 ? ColorRojo : ColorVerde);
            AgregarKpi("LITROS EN CONTENEDORES", $"{litros:0} / {capacidad:0}", ColorTexto);
            AgregarKpi("RECORRIDO FIJO / PRIORIZADO", $"{fija.DistanciaMetros:0} m / {priorizada.DistanciaMetros:0} m", ColorTexto);
            AgregarKpi("AHORRO DE RECORRIDO", ahorro, ColorAmarillo);
            AgregarKpi("LITROS RECOLECTADOS (HISTORIAL)", $"{_historial.TotalLitros():0.0}", ColorVerde);
        }

        private void AgregarKpi(string titulo, string valor, Color colorValor)
        {
            var tarjeta = new Panel
            {
                Size = new Size(200, 90),
                BackColor = ColorPanel,
                Margin = new Padding(5)
            };

            tarjeta.Controls.Add(new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = colorValor,
                Location = new Point(8, 32),
                Size = new Size(185, 30),
                AutoEllipsis = true
            });

            tarjeta.Controls.Add(new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = ColorTextoTenue,
                Location = new Point(8, 8),
                Size = new Size(185, 20),
                AutoEllipsis = true
            });

            _panelKpi.Controls.Add(tarjeta);
        }

        private void ActualizarHistorial()
        {
            _tablaHistorial.DataSource = _historial.Todos()
                .Reverse()
                .Select(r => new
                {
                    Fecha = r.FechaHora.ToString("yyyy-MM-dd HH:mm"),
                    Punto = r.NombrePunto,
                    Litros = r.LitrosRecogidos.ToString("0.0"),
                    HorasSimuladas = r.HorasSimuladas.ToString("0.0")
                })
                .ToList();
        }

        /// <summary>
        /// Muestra el resultado de las integrales numéricas junto al valor exacto, como prueba del modelo.
        /// </summary>
        private void ActualizarVerificacionMatematica()
        {
            const double K = 0.045;
            const double Horas = 4;
            const int Subdivisiones = 16;

            double numerica = ModeloMatematico.IntegralGeneracionTemporal(K, ModeloMatematico.AfluenciaEjemplo, Horas, Subdivisiones);
            double exacta = ModeloMatematico.IntegralEjemploAnalitica(K, Horas);
            double errorRelativo = Math.Abs(numerica - exacta) / exacta * 100.0;

            double volumenIntegral = ModeloMatematico.VolumenCilindroIntegralTripleLitros(0.30, 0.80);
            double volumenCerrado = ModeloMatematico.CapacidadContenedorCilindricoLitros(0.30, 0.80);

            double acumuladaZona = ModeloMatematico.GeneracionAcumuladaZona(
                K, (x, y, t) => ModeloMatematico.AfluenciaEjemplo(t) / 100.0,
                0, 10, 0, 10, Horas, 10, 10, Subdivisiones);

            _lblMatematica.Text =
                $"G(T) = ∫ k·a(t) dt,  T = {Horas:0} h, n = {Subdivisiones}{Environment.NewLine}" +
                $"  numérica = {numerica:0.000} L{Environment.NewLine}" +
                $"  exacta   = {exacta:0.000} L  (error {errorRelativo:0.0000}%){Environment.NewLine}{Environment.NewLine}" +
                $"V = ∭ r dz dr dθ  (r = 0.30 m, h = 0.80 m){Environment.NewLine}" +
                $"  integral = {volumenIntegral:0.0} L{Environment.NewLine}" +
                $"  π r² h   = {volumenCerrado:0.0} L{Environment.NewLine}{Environment.NewLine}" +
                $"Zona 10×10 m, densidad a(t)/100 personas/m²:{Environment.NewLine}" +
                $"  ∬ k·ρ dA dt = {acumuladaZona:0.000} L";
        }

        // =====================================================================
        // Dibujo de barras
        // =====================================================================

        private void PanelBarras_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using var fuenteTitulo = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            using var fuenteTexto = new Font("Segoe UI", 8.5F);
            using var pincelTexto = new SolidBrush(ColorTexto);
            using var pincelTenue = new SolidBrush(ColorTextoTenue);
            using var pincelFondoBarra = new SolidBrush(Color.FromArgb(48, 42, 47));

            g.DrawString("ORDEN DE ATENCIÓN (COLA DE PRIORIDAD: MÁS LLENO PRIMERO)", fuenteTitulo, pincelTenue, 15, 8);

            const int XNombre = 15;
            const int XBarra = 200;
            int anchoBarra = Math.Max(100, _panelBarras.Width - XBarra - 110);
            int y = 36;

            for (int i = 0; i < _enOrdenDePrioridad.Count; i++)
            {
                PuntoRecoleccion punto = _enOrdenDePrioridad[i];
                double porcentaje = punto.PorcentajeLlenado;

                using var pincelBarra = new SolidBrush(ColorPorNivel(porcentaje));

                g.DrawString($"{i + 1}. {punto.Nombre}", fuenteTexto, pincelTexto, XNombre, y + 4);
                g.FillRectangle(pincelFondoBarra, XBarra, y + 4, anchoBarra, 16);
                g.FillRectangle(pincelBarra, XBarra, y + 4, (int)(anchoBarra * porcentaje / 100.0), 16);
                g.DrawString($"{porcentaje:0.0}%  {punto.EstadoCriticidad}", fuenteTexto, pincelTexto, XBarra + anchoBarra + 8, y + 3);

                y += AlturaFilaBarra;
            }
        }

        private static Color ColorPorNivel(double porcentaje)
        {
            if (porcentaje >= PuntoRecoleccion.UmbralCritico) return ColorRojo;
            if (porcentaje >= PuntoRecoleccion.UmbralAlerta) return ColorAmarillo;
            return ColorVerde;
        }
    }
}
