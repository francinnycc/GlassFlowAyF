using GlassFlowAyF.Models;

namespace GlassFlowAyF.Services
{
    /// <summary>
    /// Parámetros del cálculo de materiales (Módulo 22). Son SUPUESTOS de trabajo:
    /// si la empresa usa otras medidas de lámina o de barra, solo se cambian aquí.
    /// </summary>
    public static class ParametrosOptimizacion
    {
        /// <summary>Lámina estándar de vidrio: 3.66 m x 2.44 m (12' x 8').</summary>
        public const decimal LaminaLargoM = 3.66m;
        public const decimal LaminaAnchoM = 2.44m;

        /// <summary>Holgura de corte entre piezas (5 mm).</summary>
        public const decimal SeparacionCorteM = 0.005m;

        /// <summary>Barra estándar de perfil de aluminio: 6 m.</summary>
        public const decimal BarraPerfilM = 6.00m;

        /// <summary>Merma por cortes a 45° del perfil (3 %).</summary>
        public const decimal MermaPerfil = 0.03m;

        /// <summary>Peso del vidrio: 2.5 kg por m² por cada mm de espesor.</summary>
        public const decimal KgPorM2PorMm = 2.5m;

        public const decimal UmbralDesperdicioAlto = 30m;
        public const decimal UmbralDesperdicioModerado = 15m;
        public const decimal UmbralDesperdicioPerfil = 15m;

        /// <summary>Medida máxima aceptada por pieza para detectar errores de digitación (m).</summary>
        public const decimal MedidaMaximaM = 20m;
    }

    public class ResultadoCalculo
    {
        public List<string> Errores { get; } = new();
        public List<string> Advertencias { get; } = new();

        /// <summary>Resultado calculado (sin guardar). Solo tiene valor cuando <see cref="Exito"/>.</summary>
        public AnalisisMaterial? Analisis { get; set; }

        public bool Exito => Errores.Count == 0 && Analisis != null;
    }

    /// <summary>
    /// Cálculo de materiales de una solicitud (HU-022-01/02/03).
    /// Es estática y no usa la base de datos: recibe la solicitud ya cargada
    /// (con Producto y Material) y devuelve el resultado. Así es fácil de probar.
    /// </summary>
    public static class CalculadoraMateriales
    {
        private sealed class Disposicion
        {
            public decimal SobreLargo { get; init; }
            public decimal SobreAncho { get; init; }
            public int Columnas { get; init; }
            public int Filas { get; init; }
            public int PorLamina { get; init; }
            public int Laminas { get; init; }
            public decimal Consumida { get; init; }
            public decimal Retazo { get; init; }
        }

        // =====================================================
        // HU-022-01 / HU-022-02: CÁLCULO
        // =====================================================
        public static ResultadoCalculo Calcular(SolicitudCotizacion s)
        {
            var r = new ResultadoCalculo();

            if (!s.Ancho.HasValue || s.Ancho.Value <= 0m)
                r.Errores.Add("Falta el ancho de la pieza.");

            if (!s.Alto.HasValue || s.Alto.Value <= 0m)
                r.Errores.Add("Falta el alto de la pieza.");

            if (s.Cantidad < 1)
                r.Errores.Add("La cantidad debe ser de al menos 1.");

            if (s.ProductoId == null && string.IsNullOrWhiteSpace(s.TipoProducto))
                r.Errores.Add("Falta seleccionar el producto.");

            // Las solicitudes anteriores a la columna "UnidadMedida" quedaron con el valor vacío.
            // El resto del sistema las trata como metros, así que aquí se hace igual.
            var unidadTexto = (s.UnidadMedida ?? string.Empty).Trim().ToLowerInvariant();
            if (unidadTexto.Length == 0)
            {
                unidadTexto = "m";
                r.Advertencias.Add("La solicitud no tiene unidad de medida registrada; se asumieron metros.");
            }

            decimal factor = 0m;
            switch (unidadTexto)
            {
                case "m": factor = 1m; break;
                case "cm": factor = 0.01m; break;
                case "mm": factor = 0.001m; break;
                default:
                    r.Errores.Add("La unidad de medida no es válida (use m, cm o mm).");
                    break;
            }

            if (r.Errores.Count > 0)
                return r;

            var ancho = s.Ancho!.Value * factor;
            var alto = s.Alto!.Value * factor;
            var cantidad = s.Cantidad;

            if (ancho > ParametrosOptimizacion.MedidaMaximaM || alto > ParametrosOptimizacion.MedidaMaximaM)
            {
                r.Errores.Add("Las medidas parecen mal ingresadas (más de 20 m). Revise la unidad de medida.");
                return r;
            }

            // ---------- Vidrio ----------
            var a = Evaluar(ancho, alto, cantidad);
            var b = Evaluar(alto, ancho, cantidad);

            Disposicion? mejor = null;
            if (a != null && b != null)
            {
                mejor = a.Consumida < b.Consumida ? a
                      : b.Consumida < a.Consumida ? b
                      : (b.Laminas < a.Laminas ? b : a);
            }
            else
            {
                mejor = a ?? b;
            }

            if (mejor == null)
            {
                r.Errores.Add(
                    $"La pieza ({ancho:0.###} x {alto:0.###} m) excede la lámina estándar " +
                    $"({ParametrosOptimizacion.LaminaLargoM:0.##} x {ParametrosOptimizacion.LaminaAnchoM:0.##} m). " +
                    "Divida el proyecto en paños o confirme una lámina especial.");
                return r;
            }

            var areaNeta = ancho * alto * cantidad;
            var desperdicioM2 = mejor.Consumida - areaNeta;
            if (desperdicioM2 < 0m) desperdicioM2 = 0m;
            var pctVidrio = mejor.Consumida > 0m ? desperdicioM2 / mejor.Consumida * 100m : 0m;

            // ---------- Perfil de aluminio ----------
            var perimetroTotal = 2m * (ancho + alto) * cantidad;
            var barras = (int)Math.Ceiling((double)(perimetroTotal * (1m + ParametrosOptimizacion.MermaPerfil)
                                                    / ParametrosOptimizacion.BarraPerfilM));
            if (barras < 1) barras = 1;
            var longitudBarras = barras * ParametrosOptimizacion.BarraPerfilM;
            var sobrante = longitudBarras - perimetroTotal;
            var pctPerfil = longitudBarras > 0m ? sobrante / longitudBarras * 100m : 0m;

            // ---------- Peso ----------
            decimal? grosor = s.Material?.Grosor;
            decimal? peso = null;
            if (grosor.HasValue && grosor.Value > 0m)
                peso = Math.Round(areaNeta * grosor.Value * ParametrosOptimizacion.KgPorM2PorMm, 2);
            else
                r.Advertencias.Add("No se indicó el grosor del material, por eso no se calculó el peso del vidrio.");

            if (s.MaterialId == null)
                r.Advertencias.Add("La solicitud no tiene material seleccionado.");

            r.Analisis = new AnalisisMaterial
            {
                SolicitudCotizacionId = s.Id,
                FechaCalculo = DateTime.Now,
                AnchoPiezaM = Math.Round(ancho, 3),
                AltoPiezaM = Math.Round(alto, 3),
                Cantidad = cantidad,
                GrosorMm = grosor,
                AreaNetaM2 = Math.Round(areaNeta, 3),
                LaminaLargoM = ParametrosOptimizacion.LaminaLargoM,
                LaminaAnchoM = ParametrosOptimizacion.LaminaAnchoM,
                PiezaSobreLargoM = Math.Round(mejor.SobreLargo, 3),
                PiezaSobreAnchoM = Math.Round(mejor.SobreAncho, 3),
                ColumnasPorLamina = mejor.Columnas,
                FilasPorLamina = mejor.Filas,
                PiezasPorLamina = mejor.PorLamina,
                LaminasNecesarias = mejor.Laminas,
                AreaConsumidaM2 = Math.Round(mejor.Consumida, 3),
                RetazoReutilizableM2 = Math.Round(mejor.Retazo, 3),
                DesperdicioM2 = Math.Round(desperdicioM2, 3),
                PorcentajeDesperdicio = Math.Round(pctVidrio, 2),
                PesoEstimadoKg = peso,
                PerimetroTotalM = Math.Round(perimetroTotal, 2),
                BarrasPerfil = barras,
                SobrantePerfilM = Math.Round(sobrante, 2),
                PorcentajeDesperdicioPerfil = Math.Round(pctPerfil, 2),
                Advertencias = r.Advertencias.Count == 0
                    ? null
                    : Truncar(string.Join(" ", r.Advertencias), 500)
            };

            return r;
        }

        /// <summary>
        /// Distribuye las piezas en la lámina en filas (corte tipo guillotina).
        /// <paramref name="sobreLargo"/> es el lado de la pieza que queda sobre el largo de la lámina.
        /// </summary>
        private static Disposicion? Evaluar(decimal sobreLargo, decimal sobreAncho, int cantidad)
        {
            var k = ParametrosOptimizacion.SeparacionCorteM;
            var largo = ParametrosOptimizacion.LaminaLargoM;
            var ancho = ParametrosOptimizacion.LaminaAnchoM;

            var columnas = (int)Math.Floor((double)(largo / (sobreLargo + k)));
            var filas = (int)Math.Floor((double)(ancho / (sobreAncho + k)));

            if (columnas < 1 || filas < 1)
                return null;

            var porLamina = columnas * filas;
            var completas = cantidad / porLamina;
            var resto = cantidad % porLamina;
            var areaLamina = largo * ancho;

            var consumida = completas * areaLamina;
            var retazo = 0m;

            if (resto > 0)
            {
                // Las piezas restantes ocupan solo un bloque de la última lámina;
                // lo demás queda como retazo reutilizable.
                var columnasUsadas = Math.Min(resto, columnas);
                var filasUsadas = (int)Math.Ceiling(resto / (double)columnas);
                var bloque = columnasUsadas * (sobreLargo + k) * filasUsadas * (sobreAncho + k);
                if (bloque > areaLamina) bloque = areaLamina;
                consumida += bloque;
                retazo = areaLamina - bloque;
            }

            return new Disposicion
            {
                SobreLargo = sobreLargo,
                SobreAncho = sobreAncho,
                Columnas = columnas,
                Filas = filas,
                PorLamina = porLamina,
                Laminas = completas + (resto > 0 ? 1 : 0),
                Consumida = consumida,
                Retazo = retazo
            };
        }

        /// <summary>Copia los resultados calculados sobre un análisis ya guardado (recálculo).</summary>
        public static void CopiarResultado(AnalisisMaterial origen, AnalisisMaterial destino)
        {
            destino.FechaCalculo = origen.FechaCalculo;
            destino.AnchoPiezaM = origen.AnchoPiezaM;
            destino.AltoPiezaM = origen.AltoPiezaM;
            destino.Cantidad = origen.Cantidad;
            destino.GrosorMm = origen.GrosorMm;
            destino.AreaNetaM2 = origen.AreaNetaM2;
            destino.LaminaLargoM = origen.LaminaLargoM;
            destino.LaminaAnchoM = origen.LaminaAnchoM;
            destino.PiezaSobreLargoM = origen.PiezaSobreLargoM;
            destino.PiezaSobreAnchoM = origen.PiezaSobreAnchoM;
            destino.ColumnasPorLamina = origen.ColumnasPorLamina;
            destino.FilasPorLamina = origen.FilasPorLamina;
            destino.PiezasPorLamina = origen.PiezasPorLamina;
            destino.LaminasNecesarias = origen.LaminasNecesarias;
            destino.AreaConsumidaM2 = origen.AreaConsumidaM2;
            destino.RetazoReutilizableM2 = origen.RetazoReutilizableM2;
            destino.DesperdicioM2 = origen.DesperdicioM2;
            destino.PorcentajeDesperdicio = origen.PorcentajeDesperdicio;
            destino.PesoEstimadoKg = origen.PesoEstimadoKg;
            destino.PerimetroTotalM = origen.PerimetroTotalM;
            destino.BarrasPerfil = origen.BarrasPerfil;
            destino.SobrantePerfilM = origen.SobrantePerfilM;
            destino.PorcentajeDesperdicioPerfil = origen.PorcentajeDesperdicioPerfil;
            destino.Advertencias = origen.Advertencias;
        }

        // =====================================================
        // HU-022-03: RECOMENDACIONES
        // =====================================================
        public static List<string> GenerarRecomendaciones(AnalisisMaterial a)
        {
            var lineas = new List<string>();
            var k = ParametrosOptimizacion.SeparacionCorteM;

            // 1. Desperdicio de vidrio
            if (a.PorcentajeDesperdicio >= ParametrosOptimizacion.UmbralDesperdicioAlto)
                lineas.Add($"Desperdicio de vidrio alto ({a.PorcentajeDesperdicio:0.#} %): agrupe este proyecto con otros pedidos del mismo espesor para compartir lámina.");
            else if (a.PorcentajeDesperdicio >= ParametrosOptimizacion.UmbralDesperdicioModerado)
                lineas.Add($"Desperdicio de vidrio moderado ({a.PorcentajeDesperdicio:0.#} %): revise si se puede combinar con otro pedido para mejorar el corte.");

            // 2. Ajuste de medida que permitiría una columna o fila más por lámina
            if (a.ColumnasPorLamina > 0 && a.FilasPorLamina > 0 && a.Cantidad > 0)
            {
                var largoMax = a.LaminaLargoM / (a.ColumnasPorLamina + 1) - k;
                var reduccion = a.PiezaSobreLargoM - largoMax;
                var nuevasPorLamina = (a.ColumnasPorLamina + 1) * a.FilasPorLamina;
                var nuevasLaminas = (int)Math.Ceiling(a.Cantidad / (double)nuevasPorLamina);
                if (reduccion > 0m && reduccion <= a.PiezaSobreLargoM * 0.10m && nuevasLaminas < a.LaminasNecesarias)
                    lineas.Add($"Si el cliente acepta reducir un lado de {a.PiezaSobreLargoM:0.###} m a {largoMax:0.###} m (−{reduccion * 100m:0.#} cm), caben {nuevasPorLamina} piezas por lámina y bastarían {nuevasLaminas} lámina(s) en lugar de {a.LaminasNecesarias}.");

                var anchoMax = a.LaminaAnchoM / (a.FilasPorLamina + 1) - k;
                var reduccion2 = a.PiezaSobreAnchoM - anchoMax;
                var nuevasPorLamina2 = a.ColumnasPorLamina * (a.FilasPorLamina + 1);
                var nuevasLaminas2 = (int)Math.Ceiling(a.Cantidad / (double)nuevasPorLamina2);
                if (reduccion2 > 0m && reduccion2 <= a.PiezaSobreAnchoM * 0.10m && nuevasLaminas2 < a.LaminasNecesarias)
                    lineas.Add($"Si el cliente acepta reducir el otro lado de {a.PiezaSobreAnchoM:0.###} m a {anchoMax:0.###} m (−{reduccion2 * 100m:0.#} cm), caben {nuevasPorLamina2} piezas por lámina y bastarían {nuevasLaminas2} lámina(s) en lugar de {a.LaminasNecesarias}.");
            }

            // 3. Retazo reutilizable
            if (a.RetazoReutilizableM2 >= 0.5m)
                lineas.Add($"Se genera un retazo reutilizable de {a.RetazoReutilizableM2:0.##} m²: guárdelo en inventario para piezas pequeñas (espejos, repisas, paños fijos).");

            // 4. Perfil de aluminio
            if (a.PorcentajeDesperdicioPerfil >= ParametrosOptimizacion.UmbralDesperdicioPerfil)
                lineas.Add($"Sobran {a.SobrantePerfilM:0.##} m de perfil ({a.PorcentajeDesperdicioPerfil:0.#} %): combine los cortes con otros marcos para completar barras de {ParametrosOptimizacion.BarraPerfilM:0.#} m.");

            // 5. Peso por pieza (seguridad de instalación)
            if (a.PesoEstimadoKg.HasValue && a.Cantidad > 0)
            {
                var porPieza = a.PesoEstimadoKg.Value / a.Cantidad;
                if (porPieza >= 40m)
                    lineas.Add($"Cada pieza pesa aprox. {porPieza:0.#} kg: programe al menos dos instaladores y ventosas de carga para la instalación.");
            }

            // 6. Corte en una sola tanda
            if (a.Cantidad > 1 && a.PiezasPorLamina > 1)
                lineas.Add($"Corte las {a.Cantidad} piezas en una sola tanda: caben {a.PiezasPorLamina} por lámina ({a.ColumnasPorLamina} x {a.FilasPorLamina}).");

            if (lineas.Count == 0)
                lineas.Add($"El aprovechamiento es adecuado (desperdicio de vidrio {a.PorcentajeDesperdicio:0.#} %). No se requieren ajustes.");

            return lineas;
        }

        public static string Truncar(string texto, int max) =>
            texto.Length <= max ? texto : texto.Substring(0, max);
    }
}
