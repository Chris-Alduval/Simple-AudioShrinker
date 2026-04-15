namespace Conversor_Archivos_Audio
{
    /// <summary>
    /// Representa una pista individual leída desde un archivo .cue.
    /// Contiene los tiempos de inicio/fin y sus metadatos propios.
    /// </summary>
    public class CuePista
    {
        // Ruta del archivo de audio al que apunta el CUE (APE, FLAC, WAV, etc.)
        public string RutaArchivo { get; set; } = string.Empty;

        // Número de pista dentro del álbum
        public int Numero { get; set; } = 0;

        // Tiempo de inicio en segundos (parseado desde MM:SS:FF del formato CUE)
        public double InicioSegundos { get; set; } = 0;

        // Tiempo de fin en segundos — 0 significa "hasta el final del archivo"
        public double FinSegundos { get; set; } = 0;

        // Metadatos individuales de la pista
        public string Titulo   { get; set; } = string.Empty;
        public string Artista  { get; set; } = string.Empty;

        // Metadatos del álbum (nivel global del CUE)
        public string Album    { get; set; } = string.Empty;
        public string Anio     { get; set; } = string.Empty;
        public string Genero   { get; set; } = string.Empty;

        /// <summary>
        /// Duración calculada en segundos. Retorna 0 si FinSegundos no está definido.
        /// </summary>
        public double DuracionSegundos =>
            FinSegundos > InicioSegundos ? FinSegundos - InicioSegundos : 0;

        /// <summary>
        /// Duración formateada como mm:ss para mostrar en el ListView.
        /// </summary>
        public string DuracionFormateada
        {
            get
            {
                if (DuracionSegundos <= 0)
                    return "--:--";

                int minutos  = (int)DuracionSegundos / 60;
                int segundos = (int)DuracionSegundos % 60;
                return $"{minutos:D2}:{segundos:D2}";
            }
        }

        /// <summary>
        /// Indica si la pista tiene al menos título y artista completos.
        /// </summary>
        public bool EstaCompleta =>
            !string.IsNullOrWhiteSpace(Titulo) &&
            !string.IsNullOrWhiteSpace(Artista);
    }
}
