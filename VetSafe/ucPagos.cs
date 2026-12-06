using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VetSafe
{
    /// <summary>
    /// Módulo PAGOS.
    /// Pestaña "Nueva venta"   -> genera Comprobante + Detalle_Comprobante (productos o servicios).
    ///                            Por cada producto vendido descuenta Producto.stock_actual y
    ///                            registra un Movimiento_Inventario de tipo "Venta" (cantidad negativa).
    /// Pestaña "Comprobantes"  -> lista los comprobantes y permite ANULAR (estado = 'Anulado');
    ///                            al anular se devuelve el stock con un movimiento "Devolucion".
    /// </summary>
    public partial class ucPagos : UserControl
    {
        private const decimal TasaIGV = 0.18m;   // IGV 18 %: se suma al subtotal de la venta
        private const string Serie = "B001";     // numero = B001-00000001

        private readonly string _usuario;
        private int _idUsuario = 0;              // se obtiene a partir del nombre de usuario del login
        private bool _cargando = false;          // evita eventos en cascada al llenar combos
        private readonly DataTable _carrito = new();

        // Comprobante seleccionado en la pestaña "Comprobantes"
        private int _idCompSel = 0;
        private string _numeroSel = "";
        private string _estadoSel = "";

        // Constructor sin parámetros (lo necesita el diseñador)
        public ucPagos() : this("")
        {
        }

        public ucPagos(string usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

        private void ucPagos_Load(object? sender, EventArgs e)
        {
            // No consultar la base de datos cuando se está en el diseñador de VS
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            ConfigurarGrilla(dgvDetalle);
            ConfigurarGrilla(dgvComp);
            ConfigurarGrilla(dgvDetHist);

            _cargando = true;
            cboTipo.Items.AddRange(new object[] { "Producto", "Servicio" });
            cboTipo.SelectedIndex = 0;
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            _cargando = false;

            ObtenerIdUsuario();
            ConfigurarCarrito();
            CargarClientes();
            CargarMetodos();
            NuevaVenta();
        }

        private void tabPagos_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            if (tabPagos.SelectedTab == tabHistorial)
            {
                CargarComprobantes();
            }
            else
            {
                CargarClientes();
                CargarItems();
            }
        }

        // ------------------------------------------------------------------
        //  Utilidades generales
        // ------------------------------------------------------------------

        private void ObtenerIdUsuario()
        {
            try
            {
                object? r = Conexion.ValorUnico(
                    "SELECT id_usuario FROM dbo.Usuario WHERE nombre_usuario = @u AND estado = 1;",
                    new SqlParameter("@u", SqlDbType.NVarChar, 40) { Value = _usuario ?? "" });
                _idUsuario = r == null ? 0 : Convert.ToInt32(r);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo identificar al usuario actual:\n" + ex.Message);
            }
        }

        private static void ConfigurarGrilla(DataGridView g)
        {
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

        private static SqlParameter Dec(string nombre, decimal valor) =>
            new(nombre, SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = valor };

        private static void Aviso(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Informar(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // ==================================================================
        //  NUEVA VENTA
        // ==================================================================

        private void ConfigurarCarrito()
        {
            _carrito.Columns.Add("Tipo", typeof(string));
            _carrito.Columns.Add("id_item", typeof(int));
            _carrito.Columns.Add("Descripción", typeof(string));
            _carrito.Columns.Add("Cantidad", typeof(int));
            _carrito.Columns.Add("P. unitario", typeof(decimal));
            _carrito.Columns.Add("Subtotal", typeof(decimal));

            dgvDetalle.DataSource = _carrito;
            dgvDetalle.Columns["id_item"].Visible = false;
            dgvDetalle.Columns["P. unitario"].DefaultCellStyle.Format = "N2";
            dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
        }

        private void CargarClientes()
        {
            try
            {
                int? idSel = cboCliente.SelectedValue as int?;
                _cargando = true;

                cboCliente.DisplayMember = "texto";
                cboCliente.ValueMember = "id_cliente";
                cboCliente.DataSource = Conexion.Consultar(@"
                    SELECT id_cliente, dni + ' - ' + nombres + ' ' + apellidos AS texto
                    FROM dbo.Cliente
                    ORDER BY apellidos, nombres;");

                if (idSel.HasValue) cboCliente.SelectedValue = idSel.Value;
                else cboCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los clientes:\n" + ex.Message);
            }
            finally
            {
                _cargando = false;
            }
        }

        private void CargarMetodos()
        {
            try
            {
                _cargando = true;
                cboMetodo.DisplayMember = "nombre";
                cboMetodo.ValueMember = "id_metodo_pago";
                cboMetodo.DataSource = Conexion.Consultar(
                    "SELECT id_metodo_pago, nombre FROM dbo.Metodo_Pago ORDER BY nombre;");
                cboMetodo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los métodos de pago:\n" + ex.Message);
            }
            finally
            {
                _cargando = false;
            }
        }

        /// <summary>Llena el combo con los productos con stock o con los servicios activos, según el tipo.</summary>
        private void CargarItems()
        {
            try
            {
                _cargando = true;
                bool esProducto = (cboTipo.SelectedItem?.ToString() ?? "Producto") == "Producto";

                string sql = esProducto
                    ? @"SELECT id_producto AS id,
                               nombre,
                               nombre + N'  (stock: ' + CAST(stock_actual AS NVARCHAR(10)) + N')' AS texto,
                               precio_venta AS precio,
                               stock_actual AS stock
                        FROM dbo.Producto
                        WHERE stock_actual > 0
                        ORDER BY nombre;"
                    : @"SELECT id_servicio AS id,
                               nombre,
                               nombre AS texto,
                               precio,
                               0 AS stock
                        FROM dbo.Servicio
                        WHERE estado = 1
                        ORDER BY nombre;";

                cboItem.DisplayMember = "texto";
                cboItem.ValueMember = "id";
                cboItem.DataSource = Conexion.Consultar(sql);
                cboItem.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los productos/servicios:\n" + ex.Message);
            }
            finally
            {
                _cargando = false;
            }

            ActualizarPrecio();
        }

        private void cboTipo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando) return;
            CargarItems();
        }

        private void cboItem_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando) return;
            ActualizarPrecio();
        }

        private void ActualizarPrecio()
        {
            nudCantidad.Value = 1;

            if (cboItem.SelectedItem is DataRowView f)
            {
                txtPrecio.Text = Convert.ToDecimal(f["precio"]).ToString("N2");

                if ((cboTipo.SelectedItem?.ToString() ?? "") == "Producto")
                {
                    int stock = Convert.ToInt32(f["stock"]);
                    nudCantidad.Maximum = Math.Max(1, stock);
                    lblAyudaItem.Text = $"Stock disponible: {stock}";
                }
                else
                {
                    nudCantidad.Maximum = 1000;
                    lblAyudaItem.Text = "";
                }
            }
            else
            {
                txtPrecio.Clear();
                nudCantidad.Maximum = 1000;
                lblAyudaItem.Text = "";
            }
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (cboItem.SelectedItem is not DataRowView f)
            { Aviso("Seleccione un producto o servicio."); cboItem.Focus(); return; }

            string tipo = cboTipo.SelectedItem?.ToString() ?? "Producto";
            int id = Convert.ToInt32(f["id"]);
            string nombre = f["nombre"].ToString() ?? "";
            decimal precio = Convert.ToDecimal(f["precio"]);
            int stock = Convert.ToInt32(f["stock"]);
            int cantidad = (int)nudCantidad.Value;

            DataRow? existente = _carrito.AsEnumerable()
                .FirstOrDefault(r => r.Field<string>("Tipo") == tipo && r.Field<int>("id_item") == id);
            int yaEnVenta = existente?.Field<int>("Cantidad") ?? 0;

            if (tipo == "Producto" && yaEnVenta + cantidad > stock)
            {
                Aviso($"Stock insuficiente. Disponible: {stock}. Ya agregado a la venta: {yaEnVenta}.");
                return;
            }

            if (existente != null)
            {
                existente["Cantidad"] = yaEnVenta + cantidad;
                existente["Subtotal"] = (yaEnVenta + cantidad) * precio;
            }
            else
            {
                _carrito.Rows.Add(tipo, id, nombre, cantidad, precio, cantidad * precio);
            }

            Recalcular();

            _cargando = true;
            cboItem.SelectedIndex = -1;
            _cargando = false;
            ActualizarPrecio();
            cboItem.Focus();
        }

        private void btnQuitar_Click(object? sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow?.DataBoundItem is not DataRowView v)
            { Aviso("Seleccione una línea de la venta."); return; }

            _carrito.Rows.Remove(v.Row);
            Recalcular();
        }

        private void Recalcular()
        {
            decimal subtotal = _carrito.AsEnumerable().Sum(r => r.Field<decimal>("Subtotal"));
            decimal igv = Math.Round(subtotal * TasaIGV, 2);
            decimal total = subtotal + igv;

            lblSubtotal.Text = "S/ " + subtotal.ToString("N2");
            lblIgv.Text = "S/ " + igv.ToString("N2");
            lblTotal.Text = "S/ " + total.ToString("N2");
        }

        private void btnNueva_Click(object? sender, EventArgs e) => NuevaVenta();

        private void NuevaVenta()
        {
            _carrito.Clear();
            Recalcular();

            _cargando = true;
            cboCliente.SelectedIndex = -1;
            cboCliente.Text = "";
            cboMetodo.SelectedIndex = -1;
            _cargando = false;

            CargarItems();
            cboCliente.Focus();
        }

        private void btnCobrar_Click(object? sender, EventArgs e)
        {
            // ----- Validaciones -----
            if (cboCliente.SelectedValue is not int idCliente)
            { Aviso("Seleccione el cliente de la lista."); cboCliente.Focus(); return; }
            if (cboMetodo.SelectedValue is not int idMetodo)
            { Aviso("Seleccione el método de pago."); cboMetodo.Focus(); return; }
            if (_carrito.Rows.Count == 0)
            { Aviso("Agregue al menos un producto o servicio a la venta."); cboItem.Focus(); return; }
            if (_idUsuario == 0)
            {
                Aviso("No se pudo identificar al usuario que registra la venta. Vuelva a iniciar sesión.");
                return;
            }

            decimal subtotal = _carrito.AsEnumerable().Sum(r => r.Field<decimal>("Subtotal"));
            decimal igv = Math.Round(subtotal * TasaIGV, 2);
            decimal total = subtotal + igv;

            var conf = MessageBox.Show($"¿Registrar la venta por S/ {total:N2}?", "VetSafe",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (conf != DialogResult.Yes) return;

            // ----- Comprobante + detalle + stock + movimientos en UNA transacción -----
            try
            {
                using var cn = Conexion.ObtenerConexion();
                cn.Open();
                using var tx = cn.BeginTransaction();

                try
                {
                    // 1) Número correlativo (se bloquea la lectura para evitar duplicados)
                    object? max;
                    using (var cmd = new SqlCommand(@"
                        SELECT ISNULL(MAX(CAST(RIGHT(numero, 8) AS INT)), 0)
                        FROM dbo.Comprobante WITH (UPDLOCK, HOLDLOCK)
                        WHERE numero LIKE @serie + '-%';", cn, tx))
                    {
                        cmd.Parameters.Add(new SqlParameter("@serie", SqlDbType.VarChar, 10) { Value = Serie });
                        max = cmd.ExecuteScalar();
                    }
                    string numero = $"{Serie}-{Convert.ToInt32(max) + 1:D8}";

                    // 2) Cabecera del comprobante (estado y fecha toman sus valores por defecto)
                    int idComprobante;
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO dbo.Comprobante
                            (id_cliente, id_usuario, id_metodo_pago, numero, subtotal, igv, total)
                        OUTPUT INSERTED.id_comprobante
                        VALUES (@cli, @usr, @met, @num, @sub, @igv, @tot);", cn, tx))
                    {
                        cmd.Parameters.Add(new SqlParameter("@cli", SqlDbType.Int) { Value = idCliente });
                        cmd.Parameters.Add(new SqlParameter("@usr", SqlDbType.Int) { Value = _idUsuario });
                        cmd.Parameters.Add(new SqlParameter("@met", SqlDbType.Int) { Value = idMetodo });
                        cmd.Parameters.Add(new SqlParameter("@num", SqlDbType.VarChar, 20) { Value = numero });
                        cmd.Parameters.Add(Dec("@sub", subtotal));
                        cmd.Parameters.Add(Dec("@igv", igv));
                        cmd.Parameters.Add(Dec("@tot", total));
                        idComprobante = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3) Detalle + stock + movimiento de inventario
                    foreach (DataRow r in _carrito.Rows)
                    {
                        bool esProducto = r.Field<string>("Tipo") == "Producto";
                        int idItem = r.Field<int>("id_item");
                        int cantidad = r.Field<int>("Cantidad");
                        decimal pu = r.Field<decimal>("P. unitario");
                        decimal sub = r.Field<decimal>("Subtotal");
                        string desc = r.Field<string>("Descripción") ?? "";

                        using (var cmd = new SqlCommand(@"
                            INSERT INTO dbo.Detalle_Comprobante
                                (id_comprobante, id_producto, id_servicio, cantidad, precio_unitario, subtotal)
                            VALUES (@comp, @prod, @serv, @cant, @pu, @sub);", cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@comp", SqlDbType.Int) { Value = idComprobante });
                            cmd.Parameters.Add(new SqlParameter("@prod", SqlDbType.Int)
                            { Value = esProducto ? idItem : DBNull.Value });
                            cmd.Parameters.Add(new SqlParameter("@serv", SqlDbType.Int)
                            { Value = esProducto ? DBNull.Value : idItem });
                            cmd.Parameters.Add(new SqlParameter("@cant", SqlDbType.Int) { Value = cantidad });
                            cmd.Parameters.Add(Dec("@pu", pu));
                            cmd.Parameters.Add(Dec("@sub", sub));
                            cmd.ExecuteNonQuery();
                        }

                        if (!esProducto) continue;

                        // Descontar stock (si no alcanza, no se actualiza ninguna fila)
                        int filas;
                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.Producto
                            SET stock_actual = stock_actual - @cant
                            WHERE id_producto = @id AND stock_actual >= @cant;", cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@cant", SqlDbType.Int) { Value = cantidad });
                            cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = idItem });
                            filas = cmd.ExecuteNonQuery();
                        }

                        if (filas == 0)
                            throw new InvalidOperationException($"Stock insuficiente para \"{desc}\".");

                        // Movimiento tipo "Venta" (CK_Movimiento_cantidad: cantidad negativa)
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO dbo.Movimiento_Inventario
                                (id_producto, id_usuario, id_comprobante, tipo, cantidad, observacion)
                            VALUES (@prod, @usr, @comp, 'Venta', @cant, @obs);", cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@prod", SqlDbType.Int) { Value = idItem });
                            cmd.Parameters.Add(new SqlParameter("@usr", SqlDbType.Int) { Value = _idUsuario });
                            cmd.Parameters.Add(new SqlParameter("@comp", SqlDbType.Int) { Value = idComprobante });
                            cmd.Parameters.Add(new SqlParameter("@cant", SqlDbType.Int) { Value = -cantidad });
                            cmd.Parameters.Add(new SqlParameter("@obs", SqlDbType.NVarChar, 200)
                            { Value = "Venta " + numero });
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();

                    Informar($"Venta registrada correctamente.\n\nComprobante: {numero}\nTotal: S/ {total:N2}");
                    NuevaVenta();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (InvalidOperationException ex)
            {
                Aviso(ex.Message);
                CargarItems();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo registrar la venta:\n" + ex.Message);
            }
        }

        // ==================================================================
        //  COMPROBANTES
        // ==================================================================

        private void CargarComprobantes()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            try
            {
                DataTable dt = Conexion.Consultar(@"
                    SELECT TOP (500)
                           c.id_comprobante,
                           c.numero                          AS [Número],
                           c.fecha_emision                   AS [Fecha],
                           cl.nombres + ' ' + cl.apellidos   AS [Cliente],
                           mp.nombre                         AS [Método],
                           u.nombre_usuario                  AS [Usuario],
                           c.subtotal                        AS [Subtotal],
                           c.igv                             AS [IGV],
                           c.total                           AS [Total],
                           c.estado                          AS [Estado]
                    FROM dbo.Comprobante c
                    INNER JOIN dbo.Cliente     cl ON cl.id_cliente     = c.id_cliente
                    INNER JOIN dbo.Metodo_Pago mp ON mp.id_metodo_pago = c.id_metodo_pago
                    INNER JOIN dbo.Usuario     u  ON u.id_usuario      = c.id_usuario
                    WHERE CAST(c.fecha_emision AS DATE) BETWEEN @desde AND @hasta
                      AND (@q = ''
                           OR c.numero LIKE '%' + @q + '%'
                           OR cl.nombres + ' ' + cl.apellidos LIKE '%' + @q + '%'
                           OR cl.dni LIKE '%' + @q + '%')
                    ORDER BY c.fecha_emision DESC, c.id_comprobante DESC;",
                    new SqlParameter("@desde", SqlDbType.Date) { Value = dtpDesde.Value.Date },
                    new SqlParameter("@hasta", SqlDbType.Date) { Value = dtpHasta.Value.Date },
                    new SqlParameter("@q", SqlDbType.NVarChar, 100) { Value = txtBuscar.Text.Trim() });

                dgvComp.DataSource = dt;

                if (dgvComp.Columns.Contains("id_comprobante"))
                    dgvComp.Columns["id_comprobante"].Visible = false;
                if (dgvComp.Columns.Contains("Fecha"))
                    dgvComp.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                foreach (string col in new[] { "Subtotal", "IGV", "Total" })
                    if (dgvComp.Columns.Contains(col))
                        dgvComp.Columns[col].DefaultCellStyle.Format = "N2";

                dgvComp.ClearSelection();

                // Limpiar selección y detalle
                _idCompSel = 0;
                _numeroSel = "";
                _estadoSel = "";
                btnAnular.Enabled = false;
                dgvDetHist.DataSource = null;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los comprobantes:\n" + ex.Message);
            }
        }

        private void btnBuscar_Click(object? sender, EventArgs e) => CargarComprobantes();

        private void txtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CargarComprobantes();
            }
        }

        /// <summary>Estado Emitido en verde, Anulado en rojo.</summary>
        private void dgvComp_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (dgvComp.Columns[e.ColumnIndex].Name != "Estado") return;

            e.CellStyle.ForeColor = e.Value.ToString() == "Anulado"
                ? Color.FromArgb(192, 57, 43)
                : Color.FromArgb(30, 132, 73);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void dgvComp_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvComp.Rows[e.RowIndex].DataBoundItem is not DataRowView f) return;

            _idCompSel = Convert.ToInt32(f["id_comprobante"]);
            _numeroSel = f["Número"].ToString() ?? "";
            _estadoSel = f["Estado"].ToString() ?? "";
            btnAnular.Enabled = _estadoSel == "Emitido";

            CargarDetalleHistorial(_idCompSel);
        }

        private void CargarDetalleHistorial(int idComprobante)
        {
            try
            {
                dgvDetHist.DataSource = Conexion.Consultar(@"
                    SELECT CASE WHEN d.id_producto IS NOT NULL THEN 'Producto' ELSE 'Servicio' END AS [Tipo],
                           COALESCE(p.nombre, s.nombre)  AS [Descripción],
                           d.cantidad                    AS [Cantidad],
                           d.precio_unitario             AS [P. unitario],
                           d.subtotal                    AS [Subtotal]
                    FROM dbo.Detalle_Comprobante d
                    LEFT JOIN dbo.Producto p ON p.id_producto = d.id_producto
                    LEFT JOIN dbo.Servicio s ON s.id_servicio = d.id_servicio
                    WHERE d.id_comprobante = @id
                    ORDER BY d.id_detalle;",
                    new SqlParameter("@id", idComprobante));

                dgvDetHist.Columns["P. unitario"].DefaultCellStyle.Format = "N2";
                dgvDetHist.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
                dgvDetHist.ClearSelection();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cargar el detalle del comprobante:\n" + ex.Message);
            }
        }

        private void btnAnular_Click(object? sender, EventArgs e)
        {
            if (_idCompSel == 0) { Aviso("Seleccione un comprobante de la lista."); return; }
            if (_estadoSel != "Emitido") { Aviso("Ese comprobante ya está anulado."); return; }
            if (_idUsuario == 0)
            {
                Aviso("No se pudo identificar al usuario que anula el comprobante. Vuelva a iniciar sesión.");
                return;
            }

            var r = MessageBox.Show(
                $"¿Anular el comprobante {_numeroSel}?\nEl stock de los productos se devolverá al inventario.",
                "VetSafe", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                using var cn = Conexion.ObtenerConexion();
                cn.Open();
                using var tx = cn.BeginTransaction();

                try
                {
                    // 1) Marcar como anulado (solo si sigue Emitido)
                    int filas;
                    using (var cmd = new SqlCommand(@"
                        UPDATE dbo.Comprobante SET estado = 'Anulado'
                        WHERE id_comprobante = @id AND estado = 'Emitido';", cn, tx))
                    {
                        cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = _idCompSel });
                        filas = cmd.ExecuteNonQuery();
                    }

                    if (filas == 0)
                    {
                        tx.Rollback();
                        Aviso("Ese comprobante ya fue anulado.");
                        CargarComprobantes();
                        return;
                    }

                    // 2) Devolver el stock y registrar los movimientos "Devolucion"
                    using (var cmd = new SqlCommand(@"
                        UPDATE p
                        SET p.stock_actual = p.stock_actual + d.cantidad
                        FROM dbo.Producto p
                        INNER JOIN (SELECT id_producto, SUM(cantidad) AS cantidad
                                    FROM dbo.Detalle_Comprobante
                                    WHERE id_comprobante = @id AND id_producto IS NOT NULL
                                    GROUP BY id_producto) d ON d.id_producto = p.id_producto;

                        INSERT INTO dbo.Movimiento_Inventario
                            (id_producto, id_usuario, id_comprobante, tipo, cantidad, observacion)
                        SELECT id_producto, @usr, @id, 'Devolucion', SUM(cantidad),
                               N'Anulación de comprobante ' + @num
                        FROM dbo.Detalle_Comprobante
                        WHERE id_comprobante = @id AND id_producto IS NOT NULL
                        GROUP BY id_producto;", cn, tx))
                    {
                        cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = _idCompSel });
                        cmd.Parameters.Add(new SqlParameter("@usr", SqlDbType.Int) { Value = _idUsuario });
                        cmd.Parameters.Add(new SqlParameter("@num", SqlDbType.NVarChar, 20) { Value = _numeroSel });
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }

                Informar("Comprobante anulado y stock devuelto al inventario.");
                CargarComprobantes();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo anular el comprobante:\n" + ex.Message);
            }
        }
    }
}