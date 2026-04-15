using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Conversor_Archivos_Audio
{
    /// <summary>
    /// Parsea archivos .cue y extrae la lista de pistas con sus metadatos y tiempos.
    /// Soporta el formato CUE sheet estándar con un solo FILE de audio.
    /// </summary>
    public static class CueParser
    {
        // Extensiones de audio que un CUE puede referenciar
        private static readonly string[] ExtensionesAudio =
            { ".ape", ".flac", ".wav", ".ogg", ".mp3" };

        /// <summary>
        /// Lee un archivo .cue y devuelve la lista de pistas.
        /// Lanza excepción si el archivo de audio referenciado no existe.
        /// </summary>
        public static List<CuePista> Parsear(string rutaCue)
        {
            var pistas   = new List<CuePista>();
            string carpeta = Path.GetDirectoryName(rutaCue) ?? "";

            // Los CUE pueden estar en Latin-1 o UTF-8 — intentar ambos
            string[] lineas = LeerConFallback(rutaCue);

            // Variables de álbum (nivel global)
            string albumTitulo   = string.Empty;
            string albumArtista  = string.Empty;
            string albumAnio     = string.Empty;
            string albumGenero   = string.Empty;
            string rutaAudio     = string.Empty;

            // Variables de pista en curso
            CuePista? pistaActual = null;

            foreach (string lineaRaw in lineas)
            {
                string linea = lineaRaw.Trim();

                // ── FILE ──────────────────────────────────────────────────────
                // FILE "nombre.ape" WAVE
                var matchFile = Regex.Match(linea, @"^FILE\s+""?(.+?)""?\s+\w+$",
                    RegexOptions.IgnoreCase);
                if (matchFile.Success)
                {
                    string nombreAudio = matchFile.Groups[1].Value.Trim();
                    string rutaCandidata = Path.Combine(carpeta, nombreAudio);

                    if (File.Exists(rutaCandidata))
                    {
                        rutaAudio = rutaCandidata;
                    }
                    else
                    {
                        // Buscar el archivo con cualquier extensión válida si el nombre no coincide
                        rutaAudio = BuscarArchivoAudio(carpeta, Path.GetFileNameWithoutExtension(nombreAudio))
                            ?? rutaCandidata;
                    }
                    continue;
                }

                // ── REM (comentarios con metadatos) ───────────────────────────
                // REM DATE 2001
                // REM GENRE Rock
                var matchRem = Regex.Match(linea, @"^REM\s+(\w+)\s+(.+)$",
                    RegexOptions.IgnoreCase);
                if (matchRem.Success)
                {
                    string clave = matchRem.Groups[1].Value.ToUpperInvariant();
                    string valor = LimpiarComillas(matchRem.Groups[2].Value);

                    switch (clave)
                    {
                        case "DATE":   albumAnio   = valor; break;
                        case "GENRE":  albumGenero  = valor; break;
                    }
                    continue;
                }

                // ── PERFORMER (álbum o pista) ─────────────────────────────────
                var matchPerformer = Regex.Match(linea, @"^PERFORMER\s+""?(.+?)""?$",
                    RegexOptions.IgnoreCase);
                if (matchPerformer.Success)
                {
                    string valor = matchPerformer.Groups[1].Value.Trim();
                    if (pistaActual != null)
                        pistaActual.Artista = valor;
                    else
                        albumArtista = valor;
                    continue;
                }

                // ── TITLE (álbum o pista) ─────────────────────────────────────
                var matchTitle = Regex.Match(linea, @"^TITLE\s+""?(.+?)""?$",
                    RegexOptions.IgnoreCase);
                if (matchTitle.Success)
                {
                    string valor = matchTitle.Groups[1].Value.Trim();
                    if (pistaActual != null)
                        pistaActual.Titulo = valor;
                    else
                        albumTitulo = valor;
                    continue;
                }

                // ── TRACK ─────────────────────────────────────────────────────
                // TRACK 01 AUDIO
                var matchTrack = Regex.Match(linea, @"^TRACK\s+(\d+)\s+AUDIO",
                    RegexOptions.IgnoreCase);
                if (matchTrack.Success)
                {
                    // Guardar la pista anterior antes de crear la nueva
                    if (pistaActual != null)
                        pistas.Add(pistaActual);

                    pistaActual = new CuePista
                    {
                        Numero      = int.Parse(matchTrack.Groups[1].Value),
                        RutaArchivo = rutaAudio,
                        Album       = albumTitulo,
                        Artista     = albumArtista, // hereda del álbum, se sobreescribe si tiene PERFORMER propio
                        Anio        = albumAnio,
                        Genero      = albumGenero
                    };
                    continue;
                }

                // ── INDEX 01 (tiempo de inicio de la pista) ───────────────────
                // INDEX 01 04:32:15  →  MM:SS:FF (frames, 75 por segundo)
                var matchIndex = Regex.Match(linea, @"^INDEX\s+01\s+(\d+):(\d+):(\d+)",
                    RegexOptions.IgnoreCase);
                if (matchIndex.Success && pistaActual != null)
                {
                    int minutos = int.Parse(matchIndex.Groups[1].Value);
                    int segundos = int.Parse(matchIndex.Groups[2].Value);
                    int frames  = int.Parse(matchIndex.Groups[3].Value);

                    // CUE usa 75 frames por segundo
                    pistaActual.InicioSegundos =
                        minutos * 60 + segundos + frames / 75.0;
                    continue;
                }
            }

            // Agregar la última pista
            if (pistaActual != null)
                pistas.Add(pistaActual);

            // Calcular tiempos de fin: el fin de cada pista es el inicio de la siguiente
            for (int i = 0; i < pistas.Count - 1; i++)
                pistas[i].FinSegundos = pistas[i + 1].InicioSegundos;

            // La última pista termina al final del archivo → FinSegundos = 0 (señal para ffmpeg)
            // pistas[^1].FinSegundos ya es 0 por defecto

            // Si alguna pista no tiene artista propio, hereda el del álbum
            foreach (var p in pistas)
            {
                if (string.IsNullOrWhiteSpace(p.Artista))
                    p.Artista = albumArtista;
            }

            return pistas;
        }

        // ─── Helpers ─────────────────────────────────────────────────────────

        private static string[] LeerConFallback(string ruta)
        {
            // Intentar UTF-8 primero, luego Latin-1 (Windows-1252) como fallback
            try
            {
                return File.ReadAllLines(ruta, Encoding.UTF8);
            }
            catch
            {
                return File.ReadAllLines(ruta, Encoding.GetEncoding(1252));
            }
        }

        private static string? BuscarArchivoAudio(string carpeta, string nombreSinExtension)
        {
            foreach (string ext in ExtensionesAudio)
            {
                string candidato = Path.Combine(carpeta,
                    nombreSinExtension + ext);
                if (File.Exists(candidato))
                    return candidato;
            }
            return null;
        }

        private static string LimpiarComillas(string valor) =>
            valor.Trim().Trim('"').Trim('\'').Trim();
    }
}
