using System.Xml.Linq;

namespace VetSafe
{
    partial class ucReportes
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
            panelFiltro = new Panel();
            lblReporte = new Label();
            cboReporte = new ComboBox();
            btnGenerar = new Button();
            btnExportar = new Button();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            lblResumen = new Label();
            dgvReporte = new DataGridView();
            panelFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.Location = new Point(17, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(116, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REPORTES";
            // 
            // panelFiltro
            // 
            panelFiltro.BackColor = Color.WhiteSmoke;
            panelFiltro.Controls.Add(lblReporte);
            panelFiltro.Controls.Add(cboReporte);
            panelFiltro.Controls.Add(btnGenerar);
            panelFiltro.Controls.Add(btnExportar);
            panelFiltro.Controls.Add(lblDesde);
            panelFiltro.Controls.Add(dtpDesde);
            panelFiltro.Controls.Add(lblHasta);
            panelFiltro.Controls.Add(dtpHasta);
            panelFiltro.Location = new Point(20, 56);
            panelFiltro.Name = "panelFiltro";
            panelFiltro.Size = new Size(711, 100);
            panelFiltro.TabIndex = 1;
            // 
            // lblReporte
            // 
            lblReporte.AutoSize = true;
            lblReporte.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReporte.Location = new Point(15, 19);
            lblReporte.Name = "lblReporte";
            lblReporte.Size = new Size(54, 15);
            lblReporte.TabIndex = 0;
            lblReporte.Text = "Reporte:";
            // 
            // cboReporte
            // 
            cboReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReporte.Location = new Point(85, 15);
            cboReporte.Name = "cboReporte";
            cboReporte.Size = new Size(300, 23);
            cboReporte.TabIndex = 0;
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.FromArgb(6, 108, 129);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(410, 11);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(130, 32);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "GENERAR";
            btnGenerar.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.FromArgb(46, 139, 87);
            btnExportar.Cursor = Cursors.Hand;
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(550, 11);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(140, 32);
            btnExportar.TabIndex = 2;
            btnExportar.Text = "EXPORTAR CSV";
            btnExportar.UseVisualStyleBackColor = false;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesde.Location = new Point(15, 63);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(46, 15);
            lblDesde.TabIndex = 3;
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.CustomFormat = "dd/MM/yyyy";
            dtpDesde.Format = DateTimePickerFormat.Custom;
            dtpDesde.Location = new Point(85, 59);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(120, 23);
            dtpDesde.TabIndex = 3;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHasta.Location = new Point(235, 63);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(43, 15);
            lblHasta.TabIndex = 5;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.CustomFormat = "dd/MM/yyyy";
            dtpHasta.Format = DateTimePickerFormat.Custom;
            dtpHasta.Location = new Point(285, 59);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(120, 23);
            dtpHasta.TabIndex = 4;
            // 
            // lblResumen
            // 
            lblResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResumen.BackColor = Color.WhiteSmoke;
            lblResumen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(6, 108, 129);
            lblResumen.Location = new Point(20, 166);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(711, 30);
            lblResumen.TabIndex = 2;
            lblResumen.Text = "Seleccione un reporte y presione GENERAR.";
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvReporte
            // 
            dgvReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(20, 204);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.Size = new Size(711, 479);
            dgvReporte.TabIndex = 3;
            // 
            // ucReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            Controls.Add(dgvReporte);
            Controls.Add(lblResumen);
            Controls.Add(panelFiltro);
            Controls.Add(lblTitulo);
            Name = "ucReportes";
            Size = new Size(751, 703);
            panelFiltro.ResumeLayout(false);
            panelFiltro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Panel panelFiltro;
        private Label lblReporte;
        private ComboBox cboReporte;
        private Button btnGenerar;
        private Button btnExportar;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Label lblResumen;
        private DataGridView dgvReporte;
    }
}