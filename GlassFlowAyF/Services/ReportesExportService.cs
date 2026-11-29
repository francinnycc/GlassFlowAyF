using ClosedXML.Excel;
using GlassFlowAyF.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GlassFlowAyF.Services
{
    public interface IReportesExportService
    {
        byte[] GenerarExcel(ReportesVentasViewModel modelo);
        byte[] GenerarPdf(ReportesVentasViewModel modelo);
    }


    public class ReportesExportService : IReportesExportService
    {
        public byte[] GenerarExcel(ReportesVentasViewModel modelo)
        {
            using var workbook =
                new XLWorkbook();

            var hoja =
                workbook.Worksheets.Add(
                    "Control de ventas");

            hoja.Cell("A1").Value =
                "GLASSFLOW A&F";

            hoja.Cell("A2").Value =
                "CONTROL DE VENTAS E INGRESOS";

            hoja.Cell("A3").Value =
                $"Generado: {DateTime.Now:dd/MM/yyyy hh:mm}";

            hoja.Range("A1:D1")
                .Merge();

            hoja.Range("A2:D2")
                .Merge();

            hoja.Range("A3:D3")
                .Merge();

            hoja.Cell("A1")
                .Style.Font.Bold = true;

            hoja.Cell("A1")
                .Style.Font.FontSize = 18;

            hoja.Cell("A2")
                .Style.Font.Bold = true;

            hoja.Cell("A2")
                .Style.Font.FontSize = 13;

            hoja.Cell("A3")
                .Style.Font.FontColor =
                    XLColor.Gray;

            var cobertura =
                modelo.TotalVentas > 0
                    ? modelo.IngresosFacturados /
                      modelo.TotalVentas *
                      100
                    : 0;

            var fila =
                5;

            hoja.Cell(fila, 1).Value =
                "Indicador";

            hoja.Cell(fila, 2).Value =
                "Valor";

            EscribirEncabezado(
                hoja,
                fila,
                2);

            fila++;

            EscribirIndicador(
                hoja,
                ref fila,
                "Ticket promedio",
                modelo.TicketPromedio,
                true);

            EscribirIndicador(
                hoja,
                ref fila,
                "Impuestos recaudados",
                modelo.ImpuestosRecaudados,
                true);

            EscribirIndicador(
                hoja,
                ref fila,
                "Cobertura de facturación",
                cobertura,
                false);

            EscribirIndicador(
                hoja,
                ref fila,
                "Pedidos facturados",
                modelo.PedidosFacturados,
                false);

            EscribirIndicador(
                hoja,
                ref fila,
                "Pedidos sin factura",
                modelo.PedidosSinFactura,
                false);

            EscribirIndicador(
                hoja,
                ref fila,
                "Facturas anuladas",
                modelo.FacturasAnuladas,
                false);

            fila += 2;

            hoja.Cell(fila, 1).Value =
                "PEDIDOS POR RANGO DE MONTO";

            hoja.Cell(fila, 1)
                .Style.Font.Bold = true;

            fila++;

            hoja.Cell(fila, 1).Value =
                "Rango";

            hoja.Cell(fila, 2).Value =
                "Pedidos";

            hoja.Cell(fila, 3).Value =
                "Total";

            EscribirEncabezado(
                hoja,
                fila,
                3);

            fila++;

            if (modelo.PedidosPorRango.Count == 0)
            {
                hoja.Cell(fila, 1).Value =
                    "No hay pedidos registrados.";

                fila++;
            }
            else
            {
                foreach (var item in modelo.PedidosPorRango)
                {
                    hoja.Cell(fila, 1).Value =
                        item.Rango;

                    hoja.Cell(fila, 2).Value =
                        item.Cantidad;

                    hoja.Cell(fila, 3).Value =
                        item.Total;

                    fila++;
                }
            }

            fila += 2;

            hoja.Cell(fila, 1).Value =
                "PARTICIPACIÓN POR MÉTODO DE PAGO";

            hoja.Cell(fila, 1)
                .Style.Font.Bold = true;

            fila++;

            hoja.Cell(fila, 1).Value =
                "Método de pago";

            hoja.Cell(fila, 2).Value =
                "Facturas";

            hoja.Cell(fila, 3).Value =
                "Total";

            hoja.Cell(fila, 4).Value =
                "Participación";

            EscribirEncabezado(
                hoja,
                fila,
                4);

            fila++;

            if (modelo.PorMetodoPago.Count == 0)
            {
                hoja.Cell(fila, 1).Value =
                    "No hay facturas emitidas.";

                fila++;
            }
            else
            {
                foreach (var item in modelo.PorMetodoPago)
                {
                    hoja.Cell(fila, 1).Value =
                        item.MetodoPago;

                    hoja.Cell(fila, 2).Value =
                        item.Cantidad;

                    hoja.Cell(fila, 3).Value =
                        item.Total;

                    hoja.Cell(fila, 4).Value =
                        item.Participacion;

                    fila++;
                }
            }

            fila += 2;

            hoja.Cell(fila, 1).Value =
                "ÚLTIMOS COMPROBANTES";

            hoja.Cell(fila, 1)
                .Style.Font.Bold = true;

            fila++;

            hoja.Cell(fila, 1).Value =
                "Factura";

            hoja.Cell(fila, 2).Value =
                "Orden";

            hoja.Cell(fila, 3).Value =
                "Estado";

            hoja.Cell(fila, 4).Value =
                "Total";

            hoja.Cell(fila, 5).Value =
                "Fecha";

            EscribirEncabezado(
                hoja,
                fila,
                5);

            fila++;

            if (modelo.UltimasFacturas.Count == 0)
            {
                hoja.Cell(fila, 1).Value =
                    "No hay comprobantes registrados.";

                fila++;
            }
            else
            {
                foreach (var item in modelo.UltimasFacturas)
                {
                    hoja.Cell(fila, 1).Value =
                        item.NumeroFactura;

                    hoja.Cell(fila, 2).Value =
                        item.NumeroOrden;

                    hoja.Cell(fila, 3).Value =
                        item.Estado;

                    hoja.Cell(fila, 4).Value =
                        item.Total;

                    hoja.Cell(fila, 5).Value =
                        item.FechaEmision;

                    hoja.Cell(fila, 5)
                        .Style.DateFormat
                        .Format =
                            "dd/MM/yyyy";

                    fila++;
                }
            }

            hoja.Column(1).Width =
                32;

            hoja.Column(2).Width =
                20;

            hoja.Column(3).Width =
                20;

            hoja.Column(4).Width =
                18;

            hoja.Column(5).Width =
                18;

            hoja.Columns()
                .AdjustToContents();

            hoja.SheetView
                .FreezeRows(5);

            using var stream =
                new MemoryStream();

            workbook.SaveAs(
                stream);

            return stream.ToArray();
        }


        public byte[] GenerarPdf(ReportesVentasViewModel modelo)
        {
            QuestPDF.Settings.License =
                LicenseType.Community;

            var cobertura =
                modelo.TotalVentas > 0
                    ? modelo.IngresosFacturados /
                      modelo.TotalVentas *
                      100
                    : 0;

            return Document.Create(documento =>
            {
                documento.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(35);
                    pagina.DefaultTextStyle(
                        texto =>
                            texto.FontSize(10));

                    pagina.Header().Column(columna =>
                    {
                        columna.Item()
                            .Text("GLASSFLOW A&F")
                            .FontSize(18)
                            .Bold()
                            .FontColor(
                                Colors.Blue.Darken3);

                        columna.Item()
                            .Text("Informe financiero y de cobranza")
                            .FontSize(12)
                            .FontColor(
                                Colors.Grey.Darken1);

                        columna.Item()
                            .PaddingTop(4)
                            .LineHorizontal(1)
                            .LineColor(
                                Colors.Blue.Darken3);
                    });

                    pagina.Content()
                        .PaddingVertical(10)
                        .Column(columna =>
                        {
                            columna.Spacing(8);

                            columna.Item()
                                .Text(
                                    $"Generado: {DateTime.Now:dd/MM/yyyy hh:mm}")
                                .FontSize(9)
                                .FontColor(
                                    Colors.Grey.Darken1)
                                .AlignRight();

                            columna.Item()
                                .PaddingTop(4)
                                .Text("Indicadores de cobranza")
                                .FontSize(14)
                                .Bold();

                            columna.Item()
                                .Table(tabla =>
                                {
                                    tabla.ColumnsDefinition(columnas =>
                                    {
                                        columnas.RelativeColumn(2);
                                        columnas.RelativeColumn(1);
                                    });

                                    AgregarFila(
                                        tabla,
                                        "Ticket promedio",
                                        $"CRC {modelo.TicketPromedio:N2}",
                                        true);

                                    AgregarFila(
                                        tabla,
                                        "Impuestos recaudados",
                                        $"CRC {modelo.ImpuestosRecaudados:N2}",
                                        true);

                                    AgregarFila(
                                        tabla,
                                        "Cobertura de facturación",
                                        $"{cobertura:N1}%",
                                        true);

                                    AgregarFila(
                                        tabla,
                                        "Pedidos facturados",
                                        modelo.PedidosFacturados
                                            .ToString(),
                                        true);

                                    AgregarFila(
                                        tabla,
                                        "Pedidos sin factura",
                                        modelo.PedidosSinFactura
                                            .ToString(),
                                        true);

                                    AgregarFila(
                                        tabla,
                                        "Facturas anuladas",
                                        modelo.FacturasAnuladas
                                            .ToString(),
                                        true);
                                });

                            columna.Item()
                                .PaddingTop(10)
                                .Text("Pedidos por rango de monto")
                                .FontSize(14)
                                .Bold();

                            columna.Item()
                                .Table(tabla =>
                                {
                                    tabla.ColumnsDefinition(columnas =>
                                    {
                                        columnas.RelativeColumn(2);
                                        columnas.ConstantColumn(70);
                                        columnas.RelativeColumn(1);
                                    });

                                    tabla.Header(cabecera =>
                                    {
                                        AgregarFila(
                                            cabecera,
                                            "Rango",
                                            "Pedidos",
                                            "Total",
                                            true);
                                    });

                                    if (modelo.PedidosPorRango.Count == 0)
                                    {
                                        AgregarFila(
                                            tabla,
                                            "No hay pedidos registrados.",
                                            "",
                                            "",
                                            false);
                                    }
                                    else
                                    {
                                        foreach (var item in modelo.PedidosPorRango)
                                        {
                                            AgregarFila(
                                                tabla,
                                                item.Rango,
                                                item.Cantidad
                                                    .ToString(),
                                                $"CRC {item.Total:N2}",
                                                false);
                                        }
                                    }
                                });

                            columna.Item()
                                .PaddingTop(10)
                                .Text(
                                    "Participación por método de pago")
                                .FontSize(14)
                                .Bold();

                            columna.Item()
                                .Table(tabla =>
                                {
                                    tabla.ColumnsDefinition(columnas =>
                                    {
                                        columnas.RelativeColumn(2);
                                        columnas.ConstantColumn(60);
                                        columnas.RelativeColumn(1);
                                        columnas.RelativeColumn(1);
                                    });

                                    tabla.Header(cabecera =>
                                    {
                                        AgregarCuatroColumnas(
                                            cabecera,
                                            "Método",
                                            "Facturas",
                                            "Total",
                                            "Participación",
                                            true);
                                    });

                                    if (modelo.PorMetodoPago.Count == 0)
                                    {
                                        AgregarCuatroColumnas(
                                            tabla,
                                            "No hay facturas emitidas.",
                                            "",
                                            "",
                                            "",
                                            false);
                                    }
                                    else
                                    {
                                        foreach (var item in modelo.PorMetodoPago)
                                        {
                                            AgregarCuatroColumnas(
                                                tabla,
                                                item.MetodoPago,
                                                item.Cantidad
                                                    .ToString(),
                                                $"CRC {item.Total:N2}",
                                                $"{item.Participacion:N1}%",
                                                false);
                                        }
                                    }
                                });

                            columna.Item()
                                .PaddingTop(10)
                                .Text("Últimos comprobantes")
                                .FontSize(14)
                                .Bold();

                            columna.Item()
                                .Table(tabla =>
                                {
                                    tabla.ColumnsDefinition(columnas =>
                                    {
                                        columnas.RelativeColumn(1);
                                        columnas.RelativeColumn(1);
                                        columnas.RelativeColumn(1);
                                        columnas.RelativeColumn(1);
                                    });

                                    tabla.Header(cabecera =>
                                    {
                                        AgregarCuatroColumnas(
                                            cabecera,
                                            "Factura",
                                            "Orden",
                                            "Estado",
                                            "Total",
                                            true);
                                    });

                                    if (modelo.UltimasFacturas.Count == 0)
                                    {
                                        AgregarCuatroColumnas(
                                            tabla,
                                            "No hay comprobantes registrados.",
                                            "",
                                            "",
                                            "",
                                            false);
                                    }
                                    else
                                    {
                                        foreach (var item in modelo.UltimasFacturas)
                                        {
                                            AgregarCuatroColumnas(
                                                tabla,
                                                item.NumeroFactura,
                                                item.NumeroOrden,
                                                item.Estado,
                                                $"CRC {item.Total:N2}",
                                                false);
                                        }
                                    }
                                });
                        });

                    pagina.Footer()
                        .AlignCenter()
                        .Text(texto =>
                        {
                            texto.Span(
                                "GlassFlow A&F · Página ");

                            texto.CurrentPageNumber();

                            texto.Span(
                                " de ");

                            texto.TotalPages();
                        });
                });
            }).GeneratePdf();
        }


        private static void EscribirEncabezado(
            IXLWorksheet hoja,
            int fila,
            int columnas)
        {
            var rango =
                hoja.Range(
                    fila,
                    1,
                    fila,
                    columnas);

            rango.Style.Font.Bold = true;

            rango.Style.Fill.BackgroundColor =
                XLColor.LightGray;

            rango.Style.Border.BottomBorder =
                XLBorderStyleValues.Thin;
        }


        private static void EscribirIndicador(
            IXLWorksheet hoja,
            ref int fila,
            string etiqueta,
            XLCellValue valor,
            bool esMoneda)
        {
            hoja.Cell(fila, 1).Value =
                etiqueta;

            hoja.Cell(fila, 2).Value =
                valor;

            if (esMoneda)
            {
                hoja.Cell(fila, 2)
                    .Style.NumberFormat
                    .Format =
                        "₡#,##0.00";
            }

            fila++;
        }


        private static void AgregarFila(
            QuestPDF.Fluent.TableDescriptor tabla,
            string valor1,
            string valor2,
            string valor3,
            bool encabezado)
        {
            EscribirCeldas(
                () =>
                    tabla.Cell(),
                valor1,
                valor2,
                valor3,
                encabezado);
        }


        private static void AgregarFila(
            QuestPDF.Fluent.TableCellDescriptor tabla,
            string valor1,
            string valor2,
            string valor3,
            bool encabezado)
        {
            EscribirCeldas(
                () =>
                    tabla.Cell(),
                valor1,
                valor2,
                valor3,
                encabezado);
        }


        private static void AgregarFila(
            QuestPDF.Fluent.TableDescriptor tabla,
            string valor1,
            string valor2,
            bool encabezado)
        {
            EscribirCeldas(
                () =>
                    tabla.Cell(),
                valor1,
                valor2,
                encabezado);
        }


        private static void AgregarFila(
            QuestPDF.Fluent.TableCellDescriptor tabla,
            string valor1,
            string valor2,
            bool encabezado)
        {
            EscribirCeldas(
                () =>
                    tabla.Cell(),
                valor1,
                valor2,
                encabezado);
        }


        private static void AgregarCuatroColumnas(
            QuestPDF.Fluent.TableDescriptor tabla,
            string valor1,
            string valor2,
            string valor3,
            string valor4,
            bool encabezado)
        {
            EscribirCuatroCeldas(
                () =>
                    tabla.Cell(),
                valor1,
                valor2,
                valor3,
                valor4,
                encabezado);
        }


        private static void AgregarCuatroColumnas(
            QuestPDF.Fluent.TableCellDescriptor tabla,
            string valor1,
            string valor2,
            string valor3,
            string valor4,
            bool encabezado)
        {
            EscribirCuatroCeldas(
                () =>
                    tabla.Cell(),
                valor1,
                valor2,
                valor3,
                valor4,
                encabezado);
        }


        private static void EscribirCuatroCeldas(
            Func<QuestPDF.Elements.Table.ITableCellContainer> celda,
            string valor1,
            string valor2,
            string valor3,
            string valor4,
            bool encabezado)
        {
            var textos =
                new[]
                {
                    (Celda: celda, Texto: valor1, Alinear: false),
                    (Celda: celda, Texto: valor2, Alinear: true),
                    (Celda: celda, Texto: valor3, Alinear: true),
                    (Celda: celda, Texto: valor4, Alinear: true)
                };

            foreach (var item in textos)
            {
                var contenedor =
                    item.Celda()
                        .Element(
                            c =>
                                EstiloCelda(
                                    c,
                                    encabezado));

                var texto =
                    item.Alinear
                        ? contenedor
                            .AlignRight()
                            .Text(item.Texto)
                        : contenedor
                            .Text(item.Texto);

                if (encabezado)
                {
                    texto.Bold();
                }
            }
        }


        private static void EscribirCeldas(
            Func<QuestPDF.Elements.Table.ITableCellContainer> celda,
            string valor1,
            string valor2,
            string valor3,
            bool encabezado)
        {
            var texto1 =
                celda()
                    .Element(
                        contenedor =>
                            EstiloCelda(
                                contenedor,
                                encabezado))
                    .Text(valor1);

            if (encabezado)
            {
                texto1.Bold();
            }

            var texto2 =
                celda()
                    .Element(
                        contenedor =>
                            EstiloCelda(
                                contenedor,
                                encabezado))
                    .AlignRight()
                    .Text(valor2);

            if (encabezado)
            {
                texto2.Bold();
            }

            var texto3 =
                celda()
                    .Element(
                        contenedor =>
                            EstiloCelda(
                                contenedor,
                                encabezado))
                    .AlignRight()
                    .Text(valor3);

            if (encabezado)
            {
                texto3.Bold();
            }
        }


        private static void EscribirCeldas(
            Func<QuestPDF.Elements.Table.ITableCellContainer> celda,
            string valor1,
            string valor2,
            bool encabezado)
        {
            var texto1 =
                celda()
                    .Element(
                        contenedor =>
                            EstiloCelda(
                                contenedor,
                                encabezado))
                    .Text(valor1);

            if (encabezado)
            {
                texto1.Bold();
            }

            var texto2 =
                celda()
                    .Element(
                        contenedor =>
                            EstiloCelda(
                                contenedor,
                                encabezado))
                    .AlignRight()
                    .Text(valor2);

            if (encabezado)
            {
                texto2.Bold();
            }
        }


        private static IContainer EstiloCelda(
            IContainer contenedor,
            bool encabezado)
        {
            contenedor = contenedor
                .BorderBottom(1)
                .BorderColor(
                    Colors.Grey.Lighten2)
                .PaddingVertical(4);

            return encabezado
                ? contenedor
                    .Background(
                        Colors.Grey.Lighten4)
                    .PaddingHorizontal(4)
                : contenedor
                    .PaddingHorizontal(4);
        }
    }
}
