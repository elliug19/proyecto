namespace RutaCircular.Home
{
    partial class ControlMapaRutas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlControlLateral = new Panel();
            lblTituloPanel = new Label();
            btnIniciarSimulacion = new Button();
            lblEstadoSimulacion = new Label();
            btnCalcularDijkstra = new Button();
            btnVaciarPunto = new Button();
            btnCargarDefectos = new Button();
            pnlFichaSeleccion = new Panel();
            lblTituloFicha = new Label();
            lblDetallePunto = new Label();
            pnlMetricasKpi = new Panel();
            pnlKpiAhorro = new Panel();
            lblKpiAhorroValor = new Label();
            lblKpiAhorroTitulo = new Label();
            pnlKpiCritico = new Panel();
            lblKpiCriticoValor = new Label();
            lblKpiCriticoTitulo = new Label();
            lblLogTitulo = new Label();
            lstLogRuta = new ListBox();
            pnlLienzoMapa = new Panel();
            pnlControlLateral.SuspendLayout();
            pnlFichaSeleccion.SuspendLayout();
            pnlMetricasKpi.SuspendLayout();
            pnlKpiAhorro.SuspendLayout();
            pnlKpiCritico.SuspendLayout();
            SuspendLayout();
            // 
            // pnlControlLateral
            // 
            pnlControlLateral.BackColor = Color.FromArgb(33, 28, 32);
            pnlControlLateral.BorderStyle = BorderStyle.None;
            pnlControlLateral.Controls.Add(lblTituloPanel);
            pnlControlLateral.Controls.Add(btnIniciarSimulacion);
            pnlControlLateral.Controls.Add(lblEstadoSimulacion);
            pnlControlLateral.Controls.Add(btnCalcularDijkstra);
            pnlControlLateral.Controls.Add(btnVaciarPunto);
            pnlControlLateral.Controls.Add(btnCargarDefectos);
            pnlControlLateral.Controls.Add(pnlFichaSeleccion);
            pnlControlLateral.Controls.Add(pnlMetricasKpi);
            pnlControlLateral.Controls.Add(lblLogTitulo);
            pnlControlLateral.Controls.Add(lstLogRuta);
            pnlControlLateral.Dock = DockStyle.Right;
            pnlControlLateral.Location = new Point(660, 0);
            pnlControlLateral.Name = "pnlControlLateral";
            pnlControlLateral.Padding = new Padding(15);
            pnlControlLateral.Size = new Size(390, 650);
            pnlControlLateral.TabIndex = 1;
            // 
            // lblTituloPanel
            // 
            lblTituloPanel.AutoSize = true;
            lblTituloPanel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTituloPanel.ForeColor = Color.FromArgb(240, 240, 240);
            lblTituloPanel.Location = new Point(15, 12);
            lblTituloPanel.Name = "lblTituloPanel";
            lblTituloPanel.Size = new Size(183, 19);
            lblTituloPanel.TabIndex = 0;
            lblTituloPanel.Text = "CENTRO DE OPERACIONES";
            // 
            // btnIniciarSimulacion
            // 
            btnIniciarSimulacion.BackColor = Color.FromArgb(5, 150, 105);
            btnIniciarSimulacion.Cursor = Cursors.Hand;
            btnIniciarSimulacion.FlatAppearance.BorderSize = 0;
            btnIniciarSimulacion.FlatStyle = FlatStyle.Flat;
            btnIniciarSimulacion.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnIniciarSimulacion.ForeColor = Color.White;
            btnIniciarSimulacion.Location = new Point(15, 38);
            btnIniciarSimulacion.Name = "btnIniciarSimulacion";
            btnIniciarSimulacion.Size = new Size(356, 38);
            btnIniciarSimulacion.TabIndex = 1;
            btnIniciarSimulacion.Text = "▶  Iniciar Simulación [Timer G(a,t)]";
            btnIniciarSimulacion.UseVisualStyleBackColor = false;
            btnIniciarSimulacion.Click += BtnIniciarSimulacion_Click;
            // 
            // lblEstadoSimulacion
            // 
            lblEstadoSimulacion.AutoSize = true;
            lblEstadoSimulacion.Font = new Font("Segoe UI", 8F);
            lblEstadoSimulacion.ForeColor = Color.FromArgb(160, 160, 170);
            lblEstadoSimulacion.Location = new Point(15, 80);
            lblEstadoSimulacion.Name = "lblEstadoSimulacion";
            lblEstadoSimulacion.Size = new Size(172, 13);
            lblEstadoSimulacion.TabIndex = 2;
            lblEstadoSimulacion.Text = "Estado: En espera (t = 0.0 h transcurrido)";
            // 
            // btnCalcularDijkstra
            // 
            btnCalcularDijkstra.BackColor = Color.FromArgb(79, 70, 229);
            btnCalcularDijkstra.Cursor = Cursors.Hand;
            btnCalcularDijkstra.FlatAppearance.BorderSize = 0;
            btnCalcularDijkstra.FlatStyle = FlatStyle.Flat;
            btnCalcularDijkstra.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCalcularDijkstra.ForeColor = Color.White;
            btnCalcularDijkstra.Location = new Point(15, 100);
            btnCalcularDijkstra.Name = "btnCalcularDijkstra";
            btnCalcularDijkstra.Size = new Size(356, 38);
            btnCalcularDijkstra.TabIndex = 3;
            btnCalcularDijkstra.Text = "⚡  Calcular Ruta Óptima (Dijkstra)";
            btnCalcularDijkstra.UseVisualStyleBackColor = false;
            btnCalcularDijkstra.Click += BtnCalcularDijkstra_Click;
            // 
            // btnVaciarPunto
            // 
            btnVaciarPunto.BackColor = Color.FromArgb(217, 119, 6);
            btnVaciarPunto.Cursor = Cursors.Hand;
            btnVaciarPunto.FlatAppearance.BorderSize = 0;
            btnVaciarPunto.FlatStyle = FlatStyle.Flat;
            btnVaciarPunto.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnVaciarPunto.ForeColor = Color.White;
            btnVaciarPunto.Location = new Point(15, 144);
            btnVaciarPunto.Name = "btnVaciarPunto";
            btnVaciarPunto.Size = new Size(205, 30);
            btnVaciarPunto.TabIndex = 4;
            btnVaciarPunto.Text = "🧹 Vaciar Contenedor";
            btnVaciarPunto.UseVisualStyleBackColor = false;
            btnVaciarPunto.Click += BtnVaciarPunto_Click;
            // 
            // btnCargarDefectos
            // 
            btnCargarDefectos.BackColor = Color.FromArgb(45, 39, 44);
            btnCargarDefectos.Cursor = Cursors.Hand;
            btnCargarDefectos.FlatAppearance.BorderColor = Color.FromArgb(80, 72, 78);
            btnCargarDefectos.FlatStyle = FlatStyle.Flat;
            btnCargarDefectos.Font = new Font("Segoe UI", 8F);
            btnCargarDefectos.ForeColor = Color.FromArgb(210, 210, 215);
            btnCargarDefectos.Location = new Point(226, 144);
            btnCargarDefectos.Name = "btnCargarDefectos";
            btnCargarDefectos.Size = new Size(145, 30);
            btnCargarDefectos.TabIndex = 5;
            btnCargarDefectos.Text = "↺ Restablecer";
            btnCargarDefectos.UseVisualStyleBackColor = false;
            btnCargarDefectos.Click += BtnCargarDefectos_Click;
            // 
            // pnlFichaSeleccion
            // 
            pnlFichaSeleccion.BackColor = Color.FromArgb(40, 34, 39);
            pnlFichaSeleccion.BorderStyle = BorderStyle.FixedSingle;
            pnlFichaSeleccion.Controls.Add(lblTituloFicha);
            pnlFichaSeleccion.Controls.Add(lblDetallePunto);
            pnlFichaSeleccion.Location = new Point(15, 182);
            pnlFichaSeleccion.Name = "pnlFichaSeleccion";
            pnlFichaSeleccion.Padding = new Padding(6);
            pnlFichaSeleccion.Size = new Size(356, 75);
            pnlFichaSeleccion.TabIndex = 6;
            // 
            // lblTituloFicha
            // 
            lblTituloFicha.AutoSize = true;
            lblTituloFicha.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblTituloFicha.ForeColor = Color.FromArgb(160, 160, 170);
            lblTituloFicha.Location = new Point(6, 4);
            lblTituloFicha.Name = "lblTituloFicha";
            lblTituloFicha.Size = new Size(167, 13);
            lblTituloFicha.TabIndex = 0;
            lblTituloFicha.Text = "FICHA TÉCNICA SELECCIONADA";
            // 
            // lblDetallePunto
            // 
            lblDetallePunto.Font = new Font("Segoe UI", 8.5F);
            lblDetallePunto.ForeColor = Color.FromArgb(215, 215, 220);
            lblDetallePunto.Location = new Point(6, 21);
            lblDetallePunto.Name = "lblDetallePunto";
            lblDetallePunto.Size = new Size(342, 48);
            lblDetallePunto.TabIndex = 1;
            lblDetallePunto.Text = "💡 Haz clic en cualquier contenedor del mapa para inspeccionar su nivel y ruta.";
            // 
            // pnlMetricasKpi
            // 
            pnlMetricasKpi.Controls.Add(pnlKpiAhorro);
            pnlMetricasKpi.Controls.Add(pnlKpiCritico);
            pnlMetricasKpi.Location = new Point(15, 265);
            pnlMetricasKpi.Name = "pnlMetricasKpi";
            pnlMetricasKpi.Size = new Size(356, 75);
            pnlMetricasKpi.TabIndex = 7;
            // 
            // pnlKpiAhorro
            // 
            pnlKpiAhorro.BackColor = Color.FromArgb(22, 46, 40);
            pnlKpiAhorro.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiAhorro.Controls.Add(lblKpiAhorroValor);
            pnlKpiAhorro.Controls.Add(lblKpiAhorroTitulo);
            pnlKpiAhorro.Location = new Point(182, 0);
            pnlKpiAhorro.Name = "pnlKpiAhorro";
            pnlKpiAhorro.Size = new Size(174, 75);
            pnlKpiAhorro.TabIndex = 1;
            // 
            // lblKpiAhorroValor
            // 
            lblKpiAhorroValor.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiAhorroValor.ForeColor = Color.FromArgb(52, 211, 153);
            lblKpiAhorroValor.Location = new Point(4, 25);
            lblKpiAhorroValor.Name = "lblKpiAhorroValor";
            lblKpiAhorroValor.Size = new Size(164, 28);
            lblKpiAhorroValor.TabIndex = 1;
            lblKpiAhorroValor.Text = "35.4%";
            lblKpiAhorroValor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKpiAhorroTitulo
            // 
            lblKpiAhorroTitulo.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
            lblKpiAhorroTitulo.ForeColor = Color.FromArgb(110, 231, 183);
            lblKpiAhorroTitulo.Location = new Point(4, 5);
            lblKpiAhorroTitulo.Name = "lblKpiAhorroTitulo";
            lblKpiAhorroTitulo.Size = new Size(164, 18);
            lblKpiAhorroTitulo.TabIndex = 0;
            lblKpiAhorroTitulo.Text = "AHORRO DE RUTA";
            lblKpiAhorroTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlKpiCritico
            // 
            pnlKpiCritico.BackColor = Color.FromArgb(52, 30, 34);
            pnlKpiCritico.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiCritico.Controls.Add(lblKpiCriticoValor);
            pnlKpiCritico.Controls.Add(lblKpiCriticoTitulo);
            pnlKpiCritico.Location = new Point(0, 0);
            pnlKpiCritico.Name = "pnlKpiCritico";
            pnlKpiCritico.Size = new Size(174, 75);
            pnlKpiCritico.TabIndex = 0;
            // 
            // lblKpiCriticoValor
            // 
            lblKpiCriticoValor.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiCriticoValor.ForeColor = Color.FromArgb(248, 113, 113);
            lblKpiCriticoValor.Location = new Point(4, 25);
            lblKpiCriticoValor.Name = "lblKpiCriticoValor";
            lblKpiCriticoValor.Size = new Size(164, 28);
            lblKpiCriticoValor.TabIndex = 1;
            lblKpiCriticoValor.Text = "16.7%";
            lblKpiCriticoValor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKpiCriticoTitulo
            // 
            lblKpiCriticoTitulo.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
            lblKpiCriticoTitulo.ForeColor = Color.FromArgb(252, 165, 165);
            lblKpiCriticoTitulo.Location = new Point(4, 5);
            lblKpiCriticoTitulo.Name = "lblKpiCriticoTitulo";
            lblKpiCriticoTitulo.Size = new Size(164, 18);
            lblKpiCriticoTitulo.TabIndex = 0;
            lblKpiCriticoTitulo.Text = "ESTADO CRÍTICO (ROJO)";
            lblKpiCriticoTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblLogTitulo
            // 
            lblLogTitulo.AutoSize = true;
            lblLogTitulo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLogTitulo.ForeColor = Color.FromArgb(200, 200, 208);
            lblLogTitulo.Location = new Point(15, 348);
            lblLogTitulo.Name = "lblLogTitulo";
            lblLogTitulo.Size = new Size(207, 15);
            lblLogTitulo.TabIndex = 8;
            lblLogTitulo.Text = "CONSOLA DE EJECUCIÓN (DIJKSTRA):";
            // 
            // lstLogRuta
            // 
            lstLogRuta.BackColor = Color.FromArgb(14, 12, 14);
            lstLogRuta.BorderStyle = BorderStyle.None;
            lstLogRuta.Font = new Font("Consolas", 8F);
            lstLogRuta.ForeColor = Color.FromArgb(56, 189, 248);
            lstLogRuta.ItemHeight = 13;
            lstLogRuta.Location = new Point(15, 368);
            lstLogRuta.Name = "lstLogRuta";
            lstLogRuta.Size = new Size(356, 260);
            lstLogRuta.TabIndex = 9;
            // 
            // pnlLienzoMapa
            // 
            pnlLienzoMapa.BackColor = Color.FromArgb(22, 19, 22);
            pnlLienzoMapa.Dock = DockStyle.Fill;
            pnlLienzoMapa.Location = new Point(0, 0);
            pnlLienzoMapa.Name = "pnlLienzoMapa";
            pnlLienzoMapa.Size = new Size(660, 650);
            pnlLienzoMapa.TabIndex = 2;
            pnlLienzoMapa.Paint += PnlLienzoMapa_Paint;
            // 
            // ControlMapaRutas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 22, 25);
            Controls.Add(pnlLienzoMapa);
            Controls.Add(pnlControlLateral);
            Font = new Font("Segoe UI", 9F);
            Name = "ControlMapaRutas";
            Size = new Size(1050, 650);
            pnlControlLateral.ResumeLayout(false);
            pnlControlLateral.PerformLayout();
            pnlFichaSeleccion.ResumeLayout(false);
            pnlFichaSeleccion.PerformLayout();
            pnlMetricasKpi.ResumeLayout(false);
            pnlKpiAhorro.ResumeLayout(false);
            pnlKpiCritico.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlControlLateral;
        private Label lblTituloPanel;
        private Button btnIniciarSimulacion;
        private Label lblEstadoSimulacion;
        private Button btnCalcularDijkstra;
        private Button btnVaciarPunto;
        private Button btnCargarDefectos;
        private Panel pnlFichaSeleccion;
        private Label lblTituloFicha;
        private Label lblDetallePunto;
        private Panel pnlMetricasKpi;
        private Panel pnlKpiCritico;
        private Label lblKpiCriticoTitulo;
        private Label lblKpiCriticoValor;
        private Panel pnlKpiAhorro;
        private Label lblKpiAhorroTitulo;
        private Label lblKpiAhorroValor;
        private Label lblLogTitulo;
        private ListBox lstLogRuta;
        private Panel pnlLienzoMapa;
    }
}
