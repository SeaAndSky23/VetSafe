namespace VetSafe
{
    partial class ucInventario
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            tabInv = new TabControl();
            tabProductos = new TabPage();
            dgvProd = new DataGridView();
            pnlProd = new Panel();
            chkPorVencer = new CheckBox();
            chkStockBajo = new CheckBox();
            txtBuscar = new TextBox();
            btnEliminarProd = new Button();
            btnGuardarProd = new Button();
            btnNuevoProd = new Button();
            dtpVencimiento = new DateTimePicker();
            lblVencimiento = new Label();
            nudStockMin = new NumericUpDown();
            lblStockMin = new Label();
            nudPrecioVenta = new NumericUpDown();
            lblPrecioVenta = new Label();
            nudPrecioCompra = new NumericUpDown();
            lblPrecioCompra = new Label();
            txtStockActual = new TextBox();
            lblStockActual = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            cboCategoria = new ComboBox();
            lblCategoria = new Label();
            tabMovimientos = new TabPage();
            dgvMov = new DataGridView();
            pnlMov = new Panel();
            lblAyuda = new Label();
            chkSoloProducto = new CheckBox();
            btnLimpiarMov = new Button();
            btnRegistrar = new Button();
            dtpVencMov = new DateTimePicker();
            lblVencMov = new Label();
            txtObs = new TextBox();
            lblObs = new Label();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cboTipo = new ComboBox();
            lblTipo = new Label();
            cboProductoMov = new ComboBox();
            lblProductoMov = new Label();
            tabInv.SuspendLayout();
            tabProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProd).BeginInit();
            pnlProd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStockMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).BeginInit();
            tabMovimientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMov).BeginInit();
            pnlMov.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // tabInv
            // 
            tabInv.Controls.Add(tabProductos);
            tabInv.Controls.Add(tabMovimientos);
            tabInv.Dock = DockStyle.Fill;
            tabInv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabInv.Location = new Point(0, 0);
            tabInv.Name = "tabInv";
            tabInv.SelectedIndex = 0;
            tabInv.Size = new Size(751, 703);
            tabInv.TabIndex = 0;
            tabInv.SelectedIndexChanged += tabInv_SelectedIndexChanged;
            // 
            // tabProductos
            // 
            tabProductos.Controls.Add(dgvProd);
            tabProductos.Controls.Add(pnlProd);
            tabProductos.Location = new Point(4, 32);
            tabProductos.Name = "tabProductos";
            tabProductos.Size = new Size(743, 667);
            tabProductos.TabIndex = 0;
            tabProductos.Text = "Productos";
            // 
            // dgvProd
            // 
            dgvProd.AllowUserToAddRows = false;
            dgvProd.AllowUserToDeleteRows = false;
            dgvProd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProd.BackgroundColor = Color.White;
            dgvProd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProd.Dock = DockStyle.Fill;
            dgvProd.Font = new Font("Segoe UI", 9F);
            dgvProd.Location = new Point(0, 235);
            dgvProd.MultiSelect = false;
            dgvProd.Name = "dgvProd";
            dgvProd.ReadOnly = true;
            dgvProd.RowHeadersVisible = false;
            dgvProd.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProd.Size = new Size(743, 432);
            dgvProd.TabIndex = 1;
            dgvProd.CellClick += dgvProd_CellClick;
            dgvProd.CellFormatting += dgvProd_CellFormatting;
            // 
            // pnlProd
            // 
            pnlProd.BackColor = Color.White;
            pnlProd.Controls.Add(chkPorVencer);
            pnlProd.Controls.Add(chkStockBajo);
            pnlProd.Controls.Add(txtBuscar);
            pnlProd.Controls.Add(btnEliminarProd);
            pnlProd.Controls.Add(btnGuardarProd);
            pnlProd.Controls.Add(btnNuevoProd);
            pnlProd.Controls.Add(dtpVencimiento);
            pnlProd.Controls.Add(lblVencimiento);
            pnlProd.Controls.Add(nudStockMin);
            pnlProd.Controls.Add(lblStockMin);
            pnlProd.Controls.Add(nudPrecioVenta);
            pnlProd.Controls.Add(lblPrecioVenta);
            pnlProd.Controls.Add(nudPrecioCompra);
            pnlProd.Controls.Add(lblPrecioCompra);
            pnlProd.Controls.Add(txtStockActual);
            pnlProd.Controls.Add(lblStockActual);
            pnlProd.Controls.Add(txtNombre);
            pnlProd.Controls.Add(lblNombre);
            pnlProd.Controls.Add(cboCategoria);
            pnlProd.Controls.Add(lblCategoria);
            pnlProd.Dock = DockStyle.Top;
            pnlProd.Location = new Point(0, 0);
            pnlProd.Name = "pnlProd";
            pnlProd.Size = new Size(743, 235);
            pnlProd.TabIndex = 0;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoria.Location = new Point(15, 15);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(121, 15);
            lblCategoria.TabIndex = 0;
            lblCategoria.Text = "Categoría (o escribir nueva)";
            // 
            // cboCategoria
            // 
            cboCategoria.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboCategoria.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboCategoria.Font = new Font("Segoe UI", 10F);
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(15, 37);
            cboCategoria.MaxLength = 60;
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(210, 25);
            cboCategoria.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(245, 15);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(55, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Producto";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(245, 37);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(290, 25);
            txtNombre.TabIndex = 1;
            // 
            // lblStockActual
            // 
            lblStockActual.AutoSize = true;
            lblStockActual.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockActual.Location = new Point(555, 15);
            lblStockActual.Name = "lblStockActual";
            lblStockActual.Size = new Size(133, 15);
            lblStockActual.TabIndex = 0;
            lblStockActual.Text = "Stock actual (solo lectura)";
            // 
            // txtStockActual
            // 
            txtStockActual.BackColor = Color.WhiteSmoke;
            txtStockActual.Font = new Font("Segoe UI", 10F);
            txtStockActual.Location = new Point(555, 37);
            txtStockActual.Name = "txtStockActual";
            txtStockActual.ReadOnly = true;
            txtStockActual.Size = new Size(130, 25);
            txtStockActual.TabIndex = 90;
            txtStockActual.TabStop = false;
            txtStockActual.Text = "0";
            // 
            // lblPrecioCompra
            // 
            lblPrecioCompra.AutoSize = true;
            lblPrecioCompra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecioCompra.Location = new Point(15, 75);
            lblPrecioCompra.Name = "lblPrecioCompra";
            lblPrecioCompra.Size = new Size(88, 15);
            lblPrecioCompra.TabIndex = 0;
            lblPrecioCompra.Text = "Precio compra";
            // 
            // nudPrecioCompra
            // 
            nudPrecioCompra.DecimalPlaces = 2;
            nudPrecioCompra.Font = new Font("Segoe UI", 10F);
            nudPrecioCompra.Location = new Point(15, 97);
            nudPrecioCompra.Maximum = new decimal(new int[] { 99999999, 0, 0, 131072 });
            nudPrecioCompra.Name = "nudPrecioCompra";
            nudPrecioCompra.Size = new Size(120, 25);
            nudPrecioCompra.TabIndex = 2;
            nudPrecioCompra.TextAlign = HorizontalAlignment.Right;
            // 
            // lblPrecioVenta
            // 
            lblPrecioVenta.AutoSize = true;
            lblPrecioVenta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecioVenta.Location = new Point(155, 75);
            lblPrecioVenta.Name = "lblPrecioVenta";
            lblPrecioVenta.Size = new Size(78, 15);
            lblPrecioVenta.TabIndex = 0;
            lblPrecioVenta.Text = "Precio venta";
            // 
            // nudPrecioVenta
            // 
            nudPrecioVenta.DecimalPlaces = 2;
            nudPrecioVenta.Font = new Font("Segoe UI", 10F);
            nudPrecioVenta.Location = new Point(155, 97);
            nudPrecioVenta.Maximum = new decimal(new int[] { 99999999, 0, 0, 131072 });
            nudPrecioVenta.Name = "nudPrecioVenta";
            nudPrecioVenta.Size = new Size(120, 25);
            nudPrecioVenta.TabIndex = 3;
            nudPrecioVenta.TextAlign = HorizontalAlignment.Right;
            // 
            // lblStockMin
            // 
            lblStockMin.AutoSize = true;
            lblStockMin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockMin.Location = new Point(295, 75);
            lblStockMin.Name = "lblStockMin";
            lblStockMin.Size = new Size(74, 15);
            lblStockMin.TabIndex = 0;
            lblStockMin.Text = "Stock mínimo";
            // 
            // nudStockMin
            // 
            nudStockMin.Font = new Font("Segoe UI", 10F);
            nudStockMin.Location = new Point(295, 97);
            nudStockMin.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudStockMin.Name = "nudStockMin";
            nudStockMin.Size = new Size(100, 25);
            nudStockMin.TabIndex = 4;
            nudStockMin.TextAlign = HorizontalAlignment.Right;
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVencimiento.Location = new Point(415, 75);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(139, 15);
            lblVencimiento.TabIndex = 0;
            lblVencimiento.Text = "Vencimiento (opcional)";
            // 
            // dtpVencimiento
            // 
            dtpVencimiento.Checked = false;
            dtpVencimiento.Font = new Font("Segoe UI", 10F);
            dtpVencimiento.Format = DateTimePickerFormat.Short;
            dtpVencimiento.Location = new Point(415, 97);
            dtpVencimiento.Name = "dtpVencimiento";
            dtpVencimiento.ShowCheckBox = true;
            dtpVencimiento.Size = new Size(140, 25);
            dtpVencimiento.TabIndex = 5;
            // 
            // btnNuevoProd
            // 
            btnNuevoProd.BackColor = Color.FromArgb(6, 108, 129);
            btnNuevoProd.Cursor = Cursors.Hand;
            btnNuevoProd.FlatAppearance.BorderSize = 0;
            btnNuevoProd.FlatStyle = FlatStyle.Flat;
            btnNuevoProd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnNuevoProd.ForeColor = Color.White;
            btnNuevoProd.Location = new Point(15, 140);
            btnNuevoProd.Name = "btnNuevoProd";
            btnNuevoProd.Size = new Size(100, 35);
            btnNuevoProd.TabIndex = 6;
            btnNuevoProd.Text = "NUEVO";
            btnNuevoProd.UseVisualStyleBackColor = false;
            btnNuevoProd.Click += btnNuevoProd_Click;
            // 
            // btnGuardarProd
            // 
            btnGuardarProd.BackColor = Color.FromArgb(6, 108, 129);
            btnGuardarProd.Cursor = Cursors.Hand;
            btnGuardarProd.FlatAppearance.BorderSize = 0;
            btnGuardarProd.FlatStyle = FlatStyle.Flat;
            btnGuardarProd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnGuardarProd.ForeColor = Color.White;
            btnGuardarProd.Location = new Point(125, 140);
            btnGuardarProd.Name = "btnGuardarProd";
            btnGuardarProd.Size = new Size(100, 35);
            btnGuardarProd.TabIndex = 7;
            btnGuardarProd.Text = "GUARDAR";
            btnGuardarProd.UseVisualStyleBackColor = false;
            btnGuardarProd.Click += btnGuardarProd_Click;
            // 
            // btnEliminarProd
            // 
            btnEliminarProd.BackColor = Color.FromArgb(170, 50, 50);
            btnEliminarProd.Cursor = Cursors.Hand;
            btnEliminarProd.FlatAppearance.BorderSize = 0;
            btnEliminarProd.FlatStyle = FlatStyle.Flat;
            btnEliminarProd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnEliminarProd.ForeColor = Color.White;
            btnEliminarProd.Location = new Point(235, 140);
            btnEliminarProd.Name = "btnEliminarProd";
            btnEliminarProd.Size = new Size(100, 35);
            btnEliminarProd.TabIndex = 8;
            btnEliminarProd.Text = "ELIMINAR";
            btnEliminarProd.UseVisualStyleBackColor = false;
            btnEliminarProd.Click += btnEliminarProd_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(15, 194);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por producto o categoría";
            txtBuscar.Size = new Size(260, 25);
            txtBuscar.TabIndex = 9;
            txtBuscar.TextChanged += FiltroProductos_Changed;
            // 
            // chkStockBajo
            // 
            chkStockBajo.AutoSize = true;
            chkStockBajo.Font = new Font("Segoe UI", 9F);
            chkStockBajo.Location = new Point(295, 197);
            chkStockBajo.Name = "chkStockBajo";
            chkStockBajo.Size = new Size(121, 19);
            chkStockBajo.TabIndex = 10;
            chkStockBajo.Text = "Solo stock bajo";
            chkStockBajo.UseVisualStyleBackColor = true;
            chkStockBajo.CheckedChanged += FiltroProductos_Changed;
            // 
            // chkPorVencer
            // 
            chkPorVencer.AutoSize = true;
            chkPorVencer.Font = new Font("Segoe UI", 9F);
            chkPorVencer.Location = new Point(430, 197);
            chkPorVencer.Name = "chkPorVencer";
            chkPorVencer.Size = new Size(210, 19);
            chkPorVencer.TabIndex = 11;
            chkPorVencer.Text = "Vencidos o por vencer (30 días)";
            chkPorVencer.UseVisualStyleBackColor = true;
            chkPorVencer.CheckedChanged += FiltroProductos_Changed;
            // 
            // tabMovimientos
            // 
            tabMovimientos.Controls.Add(dgvMov);
            tabMovimientos.Controls.Add(pnlMov);
            tabMovimientos.Location = new Point(4, 32);
            tabMovimientos.Name = "tabMovimientos";
            tabMovimientos.Size = new Size(743, 667);
            tabMovimientos.TabIndex = 1;
            tabMovimientos.Text = "Movimientos";
            // 
            // dgvMov
            // 
            dgvMov.AllowUserToAddRows = false;
            dgvMov.AllowUserToDeleteRows = false;
            dgvMov.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMov.BackgroundColor = Color.White;
            dgvMov.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMov.Dock = DockStyle.Fill;
            dgvMov.Font = new Font("Segoe UI", 9F);
            dgvMov.Location = new Point(0, 235);
            dgvMov.MultiSelect = false;
            dgvMov.Name = "dgvMov";
            dgvMov.ReadOnly = true;
            dgvMov.RowHeadersVisible = false;
            dgvMov.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMov.Size = new Size(743, 432);
            dgvMov.TabIndex = 1;
            dgvMov.CellFormatting += dgvMov_CellFormatting;
            // 
            // pnlMov
            // 
            pnlMov.BackColor = Color.White;
            pnlMov.Controls.Add(lblAyuda);
            pnlMov.Controls.Add(chkSoloProducto);
            pnlMov.Controls.Add(btnLimpiarMov);
            pnlMov.Controls.Add(btnRegistrar);
            pnlMov.Controls.Add(dtpVencMov);
            pnlMov.Controls.Add(lblVencMov);
            pnlMov.Controls.Add(txtObs);
            pnlMov.Controls.Add(lblObs);
            pnlMov.Controls.Add(nudCantidad);
            pnlMov.Controls.Add(lblCantidad);
            pnlMov.Controls.Add(cboTipo);
            pnlMov.Controls.Add(lblTipo);
            pnlMov.Controls.Add(cboProductoMov);
            pnlMov.Controls.Add(lblProductoMov);
            pnlMov.Dock = DockStyle.Top;
            pnlMov.Location = new Point(0, 0);
            pnlMov.Name = "pnlMov";
            pnlMov.Size = new Size(743, 235);
            pnlMov.TabIndex = 0;
            // 
            // lblProductoMov
            // 
            lblProductoMov.AutoSize = true;
            lblProductoMov.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductoMov.Location = new Point(15, 15);
            lblProductoMov.Name = "lblProductoMov";
            lblProductoMov.Size = new Size(55, 15);
            lblProductoMov.TabIndex = 0;
            lblProductoMov.Text = "Producto";
            // 
            // cboProductoMov
            // 
            cboProductoMov.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProductoMov.Font = new Font("Segoe UI", 10F);
            cboProductoMov.FormattingEnabled = true;
            cboProductoMov.Location = new Point(15, 37);
            cboProductoMov.Name = "cboProductoMov";
            cboProductoMov.Size = new Size(330, 25);
            cboProductoMov.TabIndex = 0;
            cboProductoMov.SelectedIndexChanged += cboProductoMov_SelectedIndexChanged;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipo.Location = new Point(365, 15);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(31, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Font = new Font("Segoe UI", 10F);
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(365, 37);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(150, 25);
            cboTipo.TabIndex = 1;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.Location = new Point(535, 15);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 10F);
            nudCantidad.Location = new Point(535, 37);
            nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(120, 25);
            nudCantidad.TabIndex = 2;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObs.Location = new Point(15, 75);
            lblObs.Name = "lblObs";
            lblObs.Size = new Size(77, 15);
            lblObs.TabIndex = 0;
            lblObs.Text = "Observación";
            // 
            // txtObs
            // 
            txtObs.Font = new Font("Segoe UI", 10F);
            txtObs.Location = new Point(15, 97);
            txtObs.MaxLength = 200;
            txtObs.Name = "txtObs";
            txtObs.Size = new Size(500, 25);
            txtObs.TabIndex = 3;
            // 
            // lblVencMov
            // 
            lblVencMov.AutoSize = true;
            lblVencMov.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVencMov.Location = new Point(535, 75);
            lblVencMov.Name = "lblVencMov";
            lblVencMov.Size = new Size(139, 15);
            lblVencMov.TabIndex = 0;
            lblVencMov.Text = "Vencimiento (Ingreso)";
            // 
            // dtpVencMov
            // 
            dtpVencMov.Checked = false;
            dtpVencMov.Font = new Font("Segoe UI", 10F);
            dtpVencMov.Format = DateTimePickerFormat.Short;
            dtpVencMov.Location = new Point(535, 97);
            dtpVencMov.Name = "dtpVencMov";
            dtpVencMov.ShowCheckBox = true;
            dtpVencMov.Size = new Size(140, 25);
            dtpVencMov.TabIndex = 4;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(6, 108, 129);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(15, 140);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(110, 35);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiarMov
            // 
            btnLimpiarMov.BackColor = Color.Gray;
            btnLimpiarMov.Cursor = Cursors.Hand;
            btnLimpiarMov.FlatAppearance.BorderSize = 0;
            btnLimpiarMov.FlatStyle = FlatStyle.Flat;
            btnLimpiarMov.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLimpiarMov.ForeColor = Color.White;
            btnLimpiarMov.Location = new Point(135, 140);
            btnLimpiarMov.Name = "btnLimpiarMov";
            btnLimpiarMov.Size = new Size(100, 35);
            btnLimpiarMov.TabIndex = 6;
            btnLimpiarMov.Text = "LIMPIAR";
            btnLimpiarMov.UseVisualStyleBackColor = false;
            btnLimpiarMov.Click += btnLimpiarMov_Click;
            // 
            // chkSoloProducto
            // 
            chkSoloProducto.AutoSize = true;
            chkSoloProducto.Font = new Font("Segoe UI", 9F);
            chkSoloProducto.Location = new Point(260, 149);
            chkSoloProducto.Name = "chkSoloProducto";
            chkSoloProducto.Size = new Size(260, 19);
            chkSoloProducto.TabIndex = 7;
            chkSoloProducto.Text = "Ver solo los movimientos del producto";
            chkSoloProducto.UseVisualStyleBackColor = true;
            chkSoloProducto.CheckedChanged += chkSoloProducto_CheckedChanged;
            // 
            // lblAyuda
            // 
            lblAyuda.AutoSize = true;
            lblAyuda.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblAyuda.ForeColor = Color.DimGray;
            lblAyuda.Location = new Point(15, 195);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(0, 15);
            lblAyuda.TabIndex = 0;
            // 
            // ucInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            Controls.Add(tabInv);
            Name = "ucInventario";
            Size = new Size(751, 703);
            Load += ucInventario_Load;
            tabInv.ResumeLayout(false);
            tabProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProd).EndInit();
            pnlProd.ResumeLayout(false);
            pnlProd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStockMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).EndInit();
            tabMovimientos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMov).EndInit();
            pnlMov.ResumeLayout(false);
            pnlMov.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabInv;
        private TabPage tabProductos;
        private TabPage tabMovimientos;

        // ---- Productos ----
        private Panel pnlProd;
        private DataGridView dgvProd;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblStockActual;
        private TextBox txtStockActual;
        private Label lblPrecioCompra;
        private NumericUpDown nudPrecioCompra;
        private Label lblPrecioVenta;
        private NumericUpDown nudPrecioVenta;
        private Label lblStockMin;
        private NumericUpDown nudStockMin;
        private Label lblVencimiento;
        private DateTimePicker dtpVencimiento;
        private Button btnNuevoProd;
        private Button btnGuardarProd;
        private Button btnEliminarProd;
        private TextBox txtBuscar;
        private CheckBox chkStockBajo;
        private CheckBox chkPorVencer;

        // ---- Movimientos ----
        private Panel pnlMov;
        private DataGridView dgvMov;
        private Label lblProductoMov;
        private ComboBox cboProductoMov;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblObs;
        private TextBox txtObs;
        private Label lblVencMov;
        private DateTimePicker dtpVencMov;
        private Button btnRegistrar;
        private Button btnLimpiarMov;
        private CheckBox chkSoloProducto;
        private Label lblAyuda;
    }
}