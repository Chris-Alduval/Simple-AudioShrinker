using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Conversor_Archivos_Audio
{
    /// <summary>
    /// Diálogo flotante que muestra resultados de cover art como filas
    /// con imagen a la derecha y texto a la izquierda.
    /// Incluye hover interactivo y selección por clic.
    /// </summary>
    public class CoverArtSelectorDialog : Form
    {
        public CoverArtResultado? ResultadoSeleccionado { get; private set; }

        private readonly List<CoverArtResultado> _resultados;
        private readonly int _archivosSeleccionados;

        private Panel _panelLista = null!;
        private Label _lblTitulo = null!;
        private Label _lblInfo = null!;
        private Button _btnCancelar = null!;
        private FlowLayoutPanel _flowResultados = null!;

        // Constantes de diseño de cada fila
        private const int FILA_ALTO = 90;
        private const int IMAGEN_ANCHO = 80;
        private const int IMAGEN_ALTO = 80;
        private const int FILA_PADDING = 8;
        private const int FILA_MARGEN = 6;

        // Colores
        private static readonly Color ColorFondo = Color.FromArgb(28, 28, 32);
        private static readonly Color ColorFilaNormal = Color.FromArgb(38, 38, 44);
        private static readonly Color ColorFilaHover = Color.FromArgb(55, 55, 65);
        private static readonly Color ColorFilaSel = Color.FromArgb(60, 90, 150);
        private static readonly Color ColorTextoTitulo = Color.FromArgb(230, 230, 235);
        private static readonly Color ColorTextoSub = Color.FromArgb(160, 160, 170);
        private static readonly Color ColorTextoFuente = Color.FromArgb(100, 160, 220);
        private static readonly Color ColorBorde = Color.FromArgb(60, 60, 70);
        private TextBox textBox1;
        private static readonly Color ColorAcentuado = Color.FromArgb(80, 120, 200);

        public CoverArtSelectorDialog(
            List<CoverArtResultado> resultados,
            int archivosSeleccionados,
            string fuente)
        {
            _resultados = resultados;
            _archivosSeleccionados = archivosSeleccionados;

            InicializarFormulario(fuente);
            ConstruirUI();
            PoblarResultados();
        }

        private void InicializarFormulario(string fuente)
        {
            Text = $"Seleccionar Cover Art — {fuente}";
            Width = 560;
            Height = 560;
            MinimumSize = new Size(500, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            BackColor = ColorFondo;
            ForeColor = ColorTextoTitulo;
        }

        private void ConstruirUI()
        {
            // ── Cabecera ─────────────────────────────────────────────────────
            var panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(20, 20, 26),
                Padding = new Padding(14, 10, 14, 0)
            };

            _lblTitulo = new Label
            {
                Text = "Elige una carátula",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = ColorTextoTitulo,
                AutoSize = true,
                Location = new Point(14, 10)
            };

            _lblInfo = new Label
            {
                Font = new Font("Segoe UI", 9f),
                ForeColor = ColorTextoSub,
                AutoSize = true,
                Location = new Point(14, 36)
            };

            _lblInfo.Text = _archivosSeleccionados > 1
                ? $"Se aplicará a {_archivosSeleccionados} archivos seleccionados"
                : "Se aplicará al archivo seleccionado";

            panelHeader.Controls.Add(_lblTitulo);
            panelHeader.Controls.Add(_lblInfo);

            // ── Lista de resultados ───────────────────────────────────────────
            _flowResultados = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = ColorFondo,
                Padding = new Padding(10, 8, 10, 8)
            };

            // ── Pie con botón cancelar ────────────────────────────────────────
            var panelPie = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(20, 20, 26)
            };

            _btnCancelar = new Button
            {
                Text = "Cancelar",
                Width = 100,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(50, 50, 60),
                ForeColor = ColorTextoTitulo,
                Font = new Font("Segoe UI", 9f),
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            _btnCancelar.FlatAppearance.BorderColor = ColorBorde;
            _btnCancelar.Location = new Point(panelPie.Width - 118, 10);
            _btnCancelar.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            _btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // Hover en botón cancelar
            _btnCancelar.MouseEnter += (s, e) =>
                _btnCancelar.BackColor = Color.FromArgb(70, 70, 85);
            _btnCancelar.MouseLeave += (s, e) =>
                _btnCancelar.BackColor = Color.FromArgb(50, 50, 60);

            panelPie.Controls.Add(_btnCancelar);

            Controls.Add(_flowResultados);
            Controls.Add(panelHeader);
            Controls.Add(panelPie);

            CancelButton = _btnCancelar;
        }

        private void PoblarResultados()
        {
            if (_resultados.Count == 0)
            {
                var lblVacio = new Label
                {
                    Text = "No se encontraron resultados.",
                    ForeColor = ColorTextoSub,
                    Font = new Font("Segoe UI", 10f),
                    AutoSize = true,
                    Margin = new Padding(10, 20, 0, 0)
                };
                _flowResultados.Controls.Add(lblVacio);
                return;
            }

            foreach (var resultado in _resultados)
                _flowResultados.Controls.Add(CrearFilaResultado(resultado));
        }

        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(24, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(282, 23);
            textBox1.TabIndex = 0;
            // 
            // CoverArtSelectorDialog
            // 
            ClientSize = new Size(562, 353);
            Controls.Add(textBox1);
            Name = "CoverArtSelectorDialog";
            ResumeLayout(false);
            PerformLayout();

        }

        /// <summary>
        /// Crea un panel de fila con imagen a la derecha, texto a la izquierda
        /// y efecto hover interactivo.
        /// </summary>
        private Panel CrearFilaResultado(CoverArtResultado resultado)
        {
            var fila = new Panel
            {
                Width = _flowResultados.ClientSize.Width - 24,
                Height = FILA_ALTO,
                BackColor = ColorFilaNormal,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, FILA_MARGEN)
            };

            // Borde redondeado simulado con Paint
            fila.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(ColorBorde, 1);
                g.DrawRectangle(pen, 0, 0, fila.Width - 1, fila.Height - 1);
            };

            // ── PictureBox de la imagen (derecha) ─────────────────────────────
            var pbx = new PictureBox
            {
                Width = IMAGEN_ANCHO,
                Height = IMAGEN_ALTO,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(20, 20, 26),
                Location = new Point(fila.Width - IMAGEN_ANCHO - FILA_PADDING, FILA_PADDING)
            };

            if (resultado.Imagen != null)
                pbx.Image = resultado.Imagen;

            // ── Etiquetas de texto (izquierda) ────────────────────────────────
            int xTexto = FILA_PADDING;
            int anchoTexto = fila.Width - IMAGEN_ANCHO - FILA_PADDING * 3 - 8;

            var lblAlbum = new Label
            {
                Text = resultado.Album.Length > 0 ? resultado.Album : "(sin título)",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = ColorTextoTitulo,
                Location = new Point(xTexto, 10),
                Width = anchoTexto,
                AutoSize = false
            };

            var lblArtista = new Label
            {
                Text = resultado.Artista.Length > 0 ? resultado.Artista : "—",
                Font = new Font("Segoe UI", 9f),
                ForeColor = ColorTextoSub,
                Location = new Point(xTexto, 32),
                Width = anchoTexto,
                AutoSize = false
            };

            var lblAnio = new Label
            {
                Text = resultado.Anio.Length > 0 ? resultado.Anio : "",
                Font = new Font("Segoe UI", 8f),
                ForeColor = ColorTextoSub,
                Location = new Point(xTexto, 52),
                Width = anchoTexto / 2,
                AutoSize = false
            };

            var lblFuente = new Label
            {
                Text = resultado.Fuente,
                Font = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = ColorTextoFuente,
                Location = new Point(xTexto, 68),
                Width = anchoTexto,
                AutoSize = false
            };

            fila.Controls.AddRange(new Control[]
            {
                pbx, lblAlbum, lblArtista, lblAnio, lblFuente
            });

            // ── Hover y selección ─────────────────────────────────────────────
            void AplicarHover(bool activo)
            {
                fila.BackColor = activo ? ColorFilaHover : ColorFilaNormal;
            }

            void Seleccionar()
            {
                // Restaurar todas las filas
                foreach (Control c in _flowResultados.Controls)
                    if (c is Panel p) p.BackColor = ColorFilaNormal;

                fila.BackColor = ColorFilaSel;
                ResultadoSeleccionado = resultado;
                DialogResult = DialogResult.OK;
                Close();
            }

            // Propagar eventos de hover y clic a todos los controles hijo
            foreach (Control ctrl in new Control[]
                { fila, pbx, lblAlbum, lblArtista, lblAnio, lblFuente })
            {
                ctrl.MouseEnter += (s, e) => AplicarHover(true);
                ctrl.MouseLeave += (s, e) =>
                {
                    // Solo quitar hover si el cursor salió realmente de la fila
                    if (!fila.ClientRectangle.Contains(
                            fila.PointToClient(Cursor.Position)))
                        AplicarHover(false);
                };
                ctrl.Click += (s, e) => Seleccionar();
            }

            // Resize dinámico cuando cambia el ancho del FlowPanel
            _flowResultados.Resize += (s, e) =>
            {
                fila.Width = _flowResultados.ClientSize.Width - 24;
                pbx.Location = new Point(fila.Width - IMAGEN_ANCHO - FILA_PADDING, FILA_PADDING);
                int nuevoAncho = fila.Width - IMAGEN_ANCHO - FILA_PADDING * 3 - 8;
                lblAlbum.Width = nuevoAncho;
                lblArtista.Width = nuevoAncho;
                lblAnio.Width = nuevoAncho / 2;
                lblFuente.Width = nuevoAncho;
            };

            return fila;
        }
    }
}
