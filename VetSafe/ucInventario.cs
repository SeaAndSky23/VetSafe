using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VetSafe
{
    /// <summary>
    /// Módulo INVENTARIO.
    /// Pestaña Productos  -> tablas Producto + Categoria_Producto.
    /// Pestaña Movimientos -> tabla Movimiento_Inventario (Ingreso, Devolucion, Ajuste).
    /// Las ventas (tipo "Venta") deben generarse desde el módulo Pagos.
    /// </summary>
    public partial class ucInventario : UserControl
    {
        private readonly string _usuario;
        private int _idUsuario = 0;     // se obtiene a partir del nombre de usuario del login
        private int _idProducto = 0;    // 0 = producto nuevo
        private bool _cargando = false; // evita eventos en cascada al llenar combos

        // Constructor sin parámetros (lo necesita el diseñador)
        public ucInventario() : this("")
        {
        }

        public ucInventario(string usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

        private void ucInventario_Load(object? sender, EventArgs e)
        {
            // No consultar la base de datos cuando se está en el diseñador de VS
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            ConfigurarGrilla(dgvProd);
            ConfigurarGrilla(dgvMov);

            _cargando = true;
            cboTipo.Items.AddRange(new object[] { "Ingreso", "Devolucion", "Ajuste" });
            cboTipo.SelectedIndex = 0;
            _cargando = false;

            ObtenerIdUsuario();
            CargarCategorias();
            ProductoNuevo();
            CargarProductos();
            ActualizarAyudaMovimiento();
        }

        private void tabInv_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            if (tabInv.SelectedTab == tabMovimientos)
            {
                CargarComboProductos();
                CargarMovimientos();
            }
            else
            {
                CargarCategorias();
                CargarProductos();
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

        private static void Aviso(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Informar(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // ==================================================================
        //  PRODUCTOS
        // ==================================================================

        private void CargarCategorias()
        {
            try
            {
                string textoActual = cboCategoria.Text;
                _cargando = true;

                cboCategoria.DisplayMember = "nombre";
                cboCategoria.ValueMember = "id_categoria";
                cboCategoria.DataSource = Conexion.Consultar(
                    "SELECT id_categoria, nombre FROM dbo.Categoria_Producto ORDER BY nombre;");
                cboCategoria.SelectedIndex = -1;
                cboCategoria.Text = textoActual;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las categorías:\n" + ex.Message);
            }
            finally
            {
                _cargando = false;
            }
        }

        private void CargarProductos()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            try
            {
                DataTable dt = Conexion.Consultar(@"
                    SELECT p.id_producto,
                           p.id_categoria,
                           p.nombre           AS [Producto],
                           c.nombre           AS [Categoría],
                           p.precio_compra    AS [P. compra],
                           p.precio_venta     AS [P. venta],
                           p.stock_actual     AS [Stock],
                           p.stock_minimo     AS [Stock mín.],
                           p.fecha_vencimiento AS [Vence]
                    FROM dbo.Producto p
                    INNER JOIN dbo.Categoria_Producto c ON c.id_categoria = p.id_categoria
                    WHERE (@q = '' OR p.nombre LIKE '%' + @q + '%' OR c.nombre LIKE '%' + @q + '%')
                      AND (@bajo = 0 OR p.stock_actual <= p.stock_minimo)
                      AND (@venc = 0 OR (p.fecha_vencimiento IS NOT NULL
                                         AND p.fecha_vencimiento <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))))
                    ORDER BY p.nombre;",
                    new SqlParameter("@q", SqlDbType.NVarChar, 100) { Value = txtBuscar.Text.Trim() },
                    new SqlParameter("@bajo", chkStockBajo.Checked ? 1 : 0),
                    new SqlParameter("@venc", chkPorVencer.Checked ? 1 : 0));

                dgvProd.DataSource = dt;

                foreach (string col in new[] { "id_producto", "id_categoria" })
                    if (dgvProd.Columns.Contains(col))
                        dgvProd.Columns[col].Visible = false;

                if (dgvProd.Columns.Contains("P. compra"))
                    dgvProd.Columns["P. compra"].DefaultCellStyle.Format = "N2";
                if (dgvProd.Columns.Contains("P. venta"))
                    dgvProd.Columns["P. venta"].DefaultCellStyle.Format = "N2";
                if (dgvProd.Columns.Contains("Vence"))
                    dgvProd.Columns["Vence"].DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvProd.ClearSelection();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los productos:\n" + ex.Message);
            }
        }

        /// <summary>Stock bajo en rojo; vencimiento vencido en rojo y por vencer (30 días) en naranja.</summary>
        private void dgvProd_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string col = dgvProd.Columns[e.ColumnIndex].Name;

            if (col == "Stock")
            {
                if (dgvProd.Rows[e.RowIndex].DataBoundItem is DataRowView f
                    && Convert.ToInt32(f["Stock"]) <= Convert.ToInt32(f["Stock mín."]))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
            else if (col == "Vence" && e.Value is DateTime fecha)
            {
                if (fecha.Date <= DateTime.Today)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (fecha.Date <= DateTime.Today.AddDays(30))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(211, 120, 0);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
        }

        private void FiltroProductos_Changed(object? sender, EventArgs e)
        {
            if (!_cargando) CargarProductos();
        }

        private void ProductoNuevo()
        {
            _idProducto = 0;

            _cargando = true;
            cboCategoria.SelectedIndex = -1;
            cboCategoria.Text = "";
            _cargando = false;

            txtNombre.Clear();
            nudPrecioCompra.Value = 0;
            nudPrecioVenta.Value = 0;
            nudStockMin.Value = 0;
            txtStockActual.Text = "0";
            dtpVencimiento.Checked = false;
            dgvProd.ClearSelection();

            btnGuardarProd.Text = "GUARDAR";
            btnEliminarProd.Enabled = false;
            txtNombre.Focus();
        }

        private void btnNuevoProd_Click(object? sender, EventArgs e) => ProductoNuevo();

        private void dgvProd_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProd.Rows[e.RowIndex].DataBoundItem is not DataRowView f) return;

            try
            {
                _cargando = true;

                _idProducto = Convert.ToInt32(f["id_producto"]);
                cboCategoria.SelectedValue = Convert.ToInt32(f["id_categoria"]);
                txtNombre.Text = f["Producto"].ToString();
                nudPrecioCompra.Value = Convert.ToDecimal(f["P. compra"]);
                nudPrecioVenta.Value = Convert.ToDecimal(f["P. venta"]);
                nudStockMin.Value = Convert.ToInt32(f["Stock mín."]);
                txtStockActual.Text = f["Stock"].ToString();

                if (f["Vence"] is DateTime venc)
                {
                    dtpVencimiento.Value = venc;
                    dtpVencimiento.Checked = true;
                }
                else
                {
                    dtpVencimiento.Checked = false;
                }
            }
            finally
            {
                _cargando = false;
            }

            btnGuardarProd.Text = "ACTUALIZAR";
            btnEliminarProd.Enabled = true;
        }

        /// <summary>Busca la categoría por nombre; si no existe la crea. Devuelve su id.</summary>
        private static int ObtenerOCrearCategoria(string nombre)
        {
            object? id = Conexion.ValorUnico(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.Categoria_Producto WHERE nombre = @n)
                    INSERT INTO dbo.Categoria_Producto (nombre) VALUES (@n);
                SELECT id_categoria FROM dbo.Categoria_Producto WHERE nombre = @n;",
                new SqlParameter("@n", SqlDbType.NVarChar, 60) { Value = nombre });
            return Convert.ToInt32(id);
        }

        private void btnGuardarProd_Click(object? sender, EventArgs e)
        {
            string categoria = cboCategoria.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            if (categoria.Length == 0)
            { Aviso("Seleccione o escriba una categoría."); cboCategoria.Focus(); return; }
            if (categoria.Length > 60)
            { Aviso("La categoría no puede superar los 60 caracteres."); cboCategoria.Focus(); return; }
            if (nombre.Length == 0)
            { Aviso("Ingrese el nombre del producto."); txtNombre.Focus(); return; }
            if (nombre.Length > 100)
            { Aviso("El nombre no puede superar los 100 caracteres."); txtNombre.Focus(); return; }

            if (nudPrecioVenta.Value < nudPrecioCompra.Value)
            {
                var r = MessageBox.Show(
                    "El precio de venta es menor que el precio de compra. ¿Desea continuar?",
                    "VetSafe", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;
            }

            object venc = dtpVencimiento.Checked ? dtpVencimiento.Value.Date : DBNull.Value;

            try
            {
                int idCategoria = ObtenerOCrearCategoria(categoria);

                var ps = new[]
                {
                    new SqlParameter("@cat", idCategoria),
                    new SqlParameter("@nom", SqlDbType.NVarChar, 100) { Value = nombre },
                    new SqlParameter("@pc", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = nudPrecioCompra.Value },
                    new SqlParameter("@pv", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = nudPrecioVenta.Value },
                    new SqlParameter("@smin", (int)nudStockMin.Value),
                    new SqlParameter("@venc", SqlDbType.Date) { Value = venc },
                    new SqlParameter("@id", _idProducto)
                };

                if (_idProducto == 0)
                {
                    // El stock inicial se registra en la pestaña Movimientos como "Ingreso"
                    Conexion.Ejecutar(@"
                        INSERT INTO dbo.Producto
                            (id_categoria, nombre, precio_compra, precio_venta, stock_minimo, fecha_vencimiento)
                        VALUES (@cat, @nom, @pc, @pv, @smin, @venc);", ps);
                    Informar("Producto registrado. Para cargar su stock inicial, registre un Ingreso en la pestaña Movimientos.");
                }
                else
                {
                    // El stock_actual NO se modifica aquí: solo cambia mediante movimientos
                    Conexion.Ejecutar(@"
                        UPDATE dbo.Producto
                        SET id_categoria = @cat, nombre = @nom, precio_compra = @pc,
                            precio_venta = @pv, stock_minimo = @smin, fecha_vencimiento = @venc
                        WHERE id_producto = @id;", ps);
                    Informar("Producto actualizado correctamente.");
                }

                CargarCategorias();
                ProductoNuevo();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar el producto:\n" + ex.Message);
            }
        }

        private void btnEliminarProd_Click(object? sender, EventArgs e)
        {
            if (_idProducto == 0) { Aviso("Seleccione un producto de la lista."); return; }

            try
            {
                object? usos = Conexion.ValorUnico(@"
                    SELECT (SELECT COUNT(*) FROM dbo.Movimiento_Inventario WHERE id_producto = @id)
                         + (SELECT COUNT(*) FROM dbo.Detalle_Comprobante   WHERE id_producto = @id);",
                    new SqlParameter("@id", _idProducto));

                if (Convert.ToInt32(usos ?? 0) > 0)
                {
                    Aviso("Este producto tiene movimientos o ventas registradas y no puede eliminarse.");
                    return;
                }

                var r = MessageBox.Show("¿Desea eliminar este producto?", "VetSafe",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;

                Conexion.Ejecutar("DELETE FROM dbo.Producto WHERE id_producto = @id;",
                    new SqlParameter("@id", _idProducto));

                ProductoNuevo();
                CargarProductos();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                Aviso("No se puede eliminar: el producto está siendo utilizado.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar el producto:\n" + ex.Message);
            }
        }

        // ==================================================================
        //  MOVIMIENTOS
        // ==================================================================

        private void CargarComboProductos()
        {
            try
            {
                int? idSel = cboProductoMov.SelectedValue as int?;
                _cargando = true;

                cboProductoMov.DisplayMember = "texto";
                cboProductoMov.ValueMember = "id_producto";
                cboProductoMov.DataSource = Conexion.Consultar(@"
                    SELECT id_producto,
                           nombre + '  (stock: ' + CAST(stock_actual AS VARCHAR(10)) + ')' AS texto
                    FROM dbo.Producto
                    ORDER BY nombre;");

                if (idSel.HasValue) cboProductoMov.SelectedValue = idSel.Value;
                else cboProductoMov.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los productos:\n" + ex.Message);
            }
            finally
            {
                _cargando = false;
            }
        }

        private void CargarMovimientos()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            try
            {
                int idProd = (chkSoloProducto.Checked && cboProductoMov.SelectedValue is int id) ? id : 0;

                DataTable dt = Conexion.Consultar(@"
                    SELECT TOP (500)
                           m.id_movimiento,
                           m.fecha              AS [Fecha],
                           p.nombre             AS [Producto],
                           m.tipo               AS [Tipo],
                           m.cantidad           AS [Cantidad],
                           m.fecha_vencimiento  AS [Vence],
                           u.nombre_usuario     AS [Usuario],
                           m.observacion        AS [Observación]
                    FROM dbo.Movimiento_Inventario m
                    INNER JOIN dbo.Producto p ON p.id_producto = m.id_producto
                    INNER JOIN dbo.Usuario  u ON u.id_usuario  = m.id_usuario
                    WHERE (@prod = 0 OR m.id_producto = @prod)
                    ORDER BY m.fecha DESC, m.id_movimiento DESC;",
                    new SqlParameter("@prod", idProd));

                dgvMov.DataSource = dt;

                if (dgvMov.Columns.Contains("id_movimiento"))
                    dgvMov.Columns["id_movimiento"].Visible = false;
                if (dgvMov.Columns.Contains("Fecha"))
                    dgvMov.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (dgvMov.Columns.Contains("Vence"))
                    dgvMov.Columns["Vence"].DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvMov.ClearSelection();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los movimientos:\n" + ex.Message);
            }
        }

        /// <summary>Cantidades que restan en rojo, las que suman en verde.</summary>
        private void dgvMov_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgvMov.Columns[e.ColumnIndex].Name != "Cantidad") return;

            int cantidad = Convert.ToInt32(e.Value);
            e.CellStyle.ForeColor = cantidad < 0 ? Color.FromArgb(192, 57, 43) : Color.FromArgb(30, 132, 73);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void cboProductoMov_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando) return;
            if (chkSoloProducto.Checked) CargarMovimientos();
        }

        private void chkSoloProducto_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_cargando) CargarMovimientos();
        }

        private void cboTipo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando) return;
            ActualizarAyudaMovimiento();
        }

        private void ActualizarAyudaMovimiento()
        {
            string tipo = cboTipo.SelectedItem?.ToString() ?? "";

            // CK_Movimiento_vencimiento: la fecha de vencimiento solo aplica a los Ingresos
            dtpVencMov.Enabled = tipo == "Ingreso";
            if (tipo != "Ingreso") dtpVencMov.Checked = false;

            lblAyuda.Text = tipo switch
            {
                "Ingreso" => "Ingreso: compra o reposición. La cantidad debe ser positiva y suma al stock.",
                "Devolucion" => "Devolución: producto devuelto por un cliente. Cantidad positiva, suma al stock.",
                "Ajuste" => "Ajuste: corrección de inventario. Positiva suma, negativa resta (no puede dejar el stock bajo 0).",
                _ => ""
            };
        }

        private void LimpiarMovimiento()
        {
            _cargando = true;
            cboTipo.SelectedIndex = 0;
            _cargando = false;

            nudCantidad.Value = 0;
            txtObs.Clear();
            dtpVencMov.Checked = false;
            ActualizarAyudaMovimiento();
        }

        private void btnLimpiarMov_Click(object? sender, EventArgs e) => LimpiarMovimiento();

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            // ----- Validaciones (reflejan CK_Movimiento_tipo / CK_Movimiento_cantidad) -----
            if (cboProductoMov.SelectedValue is not int idProducto)
            { Aviso("Seleccione el producto."); cboProductoMov.Focus(); return; }

            string tipo = cboTipo.SelectedItem?.ToString() ?? "";
            if (tipo.Length == 0)
            { Aviso("Seleccione el tipo de movimiento."); cboTipo.Focus(); return; }

            int cantidad = (int)nudCantidad.Value;

            if ((tipo == "Ingreso" || tipo == "Devolucion") && cantidad <= 0)
            { Aviso("Para un " + tipo.ToLower() + " la cantidad debe ser mayor que 0."); nudCantidad.Focus(); return; }
            if (tipo == "Ajuste" && cantidad == 0)
            { Aviso("En un ajuste la cantidad no puede ser 0."); nudCantidad.Focus(); return; }

            if (_idUsuario == 0)
            {
                Aviso("No se pudo identificar al usuario que registra el movimiento. Vuelva a iniciar sesión.");
                return;
            }

            object venc = (tipo == "Ingreso" && dtpVencMov.Checked)
                ? dtpVencMov.Value.Date
                : DBNull.Value;

            object obs = string.IsNullOrWhiteSpace(txtObs.Text) ? DBNull.Value : txtObs.Text.Trim();

            // ----- Movimiento + actualización de stock en una sola transacción -----
            try
            {
                using var cn = Conexion.ObtenerConexion();
                cn.Open();
                using var tx = cn.BeginTransaction();

                // 1) Actualizar stock (si el resultado quedaría negativo, no se actualiza ninguna fila)
                int filas;
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Producto
                    SET stock_actual = stock_actual + @cant,
                        fecha_vencimiento = CASE WHEN @venc IS NOT NULL THEN @venc ELSE fecha_vencimiento END
                    WHERE id_producto = @id
                      AND stock_actual + @cant >= 0;", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@cant", cantidad);
                    cmd.Parameters.Add(new SqlParameter("@venc", SqlDbType.Date) { Value = venc });
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    filas = cmd.ExecuteNonQuery();
                }

                if (filas == 0)
                {
                    tx.Rollback();
                    Aviso("Stock insuficiente: el ajuste dejaría el stock en negativo.");
                    return;
                }

                // 2) Registrar el movimiento
                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Movimiento_Inventario
                        (id_producto, id_usuario, tipo, cantidad, fecha_vencimiento, observacion)
                    VALUES (@prod, @usr, @tipo, @cant, @venc, @obs);", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@prod", idProducto);
                    cmd.Parameters.AddWithValue("@usr", _idUsuario);
                    cmd.Parameters.Add(new SqlParameter("@tipo", SqlDbType.VarChar, 10) { Value = tipo });
                    cmd.Parameters.AddWithValue("@cant", cantidad);
                    cmd.Parameters.Add(new SqlParameter("@venc", SqlDbType.Date) { Value = venc });
                    cmd.Parameters.Add(new SqlParameter("@obs", SqlDbType.NVarChar, 200) { Value = obs });
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();

                Informar("Movimiento registrado correctamente.");
                LimpiarMovimiento();
                CargarComboProductos();
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo registrar el movimiento:\n" + ex.Message);
            }
        }
    }
}