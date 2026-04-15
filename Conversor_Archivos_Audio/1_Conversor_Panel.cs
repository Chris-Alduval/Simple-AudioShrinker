using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using IOFile = System.IO.File;

namespace Conversor_Archivos_Audio
{
    public partial class PanelConversor : Form
    {
        private CancellationTokenSource? _cts;

        private readonly HashSet<string> rutasCargadas =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, AudioMetadata> metadatosArchivos =
            new Dictionary<string, AudioMetadata>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, CuePista> pistasCue =
            new Dictionary<string, CuePista>(StringComparer.OrdinalIgnoreCase);

        private static readonly string[] ExtensionesValidas =
            { ".wav", ".flac", ".ogg", ".ape" };

        private const int COL_NOMBRE = 0;
        private const int COL_FORMATO = 1;
        private const int COL_DURACION = 2;
        private const int COL_BITRATE = 3;
        private const int COL_PISTA = 4;
        private const int COL_TITULO = 5;
        private const int COL_ARTISTA = 6;
        private const int COL_ALBUM = 7;
        private const int COL_GENERO = 8;
        private const int COL_ANIO = 9;
        private const int COL_RUTA = 10;

        private const string PREFIJO_CUE = "CUE|";

        // Nuevas características para el ListView
        private TextBox _editBox = new TextBox { Visible = false, BorderStyle = BorderStyle.FixedSingle };
        private ListViewItem.ListViewSubItem? _subItemEditando;

        public PanelConversor()
        {
            InitializeComponent();
            InicializarListView();
            InicializarCombos();

            listView1.AllowDrop = true;
            listView1.SelectedIndexChanged += ListView_SelectedIndexChanged;

            // ─── Añadir al constructor, después de la suscripción SelectedIndexChanged ─

            // Menú contextual del ListView para "Seleccionar todo"
            var menuContexto = new ContextMenuStrip();
            var itemSelTodo = new ToolStripMenuItem("Seleccionar todo");
            itemSelTodo.Click += (s, e) =>
            {
                listView1.MultiSelect = true;
                foreach (ListViewItem it in listView1.Items)
                    it.Selected = true;
            };
            menuContexto.Items.Add(itemSelTodo);
            listView1.ContextMenuStrip = menuContexto;
            listView1.MultiSelect = true;

            // ------- Añadir el TextBox al ListView -------- NUEVA CARACTERÍSTICA
            listView1.Controls.Add(_editBox);

            // Evento para guardar al presionar Enter o cancelar al perder el foco
            _editBox.Leave += (s, e) => { _editBox.Visible = false; };
            _editBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (_subItemEditando != null) _subItemEditando.Text = _editBox.Text;
                    _editBox.Visible = false;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    _editBox.Visible = false;
                    e.Handled = true;
                }
            };

            // Suscribirse al doble clic del ListView


            chk_limitador.Checked = false;
        }

        #region Inicializar

        private void InicializarListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            listView1.Columns.Add("Nombre", 180);
            listView1.Columns.Add("Formato", 70);
            listView1.Columns.Add("Duración", 80);
            listView1.Columns.Add("Bitrate", 75);
            listView1.Columns.Add("Pista", 46);
            listView1.Columns.Add("Título", 160);
            listView1.Columns.Add("Artista", 140);
            listView1.Columns.Add("Álbum", 140);
            listView1.Columns.Add("Género", 90);
            listView1.Columns.Add("Año", 46);
            listView1.Columns.Add("Ruta", 0);
        }

        private void InicializarCombos()
        {
            cbx_formato.Items.Add(".aac (Advanced Audio Coding)");
            cbx_formato.Items.Add(".mp3 (MPEG Audio Layer 3)");
            cbx_formato.Items.Add(".wav (WAV Standard)");
            cbx_formato.Items.Add(".wav (PCM 32-Bit Float)");
            cbx_formato.SelectedIndex = -1;

            cbx_calidad.Items.AddRange(new string[] { "CBR", "VBR" });
            cbx_calidad.SelectedIndex = -1;

            cbx_bitrate.Items.Clear();
            cbx_bitrate.SelectedIndex = -1;

            cbx_presets.Items.AddRange(new string[]
            {
                "Recomendado", "Alta", "Media", "Baja"
            });
            cbx_presets.SelectedIndex = -1;
        }

        private void CargarBitrates()
        {
            cbx_bitrate.Items.Clear();
            cbx_bitrate.SelectedIndex = -1;

            if (cbx_calidad.SelectedItem == null)
                return;

            string[] cbrBitrates =
            {
                "32 kbps","40 kbps","48 kbps","56 kbps","64 kbps","80 kbps",
                "96 kbps","112 kbps","128 kbps","160 kbps","192 kbps",
                "224 kbps","256 kbps","320 kbps"
            };

            string[] vbrBitrates =
            {
                "128 kbps","160 kbps","192 kbps","256 kbps","320 kbps"
            };

            if (cbx_calidad.SelectedItem.ToString() == "CBR")
                cbx_bitrate.Items.AddRange(cbrBitrates);
            else if (cbx_calidad.SelectedItem.ToString() == "VBR")
                cbx_bitrate.Items.AddRange(vbrBitrates);
        }

        private void cbx_calidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarBitrates();
        }

        #endregion

        #region Cover Art

        private void ListView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                pbx_coverart.Image = null;
                return;
            }

            string clave = listView1.SelectedItems[0].SubItems[COL_RUTA].Text;

            Image? imagen = null;

            if (!clave.StartsWith(PREFIJO_CUE) &&
                metadatosArchivos.TryGetValue(clave, out var meta))
            {
                imagen = meta.CoverArt;
            }

            if (imagen != null)
            {
                pbx_coverart.Image = imagen;
                pbx_coverart.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pbx_coverart.Image = null;
            }
        }

        #endregion

        #region Agregar archivos

        private void btn_buscar_Click_1(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Archivos de audio y CUE (*.wav, *.flac, *.ogg, *.ape, *.cue)" +
                              "|*.wav;*.flac;*.ogg;*.ape;*.cue",
                Multiselect = true
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            int agregados = 0;
            int duplicados = 0;

            foreach (string file in ofd.FileNames)
            {
                bool esCue = Path.GetExtension(file)
                    .Equals(".cue", StringComparison.OrdinalIgnoreCase);

                if (esCue)
                {
                    var (dup, add) = AgregarCue(file);
                    duplicados += dup;
                    agregados += add;
                }
                else
                {
                    if (AgregarArchivo(file)) agregados++;
                    else duplicados++;
                }
            }

            MostrarResumenAgregado(agregados, duplicados);
        }


        // ═══════════════════════════════════════════════════════════════════════════
        // REGIÓN NUEVA — Botones de metadatos manuales
        // ═══════════════════════════════════════════════════════════════════════════
        #region Botones de metadatos manuales

        // ─── btn_MusicBrainz ─────────────────────────────────────────────────────

        private async void btn_MusicBrainz_Click(object sender, EventArgs e)
        {
            // Recopilar archivos seleccionados que NO sean pistas CUE
            var seleccionados = listView1.SelectedItems
                .Cast<ListViewItem>()
                .Where(it => !it.SubItems[COL_RUTA].Text.StartsWith(PREFIJO_CUE))
                .ToList();

            if (seleccionados.Count == 0)
            {
                MessageBox.Show(
                    "Selecciona al menos un archivo de audio en la lista.\n" +
                    "Las pistas CUE no están soportadas en esta búsqueda.",
                    "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Filtrar los que tienen metadatos incompletos
            var aCompletar = seleccionados
                .Where(it =>
                {
                    string ruta = it.SubItems[COL_RUTA].Text;
                    return metadatosArchivos.TryGetValue(ruta, out var m) && !m.EstaCompleto;
                })
                .ToList();

            if (aCompletar.Count == 0)
            {
                MessageBox.Show(
                    "Todos los archivos seleccionados ya tienen sus metadatos completos.",
                    "Sin cambios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Deshabilitar botón durante la operación
            btn_MusicBrainz.Enabled = false;
            btn_MusicBrainz.Text = "Buscando...";

            try
            {
                foreach (var item in aCompletar)
                {
                    string ruta = item.SubItems[COL_RUTA].Text;

                    List<MusicBrainzResultado> resultados;
                    try
                    {
                        resultados = await MetadataService.BuscarEnMusicBrainzAsync(
                            Path.GetFileName(ruta));
                    }
                    catch { continue; }

                    if (resultados.Count == 0)
                        continue;

                    MusicBrainzResultado? seleccionado = null;

                    this.Invoke((MethodInvoker)(() =>
                    {
                        using var dialogo = new MusicBrainzSelectorDialog(
                            Path.GetFileName(ruta), resultados);

                        if (dialogo.ShowDialog(this) != DialogResult.OK)
                            return;

                        seleccionado = dialogo.ResultadoSeleccionado!;

                        var meta = metadatosArchivos[ruta];

                        // Solo sobreescribir campos que estén vacíos
                        if (string.IsNullOrWhiteSpace(meta.Titulo))
                            meta.Titulo = seleccionado.Titulo;
                        if (string.IsNullOrWhiteSpace(meta.Artista))
                            meta.Artista = seleccionado.Artista;
                        if (string.IsNullOrWhiteSpace(meta.Album))
                            meta.Album = seleccionado.Album;
                        if (string.IsNullOrWhiteSpace(meta.Anio))
                            meta.Anio = seleccionado.Anio;
                        if (meta.NroPista == 0)
                            meta.NroPista = seleccionado.NroPista;

                        meta.MusicBrainzId = seleccionado.Id;

                        // Actualizar columnas en el ListView
                        item.SubItems[COL_PISTA].Text = meta.NroPista > 0 ? meta.NroPista.ToString() : "";
                        item.SubItems[COL_TITULO].Text = meta.Titulo;
                        item.SubItems[COL_ARTISTA].Text = meta.Artista;
                        item.SubItems[COL_ALBUM].Text = meta.Album;
                        item.SubItems[COL_ANIO].Text = meta.Anio;
                    }));

                    // Si el usuario eligió un resultado, intentar descargar cover art
                    if (seleccionado != null && metadatosArchivos[ruta].CoverArt == null)
                    {
                        var coverArt = await MetadataService.DescargarCoverArtAsync(
                            seleccionado.ReleaseId);

                        if (coverArt != null)
                        {
                            this.Invoke((MethodInvoker)(() =>
                            {
                                var meta = metadatosArchivos[ruta];
                                meta.CoverArt?.Dispose();
                                meta.CoverArt = coverArt;

                                // Actualizar PictureBox si este archivo está seleccionado
                                if (listView1.SelectedItems.Count > 0 &&
                                    listView1.SelectedItems[0].SubItems[COL_RUTA].Text
                                        .Equals(ruta, StringComparison.OrdinalIgnoreCase))
                                {
                                    pbx_coverart.Image = coverArt;
                                    pbx_coverart.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                            }));
                        }
                    }
                }
            }
            finally
            {
                btn_MusicBrainz.Enabled = true;
                btn_MusicBrainz.Text = "MusicBrainz";
            }
        }


        // ─── btn_CoverArtArchive ──────────────────────────────────────────────────

        private async void btn_CoverArtArchive_Click(object sender, EventArgs e)
        {
            await BuscarYMostrarCoverArtAsync(
                fuente: "Cover Art Archive",
                buscarAsync: q => MetadataService.BuscarEnCoverArtArchiveAsync(q));
        }


        // ─── btn_ITunes ───────────────────────────────────────────────────────────

        private async void btn_ITunes_Click(object sender, EventArgs e)
        {
            await BuscarYMostrarCoverArtAsync(
                fuente: "iTunes",
                buscarAsync: q => MetadataService.BuscarEnITunesAsync(q));
        }


        // ─── Lógica compartida de búsqueda visual de cover art ───────────────────

        /// <summary>
        /// Busca cover art en la fuente indicada usando el texto del TextBox,
        /// muestra el diálogo visual y aplica la imagen seleccionada a todos
        /// los archivos seleccionados en el ListView.
        /// </summary>
        private async Task BuscarYMostrarCoverArtAsync(
            string fuente,
            Func<string, Task<List<CoverArtResultado>>> buscarAsync)
        {
            string query = txt_BusquedaCover.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show(
                    "Escribe un término de búsqueda en el cuadro de texto.",
                    "Búsqueda vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Contar archivos normales seleccionados (no CUE)
            var seleccionados = listView1.SelectedItems
                .Cast<ListViewItem>()
                .Where(it => !it.SubItems[COL_RUTA].Text.StartsWith(PREFIJO_CUE))
                .ToList();

            if (seleccionados.Count == 0)
            {
                MessageBox.Show(
                    "Selecciona al menos un archivo en la lista.",
                    "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Notificar si hay más de un archivo seleccionado
            if (seleccionados.Count > 1)
            {
                var confirmacion = MessageBox.Show(
                    $"Se cargará el Cover Art a {seleccionados.Count} archivo(s) seleccionado(s).\n" +
                    "¿Deseas continuar?",
                    "Confirmar aplicación múltiple",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes)
                    return;
            }

            // Indicar carga visual
            var boton = fuente == "iTunes" ? btn_ITunes : btn_CoverArtArchive;
            boton.Enabled = false;
            boton.Text = "Buscando...";

            List<CoverArtResultado> resultados;

            try
            {
                resultados = await buscarAsync(query);
            }
            catch
            {
                resultados = new List<CoverArtResultado>();
            }
            finally
            {
                boton.Enabled = true;
                boton.Text = fuente == "iTunes" ? "iTunes" : "Cover Art Archive";
            }

            if (resultados.Count == 0)
            {
                MessageBox.Show(
                    $"No se encontraron resultados en {fuente} para:\n\"{query}\"",
                    "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Mostrar diálogo visual de selección
            using var dialogo = new CoverArtSelectorDialog(
                resultados, seleccionados.Count, fuente);

            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            var elegido = dialogo.ResultadoSeleccionado!;

            // Aplicar a todos los archivos seleccionados
            foreach (var item in seleccionados)
            {
                string ruta = item.SubItems[COL_RUTA].Text;

                if (!metadatosArchivos.TryGetValue(ruta, out var meta))
                    continue;

                // Crear copia independiente para cada archivo
                meta.CoverArt?.Dispose();
                meta.CoverArt = elegido.Imagen != null ? new Bitmap(elegido.Imagen) : null;
            }

            // Actualizar PictureBox con el archivo actualmente seleccionado
            if (listView1.SelectedItems.Count > 0)
            {
                string claveActual = listView1.SelectedItems[0].SubItems[COL_RUTA].Text;
                if (metadatosArchivos.TryGetValue(claveActual, out var metaActual) &&
                    metaActual.CoverArt != null)
                {
                    pbx_coverart.Image = metaActual.CoverArt;
                    pbx_coverart.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }

            MessageBox.Show(
                $"Cover art aplicado a {seleccionados.Count} archivo(s).",
                "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion


        private void menu_abrir_Click(object sender, EventArgs e)
        {
            btn_buscar_Click_1(sender, e);
        }

        private void ListView_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void ListView_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] items)
                return;

            int agregados = 0;
            int duplicados = 0;

            var carpetas = items.Where(i => Directory.Exists(i)).ToArray();
            var archivos = items.Where(i => IOFile.Exists(i)).ToArray();

            foreach (var carpeta in carpetas)
            {
                var (dup, add) = AgregarDesdeCarpeta(carpeta);
                duplicados += dup;
                agregados += add;
            }

            foreach (var archivo in archivos)
            {
                bool dentroDeUnaCarpeta = carpetas.Any(c =>
                    archivo.StartsWith(c + Path.DirectorySeparatorChar,
                        StringComparison.OrdinalIgnoreCase));

                if (dentroDeUnaCarpeta) continue;

                bool esCue = Path.GetExtension(archivo)
                    .Equals(".cue", StringComparison.OrdinalIgnoreCase);

                if (esCue)
                {
                    var (dup, add) = AgregarCue(archivo);
                    duplicados += dup;
                    agregados += add;
                }
                else
                {
                    if (AgregarArchivo(archivo)) agregados++;
                    else duplicados++;
                }
            }

            MostrarResumenAgregado(agregados, duplicados);
        }

        private (int duplicados, int agregados) AgregarDesdeCarpeta(string carpeta)
        {
            int duplicados = 0;
            int agregados = 0;

            try
            {
                var cues = Directory.GetFiles(carpeta, "*.cue", SearchOption.AllDirectories);
                var archivosConCue = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var cue in cues)
                {
                    var (dup, add) = AgregarCue(cue);
                    duplicados += dup;
                    agregados += add;

                    try
                    {
                        var pistas = CueParser.Parsear(cue);
                        foreach (var p in pistas)
                            archivosConCue.Add(p.RutaArchivo);
                    }
                    catch { }
                }

                var audioFiles = Directory
                    .GetFiles(carpeta, "*.*", SearchOption.AllDirectories)
                    .Where(f => ExtensionesValidas.Contains(
                        Path.GetExtension(f).ToLowerInvariant()) &&
                        !archivosConCue.Contains(f));

                foreach (var archivo in audioFiles)
                {
                    if (AgregarArchivo(archivo)) agregados++;
                    else duplicados++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer carpeta:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return (duplicados, agregados);
        }

        private (int duplicados, int agregados) AgregarCue(string rutaCue)
        {
            int duplicados = 0;
            int agregados = 0;

            List<CuePista> pistas;

            try
            {
                pistas = CueParser.Parsear(rutaCue);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer CUE:\n{Path.GetFileName(rutaCue)}\n{ex.Message}",
                    "Error CUE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (0, 0);
            }

            if (pistas.Count == 0)
            {
                MessageBox.Show($"El archivo CUE no contiene pistas válidas:\n{Path.GetFileName(rutaCue)}",
                    "CUE vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return (0, 0);
            }

            foreach (var pista in pistas)
            {
                string clave = $"{PREFIJO_CUE}{rutaCue}|{pista.Numero}";

                if (!rutasCargadas.Add(clave))
                {
                    duplicados++;
                    continue;
                }

                pistasCue[clave] = pista;

                var item = CrearItemCue(clave, pista);
                listView1.Items.Add(item);

                if (!pista.EstaCompleta)
                    _ = BuscarYAplicarMetadatosCueAsync(clave, pista, item);

                agregados++;
            }

            return (duplicados, agregados);
        }

        private ListViewItem CrearItemCue(string clave, CuePista pista)
        {
            string ext = Path.GetExtension(pista.RutaArchivo)
                .Replace(".", "").ToUpperInvariant();

            string nombreMostrado = !string.IsNullOrWhiteSpace(pista.Titulo)
                ? $"{pista.Numero:D2} - {pista.Titulo}"
                : Path.GetFileNameWithoutExtension(pista.RutaArchivo) + $" (Pista {pista.Numero})";

            var item = new ListViewItem(nombreMostrado);
            item.SubItems.Add(ext + "/CUE");
            item.SubItems.Add(pista.DuracionFormateada);
            item.SubItems.Add("—");
            item.SubItems.Add(pista.Numero.ToString());
            item.SubItems.Add(pista.Titulo);
            item.SubItems.Add(pista.Artista);
            item.SubItems.Add(pista.Album);
            item.SubItems.Add(pista.Genero);
            item.SubItems.Add(pista.Anio);
            item.SubItems.Add(clave);

            return item;
        }

        private bool AgregarArchivo(string ruta)
        {
            string ext = Path.GetExtension(ruta).ToLowerInvariant();
            if (!ExtensionesValidas.Contains(ext))
                return false;

            if (!rutasCargadas.Add(ruta))
                return false;

            var meta = MetadataService.LeerDesdeArchivo(ruta);
            metadatosArchivos[ruta] = meta;

            var item = CrearItemListView(ruta, meta);
            listView1.Items.Add(item);

            // Buscar metadatos de texto si están incompletos
            if (!meta.EstaCompleto)
                _ = BuscarYAplicarMetadatosAsync(ruta, item);

            // Buscar cover art automáticamente si no viene en el archivo
            if (meta.CoverArt == null)
                _ = BuscarCoverArtFaltanteAsync(ruta);

            return true;
        }

        private ListViewItem CrearItemListView(string ruta, AudioMetadata meta)
        {
            string ext = Path.GetExtension(ruta).ToLowerInvariant();
            string duracion = "";
            string bitrate = "";

            try
            {
                using var file = TagLib.File.Create(ruta);
                duracion = file.Properties.Duration.ToString(@"mm\:ss");
                bitrate = file.Properties.AudioBitrate + " kbps";
            }
            catch { }

            var item = new ListViewItem(Path.GetFileName(ruta));
            item.SubItems.Add(ext.Replace(".", "").ToUpper());
            item.SubItems.Add(duracion);
            item.SubItems.Add(bitrate);
            item.SubItems.Add(meta.NroPista > 0 ? meta.NroPista.ToString() : "");
            item.SubItems.Add(meta.Titulo);
            item.SubItems.Add(meta.Artista);
            item.SubItems.Add(meta.Album);
            item.SubItems.Add(meta.Genero);
            item.SubItems.Add(meta.Anio);
            item.SubItems.Add(ruta);

            return item;
        }

        /// <summary>
        /// Busca cover art automáticamente cuando el archivo no trae imagen embebida.
        /// Aplica la imagen a TODOS los archivos cargados que compartan
        /// el mismo Artista + Álbum, solo si hay una coincidencia única.
        /// </summary>
        private async Task BuscarCoverArtFaltanteAsync(string ruta)
        {
            // Esperar para que BuscarYAplicarMetadatosAsync pueda completar primero
            await Task.Delay(500);

            if (!metadatosArchivos.TryGetValue(ruta, out var metaOrigen))
                return;

            // Si ya se asignó cover art en ese tiempo, salir
            if (metaOrigen.CoverArt != null)
                return;

            string artista = metaOrigen.Artista;
            string album = metaOrigen.Album;

            if (string.IsNullOrWhiteSpace(artista) || string.IsNullOrWhiteSpace(album))
                return;

            Image? coverArt = await MetadataService.BuscarCoverArtAsync(artista, album);

            if (coverArt == null)
                return;

            this.Invoke((MethodInvoker)(() =>
            {
                foreach (var kvp in metadatosArchivos)
                {
                    var meta = kvp.Value;

                    bool mismoArtista = string.Equals(meta.Artista, artista,
                        StringComparison.OrdinalIgnoreCase);
                    bool mismoAlbum = string.Equals(meta.Album, album,
                        StringComparison.OrdinalIgnoreCase);

                    if (!mismoArtista || !mismoAlbum || meta.CoverArt != null)
                        continue;

                    // Copia independiente por cada archivo
                    meta.CoverArt = new Bitmap(coverArt);
                }

                // Liberar original después de copiar a todos
                coverArt.Dispose();

                // Actualizar PictureBox si el archivo seleccionado recibió cover art
                if (listView1.SelectedItems.Count > 0)
                {
                    string claveSeleccionada = listView1.SelectedItems[0]
                        .SubItems[COL_RUTA].Text;

                    if (metadatosArchivos.TryGetValue(claveSeleccionada, out var metaSel) &&
                        metaSel.CoverArt != null)
                    {
                        pbx_coverart.Image = metaSel.CoverArt;
                        pbx_coverart.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }));
        }

        private void MostrarResumenAgregado(int agregados, int duplicados)
        {
            if (duplicados == 0)
                return;

            string mensaje = agregados > 0
                ? $"Se omitieron {duplicados} archivo(s) duplicado(s)."
                : "Todos los archivos ya estaban en la lista.";

            MessageBox.Show(mensaje, "Resultado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
                EliminarSeleccionados();
        }

        private void EliminarSeleccionados()
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            var result = MessageBox.Show(
                $"¿Eliminar {listView1.SelectedItems.Count} elemento(s)?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            foreach (ListViewItem item in listView1.SelectedItems)
            {
                string clave = item.SubItems[COL_RUTA].Text;

                if (clave.StartsWith(PREFIJO_CUE))
                {
                    pistasCue.Remove(clave);
                }
                else
                {
                    if (metadatosArchivos.TryGetValue(clave, out var meta))
                        meta.CoverArt?.Dispose();
                    metadatosArchivos.Remove(clave);
                }

                rutasCargadas.Remove(clave);
                listView1.Items.Remove(item);
            }

            pbx_coverart.Image = null;
        }

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count == 0)
                return;

            var result = MessageBox.Show(
                "¿Deseas limpiar toda la lista?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            foreach (var meta in metadatosArchivos.Values)
                meta.CoverArt?.Dispose();

            listView1.Items.Clear();
            rutasCargadas.Clear();
            metadatosArchivos.Clear();
            pistasCue.Clear();
            pbx_coverart.Image = null;
        }

        #endregion

        #region MusicBrainz

        private async Task BuscarYAplicarMetadatosAsync(string ruta, ListViewItem item)
        {
            string nombreArchivo = Path.GetFileName(ruta);
            List<MusicBrainzResultado> resultados;

            try
            {
                resultados = await MetadataService.BuscarEnMusicBrainzAsync(nombreArchivo);
            }
            catch { return; }

            if (resultados.Count == 0)
                return;

            MusicBrainzResultado? seleccionado = null;

            this.Invoke((MethodInvoker)(() =>
            {
                using var dialogo = new MusicBrainzSelectorDialog(nombreArchivo, resultados);

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                seleccionado = dialogo.ResultadoSeleccionado!;

                var meta = metadatosArchivos[ruta];
                meta.Titulo = seleccionado.Titulo;
                meta.Artista = seleccionado.Artista;
                meta.Album = seleccionado.Album;
                meta.Anio = seleccionado.Anio;
                meta.NroPista = seleccionado.NroPista;
                meta.MusicBrainzId = seleccionado.Id;

                item.SubItems[COL_PISTA].Text = meta.NroPista > 0 ? meta.NroPista.ToString() : "";
                item.SubItems[COL_TITULO].Text = meta.Titulo;
                item.SubItems[COL_ARTISTA].Text = meta.Artista;
                item.SubItems[COL_ALBUM].Text = meta.Album;
                item.SubItems[COL_ANIO].Text = meta.Anio;
            }));

            if (seleccionado == null)
                return;

            Image? coverArt = await MetadataService.DescargarCoverArtAsync(seleccionado.ReleaseId);

            if (coverArt == null)
                return;

            this.Invoke((MethodInvoker)(() =>
            {
                var meta = metadatosArchivos[ruta];
                meta.CoverArt?.Dispose();
                meta.CoverArt = coverArt;

                if (listView1.SelectedItems.Count > 0 &&
                    listView1.SelectedItems[0].SubItems[COL_RUTA].Text
                        .Equals(ruta, StringComparison.OrdinalIgnoreCase))
                {
                    pbx_coverart.Image = coverArt;
                    pbx_coverart.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }));
        }

        private async Task BuscarYAplicarMetadatosCueAsync(
            string clave, CuePista pista, ListViewItem item)
        {
            string query = !string.IsNullOrWhiteSpace(pista.Artista)
                ? $"{pista.Artista} {pista.Titulo}"
                : !string.IsNullOrWhiteSpace(pista.Titulo)
                    ? pista.Titulo
                    : Path.GetFileNameWithoutExtension(pista.RutaArchivo);

            List<MusicBrainzResultado> resultados;

            try
            {
                resultados = await MetadataService.BuscarEnMusicBrainzAsync(query);
            }
            catch { return; }

            if (resultados.Count == 0)
                return;

            MusicBrainzResultado? seleccionado = null;

            this.Invoke((MethodInvoker)(() =>
            {
                using var dialogo = new MusicBrainzSelectorDialog(
                    $"Pista {pista.Numero}: {pista.Titulo}", resultados);

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                seleccionado = dialogo.ResultadoSeleccionado!;

                pista.Titulo = seleccionado.Titulo;
                pista.Artista = seleccionado.Artista;
                pista.Album = seleccionado.Album;
                pista.Anio = seleccionado.Anio;
                if (seleccionado.NroPista > 0)
                    pista.Numero = (int)seleccionado.NroPista;

                item.SubItems[COL_PISTA].Text = pista.Numero.ToString();
                item.SubItems[COL_TITULO].Text = pista.Titulo;
                item.SubItems[COL_ARTISTA].Text = pista.Artista;
                item.SubItems[COL_ALBUM].Text = pista.Album;
                item.SubItems[COL_ANIO].Text = pista.Anio;
            }));
        }

        #endregion

        #region Presets

        private void cbx_presets_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbx_presets.SelectedItem?.ToString())
            {
                case "Recomendado":
                    cbx_calidad.SelectedItem = "VBR";
                    cbx_bitrate.SelectedItem = "320 kbps";
                    break;
                case "Alta":
                    cbx_calidad.SelectedItem = "CBR";
                    cbx_bitrate.SelectedItem = "320 kbps";
                    break;
                case "Media":
                    cbx_calidad.SelectedItem = "VBR";
                    cbx_bitrate.SelectedItem = "192 kbps";
                    break;
                case "Baja":
                    cbx_calidad.SelectedItem = "CBR";
                    cbx_bitrate.SelectedItem = "128 kbps";
                    break;
            }
        }

        #endregion

        #region Conversión

        private async void button1_Click(object sender, EventArgs e)
        {
            if (cbx_calidad.SelectedItem == null || cbx_bitrate.SelectedItem == null)
            {
                MessageBox.Show("Selecciona calidad y bitrate.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listView1.Items.Count == 0)
            {
                MessageBox.Show("No hay archivos en la lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_filepath.Text))
            {
                MessageBox.Show("Selecciona una carpeta destino.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetUIConvirtiendo(true);
            _cts = new CancellationTokenSource();

            progressBar1.Value = 0;
            progressBar1.Maximum = listView1.Items.Count;

            var progress = new Progress<(int actual, int porcentaje)>(p =>
            {
                progressBar1.Value = p.actual;
                lbl_percentage.Text = $"{p.porcentaje}%";
            });

            try
            {
                var resultado = await ConvertirAsync(progress, _cts.Token);
                GuardarLog(resultado.log);

                string mensajeFinal = resultado.errores == 0
                    ? "Conversión completada sin errores."
                    : $"Conversión completada con {resultado.errores} error(es).\n" +
                      "Revisa el log para más detalles.";

                MessageBox.Show(mensajeFinal, "Resultado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Process.Start("explorer.exe", txt_filepath.Text);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Conversión cancelada por el usuario.", "Cancelado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetUIConvirtiendo(false);
                _cts.Dispose();
                _cts = null;
            }
        }

        private void SetUIConvirtiendo(bool convirtiendo)
        {
            button1.Enabled = !convirtiendo;
            btn_cancelar.Enabled = convirtiendo;
            btn_buscar.Enabled = !convirtiendo;
            btn_limpiar.Enabled = !convirtiendo;
            cbx_calidad.Enabled = !convirtiendo;
            cbx_bitrate.Enabled = !convirtiendo;
            cbx_presets.Enabled = !convirtiendo;
            cbx_formato.Enabled = !convirtiendo;
            listView1.Enabled = !convirtiendo;
            chk_limitador.Enabled = !convirtiendo;
        }

        private string ConstruirFiltroFfmpeg()
        {
            if (!chk_limitador.Checked)
                return string.Empty;

            return "-af \"alimiter=level_in=1:level_out=1:limit=0.99:attack=5:release=50\"";
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private async Task<(int errores, string log)> ConvertirAsync(
            IProgress<(int, int)> progress,
            CancellationToken token)
        {
            int errores = 0;
            var log = new StringBuilder();

            string? lame = BuscarEjecutable("lame.exe");
            string? ffmpeg = BuscarEjecutable("ffmpeg.exe");

            if (lame == null)
            {
                MessageBox.Show("No se encontró lame.exe\n\nColócalo en /tools.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (1, "ERROR: lame.exe no encontrado");
            }

            if (ffmpeg == null)
            {
                MessageBox.Show("No se encontró ffmpeg.exe\n\nColócalo en /tools.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (1, "ERROR: ffmpeg.exe no encontrado");
            }

            string calidad = cbx_calidad.SelectedItem?.ToString() ?? "CBR";
            string bitrateText = cbx_bitrate.SelectedItem?.ToString() ?? "320 kbps";
            int total = listView1.Items.Count;

            for (int i = 0; i < total; i++)
            {
                token.ThrowIfCancellationRequested();

                string clave = listView1.Items[i].SubItems[COL_RUTA].Text;
                log.AppendLine($"[{i + 1}/{total}] {listView1.Items[i].Text}");

                if (clave.StartsWith(PREFIJO_CUE))
                    errores += await ConvertirPistaCueAsync(clave, calidad, bitrateText, ffmpeg, lame, log);
                else
                    errores += await ConvertirArchivoNormalAsync(clave, calidad, bitrateText, ffmpeg, lame, log);

                int progreso = i + 1;
                int porcentaje = (int)((double)progreso / total * 100);
                progress.Report((progreso, porcentaje));
            }

            return (errores, log.ToString());
        }

        private async Task<int> ConvertirPistaCueAsync(
            string clave, string calidad, string bitrateText,
            string ffmpeg, string lame, StringBuilder log)
        {
            if (!pistasCue.TryGetValue(clave, out var pista))
            {
                log.AppendLine("  ERROR: pista CUE no encontrada en el diccionario");
                return 1;
            }

            if (!IOFile.Exists(pista.RutaArchivo))
            {
                log.AppendLine($"  ERROR: archivo de audio no encontrado: {pista.RutaArchivo}");
                return 1;
            }

            string nombreSalida = !string.IsNullOrWhiteSpace(pista.Titulo)
                ? $"{pista.Numero:D2} - {SanitizarNombreArchivo(pista.Titulo)}.mp3"
                : $"{pista.Numero:D2}.mp3";

            string salida = Path.Combine(txt_filepath.Text, nombreSalida);
            string tempWav = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".wav");
            string filtro = ConstruirFiltroFfmpeg();

            try
            {
                string tiempoArgs = pista.FinSegundos > 0
                    ? string.Format(CultureInfo.InvariantCulture,
                        "-ss {0:F3} -t {1:F3}", pista.InicioSegundos, pista.DuracionSegundos)
                    : string.Format(CultureInfo.InvariantCulture,
                        "-ss {0:F3}", pista.InicioSegundos);

                await EjecutarProceso(ffmpeg,
                    $"-y {tiempoArgs} -i \"{pista.RutaArchivo}\" " +
                    $"{filtro} -acodec pcm_f32le \"{tempWav}\"");

                log.AppendLine($"  Segmento extraído: {pista.InicioSegundos:F1}s → " +
                    $"{(pista.FinSegundos > 0 ? pista.FinSegundos.ToString("F1") + "s" : "fin")}" +
                    $"{(chk_limitador.Checked ? " [limitador activo]" : "")}");

                string lameArgs = ConstruirArgumentos(calidad, bitrateText, tempWav, salida)
                    ?? throw new Exception("Argumentos LAME inválidos");

                await EjecutarProceso(lame, lameArgs);
                log.AppendLine("  Conversión LAME OK");

                var meta = new AudioMetadata
                {
                    Titulo = pista.Titulo,
                    Artista = pista.Artista,
                    Album = pista.Album,
                    Anio = pista.Anio,
                    Genero = pista.Genero,
                    NroPista = (uint)pista.Numero
                };

                MetadataService.EscribirEnMp3(salida, meta);
                log.AppendLine("  Metadatos escritos OK");

                return 0;
            }
            catch (Exception ex)
            {
                log.AppendLine($"  ERROR: {ex.Message}");
                return 1;
            }
            finally
            {
                if (IOFile.Exists(tempWav))
                    IOFile.Delete(tempWav);
            }
        }

        private async Task<int> ConvertirArchivoNormalAsync(
            string ruta, string calidad, string bitrateText,
            string ffmpeg, string lame, StringBuilder log)
        {
            string ext = Path.GetExtension(ruta).ToLowerInvariant();
            string salida = Path.Combine(
                txt_filepath.Text,
                Path.GetFileNameWithoutExtension(ruta) + ".mp3");
            string tempWav = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".wav");
            string filtro = ConstruirFiltroFfmpeg();

            try
            {
                string inputParaLame;

                if (ext == ".wav" && !chk_limitador.Checked)
                {
                    // WAV sin limitador: directo a LAME
                    inputParaLame = ruta;
                }
                else
                {
                    // FLAC/OGG/APE siempre pasan por ffmpeg
                    // WAV solo si el limitador está activo
                    await EjecutarProceso(ffmpeg,
                        $"-y -i \"{ruta}\" {filtro} -acodec pcm_f32le \"{tempWav}\"");
                    inputParaLame = tempWav;
                }

                string lameArgs = ConstruirArgumentos(calidad, bitrateText, inputParaLame, salida)
                    ?? throw new Exception("Argumentos LAME inválidos");

                await EjecutarProceso(lame, lameArgs);
                log.AppendLine($"  Conversión LAME OK{(chk_limitador.Checked ? " [limitador activo]" : "")}");

                if (metadatosArchivos.TryGetValue(ruta, out var meta))
                {
                    log.AppendLine($"  CoverArt en memoria: {(meta.CoverArt != null ? "SÍ" : "NO")}");
                    MetadataService.EscribirEnMp3(salida, meta);
                    log.AppendLine("  Metadatos escritos OK");
                }
                else
                {
                    log.AppendLine("  AVISO: no se encontraron metadatos para este archivo");
                }

                return 0;
            }
            catch (Exception ex)
            {
                log.AppendLine($"  ERROR: {ex.Message}");
                return 1;
            }
            finally
            {
                if (IOFile.Exists(tempWav))
                    IOFile.Delete(tempWav);
            }
        }

        #endregion

        #region Helpers

        private string? ConstruirArgumentos(
            string calidad, string bitrateText,
            string inputFile, string outputFile)
        {
            string bitrate = bitrateText.Split(' ')[0];

            if (calidad == "CBR")
                return $"-b {bitrate} \"{inputFile}\" \"{outputFile}\"";

            if (calidad == "VBR")
            {
                string vbrFlag = bitrate switch
                {
                    "128" => "6",
                    "160" => "4",
                    "192" => "2",
                    "256" => "1",
                    "320" => "0",
                    _ => "2"
                };
                return $"-V {vbrFlag} -q 0 \"{inputFile}\" \"{outputFile}\"";
            }

            return null;
        }

        private string? BuscarEjecutable(string nombre)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string path1 = Path.Combine(basePath, "tools", nombre);
            if (IOFile.Exists(path1)) return path1;

            string path2 = Path.Combine(basePath, nombre);
            if (IOFile.Exists(path2)) return path2;

            string? pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                foreach (string dir in pathEnv.Split(';'))
                {
                    try
                    {
                        string fullPath = Path.Combine(dir.Trim(), nombre);
                        if (IOFile.Exists(fullPath)) return fullPath;
                    }
                    catch { }
                }
            }

            return null;
        }

        private async Task EjecutarProceso(string exe, string args)
        {
            var psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            using var p = Process.Start(psi)
                ?? throw new Exception("No se pudo iniciar el proceso.");

            var stdoutTask = p.StandardOutput.ReadToEndAsync();
            var stderrTask = p.StandardError.ReadToEndAsync();

            await p.WaitForExitAsync();
            await Task.WhenAll(stdoutTask, stderrTask);

            if (p.ExitCode != 0)
            {
                string errorOutput = await stderrTask;
                throw new Exception(
                    $"El proceso terminó con código {p.ExitCode}.\n{errorOutput}".Trim());
            }
        }

        private static string SanitizarNombreArchivo(string nombre)
        {
            char[] invalidos = Path.GetInvalidFileNameChars();
            return string.Concat(nombre.Select(c => invalidos.Contains(c) ? '_' : c));
        }

        private void GuardarLog(string contenido)
        {
            string dir = Path.Combine(Application.StartupPath, "Logs");
            Directory.CreateDirectory(dir);

            string file = Path.Combine(dir, $"log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            IOFile.WriteAllText(file, contenido, Encoding.UTF8);
        }

        private void btn_definepath_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog f = new FolderBrowserDialog();
            if (f.ShowDialog() == DialogResult.OK)
                txt_filepath.Text = f.SelectedPath;
        }

        #endregion



        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // Obtenemos la información del clic
            ListViewHitTestInfo info = listView1.HitTest(e.X, e.Y);

            // Verificación de nulidad: Si no se hizo clic sobre un ítem o subítem, salimos
            if (info.Item == null || info.SubItem == null)
                return;

            // A partir de aquí, el compilador sabe que info.Item no es NULL
            ListViewItem item = info.Item;
            ListViewItem.ListViewSubItem subItem = info.SubItem;

            int colIndex = item.SubItems.IndexOf(subItem);

            // Evitar editar columnas sensibles (Duración, Bitrate o Ruta)
            if (colIndex == COL_DURACION || colIndex == COL_BITRATE || colIndex == COL_RUTA)
                return;

            _subItemEditando = subItem;

            // Posicionar el cuadro de texto sobre la celda
            Rectangle rect = subItem.Bounds;

            // Ajuste de posición: el Bounds de la columna 0 a veces incluye el ancho de toda la fila
            if (colIndex == 0) rect.Width = listView1.Columns[0].Width;

            _editBox.Bounds = rect;
            _editBox.Text = subItem.Text;
            _editBox.Visible = true;
            _editBox.BringToFront(); // Asegura que esté por encima de otros elementos
            _editBox.Focus();
            _editBox.SelectAll();
        }
    }
}