namespace VetSafe
{
    partial class ucPagos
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
            tabPagos = new TabControl();
            tabVenta = new TabPage();
            dgvDetalle = new DataGridView();
            pnlTotales = new Panel();
            btnNueva = new Button();
            btnCobrar = new Button();
            lblTotal = new Label();
            lblTotalT = new Label();
            lblIgv = new Label();
            lblIgvT = new Label();
            lblSubtotal = new Label();
            lblSubtotalT = new Label();
            pnlVenta = new Panel();
            lblAyudaItem = new Label();
            btnQuitar = new Button();
            btnAgregar = new Button();
            txtPrecio = new TextBox();
            lblPrecio = new Label();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cboItem = new ComboBox();
            lblItem = new Label();
            cboTipo = new ComboBox();
            lblTipo = new Label();
            cboMetodo = new ComboBox();
            lblMetodo = new Label();
            cboCliente = new ComboBox();
            lblCliente = new Label();
            tabHistorial = new TabPage();
            dgvComp = new DataGridView();
            dgvDetHist = new DataGridView();
            pnlHist = new Panel();
            btnAnular = new Button();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            dtpHasta = new DateTimePicker();
            lblHasta = new Label();
            dtpDesde = new DateTimePicker();
            lblDesde = new Label();
            tabPagos.SuspendLayout();
            tabVenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            pnlTotales.SuspendLayout();
            pnlVenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetHist).BeginInit();
            pnlHist.SuspendLayout();
            SuspendLayout();
            // 
            // tabPagos
            // 
            tabPagos.Controls.Add(tabVenta);
            tabPagos.Controls.Add(tabHistorial);
            tabPagos.Dock = DockStyle.Fill;
            tabPagos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabPagos.Location = new Point(0, 0);
            tabPagos.Name = "tabPagos";
            tabPagos.SelectedIndex = 0;
            tabPagos.Size = new Size(751, 703);
            tabPagos.TabIndex = 0;
            tabPagos.SelectedIndexChanged += tabPagos_SelectedIndexChanged;
            // 
            // tabVenta
            // 
            tabVenta.Controls.Add(dgvDetalle);
            tabVenta.Controls.Add(pnlTotales);
            tabVenta.Controls.Add(pnlVenta);
            tabVenta.Location = new Point(4, 32);
            tabVenta.Name = "tabVenta";
            tabVenta.Size = new Size(743, 667);
            tabVenta.TabIndex = 0;
            tabVenta.Text = "Nueva venta";
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Dock = DockStyle.Fill;
            dgvDetalle.Font = new Font("Segoe UI", 9F);
            dgvDetalle.Location = new Point(0, 190);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(743, 387);
            dgvDetalle.TabIndex = 1;
            // 
            // pnlTotales
            // 
            pnlTotales.BackColor = Color.White;
            pnlTotales.Controls.Add(btnNueva);
            pnlTotales.Controls.Add(btnCobrar);
            pnlTotales.Controls.Add(lblTotal);
            pnlTotales.Controls.Add(lblTotalT);
            pnlTotales.Controls.Add(lblIgv);
            pnlTotales.Controls.Add(lblIgvT);
            pnlTotales.Controls.Add(lblSubtotal);
            pnlTotales.Controls.Add(lblSubtotalT);
            pnlTotales.Dock = DockStyle.Bottom;
            pnlTotales.Location = new Point(0, 577);
            pnlTotales.Name = "pnlTotales";
            pnlTotales.Size = new Size(743, 90);
            pnlTotales.TabIndex = 2;
            // 
            // btnNueva
            // 
            btnNueva.BackColor = Color.Gray;
            btnNueva.Cursor = Cursors.Hand;
            btnNueva.FlatAppearance.BorderSize = 0;
            btnNueva.FlatStyle = FlatStyle.Flat;
            btnNueva.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnNueva.ForeColor = Color.White;
            btnNueva.Location = new Point(610, 25);
            btnNueva.Name = "btnNueva";
            btnNueva.Size = new Size(110, 40);
            btnNueva.TabIndex = 1;
            btnNueva.Text = "NUEVA VENTA";
            btnNueva.UseVisualStyleBackColor = false;
            btnNueva.Click += btnNueva_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.FromArgb(46, 139, 87);
            btnCobrar.Cursor = Cursors.Hand;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(470, 25);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(130, 40);
            btnCobrar.TabIndex = 0;
            btnCobrar.Text = "COBRAR";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(6, 108, 129);
            lblTotal.Location = new Point(110, 52);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(77, 25);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "S/ 0.00";
            // 
            // lblTotalT
            // 
            lblTotalT.AutoSize = true;
            lblTotalT.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalT.Location = new Point(15, 56);
            lblTotalT.Name = "lblTotalT";
            lblTotalT.Size = new Size(54, 20);
            lblTotalT.TabIndex = 0;
            lblTotalT.Text = "TOTAL";
            // 
            // lblIgv
            // 
            lblIgv.AutoSize = true;
            lblIgv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblIgv.Location = new Point(110, 30);
            lblIgv.Name = "lblIgv";
            lblIgv.Size = new Size(55, 19);
            lblIgv.TabIndex = 0;
            lblIgv.Text = "S/ 0.00";
            // 
            // lblIgvT
            // 
            lblIgvT.AutoSize = true;
            lblIgvT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIgvT.Location = new Point(15, 32);
            lblIgvT.Name = "lblIgvT";
            lblIgvT.Size = new Size(61, 15);
            lblIgvT.TabIndex = 0;
            lblIgvT.Text = "IGV (18%):";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubtotal.Location = new Point(110, 8);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(55, 19);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "S/ 0.00";
            // 
            // lblSubtotalT
            // 
            lblSubtotalT.AutoSize = true;
            lblSubtotalT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtotalT.Location = new Point(15, 10);
            lblSubtotalT.Name = "lblSubtotalT";
            lblSubtotalT.Size = new Size(57, 15);
            lblSubtotalT.TabIndex = 0;
            lblSubtotalT.Text = "Subtotal:";
            // 
            // pnlVenta
            // 
            pnlVenta.BackColor = Color.White;
            pnlVenta.Controls.Add(lblAyudaItem);
            pnlVenta.Controls.Add(btnQuitar);
            pnlVenta.Controls.Add(btnAgregar);
            pnlVenta.Controls.Add(txtPrecio);
            pnlVenta.Controls.Add(lblPrecio);
            pnlVenta.Controls.Add(nudCantidad);
            pnlVenta.Controls.Add(lblCantidad);
            pnlVenta.Controls.Add(cboItem);
            pnlVenta.Controls.Add(lblItem);
            pnlVenta.Controls.Add(cboTipo);
            pnlVenta.Controls.Add(lblTipo);
            pnlVenta.Controls.Add(cboMetodo);
            pnlVenta.Controls.Add(lblMetodo);
            pnlVenta.Controls.Add(cboCliente);
            pnlVenta.Controls.Add(lblCliente);
            pnlVenta.Dock = DockStyle.Top;
            pnlVenta.Location = new Point(0, 0);
            pnlVenta.Name = "pnlVenta";
            pnlVenta.Size = new Size(743, 190);
            pnlVenta.TabIndex = 0;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(15, 15);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente";
            // 
            // cboCliente
            // 
            cboCliente.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboCliente.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboCliente.Font = new Font("Segoe UI", 10F);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(15, 37);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(330, 25);
            cboCliente.TabIndex = 0;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMetodo.Location = new Point(365, 15);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(85, 15);
            lblMetodo.TabIndex = 0;
            lblMetodo.Text = "Método de pago";
            // 
            // cboMetodo
            // 
            cboMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodo.Font = new Font("Segoe UI", 10F);
            cboMetodo.FormattingEnabled = true;
            cboMetodo.Location = new Point(365, 37);
            cboMetodo.Name = "cboMetodo";
            cboMetodo.Size = new Size(200, 25);
            cboMetodo.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipo.Location = new Point(15, 75);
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
            cboTipo.Location = new Point(15, 97);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(120, 25);
            cboTipo.TabIndex = 2;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // lblItem
            // 
            lblItem.AutoSize = true;
            lblItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItem.Location = new Point(155, 75);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(104, 15);
            lblItem.TabIndex = 0;
            lblItem.Text = "Producto / Servicio";
            // 
            // cboItem
            // 
            cboItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cboItem.Font = new Font("Segoe UI", 10F);
            cboItem.FormattingEnabled = true;
            cboItem.Location = new Point(155, 97);
            cboItem.Name = "cboItem";
            cboItem.Size = new Size(330, 25);
            cboItem.TabIndex = 3;
            cboItem.SelectedIndexChanged += cboItem_SelectedIndexChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.Location = new Point(505, 75);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 10F);
            nudCantidad.Location = new Point(505, 97);
            nudCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 25);
            nudCantidad.TabIndex = 4;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.Location = new Point(600, 75);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(77, 15);
            lblPrecio.TabIndex = 0;
            lblPrecio.Text = "Precio (S/)";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = Color.WhiteSmoke;
            txtPrecio.Font = new Font("Segoe UI", 10F);
            txtPrecio.Location = new Point(600, 97);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(110, 25);
            txtPrecio.TabIndex = 90;
            txtPrecio.TabStop = false;
            txtPrecio.TextAlign = HorizontalAlignment.Right;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(6, 108, 129);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(15, 140);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 35);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.BackColor = Color.FromArgb(170, 50, 50);
            btnQuitar.Cursor = Cursors.Hand;
            btnQuitar.FlatAppearance.BorderSize = 0;
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnQuitar.ForeColor = Color.White;
            btnQuitar.Location = new Point(125, 140);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(100, 35);
            btnQuitar.TabIndex = 6;
            btnQuitar.Text = "QUITAR";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // lblAyudaItem
            // 
            lblAyudaItem.AutoSize = true;
            lblAyudaItem.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblAyudaItem.ForeColor = Color.DimGray;
            lblAyudaItem.Location = new Point(245, 150);
            lblAyudaItem.Name = "lblAyudaItem";
            lblAyudaItem.Size = new Size(0, 15);
            lblAyudaItem.TabIndex = 0;
            // 
            // tabHistorial
            // 
            tabHistorial.Controls.Add(dgvComp);
            tabHistorial.Controls.Add(dgvDetHist);
            tabHistorial.Controls.Add(pnlHist);
            tabHistorial.Location = new Point(4, 32);
            tabHistorial.Name = "tabHistorial";
            tabHistorial.Size = new Size(743, 667);
            tabHistorial.TabIndex = 1;
            tabHistorial.Text = "Comprobantes";
            // 
            // dgvComp
            // 
            dgvComp.AllowUserToAddRows = false;
            dgvComp.AllowUserToDeleteRows = false;
            dgvComp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComp.BackgroundColor = Color.White;
            dgvComp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComp.Dock = DockStyle.Fill;
            dgvComp.Font = new Font("Segoe UI", 9F);
            dgvComp.Location = new Point(0, 80);
            dgvComp.MultiSelect = false;
            dgvComp.Name = "dgvComp";
            dgvComp.ReadOnly = true;
            dgvComp.RowHeadersVisible = false;
            dgvComp.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComp.Size = new Size(743, 417);
            dgvComp.TabIndex = 1;
            dgvComp.CellClick += dgvComp_CellClick;
            dgvComp.CellFormatting += dgvComp_CellFormatting;
            // 
            // dgvDetHist
            // 
            dgvDetHist.AllowUserToAddRows = false;
            dgvDetHist.AllowUserToDeleteRows = false;
            dgvDetHist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetHist.BackgroundColor = Color.White;
            dgvDetHist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetHist.Dock = DockStyle.Bottom;
            dgvDetHist.Font = new Font("Segoe UI", 9F);
            dgvDetHist.Location = new Point(0, 497);
            dgvDetHist.MultiSelect = false;
            dgvDetHist.Name = "dgvDetHist";
            dgvDetHist.ReadOnly = true;
            dgvDetHist.RowHeadersVisible = false;
            dgvDetHist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetHist.Size = new Size(743, 170);
            dgvDetHist.TabIndex = 2;
            // 
            // pnlHist
            // 
            pnlHist.BackColor = Color.White;
            pnlHist.Controls.Add(btnAnular);
            pnlHist.Controls.Add(btnBuscar);
            pnlHist.Controls.Add(txtBuscar);
            pnlHist.Controls.Add(lblBuscar);
            pnlHist.Controls.Add(dtpHasta);
            pnlHist.Controls.Add(lblHasta);
            pnlHist.Controls.Add(dtpDesde);
            pnlHist.Controls.Add(lblDesde);
            pnlHist.Dock = DockStyle.Top;
            pnlHist.Location = new Point(0, 0);
            pnlHist.Name = "pnlHist";
            pnlHist.Size = new Size(743, 80);
            pnlHist.TabIndex = 0;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesde.Location = new Point(15, 10);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(41, 15);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Desde";
            // 
            // dtpDesde
            // 
            dtpDesde.Font = new Font("Segoe UI", 10F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(15, 32);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(115, 25);
            dtpDesde.TabIndex = 0;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHasta.Location = new Point(145, 10);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(38, 15);
            lblHasta.TabIndex = 0;
            lblHasta.Text = "Hasta";
            // 
            // dtpHasta
            // 
            dtpHasta.Font = new Font("Segoe UI", 10F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(145, 32);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(115, 25);
            dtpHasta.TabIndex = 1;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.Location = new Point(275, 10);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(150, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Número, cliente o DNI";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(275, 32);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(190, 25);
            txtBuscar.TabIndex = 2;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(6, 108, 129);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(475, 29);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 32);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnAnular
            // 
            btnAnular.BackColor = Color.FromArgb(192, 57, 43);
            btnAnular.Cursor = Cursors.Hand;
            btnAnular.Enabled = false;
            btnAnular.FlatAppearance.BorderSize = 0;
            btnAnular.FlatStyle = FlatStyle.Flat;
            btnAnular.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAnular.ForeColor = Color.White;
            btnAnular.Location = new Point(600, 29);
            btnAnular.Name = "btnAnular";
            btnAnular.Size = new Size(120, 32);
            btnAnular.TabIndex = 4;
            btnAnular.Text = "ANULAR";
            btnAnular.UseVisualStyleBackColor = false;
            btnAnular.Click += btnAnular_Click;
            // 
            // ucPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            Controls.Add(tabPagos);
            Name = "ucPagos";
            Size = new Size(751, 703);
            Load += ucPagos_Load;
            tabPagos.ResumeLayout(false);
            tabVenta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            pnlTotales.ResumeLayout(false);
            pnlTotales.PerformLayout();
            pnlVenta.ResumeLayout(false);
            pnlVenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            tabHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvComp).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetHist).EndInit();
            pnlHist.ResumeLayout(false);
            pnlHist.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabPagos;
        private TabPage tabVenta;
        private TabPage tabHistorial;

        // ---- Nueva venta ----
        private Panel pnlVenta;
        private DataGridView dgvDetalle;
        private Panel pnlTotales;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblMetodo;
        private ComboBox cboMetodo;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblItem;
        private ComboBox cboItem;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnQuitar;
        private Label lblAyudaItem;
        private Label lblSubtotalT;
        private Label lblSubtotal;
        private Label lblIgvT;
        private Label lblIgv;
        private Label lblTotalT;
        private Label lblTotal;
        private Button btnCobrar;
        private Button btnNueva;

        // ---- Comprobantes ----
        private Panel pnlHist;
        private DataGridView dgvComp;
        private DataGridView dgvDetHist;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnAnular;
    }
}