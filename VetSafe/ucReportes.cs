using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VetSafe
{
    /// <summary>
    /// Módulo REPORTES: consultas de solo lectura sobre SistemaVeterinaria
    /// (citas, ventas, productos, servicios, inventario y consultas por veterinario).
    /// </summary>
    public partial class ucReportes : UserControl
    {
        // Reportes disponibles y si usan el rango de fechas
        private static readonly (string Nombre, bool UsaFechas)[] Reportes =
        {
            ("Citas por rango de fechas",                true),
            ("Ventas (comprobantes) por rango de fechas", true),
            ("Ingresos por método de pago",              true),
            ("Productos más vendidos",                   true),
            ("Servicios más solicitados",                true),
            ("Consultas por veterinario",                true),
            ("Inventario: stock bajo",                   false),
            ("Inventario: vencidos o por vencer (30 días)", false),
        };

        private bool _cargando = false;

        public ucReportes()
        {
            InitializeComponent();

            this.Load += ucReportes_Load;
            btnGenerar.Click += (s, e) => Generar();
            btnExportar.Click += (s, e) => ExportarCsv();
            cboReporte.SelectedIndexChanged += cboReporte_SelectedIndexChanged;
            dgvReporte.CellFormatting += dgvReporte_CellFormatting;
        }

        private void ucReportes_Load(object? sender, EventArgs e)
        {
            // No consultar la base de datos cuando se está en el diseñador de VS
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            ConfigurarGrilla();

            _cargando = true;
            foreach (var r in Reportes) cboReporte.Items.Add(r.Nombre);
            cboReporte.SelectedIndex = 0;
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpHasta.Value = DateTime.Today;
            _cargando = false;

            ActualizarFiltros();
        }

        //  Estilo de la grilla (igual que los demás módulos)
        private void ConfigurarGrilla()
        {
            var g = dgvReporte;

            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(6, 108, 129);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersHeight = 32;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(6, 108, 129);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 247, 249);
        }

        private void cboReporte_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando) return;
            ActualizarFiltros();
        }

        /// <summary>Habilita las fechas solo en los reportes que las usan y limpia la grilla.</summary>
        private void ActualizarFiltros()
        {
            int i = cboReporte.SelectedIndex;
            bool usaFechas = i >= 0 && Reportes[i].UsaFechas;

            dtpDesde.Enabled = usaFechas;
            dtpHasta.Enabled = usaFechas;
            lblDesde.Enabled = usaFechas;
            lblHasta.Enabled = usaFechas;

            dgvReporte.DataSource = null;
            lblResumen.Text = "Seleccione un reporte y presione GENERAR.";
        }

        //  Generar reporte
        private void Generar()
        {
            int i = cboReporte.SelectedIndex;
            if (i < 0) { Aviso("Seleccione un reporte."); cboReporte.Focus(); return; }

            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (Reportes[i].UsaFechas && desde > hasta)
            {
                Aviso("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.");
                dtpDesde.Focus();
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                DataTable dt;
                string resumen;

                switch (i)
                {
                    case 0: dt = RepCitas(desde, hasta, out resumen); break;
                    case 1: dt = RepVentas(desde, hasta, out resumen); break;
                    case 2: dt = RepMetodoPago(desde, hasta, out resumen); break;
                    case 3: dt = RepProductosVendidos(desde, hasta, out resumen); break;
                    case 4: dt = RepServiciosSolicitados(desde, hasta, out resumen); break;
                    case 5: dt = RepConsultasVeterinario(desde, hasta, out resumen); break;
                    case 6: dt = RepStockBajo(out resumen); break;
                    default: dt = RepPorVencer(out resumen); break;
                }

                dgvReporte.DataSource = dt;
                FormatearColumnas();
                dgvReporte.ClearSelection();

                lblResumen.Text = "  " + (dt.Rows.Count == 0
                    ? "No se encontraron registros para los filtros indicados."
                    : resumen);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo generar el reporte:\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static SqlParameter[] ParamsFechas(DateTime desde, DateTime hasta) => new[]
        {
            new SqlParameter("@d", SqlDbType.Date) { Value = desde },
            new SqlParameter("@h", SqlDbType.Date) { Value = hasta }
        };

        // 1) Citas
        private static DataTable RepCitas(DateTime desde, DateTime hasta, out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT c.fecha_hora_programada                AS [Fecha y hora],
                       m.nombre                               AS [Mascota],
                       cl.nombres + ' ' + cl.apellidos        AS [Cliente],
                       cl.celular                             AS [Celular],
                       t.nombres + ' ' + t.apellido_paterno   AS [Veterinario],
                       s.nombre                               AS [Servicio],
                       c.motivo                               AS [Motivo],
                       c.estado                               AS [Estado]
                FROM dbo.Cita c
                INNER JOIN dbo.Mascota    m  ON m.id_mascota    = c.id_mascota
                INNER JOIN dbo.Cliente    cl ON cl.id_cliente   = m.id_cliente
                INNER JOIN dbo.Trabajador t  ON t.id_trabajador = c.id_trabajador
                INNER JOIN dbo.Servicio   s  ON s.id_servicio   = c.id_servicio
                WHERE CAST(c.fecha_hora_programada AS DATE) BETWEEN @d AND @h
                ORDER BY c.fecha_hora_programada;",
                ParamsFechas(desde, hasta));

            resumen = $"Total: {dt.Rows.Count} cita(s)  |  " +
                      $"Programadas: {Contar(dt, "Estado", "Programada")}  |  " +
                      $"Atendidas: {Contar(dt, "Estado", "Atendida")}  |  " +
                      $"Canceladas: {Contar(dt, "Estado", "Cancelada")}";
            return dt;
        }

        // 2) Ventas
        private static DataTable RepVentas(DateTime desde, DateTime hasta, out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT c.numero                               AS [N° comprobante],
                       c.fecha_emision                        AS [Fecha],
                       cl.nombres + ' ' + cl.apellidos        AS [Cliente],
                       mp.nombre                              AS [Método de pago],
                       u.nombre_usuario                       AS [Usuario],
                       c.estado                               AS [Estado],
                       c.subtotal                             AS [Subtotal],
                       c.igv                                  AS [IGV],
                       c.total                                AS [Total]
                FROM dbo.Comprobante c
                INNER JOIN dbo.Cliente     cl ON cl.id_cliente     = c.id_cliente
                INNER JOIN dbo.Metodo_Pago mp ON mp.id_metodo_pago = c.id_metodo_pago
                INNER JOIN dbo.Usuario     u  ON u.id_usuario      = c.id_usuario
                WHERE CAST(c.fecha_emision AS DATE) BETWEEN @d AND @h
                ORDER BY c.fecha_emision DESC;",
                ParamsFechas(desde, hasta));

            resumen = $"Comprobantes: {dt.Rows.Count}  |  Anulados: {Contar(dt, "Estado", "Anulado")}  |  " +
                      $"Total emitido: S/ {Sumar(dt, "Total", "Estado = 'Emitido'"):N2}";
            return dt;
        }

        // 3) Ingresos por método de pago
        private static DataTable RepMetodoPago(DateTime desde, DateTime hasta, out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT mp.nombre        AS [Método de pago],
                       COUNT(*)         AS [Comprobantes],
                       SUM(c.subtotal)  AS [Subtotal],
                       SUM(c.igv)       AS [IGV],
                       SUM(c.total)     AS [Total]
                FROM dbo.Comprobante c
                INNER JOIN dbo.Metodo_Pago mp ON mp.id_metodo_pago = c.id_metodo_pago
                WHERE c.estado = 'Emitido'
                  AND CAST(c.fecha_emision AS DATE) BETWEEN @d AND @h
                GROUP BY mp.nombre
                ORDER BY SUM(c.total) DESC;",
                ParamsFechas(desde, hasta));

            resumen = $"Total general (comprobantes emitidos): S/ {Sumar(dt, "Total", null):N2}";
            return dt;
        }

        // 4) Productos más vendidos
        private static DataTable RepProductosVendidos(DateTime desde, DateTime hasta, out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT p.nombre         AS [Producto],
                       cat.nombre       AS [Categoría],
                       SUM(d.cantidad)  AS [Unidades vendidas],
                       SUM(d.subtotal)  AS [Importe]
                FROM dbo.Detalle_Comprobante d
                INNER JOIN dbo.Comprobante        c   ON c.id_comprobante = d.id_comprobante
                INNER JOIN dbo.Producto           p   ON p.id_producto    = d.id_producto
                INNER JOIN dbo.Categoria_Producto cat ON cat.id_categoria = p.id_categoria
                WHERE c.estado = 'Emitido'
                  AND CAST(c.fecha_emision AS DATE) BETWEEN @d AND @h
                GROUP BY p.nombre, cat.nombre
                ORDER BY SUM(d.cantidad) DESC, SUM(d.subtotal) DESC;",
                ParamsFechas(desde, hasta));

            resumen = $"Productos distintos: {dt.Rows.Count}  |  Unidades: {Sumar(dt, "Unidades vendidas", null):N0}  |  " +
                      $"Importe: S/ {Sumar(dt, "Importe", null):N2}";
            return dt;
        }

        // 5) Servicios más solicitados (ventas de servicios)
        private static DataTable RepServiciosSolicitados(DateTime desde, DateTime hasta, out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT s.nombre         AS [Servicio],
                       SUM(d.cantidad)  AS [Veces facturado],
                       SUM(d.subtotal)  AS [Importe]
                FROM dbo.Detalle_Comprobante d
                INNER JOIN dbo.Comprobante c ON c.id_comprobante = d.id_comprobante
                INNER JOIN dbo.Servicio    s ON s.id_servicio    = d.id_servicio
                WHERE c.estado = 'Emitido'
                  AND CAST(c.fecha_emision AS DATE) BETWEEN @d AND @h
                GROUP BY s.nombre
                ORDER BY SUM(d.cantidad) DESC, SUM(d.subtotal) DESC;",
                ParamsFechas(desde, hasta));

            resumen = $"Servicios distintos: {dt.Rows.Count}  |  Importe: S/ {Sumar(dt, "Importe", null):N2}";
            return dt;
        }

        // 6) Consultas (historias clínicas) por veterinario
        private static DataTable RepConsultasVeterinario(DateTime desde, DateTime hasta, out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT t.nombres + ' ' + t.apellido_paterno + ' ' + t.apellido_materno AS [Veterinario],
                       COUNT(*)                      AS [Consultas],
                       COUNT(DISTINCT c.id_mascota)  AS [Mascotas atendidas],
                       MAX(c.fecha)                  AS [Última consulta]
                FROM dbo.Consulta c
                INNER JOIN dbo.Trabajador t ON t.id_trabajador = c.id_trabajador
                WHERE CAST(c.fecha AS DATE) BETWEEN @d AND @h
                GROUP BY t.nombres, t.apellido_paterno, t.apellido_materno
                ORDER BY COUNT(*) DESC;",
                ParamsFechas(desde, hasta));

            resumen = $"Veterinarios: {dt.Rows.Count}  |  Consultas: {Sumar(dt, "Consultas", null):N0}";
            return dt;
        }

        // 7) Stock bajo
        private static DataTable RepStockBajo(out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT p.nombre                         AS [Producto],
                       cat.nombre                       AS [Categoría],
                       p.stock_actual                   AS [Stock actual],
                       p.stock_minimo                   AS [Stock mínimo],
                       p.stock_minimo - p.stock_actual  AS [Faltante],
                       p.precio_compra                  AS [P. compra]
                FROM dbo.Producto p
                INNER JOIN dbo.Categoria_Producto cat ON cat.id_categoria = p.id_categoria
                WHERE p.stock_actual <= p.stock_minimo
                ORDER BY p.stock_actual - p.stock_minimo, p.nombre;");

            resumen = $"Productos con stock igual o inferior al mínimo: {dt.Rows.Count}";
            return dt;
        }

        // 8) Vencidos o por vencer
        private static DataTable RepPorVencer(out string resumen)
        {
            DataTable dt = Conexion.Consultar(@"
                SELECT p.nombre                                                          AS [Producto],
                       cat.nombre                                                        AS [Categoría],
                       p.stock_actual                                                    AS [Stock],
                       p.fecha_vencimiento                                               AS [Vence],
                       DATEDIFF(DAY, CAST(GETDATE() AS DATE), p.fecha_vencimiento)       AS [Días restantes]
                FROM dbo.Producto p
                INNER JOIN dbo.Categoria_Producto cat ON cat.id_categoria = p.id_categoria
                WHERE p.fecha_vencimiento IS NOT NULL
                  AND p.fecha_vencimiento <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
                ORDER BY p.fecha_vencimiento;");

            int vencidos = 0;
            foreach (DataRow r in dt.Rows)
                if (Convert.ToInt32(r["Días restantes"]) <= 0) vencidos++;

            resumen = $"Total: {dt.Rows.Count} producto(s)  |  Vencidos: {vencidos}  |  Por vencer: {dt.Rows.Count - vencidos}";
            return dt;
        }

        //  Formato de columnas y colores

        private void FormatearColumnas()
        {
            foreach (DataGridViewColumn col in dgvReporte.Columns)
            {
                switch (col.Name)
                {
                    case "Fecha y hora":
                    case "Fecha":
                    case "Última consulta":
                        col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                        break;
                    case "Vence":
                        col.DefaultCellStyle.Format = "dd/MM/yyyy";
                        break;
                    case "Subtotal":
                    case "IGV":
                    case "Total":
                    case "Importe":
                    case "P. compra":
                        col.DefaultCellStyle.Format = "N2";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        break;
                    case "Comprobantes":
                    case "Unidades vendidas":
                    case "Veces facturado":
                    case "Consultas":
                    case "Mascotas atendidas":
                    case "Stock":
                    case "Stock actual":
                    case "Stock mínimo":
                    case "Faltante":
                    case "Días restantes":
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        break;
                }
            }
        }

        private void dgvReporte_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string col = dgvReporte.Columns[e.ColumnIndex].Name;

            if (col == "Estado")
            {
                switch (e.Value.ToString())
                {
                    case "Atendida":
                        e.CellStyle.ForeColor = Color.FromArgb(30, 132, 73);
                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        break;
                    case "Cancelada":
                    case "Anulado":
                        e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        break;
                }
            }
            else if (col == "Días restantes" && e.Value is int dias)
            {
                if (dias <= 0)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(211, 120, 0);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
            else if (col == "Faltante" && e.Value is int falta && falta >= 0)
            {
                e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        //  Exportar a CSV (se abre directamente en Excel)

        private void ExportarCsv()
        {
            if (dgvReporte.DataSource == null || dgvReporte.Rows.Count == 0)
            {
                Aviso("Primero genere un reporte con datos para poder exportarlo.");
                return;
            }

            string nombreSugerido = "Reporte_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

            using var dlg = new SaveFileDialog
            {
                Title = "Exportar reporte",
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = nombreSugerido
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                var columnas = new System.Collections.Generic.List<DataGridViewColumn>();
                foreach (DataGridViewColumn c in dgvReporte.Columns)
                    if (c.Visible) columnas.Add(c);

                sb.AppendLine(string.Join(";", columnas.ConvertAll(c => Csv(c.HeaderText))));

                foreach (DataGridViewRow fila in dgvReporte.Rows)
                {
                    var celdas = new System.Collections.Generic.List<string>();
                    foreach (var c in columnas)
                        celdas.Add(Csv(Convert.ToString(fila.Cells[c.Index].FormattedValue, CultureInfo.CurrentCulture) ?? ""));
                    sb.AppendLine(string.Join(";", celdas));
                }

                // UTF-8 con BOM para que Excel respete las tildes
                System.IO.File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                Informar("Reporte exportado correctamente.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo exportar el reporte:\n" + ex.Message);
            }
        }

        private static string Csv(string texto)
        {
            if (texto.Contains(';') || texto.Contains('"') || texto.Contains('\n') || texto.Contains('\r'))
                return "\"" + texto.Replace("\"", "\"\"") + "\"";
            return texto;
        }

        //  Utilidades

        private static int Contar(DataTable dt, string columna, string valor)
        {
            int n = 0;
            foreach (DataRow r in dt.Rows)
                if (string.Equals(r[columna]?.ToString(), valor, StringComparison.Ordinal)) n++;
            return n;
        }

        private static decimal Sumar(DataTable dt, string columna, string? filtro)
        {
            object r = dt.Compute($"SUM([{columna}])", filtro ?? "");
            return r == DBNull.Value ? 0m : Convert.ToDecimal(r);
        }

        private static void Aviso(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Informar(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}