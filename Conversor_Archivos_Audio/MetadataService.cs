using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Conversor_Archivos_Audio
{
    public static class MetadataService
    {
        private static readonly HttpClient Http = CrearHttpClient();

        private static HttpClient CrearHttpClient()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("ConversorAudio", "1.0"));
            client.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("(contacto@tuapp.com)"));
            client.Timeout = TimeSpan.FromSeconds(10);
            return client;
        }

        // ─── Lectura desde archivo origen ────────────────────────────────────

        public static AudioMetadata LeerDesdeArchivo(string ruta)
        {
            var meta = new AudioMetadata();

            try
            {
                using var file = TagLib.File.Create(ruta);
                var tag = file.Tag;

                meta.Titulo = tag.Title ?? string.Empty;
                meta.Artista = tag.FirstPerformer ?? string.Empty;
                meta.Album = tag.Album ?? string.Empty;
                meta.Genero = tag.FirstGenre ?? string.Empty;
                meta.Anio = tag.Year > 0 ? tag.Year.ToString() : string.Empty;
                meta.NroPista = tag.Track;

                // Bloque separado: si la imagen falla no se pierden los metadatos de texto
                var picture = tag.Pictures?.FirstOrDefault();
                if (picture?.Data?.Data != null && picture.Data.Data.Length > 0)
                    meta.CoverArt = CargarImagenDesdeBytes(picture.Data.Data);
            }
            catch { }

            return meta;
        }

        // ─── Carga de imagen con múltiples estrategias ───────────────────────

        /// <summary>
        /// Intenta cargar una imagen desde bytes con tres estrategias en cascada
        /// para cubrir PNG y JPEG embebidos en FLAC/APE que GDI+ rechaza con
        /// validateImageData=true.
        /// </summary>
        private static Image? CargarImagenDesdeBytes(byte[] bytes)
        {
            // Estrategia 1: carga directa sin validación estricta
            try
            {
                using var ms = new MemoryStream(bytes);
                var imagen = Image.FromStream(ms, false, false);
                return new Bitmap(imagen);
            }
            catch { }

            // Estrategia 2: Bitmap directo — cubre PNG embebido en FLAC
            try
            {
                using var ms = new MemoryStream(bytes);
                return new Bitmap(ms);
            }
            catch { }

            // Estrategia 3: archivo temporal en disco — último recurso
            string? temp = null;
            try
            {
                temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".tmp");
                File.WriteAllBytes(temp, bytes);
                var imagen = Image.FromFile(temp);
                return new Bitmap(imagen);
            }
            catch { }
            finally
            {
                if (temp != null && File.Exists(temp))
                    File.Delete(temp);
            }

            return null;
        }

        // ─── Escritura en archivo MP3 destino ────────────────────────────────

        // ─── Añadir dentro de la clase MetadataService ───────────────────────────

        /// <summary>
        /// Busca cover art en Cover Art Archive vía MusicBrainz y devuelve
        /// todos los resultados encontrados con sus imágenes descargadas.
        /// </summary>
        public static async Task<List<CoverArtResultado>> BuscarEnCoverArtArchiveAsync(
            string query, int limite = 8)
        {
            var resultados = new List<CoverArtResultado>();

            if (string.IsNullOrWhiteSpace(query))
                return resultados;

            try
            {
                string urlBusqueda = $"https://musicbrainz.org/ws/2/release/" +
                                     $"?query={Uri.EscapeDataString(query)}" +
                                     $"&limit={limite}&fmt=json";

                var response = await Http.GetAsync(urlBusqueda);
                if (!response.IsSuccessStatusCode)
                    return resultados;

                string json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("releases", out var releases))
                    return resultados;

                // Descargar imágenes en paralelo para mayor velocidad
                var tareas = new List<Task<CoverArtResultado?>>();

                foreach (var release in releases.EnumerateArray())
                {
                    string releaseId = release.TryGetProperty("id", out var rid)
                        ? rid.GetString() ?? "" : "";
                    string titulo = release.TryGetProperty("title", out var t)
                        ? t.GetString() ?? "" : "";
                    string anio = "";
                    string artista = "";

                    if (release.TryGetProperty("date", out var fecha))
                    {
                        string f = fecha.GetString() ?? "";
                        anio = f.Length >= 4 ? f[..4] : f;
                    }

                    if (release.TryGetProperty("artist-credit", out var credits) &&
                        credits.GetArrayLength() > 0 &&
                        credits[0].TryGetProperty("artist", out var artistObj) &&
                        artistObj.TryGetProperty("name", out var nombre))
                    {
                        artista = nombre.GetString() ?? "";
                    }

                    if (string.IsNullOrWhiteSpace(releaseId))
                        continue;

                    // Capturar variables para el closure
                    string capReleaseId = releaseId;
                    string capTitulo = titulo;
                    string capAnio = anio;
                    string capArtista = artista;

                    tareas.Add(Task.Run(async () =>
                    {
                        var imagen = await DescargarCoverArtAsync(capReleaseId);
                        if (imagen == null)
                            return null;

                        return new CoverArtResultado
                        {
                            ReleaseId = capReleaseId,
                            Album = capTitulo,
                            Artista = capArtista,
                            Anio = capAnio,
                            Fuente = "Cover Art Archive",
                            Imagen = imagen
                        };
                    }));
                }

                var completados = await Task.WhenAll(tareas);

                foreach (var r in completados)
                    if (r != null)
                        resultados.Add(r);
            }
            catch { }

            return resultados;
        }

        /// <summary>
        /// Busca cover art en iTunes Search API y devuelve todos los resultados
        /// con sus imágenes descargadas en alta resolución (600x600).
        /// </summary>
        public static async Task<List<CoverArtResultado>> BuscarEnITunesAsync(
            string query, int limite = 8)
        {
            var resultados = new List<CoverArtResultado>();

            if (string.IsNullOrWhiteSpace(query))
                return resultados;

            try
            {
                string url = $"https://itunes.apple.com/search" +
                             $"?term={Uri.EscapeDataString(query)}" +
                             $"&media=music&entity=album&limit={limite}";

                var response = await Http.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return resultados;

                string json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("results", out var results))
                    return resultados;

                var tareas = new List<Task<CoverArtResultado?>>();

                foreach (var item in results.EnumerateArray())
                {
                    string artworkUrl = item.TryGetProperty("artworkUrl100", out var aw)
                        ? (aw.GetString() ?? "").Replace("100x100bb", "600x600bb") : "";
                    string album = item.TryGetProperty("collectionName", out var col)
                        ? col.GetString() ?? "" : "";
                    string artista = item.TryGetProperty("artistName", out var art)
                        ? art.GetString() ?? "" : "";
                    string anio = "";

                    if (item.TryGetProperty("releaseDate", out var fecha))
                    {
                        string f = fecha.GetString() ?? "";
                        anio = f.Length >= 4 ? f[..4] : f;
                    }

                    if (string.IsNullOrWhiteSpace(artworkUrl))
                        continue;

                    string capUrl = artworkUrl;
                    string capAlbum = album;
                    string capArtista = artista;
                    string capAnio = anio;

                    tareas.Add(Task.Run(async () =>
                    {
                        try
                        {
                            var imgResponse = await Http.GetAsync(capUrl);
                            if (!imgResponse.IsSuccessStatusCode)
                                return null;

                            byte[] bytes = await imgResponse.Content.ReadAsByteArrayAsync();
                            var imagen = CargarImagenDesdeBytes(bytes);
                            if (imagen == null)
                                return null;

                            return new CoverArtResultado
                            {
                                ImageUrl = capUrl,
                                Album = capAlbum,
                                Artista = capArtista,
                                Anio = capAnio,
                                Fuente = "iTunes",
                                Imagen = imagen
                            };
                        }
                        catch { return null; }
                    }));
                }

                var completados = await Task.WhenAll(tareas);

                foreach (var r in completados)
                    if (r != null)
                        resultados.Add(r);
            }
            catch { }

            return resultados;
        }


        public static void EscribirEnMp3(string rutaMp3, AudioMetadata meta)
        {
            try
            {
                using var file = TagLib.File.Create(rutaMp3);
                var tag = file.Tag;

                tag.Title = meta.Titulo;
                tag.Performers = new[] { meta.Artista };
                tag.Album = meta.Album;
                tag.Genres = new[] { meta.Genero };
                tag.Track = meta.NroPista;

                if (uint.TryParse(meta.Anio, out uint anio))
                    tag.Year = anio;

                if (meta.CoverArt != null)
                {
                    try
                    {
                        byte[] imageBytes;
                        using (var ms = new MemoryStream())
                        {
                            meta.CoverArt.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                            ms.Seek(0, SeekOrigin.Begin);
                            imageBytes = ms.ToArray();
                        }

                        if (imageBytes.Length > 0)
                        {
                            tag.Pictures = new TagLib.IPicture[]
                            {
                                new TagLib.Picture
                                {
                                    Type        = TagLib.PictureType.FrontCover,
                                    MimeType    = "image/jpeg",
                                    Description = "Cover",
                                    Data        = new TagLib.ByteVector(imageBytes)
                                }
                            };
                        }
                    }
                    catch (Exception exImg)
                    {
                        throw new Exception($"Error al procesar cover art: {exImg.Message}");
                    }
                }

                file.Save();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al escribir metadatos en MP3: {ex.Message}");
            }
        }

        // ─── Búsqueda en MusicBrainz ─────────────────────────────────────────

        public static async Task<List<MusicBrainzResultado>> BuscarEnMusicBrainzAsync(
            string nombreArchivo)
        {
            var resultados = new List<MusicBrainzResultado>();

            try
            {
                string query = LimpiarNombreParaBusqueda(nombreArchivo);

                string url = $"https://musicbrainz.org/ws/2/recording/" +
                             $"?query={Uri.EscapeDataString(query)}" +
                             $"&limit=10&fmt=json";

                var response = await Http.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return resultados;

                string json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("recordings", out var recordings))
                    return resultados;

                foreach (var rec in recordings.EnumerateArray())
                {
                    var resultado = new MusicBrainzResultado();

                    resultado.Id = rec.TryGetProperty("id", out var id) ? id.GetString() ?? "" : "";
                    resultado.Titulo = rec.TryGetProperty("title", out var title) ? title.GetString() ?? "" : "";

                    if (rec.TryGetProperty("artist-credit", out var credits) &&
                        credits.GetArrayLength() > 0)
                    {
                        var credit = credits[0];
                        if (credit.TryGetProperty("artist", out var artistObj) &&
                            artistObj.TryGetProperty("name", out var nombre))
                            resultado.Artista = nombre.GetString() ?? "";
                    }

                    if (rec.TryGetProperty("releases", out var releases) &&
                        releases.GetArrayLength() > 0)
                    {
                        var release = releases[0];

                        if (release.TryGetProperty("id", out var releaseId))
                            resultado.ReleaseId = releaseId.GetString() ?? "";

                        if (release.TryGetProperty("title", out var albumTitle))
                            resultado.Album = albumTitle.GetString() ?? "";

                        if (release.TryGetProperty("date", out var fecha))
                        {
                            string fechaStr = fecha.GetString() ?? "";
                            resultado.Anio = fechaStr.Length >= 4 ? fechaStr[..4] : fechaStr;
                        }

                        if (release.TryGetProperty("media", out var media) &&
                            media.GetArrayLength() > 0 &&
                            media[0].TryGetProperty("track", out var tracks) &&
                            tracks.GetArrayLength() > 0 &&
                            tracks[0].TryGetProperty("number", out var trackNum))
                        {
                            if (uint.TryParse(trackNum.GetString(), out uint num))
                                resultado.NroPista = num;
                        }
                    }

                    if (rec.TryGetProperty("score", out var score))
                        resultado.Score = score.GetInt32();

                    if (!string.IsNullOrWhiteSpace(resultado.Titulo))
                        resultados.Add(resultado);
                }
            }
            catch { }

            return resultados;
        }

        private static string LimpiarNombreParaBusqueda(string nombreArchivo)
        {
            string nombre = Path.GetFileNameWithoutExtension(nombreArchivo);
            nombre = System.Text.RegularExpressions.Regex.Replace(
                nombre, @"^\d+[\s\-\.]+", "");
            return nombre.Trim();
        }

        // ─── Búsqueda de cover art con fallback ──────────────────────────────

        /// <summary>
        /// Busca cover art por artista y álbum.
        /// Intenta primero Cover Art Archive vía MusicBrainz, luego iTunes como fallback.
        /// Solo descarga si hay exactamente una coincidencia en la fuente consultada.
        /// </summary>
        public static async Task<Image?> BuscarCoverArtAsync(string artista, string album)
        {
            if (string.IsNullOrWhiteSpace(artista) || string.IsNullOrWhiteSpace(album))
                return null;

            // Intento 1: Cover Art Archive vía MusicBrainz
            try
            {
                string query = Uri.EscapeDataString($"artist:{artista} release:{album}");
                string url = $"https://musicbrainz.org/ws/2/release/?query={query}&limit=2&fmt=json";
                var response = await Http.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.TryGetProperty("releases", out var releases) &&
                        releases.GetArrayLength() == 1)
                    {
                        string releaseId = releases[0]
                            .TryGetProperty("id", out var rid) ? rid.GetString() ?? "" : "";

                        if (!string.IsNullOrWhiteSpace(releaseId))
                        {
                            var imagen = await DescargarCoverArtAsync(releaseId);
                            if (imagen != null)
                                return imagen;
                        }
                    }
                }
            }
            catch { }

            // Intento 2: iTunes Search API (fallback)
            try
            {
                string query = Uri.EscapeDataString($"{artista} {album}");
                string url = $"https://itunes.apple.com/search?term={query}&media=music&entity=album&limit=2";
                var response = await Http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("results", out var results))
                    return null;

                if (results.GetArrayLength() != 1)
                    return null;

                if (!results[0].TryGetProperty("artworkUrl100", out var artworkUrl))
                    return null;

                string imageUrl = (artworkUrl.GetString() ?? "")
                    .Replace("100x100bb", "600x600bb");

                if (string.IsNullOrWhiteSpace(imageUrl))
                    return null;

                var imgResponse = await Http.GetAsync(imageUrl);
                if (!imgResponse.IsSuccessStatusCode)
                    return null;

                byte[] bytes = await imgResponse.Content.ReadAsByteArrayAsync();
                return CargarImagenDesdeBytes(bytes);
            }
            catch { }

            return null;
        }

        // ─── Descarga de cover art desde Cover Art Archive ───────────────────

        public static async Task<Image?> DescargarCoverArtAsync(string releaseId)
        {
            if (string.IsNullOrWhiteSpace(releaseId))
                return null;

            try
            {
                string url = $"https://coverartarchive.org/release/{releaseId}/front";
                var response = await Http.GetAsync(url, HttpCompletionOption.ResponseContentRead);

                if (!response.IsSuccessStatusCode)
                    return null;

                byte[] bytes = await response.Content.ReadAsByteArrayAsync();

                if (bytes.Length == 0)
                    return null;

                return CargarImagenDesdeBytes(bytes);
            }
            catch
            {
                return null;
            }
        }
    }

    // ─── Modelo de resultado de MusicBrainz ──────────────────────────────────

    public class MusicBrainzResultado
    {
        public string Id { get; set; } = string.Empty;
        public string ReleaseId { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Artista { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public string Anio { get; set; } = string.Empty;
        public uint NroPista { get; set; } = 0;
        public int Score { get; set; } = 0;

        public override string ToString() =>
            $"[{Score}%] {Artista} — {Titulo} ({Album}, {Anio})";
    }
}