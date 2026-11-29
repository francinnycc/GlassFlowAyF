using System.ComponentModel.DataAnnotations;

namespace GlassFlowAyF.Models
{
    /// <summary>Estado de una etapa de la lista de verificación (HU-019-02).</summary>
    public class InstalacionEtapa
    {
        public int Id { get; set; }

        [Required]
        public int TrabajoInstalacionId { get; set; }

        public TrabajoInstalacion? TrabajoInstalacion { get; set; }

        /// <summary>Clave de la etapa. Ver EstadosInstalacion.Etapas.</summary>
        [Required]
        [StringLength(40)]
        public string Clave { get; set; } = string.Empty;

        /// <summary>Pendiente | En proceso | Completada</summary>
        [Required]
        [StringLength(30)]
        public string Estado { get; set; } = EstadosInstalacion.Pendiente;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }

    /// <summary>Textos y catálogo de etapas del Módulo 19, centralizados.</summary>
    public static class EstadosInstalacion
    {
        // Estados permitidos de una etapa
        public const string Pendiente = "Pendiente";
        public const string EnProceso = "En proceso";
        public const string Completada = "Completada";

        public static readonly string[] EstadosEtapa =
            { Pendiente, EnProceso, Completada };

        // Estados del trabajo de instalación
        public const string Programada = "Programada";
        public const string TrabajoEnProceso = "En proceso";
        /// <summary>El instalador terminó la lista; falta la aprobación del administrador.</summary>
        public const string Finalizada = "Finalizada";
        /// <summary>El administrador aprobó el cierre (HU-019-05).</summary>
        public const string Instalado = "Instalado";

        /// <summary>Etapas de la lista de verificación, en orden.</summary>
        public static readonly (string Clave, string Titulo)[] Etapas =
        {
            ("Medidas",     "Medidas confirmadas"),
            ("Material",    "Material recibido"),
            ("Inicio",      "Instalación iniciada"),
            ("Instalacion", "Instalación realizada"),
            ("Acabados",    "Revisión de acabados"),
            ("Limpieza",    "Limpieza final"),
        };

        public static string Titulo(string clave) =>
            Etapas.Where(e => e.Clave == clave).Select(e => e.Titulo).FirstOrDefault() ?? clave;

        public static bool Bandera(TrabajoInstalacion t, string clave) => clave switch
        {
            "Medidas" => t.MedidasConfirmadas,
            "Material" => t.MaterialListo,
            "Inicio" => t.InstalacionIniciada,
            "Instalacion" => t.InstalacionRealizada,
            "Acabados" => t.RevisionAcabados,
            "Limpieza" => t.LimpiezaFinal,
            _ => false
        };

        public static void AsignarBandera(TrabajoInstalacion t, string clave, bool valor)
        {
            switch (clave)
            {
                case "Medidas": t.MedidasConfirmadas = valor; break;
                case "Material": t.MaterialListo = valor; break;
                case "Inicio": t.InstalacionIniciada = valor; break;
                case "Instalacion": t.InstalacionRealizada = valor; break;
                case "Acabados": t.RevisionAcabados = valor; break;
                case "Limpieza": t.LimpiezaFinal = valor; break;
            }
        }

        public static bool ListaCompleta(TrabajoInstalacion t) =>
            Etapas.All(e => Bandera(t, e.Clave));

        /// <summary>Títulos de las etapas que aún no están completadas.</summary>
        public static List<string> EtapasPendientes(TrabajoInstalacion t) =>
            Etapas.Where(e => !Bandera(t, e.Clave)).Select(e => e.Titulo).ToList();
    }
}
