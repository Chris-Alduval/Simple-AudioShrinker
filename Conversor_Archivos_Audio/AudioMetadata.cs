using System.Drawing;

namespace Conversor_Archivos_Audio
{
    /// <summary>
    /// Contiene todos los metadatos de un archivo de audio,
    /// tanto los leídos desde el archivo origen como los obtenidos de MusicBrainz.
    /// </summary>
    public class AudioMetadata
    {
        public string Titulo    { get; set; } = string.Empty;
        public string Artista   { get; set; } = string.Empty;
        public string Album     { get; set; } = string.Empty;
        public string Genero    { get; set; } = string.Empty;
        public string Anio      { get; set; } = string.Empty;
        public uint   NroPista  { get; set; } = 0;
        public Image? CoverArt  { get; set; } = null;

        // ID de grabación de MusicBrainz, útil para búsquedas futuras
        public string? MusicBrainzId { get; set; } = null;

        /// <summary>
        /// Indica si al menos los campos mínimos (título y artista) están completos.
        /// </summary>
        public bool EstaCompleto =>
            !string.IsNullOrWhiteSpace(Titulo) &&
            !string.IsNullOrWhiteSpace(Artista);
    }
}
