namespace GlassFlowAyF.Models
{
    /// <summary>
    /// Secuencia de estados del proyecto (solicitud de cotización), reutilizada por el
    /// seguimiento visual de Cotizaciones y por el control de transiciones del Módulo 20.
    /// </summary>
    public static class EstadosProyecto
    {
        public static readonly string[] Secuencia =
        {
            "Solicitado",
            "En revisión",
            "Pendiente de información",
            "Visita programada",
            "Visita Técnica Completada",
            EstadosRevision.Cotizado,
            EstadosRevision.AprobadoCliente,
            "En producción",
            "Instalación programada",
            "Instalado",
            "Finalizado"
        };

        public const string MensajeEstadoObligatorio = "Debe seleccionar un estado.";
        public const string MensajeTransicionInvalida =
            "El estado seleccionado no respeta la secuencia del proceso.";
        public const string MensajeSinPropuestaAprobada =
            "Debe existir una propuesta aprobada por el cliente antes de avanzar a producción.";

        public static int Indice(string? estado) =>
            string.IsNullOrWhiteSpace(estado) ? -1 : Array.IndexOf(Secuencia, estado.Trim());

        public static bool EsTransicionValida(string? actual, string? nuevo)
        {
            var actualIndice = Indice(actual);
            var nuevoIndice = Indice(nuevo);
            return actualIndice >= 0 && nuevoIndice == actualIndice + 1;
        }

        /// <summary>
        /// Las etapas desde la aprobación del cliente están sujetas a la regla M15.
        /// </summary>
        public static bool RequiereAprobacionCliente(string? estado)
        {
            var indice = Indice(estado);
            return indice >= Indice(EstadosRevision.AprobadoCliente);
        }

        /// <summary>
        /// Posición visual de estados derivados (modificación o rechazo) en la línea de tiempo.
        /// </summary>
        public static string EstadoParaLineaTiempo(string? estado) =>
            estado == EstadosRevision.SolicitudModificacion ||
            estado == EstadosRevision.RechazadaCliente
                ? EstadosRevision.Cotizado
                : estado ?? string.Empty;
    }
}
