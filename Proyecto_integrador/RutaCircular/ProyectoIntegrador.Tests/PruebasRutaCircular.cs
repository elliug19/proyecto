using RutaCircular.Domain;
using RutaCircular.Infraestructure;
using RutaCircular.Tools;
using Xunit;

namespace ProyectoIntegrador.Tests
{
    /// <summary>
    /// Casos de prueba de la Tabla VIII del informe (numerados igual) más pruebas de las estructuras propias.
    /// Se ejecutan con: dotnet test
    /// </summary>
    public class PruebasRutaCircular
    {
        private static PuntoRecoleccion Punto(int id, string nombre, string zona, double capacidad, double nivel)
            => PuntoRecoleccion.CrearPunto(id, nombre, zona, "Ordinario", capacidad, nivel, 10, 10);

        /// <summary>Escenario base: un solo contenedor crítico (Plazoleta, 86 %).</summary>
        private static List<PuntoRecoleccion> EscenarioBase() => new List<PuntoRecoleccion>
        {
            Punto(1, "Cuarto Central", PuntoRecoleccion.ZonaAcopio, 1000, 120),
            Punto(2, "Pasillo Central", "Pasillos", 120, 35),
            Punto(3, "Sanitarios", "Baños", 150, 95),
            Punto(4, "Plazoleta de Comidas", "Comidas", 250, 215),
            Punto(5, "Pasillo Sur", "Pasillos", 120, 80),
            Punto(6, "Parqueadero N1", "Parqueadero", 200, 45)
        };

        // ---- Caso 1 y 2: Dijkstra ----
        [Fact]
        public void Caso1_Dijkstra_CuartoAPlazoleta_Es90Metros()
        {
            var grafo = GrafoDijkstra.CrearGrafoCentroComercial();

            ResultadoRuta r = grafo.CalcularRutaMasCorta(GrafoDijkstra.NodoOrigen, "Plazoleta de Comidas");

            Assert.True(r.ExisteCamino);
            Assert.Equal(90, r.DistanciaTotal);
            Assert.Equal(new[] { "Cuarto de Residuos", "Pasillo Central", "Sanitarios", "Plazoleta de Comidas" }, r.NodosRuta);
        }

        [Fact]
        public void Caso2_Dijkstra_NodoInexistente_NoLanzaExcepcion()
        {
            var grafo = GrafoDijkstra.CrearGrafoCentroComercial();

            ResultadoRuta r = grafo.CalcularRutaMasCorta(GrafoDijkstra.NodoOrigen, "No existe");

            Assert.False(r.ExisteCamino);
            Assert.False(string.IsNullOrEmpty(r.DetallePasos));
        }

        // ---- Caso 3: cola de prioridad ----
        [Fact]
        public void Caso3_ColaPrioridad_ExtraeEnOrdenDecrecienteDeLlenado()
        {
            var cola = new ColaPrioridadPuntos();
            foreach (PuntoRecoleccion p in EscenarioBase())
                cola.Encolar(p);

            var porcentajes = new List<double>();
            while (cola.Conteo > 0)
                porcentajes.Add(cola.Desencolar().PorcentajeLlenado);

            Assert.Equal(new[] { 86.0, 66.7, 63.3, 29.2, 22.5, 12.0 }, porcentajes);
        }

        [Fact]
        public void MinHeap_OrdenaCualquierSecuencia()
        {
            var heap = new MinHeap<int>((a, b) => a.CompareTo(b));
            foreach (int n in new[] { 9, 3, 7, 1, 8, 2, 5, 3 })
                heap.Encolar(n);

            var salida = new List<int>();
            while (!heap.EstaVacio)
                salida.Add(heap.Desencolar());

            Assert.Equal(new[] { 1, 2, 3, 3, 5, 7, 8, 9 }, salida);
        }

        // ---- Rutas: fija vs priorizada ----
        [Fact]
        public void Planificador_RutaFija_Mide220Metros()
        {
            var planificador = new PlanificadorRutas(GrafoDijkstra.CrearGrafoCentroComercial());

            PlanRuta fija = planificador.RutaFija(EscenarioBase());

            Assert.Equal(220, fija.DistanciaMetros);
        }

        [Fact]
        public void Planificador_SoloPlazoletaCritica_Mide180MetrosYAhorra18Coma2()
        {
            var planificador = new PlanificadorRutas(GrafoDijkstra.CrearGrafoCentroComercial());
            List<PuntoRecoleccion> puntos = EscenarioBase();

            PlanRuta fija = planificador.RutaFija(puntos);
            PlanRuta priorizada = planificador.RutaPriorizada(puntos, 80);

            Assert.Equal(180, priorizada.DistanciaMetros);
            Assert.Equal(18.2, ModeloMatematico.CalcularEficienciaRecorrido(priorizada.DistanciaMetros, fija.DistanciaMetros));
        }

        [Fact]
        public void Planificador_TresCriticos_VisitaPorLlenadoYMide270Metros()
        {
            var planificador = new PlanificadorRutas(GrafoDijkstra.CrearGrafoCentroComercial());
            List<PuntoRecoleccion> puntos = EscenarioBase();

            PlanRuta priorizada = planificador.RutaPriorizada(puntos, 60); // Plazoleta, Pasillo Sur y Sanitarios

            Assert.Equal(new[] { "Plazoleta de Comidas", "Pasillo Sur", "Sanitarios" }, priorizada.OrdenVisita);
            Assert.Equal(270, priorizada.DistanciaMetros);
        }

        // ---- Casos 4, 5 y 6: persistencia y validación ----
        [Fact]
        public void Caso4_Repositorio_CrearEditarEliminar_PersisteEnArchivo()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"puntos_{Guid.NewGuid():N}.csv");
            try
            {
                var repo = new RepositoryPuntoRecoleccion(ruta);
                repo.Add(Punto(1, "Sanitarios", "Baños", 150, 10));
                repo.Add(Punto(2, "Pasillo Sur", "Pasillos", 120, 20));
                repo.Commit();

                var segundo = new RepositoryPuntoRecoleccion(ruta);
                PuntoRecoleccion editado = segundo.GetById(1);
                editado.NivelActualLitros = 99;
                segundo.Update(editado);
                segundo.Delete(2);
                segundo.Commit();

                var tercero = new RepositoryPuntoRecoleccion(ruta);
                Assert.Single(tercero.GetAll());
                Assert.Equal(99, tercero.GetById(1).NivelActualLitros);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [Fact]
        public void Caso5_Validacion_NivelMayorQueCapacidad_SeRechaza()
        {
            PuntoRecoleccion invalido = Punto(1, "Sanitarios", "Baños", 100, 150);
            PuntoRecoleccion sinNombre = Punto(2, "", "Baños", 100, 10);

            Assert.NotNull(invalido.Validar());
            Assert.NotNull(sinNombre.Validar());
            Assert.Null(Punto(3, "Sanitarios", "Baños", 100, 10).Validar());
        }

        [Fact]
        public void Caso6_ArchivoConLineaDanada_SeOmiteYSeInforma()
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"puntos_{Guid.NewGuid():N}.csv");
            try
            {
                File.WriteAllLines(ruta, new[]
                {
                    "1;Sanitarios;Baños;Ordinario;150.0;95.0;240;310",
                    "esto no es un punto",
                    "3;Pasillo Sur;Pasillos;Reciclable;abc;80.0;330;400"
                });

                var repo = new RepositoryPuntoRecoleccion(ruta);

                Assert.Single(repo.GetAll());
                Assert.Equal(2, repo.LineasInvalidas);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        // ---- Casos 7 y 8: modelo matemático ----
        [Fact]
        public void Caso7_IntegralTemporal_N16_ErrorRelativoMenorQueUnDecimo()
        {
            double numerica = ModeloMatematico.IntegralGeneracionTemporal(0.045, ModeloMatematico.AfluenciaEjemplo, 4, 16);
            double exacta = ModeloMatematico.IntegralEjemploAnalitica(0.045, 4);

            Assert.Equal(93.892, exacta, 3);
            Assert.True(Math.Abs(numerica - exacta) / exacta * 100 < 0.1);
            Assert.Equal(93.901, numerica, 3);
        }

        [Fact]
        public void Caso8_VolumenCilindro_IntegralTripleIgualAFormulaCerrada()
        {
            double porIntegral = ModeloMatematico.VolumenCilindroIntegralTripleLitros(0.30, 0.80);

            Assert.Equal(226.2, Math.Round(porIntegral, 1));
            Assert.Equal(ModeloMatematico.CapacidadContenedorCilindricoLitros(0.30, 0.80), Math.Round(porIntegral, 1));
        }

        [Fact]
        public void GeneracionResiduos_EjemploDelInforme_Da80Litros()
        {
            Assert.Equal(80, ModeloMatematico.GeneracionResiduos(800, 2, 0.05), 6);
        }

        // ---- Estructura propia: lista doble e historial ----
        [Fact]
        public void ListaDoble_AgregaYRecorreEnOrdenYNavega()
        {
            var lista = new ListaDoble<int>();
            lista.LlenarDesdeLista(new[] { 1, 2, 3 });

            Assert.Equal(3, lista.Count);
            Assert.Equal(new[] { 1, 2, 3 }, lista.Recorrer());

            lista.IrAlUltimo();
            Assert.Equal(3, lista.ObtenerActual());
            lista.Anterior();
            Assert.Equal(2, lista.ObtenerActual());
        }

        // ---- Caso 9: exportación asíncrona ----
        [Fact]
        public async Task Caso9_ExportarHistorial_EscribeTodosLosRegistros()
        {
            string rutaHistorial = Path.Combine(Path.GetTempPath(), $"hist_{Guid.NewGuid():N}.csv");
            string rutaExportado = Path.Combine(Path.GetTempPath(), $"export_{Guid.NewGuid():N}.csv");
            try
            {
                var historial = new HistorialRecolecciones(rutaHistorial);
                historial.Registrar(new RegistroRecoleccion(DateTime.Now, 4, "Plazoleta de Comidas", 215, 1.5));
                historial.Registrar(new RegistroRecoleccion(DateTime.Now, 3, "Sanitarios", 95, 2.0));

                int cantidad = await historial.ExportarAsync(rutaExportado);

                Assert.Equal(2, cantidad);
                Assert.Equal(3, File.ReadAllLines(rutaExportado).Length); // encabezado + 2 registros
            }
            finally
            {
                File.Delete(rutaHistorial);
                File.Delete(rutaExportado);
            }
        }
    }
}
