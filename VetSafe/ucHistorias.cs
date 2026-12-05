using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VetSafe
{
    /// <summary>
    /// Módulo HISTORIAS CLÍNICAS: registra y consulta la tabla dbo.Consulta
    /// (mascota, veterinario, cita opcional, peso, síntomas, diagnóstico, tratamiento, próxima visita).
    /// </summary>
    public partial class ucHistorias : UserControl
    {
        private int _idConsulta = 0;      // 0 = historia nueva
        private bool _cargando = false;   // evita eventos en cascada al llenar combos

        public ucHistorias()
        {
            InitializeComponent();

            this.Load += ucHistorias_Load;

            cboCliente.SelectedIndexChanged += (s, e) => { if (!_cargando) CargarMascotas(); };
            cboMascota.SelectedIndexChanged += (s, e) => { if (!_cargando) CargarCitas(0); };
            cboCita.SelectedIndexChanged += cboCita_SelectedIndexChanged;
            btnNuevo.Click += (s, e) => Nueva();
            btnGuardar.Click += (s, e) => Guardar();
            btnBuscar.Click += (s, e) => CargarHistorias();
            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; CargarHistorias(); }
            };
            dgvHistorias.CellClick += dgvHistorias_CellClick;
        }

        private void ucHistorias_Load(object? sender, EventArgs e)
        {
            // No consultar la base de datos cuando se está en el diseñador de VS
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            ConfigurarGrilla();
            CargarClientes();
            CargarVeterinarios(0);
            Nueva();
            CargarHistorias();
        }

        //  Estilo de la grilla (igual que los demás módulos)

        private void ConfigurarGrilla()
        {
            var g = dgvHistorias;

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

        //  Carga de combos
        private void CargarClientes()
        {
            try
            {
                _cargando = true;
                cboCliente.DisplayMember = "texto";
                cboCliente.ValueMember = "id_cliente";
                cboCliente.DataSource = Conexion.Consultar(@"
                    SELECT id_cliente, dni + ' - ' + nombres + ' ' + apellidos AS texto
                    FROM dbo.Cliente
                    ORDER BY apellidos, nombres;");
                cboCliente.SelectedIndex = -1;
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

        /// <summary>Veterinarios activos (y el indicado, aunque esté inactivo, al editar).</summary>
        private void CargarVeterinarios(int idIncluir)
        {
            try
            {
                bool previo = _cargando;
                _cargando = true;
                cboVeterinario.DisplayMember = "texto";
                cboVeterinario.ValueMember = "id_trabajador";
                cboVeterinario.DataSource = Conexion.Consultar(@"
                    SELECT id_trabajador,
                           nombres + ' ' + apellido_paterno + ' ' + apellido_materno AS texto
                    FROM dbo.Trabajador
                    WHERE estado = 1 OR id_trabajador = @i
                    ORDER BY nombres, apellido_paterno;",
                    new SqlParameter("@i", idIncluir));
                cboVeterinario.SelectedIndex = -1;
                _cargando = previo;
            }
            catch (Exception ex)
            {
                _cargando = false;
                MostrarError("No se pudieron cargar los veterinarios:\n" + ex.Message);
            }
        }

        private void CargarMascotas()
        {
            if (cboCliente.SelectedValue is not int idCliente)
            {
                cboMascota.DataSource = null;
                cboCita.DataSource = null;
                return;
            }

            try
            {
                bool previo = _cargando;
                _cargando = true;
                cboMascota.DisplayMember = "nombre";
                cboMascota.ValueMember = "id_mascota";
                cboMascota.DataSource = Conexion.Consultar(
                    "SELECT id_mascota, nombre FROM dbo.Mascota WHERE id_cliente = @c ORDER BY nombre;",
                    new SqlParameter("@c", idCliente));
                cboMascota.SelectedIndex = -1;
                cboCita.DataSource = null;
                _cargando = previo;
            }
            catch (Exception ex)
            {
                _cargando = false;
                MostrarError("No se pudieron cargar las mascotas:\n" + ex.Message);
            }
        }

        /// <summary>
        /// Citas "Programada" de la mascota seleccionada (más la cita ya vinculada al editar).
        /// La opción 0 = sin cita.
        /// </summary>
        private void CargarCitas(int idCitaActual)
        {
            if (cboMascota.SelectedValue is not int idMascota)
            {
                cboCita.DataSource = null;
                return;
            }

            try
            {
                bool previo = _cargando;
                _cargando = true;
                cboCita.DisplayMember = "texto";
                cboCita.ValueMember = "id_cita";
                cboCita.DataSource = Conexion.Consultar(@"
                    SELECT 0 AS id_cita, 0 AS id_trabajador, N'(Sin cita)' AS texto
                    UNION ALL
                    SELECT c.id_cita, c.id_trabajador,
                           CONVERT(nvarchar(16), c.fecha_hora_programada, 120) + N' - ' + s.nombre
                    FROM dbo.Cita c
                    INNER JOIN dbo.Servicio s ON s.id_servicio = c.id_servicio
                    WHERE c.id_mascota = @m
                      AND (c.estado = 'Programada' OR c.id_cita = @a)
                    ORDER BY texto;",
                    new SqlParameter("@m", idMascota),
                    new SqlParameter("@a", idCitaActual));
                cboCita.SelectedValue = idCitaActual;   // 0 = "(Sin cita)"
                _cargando = previo;
            }
            catch (Exception ex)
            {
                _cargando = false;
                MostrarError("No se pudieron cargar las citas:\n" + ex.Message);
            }
        }

        /// <summary>Al elegir una cita se propone el veterinario de esa cita.</summary>
        private void cboCita_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando || _idConsulta != 0) return;
            if (cboCita.SelectedItem is DataRowView fila && Convert.ToInt32(fila["id_cita"]) > 0)
                cboVeterinario.SelectedValue = Convert.ToInt32(fila["id_trabajador"]);
        }

        //  Listado de historias
        private void CargarHistorias()
        {
            try
            {
                DataTable dt = Conexion.Consultar(@"
                    SELECT c.id_consulta,
                           c.id_mascota,
                           m.id_cliente,
                           c.id_trabajador,
                           c.id_cita,
                           c.sintomas,
                           c.tratamiento,
                           c.fecha                              AS [Fecha],
                           m.nombre                             AS [Mascota],
                           cl.nombres + ' ' + cl.apellidos      AS [Cliente],
                           t.nombres + ' ' + t.apellido_paterno AS [Veterinario],
                           c.peso                               AS [Peso (kg)],
                           c.diagnostico                        AS [Diagnóstico],
                           c.proxima_visita                     AS [Próxima visita]
                    FROM dbo.Consulta c
                    INNER JOIN dbo.Mascota    m  ON m.id_mascota    = c.id_mascota
                    INNER JOIN dbo.Cliente    cl ON cl.id_cliente   = m.id_cliente
                    INNER JOIN dbo.Trabajador t  ON t.id_trabajador = c.id_trabajador
                    WHERE (@q = ''
                           OR m.nombre LIKE '%' + @q + '%'
                           OR cl.nombres + ' ' + cl.apellidos LIKE '%' + @q + '%'
                           OR cl.dni LIKE '%' + @q + '%'
                           OR c.diagnostico LIKE '%' + @q + '%')
                    ORDER BY c.fecha DESC;",
                    new SqlParameter("@q", txtBuscar.Text.Trim()));

                dgvHistorias.DataSource = dt;

                foreach (string col in new[] { "id_consulta", "id_mascota", "id_cliente", "id_trabajador",
                                               "id_cita", "sintomas", "tratamiento" })
                    if (dgvHistorias.Columns.Contains(col))
                        dgvHistorias.Columns[col].Visible = false;

                dgvHistorias.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvHistorias.Columns["Peso (kg)"].DefaultCellStyle.Format = "0.00";
                dgvHistorias.Columns["Próxima visita"].DefaultCellStyle.Format = "dd/MM/yyyy";

                lblTotal.Text = $"Total: {dt.Rows.Count} consulta(s)";
                dgvHistorias.ClearSelection();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las historias clínicas:\n" + ex.Message);
            }
        }

        //  Formulario
        private void Nueva()
        {
            _idConsulta = 0;

            try
            {
                _cargando = true;
                CargarVeterinarios(0);
                cboCliente.SelectedIndex = -1;
                cboMascota.DataSource = null;
                cboCita.DataSource = null;
                cboVeterinario.SelectedIndex = -1;
            }
            finally
            {
                _cargando = false;
            }

            cboCliente.Enabled = true;
            cboMascota.Enabled = true;
            cboCita.Enabled = true;

            dtpFecha.Value = DateTime.Now;
            txtPeso.Clear();
            dtpProxima.Checked = false;
            txtSintomas.Clear();
            txtDiagnostico.Clear();
            txtTratamiento.Clear();

            btnGuardar.Text = "GUARDAR";
            dgvHistorias.ClearSelection();
            cboCliente.Focus();
        }

        private void dgvHistorias_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvHistorias.Rows[e.RowIndex].DataBoundItem is not DataRowView fila) return;

            try
            {
                _cargando = true;

                _idConsulta = Convert.ToInt32(fila["id_consulta"]);

                cboCliente.SelectedValue = Convert.ToInt32(fila["id_cliente"]);
                CargarMascotas();
                cboMascota.SelectedValue = Convert.ToInt32(fila["id_mascota"]);

                int idCita = fila["id_cita"] == DBNull.Value ? 0 : Convert.ToInt32(fila["id_cita"]);
                CargarCitas(idCita);

                CargarVeterinarios(Convert.ToInt32(fila["id_trabajador"]));
                cboVeterinario.SelectedValue = Convert.ToInt32(fila["id_trabajador"]);

                DateTime fecha = Convert.ToDateTime(fila["Fecha"]);
                dtpFecha.Value = fecha;

                txtPeso.Text = fila["Peso (kg)"] == DBNull.Value
                    ? ""
                    : Convert.ToDecimal(fila["Peso (kg)"]).ToString("0.00", CultureInfo.InvariantCulture);

                if (fila["Próxima visita"] is DateTime prox)
                {
                    dtpProxima.Value = prox;
                    dtpProxima.Checked = true;
                }
                else
                {
                    dtpProxima.Checked = false;
                }

                txtSintomas.Text = fila["sintomas"] == DBNull.Value ? "" : fila["sintomas"].ToString();
                txtDiagnostico.Text = fila["Diagnóstico"] == DBNull.Value ? "" : fila["Diagnóstico"].ToString();
                txtTratamiento.Text = fila["tratamiento"] == DBNull.Value ? "" : fila["tratamiento"].ToString();

                // Al editar no se cambia la mascota ni la cita vinculada
                cboCliente.Enabled = false;
                cboMascota.Enabled = false;
                cboCita.Enabled = false;

                btnGuardar.Text = "ACTUALIZAR";
            }
            finally
            {
                _cargando = false;
            }
        }

        //  Guardar (INSERT / UPDATE)

        private void Guardar()
        {
            // ----- Validaciones (reflejan las restricciones de la BD) -----
            if (_idConsulta == 0 && cboMascota.SelectedValue is not int)
            {
                Aviso("Seleccione el cliente y la mascota."); cboCliente.Focus(); return;
            }
            if (cboVeterinario.SelectedValue is not int idTrabajador)
            {
                Aviso("Seleccione el veterinario."); cboVeterinario.Focus(); return;
            }

            string sintomas = txtSintomas.Text.Trim();
            string diagnostico = txtDiagnostico.Text.Trim();
            string tratamiento = txtTratamiento.Text.Trim();

            if (sintomas.Length == 0 && diagnostico.Length == 0)
            {
                Aviso("Ingrese al menos los síntomas o el diagnóstico."); txtSintomas.Focus(); return;
            }

            // Peso: opcional, decimal(6,2) y mayor que 0 (CK_Consulta_peso)
            decimal? peso = null;
            string textoPeso = txtPeso.Text.Trim().Replace(',', '.');
            if (textoPeso.Length > 0)
            {
                if (!decimal.TryParse(textoPeso, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal p)
                    || p <= 0 || p > 9999.99m)
                {
                    Aviso("El peso debe ser un número mayor que 0 (máximo 9999.99)."); txtPeso.Focus(); return;
                }
                peso = Math.Round(p, 2);
            }

            DateTime fecha = new DateTime(dtpFecha.Value.Year, dtpFecha.Value.Month, dtpFecha.Value.Day,
                                          dtpFecha.Value.Hour, dtpFecha.Value.Minute, 0);

            if (dtpProxima.Checked && dtpProxima.Value.Date < fecha.Date)
            {
                Aviso("La próxima visita no puede ser anterior a la fecha de la consulta."); dtpProxima.Focus(); return;
            }

            int idCita = cboCita.SelectedValue is int c && c > 0 ? c : 0;

            // Parámetros comunes (se crean nuevos por cada comando)
            SqlParameter[] ParametrosComunes() => new[]
            {
                new SqlParameter("@trabajador", SqlDbType.Int) { Value = idTrabajador },
                new SqlParameter("@fecha", SqlDbType.DateTime) { Value = fecha },
                new SqlParameter("@peso", SqlDbType.Decimal) { Precision = 6, Scale = 2,
                    Value = peso.HasValue ? peso.Value : DBNull.Value },
                new SqlParameter("@sintomas", SqlDbType.NVarChar, 500) {
                    Value = sintomas.Length == 0 ? DBNull.Value : sintomas },
                new SqlParameter("@diagnostico", SqlDbType.NVarChar, 500) {
                    Value = diagnostico.Length == 0 ? DBNull.Value : diagnostico },
                new SqlParameter("@tratamiento", SqlDbType.NVarChar, 500) {
                    Value = tratamiento.Length == 0 ? DBNull.Value : tratamiento },
                new SqlParameter("@proxima", SqlDbType.Date) {
                    Value = dtpProxima.Checked ? dtpProxima.Value.Date : DBNull.Value }
            };

            try
            {
                if (_idConsulta == 0)
                {
                    int idMascota = (int)cboMascota.SelectedValue!;

                    // INSERT + marcar la cita como "Atendida" en una sola transacción
                    using var cn = Conexion.ObtenerConexion();
                    cn.Open();
                    using var tx = cn.BeginTransaction();
                    try
                    {
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO dbo.Consulta
                                (id_mascota, id_trabajador, id_cita, fecha, peso,
                                 sintomas, diagnostico, tratamiento, proxima_visita)
                            VALUES
                                (@mascota, @trabajador, @cita, @fecha, @peso,
                                 @sintomas, @diagnostico, @tratamiento, @proxima);", cn, tx))
                        {
                            cmd.Parameters.AddRange(ParametrosComunes());
                            cmd.Parameters.Add(new SqlParameter("@mascota", SqlDbType.Int) { Value = idMascota });
                            cmd.Parameters.Add(new SqlParameter("@cita", SqlDbType.Int)
                            {
                                Value = idCita == 0 ? DBNull.Value : idCita
                            });
                            cmd.ExecuteNonQuery();
                        }

                        if (idCita > 0)
                        {
                            using var up = new SqlCommand(
                                "UPDATE dbo.Cita SET estado = 'Atendida' WHERE id_cita = @c AND estado = 'Programada';",
                                cn, tx);
                            up.Parameters.Add(new SqlParameter("@c", SqlDbType.Int) { Value = idCita });
                            up.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }

                    Informar("Historia clínica registrada correctamente.");
                }
                else
                {
                    var ps = new List<SqlParameter>(ParametrosComunes())
                    {
                        new SqlParameter("@id", SqlDbType.Int) { Value = _idConsulta }
                    };

                    Conexion.Ejecutar(@"
                        UPDATE dbo.Consulta
                        SET id_trabajador  = @trabajador,
                            fecha          = @fecha,
                            peso           = @peso,
                            sintomas       = @sintomas,
                            diagnostico    = @diagnostico,
                            tratamiento    = @tratamiento,
                            proxima_visita = @proxima
                        WHERE id_consulta = @id;", ps.ToArray());

                    Informar("Historia clínica actualizada correctamente.");
                }

                Nueva();
                CargarHistorias();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                // Índice único UX_Consulta_cita
                Aviso("Esa cita ya tiene una historia clínica registrada.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar la historia clínica:\n" + ex.Message);
            }
        }

        //  Mensajes

        private static void Aviso(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Informar(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string msg) =>
            MessageBox.Show(msg, "VetSafe", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}