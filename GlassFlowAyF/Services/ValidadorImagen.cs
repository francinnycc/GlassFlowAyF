using Microsoft.AspNetCore.Http;

namespace GlassFlowAyF.Services
{
    /// <summary>
    /// Valida fotografías de evidencia (HU-019-03): extensión, tamaño y firma real
    /// del archivo (no basta con cambiarle el nombre a un .pdf para subirlo).
    /// </summary>
    public static class ValidadorImagen
    {
        public const long TamanoMaximoBytes = 8L * 1024 * 1024; // 8 MB por foto

        private static readonly HashSet<string> Extensiones =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

        public static bool ExtensionPermitida(string nombre) =>
            Extensiones.Contains(Path.GetExtension(nombre));

        /// <summary>Devuelve el mensaje de error, o null si la imagen es válida.</summary>
        public static async Task<string?> ValidarAsync(IFormFile archivo)
        {
            var nombre = Path.GetFileName(archivo.FileName);

            if (archivo.Length == 0)
                return $"«{nombre}» está vacío.";

            if (!ExtensionPermitida(nombre))
                return $"«{nombre}»: el formato del archivo no es compatible (solo JPG, PNG o WEBP).";

            if (archivo.Length > TamanoMaximoBytes)
                return $"«{nombre}» supera el tamaño máximo de 8 MB.";

            var cabecera = new byte[12];
            int leidos;
            await using (var stream = archivo.OpenReadStream())
            {
                leidos = await stream.ReadAsync(cabecera, 0, cabecera.Length);
            }

            if (leidos < 12 || !EsImagen(cabecera))
                return $"«{nombre}»: el archivo no es una imagen válida.";

            return null;
        }

        private static bool EsImagen(byte[] b)
        {
            var jpeg = b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF;

            var png = b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47
                   && b[4] == 0x0D && b[5] == 0x0A && b[6] == 0x1A && b[7] == 0x0A;

            var webp = b[0] == 0x52 && b[1] == 0x49 && b[2] == 0x46 && b[3] == 0x46   // RIFF
                    && b[8] == 0x57 && b[9] == 0x45 && b[10] == 0x42 && b[11] == 0x50; // WEBP

            return jpeg || png || webp;
        }
    }
}
