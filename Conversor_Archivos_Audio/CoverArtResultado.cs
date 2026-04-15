using System.Drawing;

namespace Conversor_Archivos_Audio
{
    /// <summary>
    /// Representa un resultado de búsqueda de cover art con su imagen
    /// y metadatos asociados para mostrar en el diálogo de selección.
    /// </summary>
    public class CoverArtResultado
    {
        public string   Titulo    { get; set; } = string.Empty;
        public string   Artista   { get; set; } = string.Empty;
        public string   Album     { get; set; } = string.Empty;
        public string   Anio      { get; set; } = string.Empty;
        public string   Fuente    { get; set; } = string.Empty; // "MusicBrainz" o "iTunes"
        public string   ReleaseId { get; set; } = string.Empty;
        public string   ImageUrl  { get; set; } = string.Empty;
        public Image?   Imagen    { get; set; } = null;
    }
}
