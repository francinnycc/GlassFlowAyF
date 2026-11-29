using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using Xunit;

namespace GlassFlowAyF.Tests;

/// <summary>Pruebas del cálculo de materiales (Sprint 4, HU-022-01/02/03). No usan base de datos.</summary>
public class CalculadoraMaterialesTests
{
    private static SolicitudCotizacion Solicitud(
        decimal? ancho, decimal? alto, int cantidad = 1, string unidad = "m") =>
        new()
        {
            Id = 1,
            ProductoId = 1,
            TipoProducto = "Ventana",
            Ancho = ancho,
            Alto = alto,
            Cantidad = cantidad,
            UnidadMedida = unidad
        };

    [Fact]
    public void SinMedidas_InformaQueFaltaInformacion()
    {
        var r = CalculadoraMateriales.Calcular(Solicitud(null, null));

        Assert.False(r.Exito);
        Assert.Contains(r.Errores, e => e.Contains("ancho"));
        Assert.Contains(r.Errores, e => e.Contains("alto"));
    }

    [Fact]
    public void MedidasValidas_CalculaAreaYLaminas()
    {
        var r = CalculadoraMateriales.Calcular(Solicitud(1.2m, 1.5m));

        Assert.True(r.Exito);
        Assert.Equal(1.8m, r.Analisis!.AreaNetaM2);
        Assert.Equal(1, r.Analisis.LaminasNecesarias);
        Assert.True(r.Analisis.PorcentajeDesperdicio < 5m);
    }

    [Fact]
    public void CuatroPiezas_CabenEnUnaLamina()
    {
        var r = CalculadoraMateriales.Calcular(Solicitud(1.2m, 1.5m, cantidad: 4));

        Assert.True(r.Exito);
        Assert.Equal(4, r.Analisis!.PiezasPorLamina);
        Assert.Equal(1, r.Analisis.LaminasNecesarias);
    }

    [Fact]
    public void UnidadVacia_SeAsumenMetros()
    {
        var r = CalculadoraMateriales.Calcular(Solicitud(1.2m, 1.5m, unidad: ""));

        Assert.True(r.Exito);
        Assert.Equal(1.8m, r.Analisis!.AreaNetaM2);
        Assert.Contains(r.Advertencias, a => a.Contains("metros"));
    }

    [Fact]
    public void UnidadEnCentimetros_EquivaleAMetros()
    {
        var enM = CalculadoraMateriales.Calcular(Solicitud(1.2m, 1.5m));
        var enCm = CalculadoraMateriales.Calcular(Solicitud(120m, 150m, unidad: "cm"));

        Assert.Equal(enM.Analisis!.AreaNetaM2, enCm.Analisis!.AreaNetaM2);
    }

    [Fact]
    public void PiezaMasGrandeQueLamina_NoCalcula()
    {
        var r = CalculadoraMateriales.Calcular(Solicitud(5m, 5m));

        Assert.False(r.Exito);
        Assert.Contains(r.Errores, e => e.Contains("excede"));
    }

    [Fact]
    public void CambiarMedidas_ActualizaElResultado()
    {
        var antes = CalculadoraMateriales.Calcular(Solicitud(1.2m, 1.5m));
        var despues = CalculadoraMateriales.Calcular(Solicitud(2m, 2m));

        Assert.NotEqual(antes.Analisis!.AreaNetaM2, despues.Analisis!.AreaNetaM2);
    }

    [Fact]
    public void Recomendaciones_SiempreDevuelveAlgo()
    {
        var r = CalculadoraMateriales.Calcular(Solicitud(1.2m, 1.5m));

        var lineas = CalculadoraMateriales.GenerarRecomendaciones(r.Analisis!);

        Assert.NotEmpty(lineas);
    }
}
