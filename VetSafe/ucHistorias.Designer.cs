namespace VetSafe
{
    partial class ucHistorias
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
            lblTitulo = new Label();
            panelForm = new Panel();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            lblMascota = new Label();
            cboMascota = new ComboBox();
            lblVeterinario = new Label();
            cboVeterinario = new ComboBox();
            lblCita = new Label();
            cboCita = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblPeso = new Label();
            txtPeso = new TextBox();
            lblProxima = new Label();
            dtpProxima = new DateTimePicker();
            lblSintomas = new Label();
            txtSintomas = new TextBox();
            lblDiagnostico = new Label();
            txtDiagnostico = new TextBox();
            lblTratamiento = new Label();
            txtTratamiento = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            panelFiltro = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            lblTotal = new Label();
            dgvHistorias = new DataGridView();
            panelForm.SuspendLayout();
            panelFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorias).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.Location = new Point(17, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(215, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "HISTORIAS CLÍNICAS";
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.WhiteSmoke;
            panelForm.Controls.Add(lblCliente);
            panelForm.Controls.Add(cboCliente);
            panelForm.Controls.Add(lblMascota);
            panelForm.Controls.Add(cboMascota);
            panelForm.Controls.Add(lblVeterinario);
            panelForm.Controls.Add(cboVeterinario);
            panelForm.Controls.Add(lblCita);
            panelForm.Controls.Add(cboCita);
            panelForm.Controls.Add(lblFecha);
            panelForm.Controls.Add(dtpFecha);
            panelForm.Controls.Add(lblPeso);
            panelForm.Controls.Add(txtPeso);
            panelForm.Controls.Add(lblProxima);
            panelForm.Controls.Add(dtpProxima);
            panelForm.Controls.Add(lblSintomas);
            panelForm.Controls.Add(txtSintomas);
            panelForm.Controls.Add(lblDiagnostico);
            panelForm.Controls.Add(txtDiagnostico);
            panelForm.Controls.Add(lblTratamiento);
            panelForm.Controls.Add(txtTratamiento);
            panelForm.Controls.Add(btnNuevo);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Location = new Point(20, 56);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(711, 365);
            panelForm.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(15, 19);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(50, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // cboCliente
            // 
            cboCliente.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboCliente.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboCliente.Location = new Point(95, 15);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(250, 23);
            cboCliente.TabIndex = 0;
            // 
            // lblMascota
            // 
            lblMascota.AutoSize = true;
            lblMascota.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMascota.Location = new Point(15, 59);
            lblMascota.Name = "lblMascota";
            lblMascota.Size = new Size(58, 15);
            lblMascota.TabIndex = 2;
            lblMascota.Text = "Mascota:";
            // 
            // cboMascota
            // 
            cboMascota.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMascota.Location = new Point(95, 55);
            cboMascota.Name = "cboMascota";
            cboMascota.Size = new Size(250, 23);
            cboMascota.TabIndex = 1;
            // 
            // lblVeterinario
            // 
            lblVeterinario.AutoSize = true;
            lblVeterinario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVeterinario.Location = new Point(365, 19);
            lblVeterinario.Name = "lblVeterinario";
            lblVeterinario.Size = new Size(74, 15);
            lblVeterinario.TabIndex = 4;
            lblVeterinario.Text = "Veterinario:";
            // 
            // cboVeterinario
            // 
            cboVeterinario.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVeterinario.Location = new Point(450, 15);
            cboVeterinario.Name = "cboVeterinario";
            cboVeterinario.Size = new Size(240, 23);
            cboVeterinario.TabIndex = 2;
            // 
            // lblCita
            // 
            lblCita.AutoSize = true;
            lblCita.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCita.Location = new Point(365, 59);
            lblCita.Name = "lblCita";
            lblCita.Size = new Size(34, 15);
            lblCita.TabIndex = 6;
            lblCita.Text = "Cita:";
            // 
            // cboCita
            // 
            cboCita.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCita.Location = new Point(450, 55);
            cboCita.Name = "cboCita";
            cboCita.Size = new Size(240, 23);
            cboCita.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFecha.Location = new Point(15, 99);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(42, 15);
            lblFecha.TabIndex = 8;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(95, 95);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 23);
            dtpFecha.TabIndex = 4;
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeso.Location = new Point(365, 99);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(61, 15);
            lblPeso.TabIndex = 10;
            lblPeso.Text = "Peso (kg):";
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(450, 95);
            txtPeso.MaxLength = 7;
            txtPeso.Name = "txtPeso";
            txtPeso.PlaceholderText = "Ej. 12.50";
            txtPeso.Size = new Size(100, 23);
            txtPeso.TabIndex = 5;
            // 
            // lblProxima
            // 
            lblProxima.AutoSize = true;
            lblProxima.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProxima.Location = new Point(15, 139);
            lblProxima.Name = "lblProxima";
            lblProxima.Size = new Size(79, 15);
            lblProxima.TabIndex = 12;
            lblProxima.Text = "Próx. visita:";
            // 
            // dtpProxima
            // 
            dtpProxima.Format = DateTimePickerFormat.Short;
            dtpProxima.Location = new Point(95, 135);
            dtpProxima.Name = "dtpProxima";
            dtpProxima.ShowCheckBox = true;
            dtpProxima.Size = new Size(150, 23);
            dtpProxima.TabIndex = 6;
            // 
            // lblSintomas
            // 
            lblSintomas.AutoSize = true;
            lblSintomas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSintomas.Location = new Point(15, 178);
            lblSintomas.Name = "lblSintomas";
            lblSintomas.Size = new Size(61, 15);
            lblSintomas.TabIndex = 14;
            lblSintomas.Text = "Síntomas:";
            // 
            // txtSintomas
            // 
            txtSintomas.Location = new Point(95, 175);
            txtSintomas.MaxLength = 500;
            txtSintomas.Multiline = true;
            txtSintomas.Name = "txtSintomas";
            txtSintomas.ScrollBars = ScrollBars.Vertical;
            txtSintomas.Size = new Size(595, 45);
            txtSintomas.TabIndex = 7;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiagnostico.Location = new Point(15, 228);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(74, 15);
            lblDiagnostico.TabIndex = 16;
            lblDiagnostico.Text = "Diagnóstico:";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(95, 225);
            txtDiagnostico.MaxLength = 500;
            txtDiagnostico.Multiline = true;
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.ScrollBars = ScrollBars.Vertical;
            txtDiagnostico.Size = new Size(595, 45);
            txtDiagnostico.TabIndex = 8;
            // 
            // lblTratamiento
            // 
            lblTratamiento.AutoSize = true;
            lblTratamiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTratamiento.Location = new Point(15, 278);
            lblTratamiento.Name = "lblTratamiento";
            lblTratamiento.Size = new Size(78, 15);
            lblTratamiento.TabIndex = 18;
            lblTratamiento.Text = "Tratamiento:";
            // 
            // txtTratamiento
            // 
            txtTratamiento.Location = new Point(95, 275);
            txtTratamiento.MaxLength = 500;
            txtTratamiento.Multiline = true;
            txtTratamiento.Name = "txtTratamiento";
            txtTratamiento.ScrollBars = ScrollBars.Vertical;
            txtTratamiento.Size = new Size(595, 45);
            txtTratamiento.TabIndex = 9;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(6, 108, 129);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(490, 327);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(96, 32);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(6, 108, 129);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(594, 327);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(96, 32);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // panelFiltro
            // 
            panelFiltro.BackColor = Color.WhiteSmoke;
            panelFiltro.Controls.Add(lblBuscar);
            panelFiltro.Controls.Add(txtBuscar);
            panelFiltro.Controls.Add(btnBuscar);
            panelFiltro.Controls.Add(lblTotal);
            panelFiltro.Location = new Point(20, 430);
            panelFiltro.Name = "panelFiltro";
            panelFiltro.Size = new Size(711, 40);
            panelFiltro.TabIndex = 2;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.Location = new Point(12, 12);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(47, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(65, 8);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Mascota, cliente, DNI o diagnóstico";
            txtBuscar.Size = new Size(280, 23);
            txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(6, 108, 129);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(355, 6);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(92, 28);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.Location = new Point(490, 12);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(210, 15);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total: 0 consulta(s)";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvHistorias
            // 
            dgvHistorias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorias.Location = new Point(20, 478);
            dgvHistorias.Name = "dgvHistorias";
            dgvHistorias.Size = new Size(711, 205);
            dgvHistorias.TabIndex = 3;
            // 
            // ucHistorias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            Controls.Add(dgvHistorias);
            Controls.Add(panelFiltro);
            Controls.Add(panelForm);
            Controls.Add(lblTitulo);
            Name = "ucHistorias";
            Size = new Size(751, 703);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelFiltro.ResumeLayout(false);
            panelFiltro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Panel panelForm;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblMascota;
        private ComboBox cboMascota;
        private Label lblVeterinario;
        private ComboBox cboVeterinario;
        private Label lblCita;
        private ComboBox cboCita;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblPeso;
        private TextBox txtPeso;
        private Label lblProxima;
        private DateTimePicker dtpProxima;
        private Label lblSintomas;
        private TextBox txtSintomas;
        private Label lblDiagnostico;
        private TextBox txtDiagnostico;
        private Label lblTratamiento;
        private TextBox txtTratamiento;
        private Button btnNuevo;
        private Button btnGuardar;
        private Panel panelFiltro;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblTotal;
        private DataGridView dgvHistorias;
    }
}