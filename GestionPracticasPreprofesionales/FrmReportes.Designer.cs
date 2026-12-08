namespace GestionPracticasPreprofesionales
{
    partial class FrmReportes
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
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gbxFiltrosReporte = new System.Windows.Forms.GroupBox();
            this.cmbEmpresa = new System.Windows.Forms.ComboBox();
            this.cmbCarrera = new System.Windows.Forms.ComboBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.cmbTipoReporte = new System.Windows.Forms.ComboBox();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.lblFechaHasta = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblCarrera = new System.Windows.Forms.Label();
            this.lblFechaDesde = new System.Windows.Forms.Label();
            this.lblTipoReporte = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.pnlPendientes = new System.Windows.Forms.Panel();
            this.lblPendientes = new System.Windows.Forms.Label();
            this.lblTituloPendientes = new System.Windows.Forms.Label();
            this.pnlFinalizadas = new System.Windows.Forms.Panel();
            this.lblFinalizadas = new System.Windows.Forms.Label();
            this.lblTituloFinalizadas = new System.Windows.Forms.Label();
            this.pnlTotalRegistros = new System.Windows.Forms.Panel();
            this.lblTotalRegistros = new System.Windows.Forms.Label();
            this.lblTituloTotal = new System.Windows.Forms.Label();
            this.lblResultados = new System.Windows.Forms.Label();
            this.dgvReportes = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpresa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHorasRequeridas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHorasRealizadas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlEncabezado.SuspendLayout();
            this.gbxFiltrosReporte.SuspendLayout();
            this.pnlPendientes.SuspendLayout();
            this.pnlFinalizadas.SuspendLayout();
            this.pnlTotalRegistros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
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
            this.pnlEncabezado.Size = new System.Drawing.Size(884, 80);
            this.pnlEncabezado.TabIndex = 4;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(100, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(399, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Consulta y generación de reportes de prácticas preprofesionales";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(100, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(211, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Reportes";
            // 
            // gbxFiltrosReporte
            // 
            this.gbxFiltrosReporte.BackColor = System.Drawing.Color.White;
            this.gbxFiltrosReporte.Controls.Add(this.dtpHasta);
            this.gbxFiltrosReporte.Controls.Add(this.dtpDesde);
            this.gbxFiltrosReporte.Controls.Add(this.cmbEmpresa);
            this.gbxFiltrosReporte.Controls.Add(this.cmbCarrera);
            this.gbxFiltrosReporte.Controls.Add(this.cmbEstado);
            this.gbxFiltrosReporte.Controls.Add(this.cmbTipoReporte);
            this.gbxFiltrosReporte.Controls.Add(this.lblEmpresa);
            this.gbxFiltrosReporte.Controls.Add(this.lblFechaHasta);
            this.gbxFiltrosReporte.Controls.Add(this.lblEstado);
            this.gbxFiltrosReporte.Controls.Add(this.lblCarrera);
            this.gbxFiltrosReporte.Controls.Add(this.lblFechaDesde);
            this.gbxFiltrosReporte.Controls.Add(this.lblTipoReporte);
            this.gbxFiltrosReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxFiltrosReporte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.gbxFiltrosReporte.Location = new System.Drawing.Point(20, 95);
            this.gbxFiltrosReporte.Name = "gbxFiltrosReporte";
            this.gbxFiltrosReporte.Size = new System.Drawing.Size(840, 180);
            this.gbxFiltrosReporte.TabIndex = 5;
            this.gbxFiltrosReporte.TabStop = false;
            this.gbxFiltrosReporte.Text = "Filtros del reporte";
            // 
            // cmbEmpresa
            // 
            this.cmbEmpresa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpresa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEmpresa.ForeColor = System.Drawing.Color.Black;
            this.cmbEmpresa.FormattingEnabled = true;
            this.cmbEmpresa.Items.AddRange(new object[] {
            "Todas las empresas"});
            this.cmbEmpresa.Location = new System.Drawing.Point(430, 150);
            this.cmbEmpresa.Name = "cmbEmpresa";
            this.cmbEmpresa.Size = new System.Drawing.Size(370, 25);
            this.cmbEmpresa.TabIndex = 9;
            // 
            // cmbCarrera
            // 
            this.cmbCarrera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCarrera.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCarrera.ForeColor = System.Drawing.Color.Black;
            this.cmbCarrera.FormattingEnabled = true;
            this.cmbCarrera.Items.AddRange(new object[] {
            "Todas las carreras",
            "",
            "Ingeniería en Software",
            "",
            "Ingeniería en Sistemas",
            "",
            "Ingeniería en Tecnologías de la Información",
            "",
            "Otras carreras"});
            this.cmbCarrera.Location = new System.Drawing.Point(20, 150);
            this.cmbCarrera.Name = "cmbCarrera";
            this.cmbCarrera.Size = new System.Drawing.Size(370, 25);
            this.cmbCarrera.TabIndex = 8;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.ForeColor = System.Drawing.Color.Black;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "Todos",
            "",
            "Pendiente",
            "",
            "En ejecución",
            "",
            "Finalizado",
            "",
            "Aprobado",
            "",
            "Rechazado",
            "",
            "Vigente",
            "",
            "Vencido",
            "",
            "Cancelado"});
            this.cmbEstado.Location = new System.Drawing.Point(430, 50);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(370, 25);
            this.cmbEstado.TabIndex = 7;
            // 
            // cmbTipoReporte
            // 
            this.cmbTipoReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoReporte.ForeColor = System.Drawing.Color.Black;
            this.cmbTipoReporte.FormattingEnabled = true;
            this.cmbTipoReporte.Items.AddRange(new object[] {
            "Reporte general",
            "Reporte de convenios",
            "Reporte de estudiantes",
            "",
            "Reporte de asignaciones",
            "",
            "Reporte de horas prácticas",
            "",
            "Reporte de cumplimiento",
            "",
            "Reporte de validación institucional"});
            this.cmbTipoReporte.Location = new System.Drawing.Point(20, 50);
            this.cmbTipoReporte.Name = "cmbTipoReporte";
            this.cmbTipoReporte.Size = new System.Drawing.Size(370, 25);
            this.cmbTipoReporte.TabIndex = 6;
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpresa.ForeColor = System.Drawing.Color.Black;
            this.lblEmpresa.Location = new System.Drawing.Point(430, 130);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(136, 17);
            this.lblEmpresa.TabIndex = 5;
            this.lblEmpresa.Text = "Empresa o institución:";
            // 
            // lblFechaHasta
            // 
            this.lblFechaHasta.AutoSize = true;
            this.lblFechaHasta.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaHasta.ForeColor = System.Drawing.Color.Black;
            this.lblFechaHasta.Location = new System.Drawing.Point(430, 80);
            this.lblFechaHasta.Name = "lblFechaHasta";
            this.lblFechaHasta.Size = new System.Drawing.Size(79, 17);
            this.lblFechaHasta.TabIndex = 4;
            this.lblFechaHasta.Text = "Fecha hasta:";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.Black;
            this.lblEstado.Location = new System.Drawing.Point(430, 30);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(51, 17);
            this.lblEstado.TabIndex = 3;
            this.lblEstado.Text = "Estado:";
            // 
            // lblCarrera
            // 
            this.lblCarrera.AutoSize = true;
            this.lblCarrera.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCarrera.ForeColor = System.Drawing.Color.Black;
            this.lblCarrera.Location = new System.Drawing.Point(20, 130);
            this.lblCarrera.Name = "lblCarrera";
            this.lblCarrera.Size = new System.Drawing.Size(55, 17);
            this.lblCarrera.TabIndex = 2;
            this.lblCarrera.Text = "Carrera:";
            // 
            // lblFechaDesde
            // 
            this.lblFechaDesde.AutoSize = true;
            this.lblFechaDesde.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDesde.ForeColor = System.Drawing.Color.Black;
            this.lblFechaDesde.Location = new System.Drawing.Point(20, 80);
            this.lblFechaDesde.Name = "lblFechaDesde";
            this.lblFechaDesde.Size = new System.Drawing.Size(84, 17);
            this.lblFechaDesde.TabIndex = 1;
            this.lblFechaDesde.Text = "Fecha desde:";
            // 
            // lblTipoReporte
            // 
            this.lblTipoReporte.AutoSize = true;
            this.lblTipoReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoReporte.ForeColor = System.Drawing.Color.Black;
            this.lblTipoReporte.Location = new System.Drawing.Point(20, 30);
            this.lblTipoReporte.Name = "lblTipoReporte";
            this.lblTipoReporte.Size = new System.Drawing.Size(104, 17);
            this.lblTipoReporte.TabIndex = 0;
            this.lblTipoReporte.Text = "Tipo de reporte:";
            // 
            // dtpDesde
            // 
            this.dtpDesde.CalendarFont = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(20, 100);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(370, 25);
            this.dtpDesde.TabIndex = 10;
            // 
            // dtpHasta
            // 
            this.dtpHasta.CalendarFont = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(430, 100);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(370, 25);
            this.dtpHasta.TabIndex = 11;
            // 
            // btnPdf
            // 
            this.btnPdf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.btnPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPdf.ForeColor = System.Drawing.Color.White;
            this.btnPdf.Location = new System.Drawing.Point(665, 290);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(195, 40);
            this.btnPdf.TabIndex = 22;
            this.btnPdf.Text = "Exportar PDF";
            this.btnPdf.UseVisualStyleBackColor = false;
            // 
            // btnExcel
            // 
            this.btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(115)))), ((int)(((byte)(70)))));
            this.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(450, 290);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(195, 40);
            this.btnExcel.TabIndex = 21;
            this.btnExcel.Text = "Exportar Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnLimpiar.Location = new System.Drawing.Point(235, 290);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(195, 40);
            this.btnLimpiar.TabIndex = 20;
            this.btnLimpiar.Text = "Limpiar filtros";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerar.ForeColor = System.Drawing.Color.White;
            this.btnGenerar.Location = new System.Drawing.Point(20, 290);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(195, 40);
            this.btnGenerar.TabIndex = 19;
            this.btnGenerar.Text = "Generar reporte";
            this.btnGenerar.UseVisualStyleBackColor = false;
            // 
            // pnlPendientes
            // 
            this.pnlPendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlPendientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPendientes.Controls.Add(this.lblPendientes);
            this.pnlPendientes.Controls.Add(this.lblTituloPendientes);
            this.pnlPendientes.Location = new System.Drawing.Point(600, 345);
            this.pnlPendientes.Name = "pnlPendientes";
            this.pnlPendientes.Size = new System.Drawing.Size(260, 75);
            this.pnlPendientes.TabIndex = 25;
            // 
            // lblPendientes
            // 
            this.lblPendientes.BackColor = System.Drawing.Color.Transparent;
            this.lblPendientes.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.lblPendientes.Location = new System.Drawing.Point(0, 30);
            this.lblPendientes.Name = "lblPendientes";
            this.lblPendientes.Size = new System.Drawing.Size(258, 38);
            this.lblPendientes.TabIndex = 1;
            this.lblPendientes.Text = "0";
            this.lblPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloPendientes
            // 
            this.lblTituloPendientes.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloPendientes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloPendientes.Location = new System.Drawing.Point(0, 5);
            this.lblTituloPendientes.Name = "lblTituloPendientes";
            this.lblTituloPendientes.Size = new System.Drawing.Size(258, 25);
            this.lblTituloPendientes.TabIndex = 0;
            this.lblTituloPendientes.Text = "Prácticas pendientes";
            this.lblTituloPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFinalizadas
            // 
            this.pnlFinalizadas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlFinalizadas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFinalizadas.Controls.Add(this.lblFinalizadas);
            this.pnlFinalizadas.Controls.Add(this.lblTituloFinalizadas);
            this.pnlFinalizadas.Location = new System.Drawing.Point(310, 345);
            this.pnlFinalizadas.Name = "pnlFinalizadas";
            this.pnlFinalizadas.Size = new System.Drawing.Size(260, 75);
            this.pnlFinalizadas.TabIndex = 24;
            // 
            // lblFinalizadas
            // 
            this.lblFinalizadas.BackColor = System.Drawing.Color.Transparent;
            this.lblFinalizadas.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalizadas.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblFinalizadas.Location = new System.Drawing.Point(0, 30);
            this.lblFinalizadas.Name = "lblFinalizadas";
            this.lblFinalizadas.Size = new System.Drawing.Size(258, 38);
            this.lblFinalizadas.TabIndex = 1;
            this.lblFinalizadas.Text = "0";
            this.lblFinalizadas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloFinalizadas
            // 
            this.lblTituloFinalizadas.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloFinalizadas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloFinalizadas.Location = new System.Drawing.Point(0, 5);
            this.lblTituloFinalizadas.Name = "lblTituloFinalizadas";
            this.lblTituloFinalizadas.Size = new System.Drawing.Size(258, 25);
            this.lblTituloFinalizadas.TabIndex = 0;
            this.lblTituloFinalizadas.Text = "Prácticas finalizadas";
            this.lblTituloFinalizadas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalRegistros
            // 
            this.pnlTotalRegistros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlTotalRegistros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalRegistros.Controls.Add(this.lblTotalRegistros);
            this.pnlTotalRegistros.Controls.Add(this.lblTituloTotal);
            this.pnlTotalRegistros.Location = new System.Drawing.Point(20, 345);
            this.pnlTotalRegistros.Name = "pnlTotalRegistros";
            this.pnlTotalRegistros.Size = new System.Drawing.Size(260, 75);
            this.pnlTotalRegistros.TabIndex = 23;
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalRegistros.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRegistros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblTotalRegistros.Location = new System.Drawing.Point(0, 30);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(258, 38);
            this.lblTotalRegistros.TabIndex = 1;
            this.lblTotalRegistros.Text = "0";
            this.lblTotalRegistros.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloTotal
            // 
            this.lblTituloTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTotal.Location = new System.Drawing.Point(0, 5);
            this.lblTituloTotal.Name = "lblTituloTotal";
            this.lblTituloTotal.Size = new System.Drawing.Size(258, 25);
            this.lblTituloTotal.TabIndex = 0;
            this.lblTituloTotal.Text = "Total de registros";
            this.lblTituloTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResultados
            // 
            this.lblResultados.AutoSize = true;
            this.lblResultados.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblResultados.Location = new System.Drawing.Point(20, 440);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new System.Drawing.Size(181, 21);
            this.lblResultados.TabIndex = 26;
            this.lblResultados.Text = "Resultados del reporte";
            // 
            // dgvReportes
            // 
            this.dgvReportes.AllowUserToAddRows = false;
            this.dgvReportes.AllowUserToDeleteRows = false;
            this.dgvReportes.AllowUserToResizeColumns = false;
            this.dgvReportes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReportes.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReportes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReportes.ColumnHeadersHeight = 35;
            this.dgvReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReportes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colEstudiante,
            this.colEmpresa,
            this.colHorasRequeridas,
            this.colHorasRealizadas,
            this.colEstado});
            this.dgvReportes.EnableHeadersVisualStyles = false;
            this.dgvReportes.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvReportes.Location = new System.Drawing.Point(20, 470);
            this.dgvReportes.MultiSelect = false;
            this.dgvReportes.Name = "dgvReportes";
            this.dgvReportes.ReadOnly = true;
            this.dgvReportes.RowHeadersVisible = false;
            this.dgvReportes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportes.Size = new System.Drawing.Size(840, 190);
            this.dgvReportes.TabIndex = 27;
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
            // colEmpresa
            // 
            this.colEmpresa.FillWeight = 150F;
            this.colEmpresa.HeaderText = "Empresa";
            this.colEmpresa.Name = "colEmpresa";
            this.colEmpresa.ReadOnly = true;
            // 
            // colHorasRequeridas
            // 
            this.colHorasRequeridas.FillWeight = 110F;
            this.colHorasRequeridas.HeaderText = "Horas requeridas";
            this.colHorasRequeridas.Name = "colHorasRequeridas";
            this.colHorasRequeridas.ReadOnly = true;
            // 
            // colHorasRealizadas
            // 
            this.colHorasRealizadas.FillWeight = 110F;
            this.colHorasRealizadas.HeaderText = "Horas realizadas";
            this.colHorasRealizadas.Name = "colHorasRealizadas";
            this.colHorasRealizadas.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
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
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(884, 711);
            this.Controls.Add(this.dgvReportes);
            this.Controls.Add(this.lblResultados);
            this.Controls.Add(this.pnlPendientes);
            this.Controls.Add(this.pnlFinalizadas);
            this.Controls.Add(this.pnlTotalRegistros);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.gbxFiltrosReporte);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "Reportes";
            this.Text = "Gestión de Reportes";
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.gbxFiltrosReporte.ResumeLayout(false);
            this.gbxFiltrosReporte.PerformLayout();
            this.pnlPendientes.ResumeLayout(false);
            this.pnlFinalizadas.ResumeLayout(false);
            this.pnlTotalRegistros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbxFiltrosReporte;
        private System.Windows.Forms.Label lblEmpresa;
        private System.Windows.Forms.Label lblFechaHasta;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblCarrera;
        private System.Windows.Forms.Label lblFechaDesde;
        private System.Windows.Forms.Label lblTipoReporte;
        private System.Windows.Forms.ComboBox cmbTipoReporte;
        private System.Windows.Forms.ComboBox cmbEmpresa;
        private System.Windows.Forms.ComboBox cmbCarrera;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Panel pnlPendientes;
        private System.Windows.Forms.Label lblPendientes;
        private System.Windows.Forms.Label lblTituloPendientes;
        private System.Windows.Forms.Panel pnlFinalizadas;
        private System.Windows.Forms.Label lblFinalizadas;
        private System.Windows.Forms.Label lblTituloFinalizadas;
        private System.Windows.Forms.Panel pnlTotalRegistros;
        private System.Windows.Forms.Label lblTotalRegistros;
        private System.Windows.Forms.Label lblTituloTotal;
        private System.Windows.Forms.Label lblResultados;
        private System.Windows.Forms.DataGridView dgvReportes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpresa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHorasRequeridas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHorasRealizadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}