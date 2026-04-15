using System.Collections.Generic;
using System.Windows.Forms;

namespace Conversor_Archivos_Audio
{
    /// <summary>
    /// Diálogo que muestra los resultados de MusicBrainz para que
    /// el usuario elija cuál aplicar al archivo.
    /// </summary>
    public class MusicBrainzSelectorDialog : Form
    {
        private readonly ListBox  _listBox;
        private readonly Button   _btnAceptar;
        private readonly Button   _btnCancelar;
        private readonly Label    _lblInstruccion;

        public MusicBrainzResultado? ResultadoSeleccionado { get; private set; }

        public MusicBrainzSelectorDialog(
            string nombreArchivo,
            List<MusicBrainzResultado> resultados)
        {
            Text            = "Seleccionar metadatos — MusicBrainz";
            Width           = 700;
            Height          = 380;
            MinimumSize     = new System.Drawing.Size(600, 340);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;

            _lblInstruccion = new Label
            {
                Text      = $"Archivo: {nombreArchivo}\n" +
                            "Selecciona el resultado más adecuado:",
                Dock      = DockStyle.Top,
                Height    = 46,
                Padding   = new Padding(8, 8, 8, 0),
                Font      = new System.Drawing.Font("Segoe UI", 9f)
            };

            _listBox = new ListBox
            {
                Dock          = DockStyle.Fill,
                Font          = new System.Drawing.Font("Segoe UI", 9f),
                ScrollAlwaysVisible = true
            };

            foreach (var r in resultados)
                _listBox.Items.Add(r);

            if (_listBox.Items.Count > 0)
                _listBox.SelectedIndex = 0;

            // Doble clic también confirma la selección
            _listBox.DoubleClick += (s, e) => Confirmar();

            var panelBotones = new FlowLayoutPanel
            {
                Dock          = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height        = 44,
                Padding       = new Padding(8)
            };

            _btnCancelar = new Button
            {
                Text        = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Width       = 90,
                Height      = 28
            };

            _btnAceptar = new Button
            {
                Text        = "Aplicar",
                Width       = 90,
                Height      = 28
            };
            _btnAceptar.Click += (s, e) => Confirmar();

            panelBotones.Controls.Add(_btnCancelar);
            panelBotones.Controls.Add(_btnAceptar);

            Controls.Add(_listBox);
            Controls.Add(_lblInstruccion);
            Controls.Add(panelBotones);

            AcceptButton = _btnAceptar;
            CancelButton = _btnCancelar;
        }

        private void Confirmar()
        {
            if (_listBox.SelectedItem is MusicBrainzResultado seleccionado)
            {
                ResultadoSeleccionado = seleccionado;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Selecciona un resultado de la lista.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
