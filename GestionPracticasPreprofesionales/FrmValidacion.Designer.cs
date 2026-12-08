namespace GestionPracticasPreprofesionales
{
    partial class FrmValidacion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gbxDatosValidacion = new System.Windows.Forms.GroupBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblAsignacion = new System.Windows.Forms.Label();
            this.lblHorasRequeridas = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblResponsable = new System.Windows.Forms.Label();
            this.lblEstudiante = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblHorasCumplidas = new System.Windows.Forms.Label();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtHorasRequeridas = new System.Windows.Forms.TextBox();
            this.txtHorasCumplidas = new System.Windows.Forms.TextBox();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.cmbAsignacion = new System.Windows.Forms.ComboBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.cmbResponsable = new System.Windows.Forms.ComboBox();
            this.cmbEstudiante = new System.Windows.Forms.ComboBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.gbxRequisitos = new System.Windows.Forms.GroupBox();
            this.chkConvenio = new System.Windows.Forms.CheckBox();
            this.chkInforme = new System.Windows.Forms.CheckBox();
            this.chkHoras = new System.Windows.Forms.CheckBox();
            this.chkEvaluacion = new System.Windows.Forms.CheckBox();
            this.btnCertificado = new System.Windows.Forms.Button();
            this.btnRechazar = new System.Windows.Forms.Button();
            this.btnAprobar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.dgvValidaciones = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHorasRequeridas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHorasCumplidas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.gbxDatosValidacion.SuspendLayout();
            this.gbxRequisitos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValidaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.pnlEncabezado.Controls.Add(this.picLogo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(867, 80);
            this.pnlEncabezado.TabIndex = 5;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::GestionPracticasPreprofesionales.Properties.Resources.universidad_de_guayaquil_1_1024x10242;
            this.picLogo.Location = new System.Drawing.Point(20, 10);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(60, 60);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(100, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(400, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Revisión, aprobación y certificación de prácticas preprofesionales";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(100, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(243, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Validación Institucional";
            // 
            // gbxDatosValidacion
            // 
            this.gbxDatosValidacion.BackColor = System.Drawing.Color.White;
            this.gbxDatosValidacion.Controls.Add(this.dtpFecha);
            this.gbxDatosValidacion.Controls.Add(this.cmbEstudiante);
            this.gbxDatosValidacion.Controls.Add(this.cmbResponsable);
            this.gbxDatosValidacion.Controls.Add(this.cmbEstado);
            this.gbxDatosValidacion.Controls.Add(this.cmbAsignacion);
            this.gbxDatosValidacion.Controls.Add(this.txtObservaciones);
            this.gbxDatosValidacion.Controls.Add(this.txtHorasCumplidas);
            this.gbxDatosValidacion.Controls.Add(this.txtHorasRequeridas);
            this.gbxDatosValidacion.Controls.Add(this.txtCodigo);
            this.gbxDatosValidacion.Controls.Add(this.lblObservaciones);
            this.gbxDatosValidacion.Controls.Add(this.lblHorasCumplidas);
            this.gbxDatosValidacion.Controls.Add(this.lblFecha);
            this.gbxDatosValidacion.Controls.Add(this.lblEstudiante);
            this.gbxDatosValidacion.Controls.Add(this.lblResponsable);
            this.gbxDatosValidacion.Controls.Add(this.lblEstado);
            this.gbxDatosValidacion.Controls.Add(this.lblHorasRequeridas);
            this.gbxDatosValidacion.Controls.Add(this.lblAsignacion);
            this.gbxDatosValidacion.Controls.Add(this.lblCodigo);
            this.gbxDatosValidacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxDatosValidacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.gbxDatosValidacion.Location = new System.Drawing.Point(20, 95);
            this.gbxDatosValidacion.Name = "gbxDatosValidacion";
            this.gbxDatosValidacion.Size = new System.Drawing.Size(840, 320);
            this.gbxDatosValidacion.TabIndex = 6;
            this.gbxDatosValidacion.TabStop = false;
            this.gbxDatosValidacion.Text = "Datos de validación institucional";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.ForeColor = System.Drawing.Color.Black;
            this.lblCodigo.Location = new System.Drawing.Point(20, 30);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(135, 17);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código de validación:";
            // 
            // lblAsignacion
            // 
            this.lblAsignacion.AutoSize = true;
            this.lblAsignacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAsignacion.ForeColor = System.Drawing.Color.Black;
            this.lblAsignacion.Location = new System.Drawing.Point(20, 80);
            this.lblAsignacion.Name = "lblAsignacion";
            this.lblAsignacion.Size = new System.Drawing.Size(149, 17);
            this.lblAsignacion.TabIndex = 1;
            this.lblAsignacion.Text = "Asignación de prácticas:";
            // 
            // lblHorasRequeridas
            // 
            this.lblHorasRequeridas.AutoSize = true;
            this.lblHorasRequeridas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorasRequeridas.ForeColor = System.Drawing.Color.Black;
            this.lblHorasRequeridas.Location = new System.Drawing.Point(20, 130);
            this.lblHorasRequeridas.Name = "lblHorasRequeridas";
            this.lblHorasRequeridas.Size = new System.Drawing.Size(113, 17);
            this.lblHorasRequeridas.TabIndex = 2;
            this.lblHorasRequeridas.Text = "Horas requeridas:";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.Black;
            this.lblEstado.Location = new System.Drawing.Point(20, 180);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(132, 17);
            this.lblEstado.TabIndex = 3;
            this.lblEstado.Text = "Estado de validación:";
            // 
            // lblResponsable
            // 
            this.lblResponsable.AutoSize = true;
            this.lblResponsable.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResponsable.ForeColor = System.Drawing.Color.Black;
            this.lblResponsable.Location = new System.Drawing.Point(430, 180);
            this.lblResponsable.Name = "lblResponsable";
            this.lblResponsable.Size = new System.Drawing.Size(158, 17);
            this.lblResponsable.TabIndex = 4;
            this.lblResponsable.Text = "Responsable institucional:";
            // 
            // lblEstudiante
            // 
            this.lblEstudiante.AutoSize = true;
            this.lblEstudiante.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstudiante.ForeColor = System.Drawing.Color.Black;
            this.lblEstudiante.Location = new System.Drawing.Point(430, 30);
            this.lblEstudiante.Name = "lblEstudiante";
            this.lblEstudiante.Size = new System.Drawing.Size(71, 17);
            this.lblEstudiante.TabIndex = 5;
            this.lblEstudiante.Text = "Estudiante:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.Black;
            this.lblFecha.Location = new System.Drawing.Point(430, 80);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(125, 17);
            this.lblFecha.TabIndex = 6;
            this.lblFecha.Text = "Fecha de validación:";
            // 
            // lblHorasCumplidas
            // 
            this.lblHorasCumplidas.AutoSize = true;
            this.lblHorasCumplidas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorasCumplidas.ForeColor = System.Drawing.Color.Black;
            this.lblHorasCumplidas.Location = new System.Drawing.Point(430, 130);
            this.lblHorasCumplidas.Name = "lblHorasCumplidas";
            this.lblHorasCumplidas.Size = new System.Drawing.Size(109, 17);
            this.lblHorasCumplidas.TabIndex = 7;
            this.lblHorasCumplidas.Text = "Horas cumplidas:";
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObservaciones.ForeColor = System.Drawing.Color.Black;
            this.lblObservaciones.Location = new System.Drawing.Point(20, 230);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(97, 17);
            this.lblObservaciones.TabIndex = 8;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigo.ForeColor = System.Drawing.Color.Black;
            this.txtCodigo.Location = new System.Drawing.Point(20, 50);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(370, 25);
            this.txtCodigo.TabIndex = 9;
            // 
            // txtHorasRequeridas
            // 
            this.txtHorasRequeridas.BackColor = System.Drawing.Color.Gainsboro;
            this.txtHorasRequeridas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHorasRequeridas.ForeColor = System.Drawing.Color.Black;
            this.txtHorasRequeridas.Location = new System.Drawing.Point(20, 150);
            this.txtHorasRequeridas.Name = "txtHorasRequeridas";
            this.txtHorasRequeridas.ReadOnly = true;
            this.txtHorasRequeridas.Size = new System.Drawing.Size(370, 25);
            this.txtHorasRequeridas.TabIndex = 10;
            this.txtHorasRequeridas.Text = "0";
            // 
            // txtHorasCumplidas
            // 
            this.txtHorasCumplidas.BackColor = System.Drawing.Color.Gainsboro;
            this.txtHorasCumplidas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHorasCumplidas.ForeColor = System.Drawing.Color.Black;
            this.txtHorasCumplidas.Location = new System.Drawing.Point(430, 150);
            this.txtHorasCumplidas.Name = "txtHorasCumplidas";
            this.txtHorasCumplidas.ReadOnly = true;
            this.txtHorasCumplidas.Size = new System.Drawing.Size(370, 25);
            this.txtHorasCumplidas.TabIndex = 11;
            this.txtHorasCumplidas.Text = "0";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.BackColor = System.Drawing.Color.White;
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObservaciones.ForeColor = System.Drawing.Color.Black;
            this.txtObservaciones.Location = new System.Drawing.Point(20, 250);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.Size = new System.Drawing.Size(780, 50);
            this.txtObservaciones.TabIndex = 12;
            // 
            // cmbAsignacion
            // 
            this.cmbAsignacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAsignacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAsignacion.ForeColor = System.Drawing.Color.Black;
            this.cmbAsignacion.FormattingEnabled = true;
            this.cmbAsignacion.Location = new System.Drawing.Point(20, 100);
            this.cmbAsignacion.Name = "cmbAsignacion";
            this.cmbAsignacion.Size = new System.Drawing.Size(370, 25);
            this.cmbAsignacion.TabIndex = 13;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.ForeColor = System.Drawing.Color.Black;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "Pendiente de validación",
            "",
            "En revisión",
            "",
            "Aprobado",
            "",
            "Rechazado",
            "",
            "Certificado"});
            this.cmbEstado.Location = new System.Drawing.Point(20, 200);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(370, 25);
            this.cmbEstado.TabIndex = 14;
            // 
            // cmbResponsable
            // 
            this.cmbResponsable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResponsable.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbResponsable.ForeColor = System.Drawing.Color.Black;
            this.cmbResponsable.FormattingEnabled = true;
            this.cmbResponsable.Location = new System.Drawing.Point(430, 200);
            this.cmbResponsable.Name = "cmbResponsable";
            this.cmbResponsable.Size = new System.Drawing.Size(370, 25);
            this.cmbResponsable.TabIndex = 15;
            // 
            // cmbEstudiante
            // 
            this.cmbEstudiante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstudiante.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstudiante.ForeColor = System.Drawing.Color.Black;
            this.cmbEstudiante.FormattingEnabled = true;
            this.cmbEstudiante.Location = new System.Drawing.Point(430, 50);
            this.cmbEstudiante.Name = "cmbEstudiante";
            this.cmbEstudiante.Size = new System.Drawing.Size(370, 25);
            this.cmbEstudiante.TabIndex = 16;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(430, 100);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(370, 25);
            this.dtpFecha.TabIndex = 17;
            // 
            // gbxRequisitos
            // 
            this.gbxRequisitos.BackColor = System.Drawing.Color.White;
            this.gbxRequisitos.Controls.Add(this.chkEvaluacion);
            this.gbxRequisitos.Controls.Add(this.chkHoras);
            this.gbxRequisitos.Controls.Add(this.chkInforme);
            this.gbxRequisitos.Controls.Add(this.chkConvenio);
            this.gbxRequisitos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxRequisitos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.gbxRequisitos.Location = new System.Drawing.Point(20, 430);
            this.gbxRequisitos.Name = "gbxRequisitos";
            this.gbxRequisitos.Size = new System.Drawing.Size(840, 100);
            this.gbxRequisitos.TabIndex = 18;
            this.gbxRequisitos.TabStop = false;
            this.gbxRequisitos.Text = "Verificación de requisitos";
            // 
            // chkConvenio
            // 
            this.chkConvenio.AutoSize = true;
            this.chkConvenio.BackColor = System.Drawing.Color.Transparent;
            this.chkConvenio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkConvenio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkConvenio.ForeColor = System.Drawing.Color.Black;
            this.chkConvenio.Location = new System.Drawing.Point(20, 30);
            this.chkConvenio.Name = "chkConvenio";
            this.chkConvenio.Size = new System.Drawing.Size(127, 21);
            this.chkConvenio.TabIndex = 0;
            this.chkConvenio.Text = "Convenio vigente";
            this.chkConvenio.UseVisualStyleBackColor = false;
            // 
            // chkInforme
            // 
            this.chkInforme.AutoSize = true;
            this.chkInforme.BackColor = System.Drawing.Color.Transparent;
            this.chkInforme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInforme.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInforme.ForeColor = System.Drawing.Color.Black;
            this.chkInforme.Location = new System.Drawing.Point(20, 60);
            this.chkInforme.Name = "chkInforme";
            this.chkInforme.Size = new System.Drawing.Size(171, 21);
            this.chkInforme.TabIndex = 1;
            this.chkInforme.Text = "Informe final presentado";
            this.chkInforme.UseVisualStyleBackColor = false;
            // 
            // chkHoras
            // 
            this.chkHoras.AutoSize = true;
            this.chkHoras.BackColor = System.Drawing.Color.Transparent;
            this.chkHoras.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHoras.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHoras.ForeColor = System.Drawing.Color.Black;
            this.chkHoras.Location = new System.Drawing.Point(430, 30);
            this.chkHoras.Name = "chkHoras";
            this.chkHoras.Size = new System.Drawing.Size(141, 21);
            this.chkHoras.TabIndex = 2;
            this.chkHoras.Text = "Horas completadas";
            this.chkHoras.UseVisualStyleBackColor = false;
            // 
            // chkEvaluacion
            // 
            this.chkEvaluacion.AutoSize = true;
            this.chkEvaluacion.BackColor = System.Drawing.Color.Transparent;
            this.chkEvaluacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkEvaluacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEvaluacion.ForeColor = System.Drawing.Color.Black;
            this.chkEvaluacion.Location = new System.Drawing.Point(430, 60);
            this.chkEvaluacion.Name = "chkEvaluacion";
            this.chkEvaluacion.Size = new System.Drawing.Size(142, 21);
            this.chkEvaluacion.TabIndex = 3;
            this.chkEvaluacion.Text = "Evaluación del tutor";
            this.chkEvaluacion.UseVisualStyleBackColor = false;
            // 
            // btnCertificado
            // 
            this.btnCertificado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnCertificado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCertificado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCertificado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCertificado.ForeColor = System.Drawing.Color.White;
            this.btnCertificado.Location = new System.Drawing.Point(665, 545);
            this.btnCertificado.Name = "btnCertificado";
            this.btnCertificado.Size = new System.Drawing.Size(195, 35);
            this.btnCertificado.TabIndex = 26;
            this.btnCertificado.Text = "Generar certificado";
            this.btnCertificado.UseVisualStyleBackColor = false;
            // 
            // btnRechazar
            // 
            this.btnRechazar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.btnRechazar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRechazar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechazar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRechazar.ForeColor = System.Drawing.Color.White;
            this.btnRechazar.Location = new System.Drawing.Point(450, 545);
            this.btnRechazar.Name = "btnRechazar";
            this.btnRechazar.Size = new System.Drawing.Size(195, 35);
            this.btnRechazar.TabIndex = 25;
            this.btnRechazar.Text = "Rechazar";
            this.btnRechazar.UseVisualStyleBackColor = false;
            // 
            // btnAprobar
            // 
            this.btnAprobar.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAprobar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAprobar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAprobar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAprobar.ForeColor = System.Drawing.Color.White;
            this.btnAprobar.Location = new System.Drawing.Point(235, 545);
            this.btnAprobar.Name = "btnAprobar";
            this.btnAprobar.Size = new System.Drawing.Size(195, 35);
            this.btnAprobar.TabIndex = 24;
            this.btnAprobar.Text = "Aprobar";
            this.btnAprobar.UseVisualStyleBackColor = false;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.Gainsboro;
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnNuevo.Location = new System.Drawing.Point(20, 545);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(195, 35);
            this.btnNuevo.TabIndex = 23;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(720, 597);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(140, 32);
            this.btnBuscar.TabIndex = 29;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(160, 600);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(545, 25);
            this.txtBuscar.TabIndex = 28;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(20, 605);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(111, 17);
            this.lblBuscar.TabIndex = 27;
            this.lblBuscar.Text = "Buscar validación:";
            // 
            // dgvValidaciones
            // 
            this.dgvValidaciones.AllowUserToAddRows = false;
            this.dgvValidaciones.AllowUserToDeleteRows = false;
            this.dgvValidaciones.AllowUserToResizeColumns = false;
            this.dgvValidaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvValidaciones.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvValidaciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvValidaciones.ColumnHeadersHeight = 35;
            this.dgvValidaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvValidaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colEstudiante,
            this.colFecha,
            this.colHorasRequeridas,
            this.colHorasCumplidas,
            this.colEstado});
            this.dgvValidaciones.EnableHeadersVisualStyles = false;
            this.dgvValidaciones.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvValidaciones.Location = new System.Drawing.Point(20, 645);
            this.dgvValidaciones.MultiSelect = false;
            this.dgvValidaciones.Name = "dgvValidaciones";
            this.dgvValidaciones.ReadOnly = true;
            this.dgvValidaciones.RowHeadersVisible = false;
            this.dgvValidaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvValidaciones.Size = new System.Drawing.Size(840, 150);
            this.dgvValidaciones.TabIndex = 30;
            // 
            // colCodigo
            // 
            this.colCodigo.FillWeight = 65F;
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            // 
            // colEstudiante
            // 
            this.colEstudiante.FillWeight = 150F;
            this.colEstudiante.HeaderText = "Estudiante";
            this.colEstudiante.Name = "colEstudiante";
            this.colEstudiante.ReadOnly = true;
            // 
            // colFecha
            // 
            this.colFecha.FillWeight = 85F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            // 
            // colHorasRequeridas
            // 
            this.colHorasRequeridas.FillWeight = 110F;
            this.colHorasRequeridas.HeaderText = "Horas requeridas";
            this.colHorasRequeridas.Name = "colHorasRequeridas";
            this.colHorasRequeridas.ReadOnly = true;
            // 
            // colHorasCumplidas
            // 
            this.colHorasCumplidas.FillWeight = 110F;
            this.colHorasCumplidas.HeaderText = "Horas cumplidas";
            this.colHorasCumplidas.Name = "colHorasCumplidas";
            this.colHorasCumplidas.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // FrmValidacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(0, 815);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(884, 749);
            this.Controls.Add(this.dgvValidaciones);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.btnCertificado);
            this.Controls.Add(this.btnRechazar);
            this.Controls.Add(this.btnAprobar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.gbxRequisitos);
            this.Controls.Add(this.gbxDatosValidacion);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmValidacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "Validación";
            this.Text = "Validación Institucional";
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.gbxDatosValidacion.ResumeLayout(false);
            this.gbxDatosValidacion.PerformLayout();
            this.gbxRequisitos.ResumeLayout(false);
            this.gbxRequisitos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValidaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbxDatosValidacion;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.Label lblHorasCumplidas;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.Label lblResponsable;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblHorasRequeridas;
        private System.Windows.Forms.Label lblAsignacion;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.TextBox txtHorasCumplidas;
        private System.Windows.Forms.TextBox txtHorasRequeridas;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.ComboBox cmbEstudiante;
        private System.Windows.Forms.ComboBox cmbResponsable;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.ComboBox cmbAsignacion;
        private System.Windows.Forms.GroupBox gbxRequisitos;
        private System.Windows.Forms.CheckBox chkEvaluacion;
        private System.Windows.Forms.CheckBox chkHoras;
        private System.Windows.Forms.CheckBox chkInforme;
        private System.Windows.Forms.CheckBox chkConvenio;
        private System.Windows.Forms.Button btnCertificado;
        private System.Windows.Forms.Button btnRechazar;
        private System.Windows.Forms.Button btnAprobar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.DataGridView dgvValidaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHorasRequeridas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHorasCumplidas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}