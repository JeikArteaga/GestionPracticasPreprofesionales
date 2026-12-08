namespace GestionPracticasPreprofesionales
{
    partial class FrmSeguimiento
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
            this.gbxDatosSeguimiento = new System.Windows.Forms.GroupBox();
            this.nudHoras = new System.Windows.Forms.NumericUpDown();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.cmbAsignacion = new System.Windows.Forms.ComboBox();
            this.cmbEstudiante = new System.Windows.Forms.ComboBox();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.txtActividad = new System.Windows.Forms.TextBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblAsignacion = new System.Windows.Forms.Label();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.lblActividad = new System.Windows.Forms.Label();
            this.lblHoras = new System.Windows.Forms.Label();
            this.lblEstudiante = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.pnlHorasRequeridas = new System.Windows.Forms.Panel();
            this.lblHorasRequeridas = new System.Windows.Forms.Label();
            this.lblTituloRequeridas = new System.Windows.Forms.Label();
            this.pnlHorasAcumuladas = new System.Windows.Forms.Panel();
            this.lblHorasAcumuladas = new System.Windows.Forms.Label();
            this.lblTituloAcumuladas = new System.Windows.Forms.Label();
            this.pnlHorasPendientes = new System.Windows.Forms.Panel();
            this.lblHorasPendientes = new System.Windows.Forms.Label();
            this.lblTituloPendientes = new System.Windows.Forms.Label();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.dgvSeguimiento = new System.Windows.Forms.DataGridView();
            this.colRegistro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActividad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlEncabezado.SuspendLayout();
            this.gbxDatosSeguimiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHoras)).BeginInit();
            this.pnlHorasRequeridas.SuspendLayout();
            this.pnlHorasAcumuladas.SuspendLayout();
            this.pnlHorasPendientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeguimiento)).BeginInit();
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
            this.pnlEncabezado.TabIndex = 3;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(100, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(357, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Control de actividades y cumplimiento de horas prácticas";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(100, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(427, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Seguimiento y Registro de Horas Prácticas";
            // 
            // gbxDatosSeguimiento
            // 
            this.gbxDatosSeguimiento.BackColor = System.Drawing.Color.White;
            this.gbxDatosSeguimiento.Controls.Add(this.nudHoras);
            this.gbxDatosSeguimiento.Controls.Add(this.dtpFecha);
            this.gbxDatosSeguimiento.Controls.Add(this.cmbEstado);
            this.gbxDatosSeguimiento.Controls.Add(this.cmbAsignacion);
            this.gbxDatosSeguimiento.Controls.Add(this.cmbEstudiante);
            this.gbxDatosSeguimiento.Controls.Add(this.txtObservaciones);
            this.gbxDatosSeguimiento.Controls.Add(this.txtActividad);
            this.gbxDatosSeguimiento.Controls.Add(this.txtCodigo);
            this.gbxDatosSeguimiento.Controls.Add(this.lblEstado);
            this.gbxDatosSeguimiento.Controls.Add(this.lblFecha);
            this.gbxDatosSeguimiento.Controls.Add(this.lblAsignacion);
            this.gbxDatosSeguimiento.Controls.Add(this.lblObservaciones);
            this.gbxDatosSeguimiento.Controls.Add(this.lblActividad);
            this.gbxDatosSeguimiento.Controls.Add(this.lblHoras);
            this.gbxDatosSeguimiento.Controls.Add(this.lblEstudiante);
            this.gbxDatosSeguimiento.Controls.Add(this.lblCodigo);
            this.gbxDatosSeguimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxDatosSeguimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.gbxDatosSeguimiento.Location = new System.Drawing.Point(20, 95);
            this.gbxDatosSeguimiento.Name = "gbxDatosSeguimiento";
            this.gbxDatosSeguimiento.Size = new System.Drawing.Size(840, 280);
            this.gbxDatosSeguimiento.TabIndex = 4;
            this.gbxDatosSeguimiento.TabStop = false;
            this.gbxDatosSeguimiento.Text = "Registro de actividades y horas";
            // 
            // nudHoras
            // 
            this.nudHoras.DecimalPlaces = 2;
            this.nudHoras.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudHoras.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudHoras.Location = new System.Drawing.Point(20, 150);
            this.nudHoras.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.nudHoras.Name = "nudHoras";
            this.nudHoras.Size = new System.Drawing.Size(370, 25);
            this.nudHoras.TabIndex = 15;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(430, 100);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(370, 25);
            this.dtpFecha.TabIndex = 14;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.ForeColor = System.Drawing.Color.Black;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "Pendiente de revisión",
            "",
            "En revisión",
            "",
            "Aprobado",
            "",
            "Rechazado"});
            this.cmbEstado.Location = new System.Drawing.Point(430, 150);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(370, 25);
            this.cmbEstado.TabIndex = 13;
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
            this.cmbAsignacion.TabIndex = 12;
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
            this.cmbEstudiante.TabIndex = 11;
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.BackColor = System.Drawing.Color.White;
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObservaciones.ForeColor = System.Drawing.Color.Black;
            this.txtObservaciones.Location = new System.Drawing.Point(430, 200);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.Size = new System.Drawing.Size(370, 65);
            this.txtObservaciones.TabIndex = 10;
            // 
            // txtActividad
            // 
            this.txtActividad.BackColor = System.Drawing.Color.White;
            this.txtActividad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtActividad.ForeColor = System.Drawing.Color.Black;
            this.txtActividad.Location = new System.Drawing.Point(20, 200);
            this.txtActividad.Multiline = true;
            this.txtActividad.Name = "txtActividad";
            this.txtActividad.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtActividad.Size = new System.Drawing.Size(370, 65);
            this.txtActividad.TabIndex = 9;
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.Color.White;
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigo.ForeColor = System.Drawing.Color.Black;
            this.txtCodigo.Location = new System.Drawing.Point(20, 50);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(370, 25);
            this.txtCodigo.TabIndex = 8;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.Black;
            this.lblEstado.Location = new System.Drawing.Point(430, 130);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(119, 17);
            this.lblEstado.TabIndex = 7;
            this.lblEstado.Text = "Estado de revisión:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.Black;
            this.lblFecha.Location = new System.Drawing.Point(430, 80);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(119, 17);
            this.lblFecha.TabIndex = 6;
            this.lblFecha.Text = "Fecha de actividad:";
            // 
            // lblAsignacion
            // 
            this.lblAsignacion.AutoSize = true;
            this.lblAsignacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAsignacion.ForeColor = System.Drawing.Color.Black;
            this.lblAsignacion.Location = new System.Drawing.Point(20, 80);
            this.lblAsignacion.Name = "lblAsignacion";
            this.lblAsignacion.Size = new System.Drawing.Size(149, 17);
            this.lblAsignacion.TabIndex = 5;
            this.lblAsignacion.Text = "Asignación de prácticas:";
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObservaciones.ForeColor = System.Drawing.Color.Black;
            this.lblObservaciones.Location = new System.Drawing.Point(430, 180);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(97, 17);
            this.lblObservaciones.TabIndex = 4;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // lblActividad
            // 
            this.lblActividad.AutoSize = true;
            this.lblActividad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActividad.ForeColor = System.Drawing.Color.Black;
            this.lblActividad.Location = new System.Drawing.Point(20, 180);
            this.lblActividad.Name = "lblActividad";
            this.lblActividad.Size = new System.Drawing.Size(121, 17);
            this.lblActividad.TabIndex = 3;
            this.lblActividad.Text = "Actividad realizada:";
            // 
            // lblHoras
            // 
            this.lblHoras.AutoSize = true;
            this.lblHoras.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoras.ForeColor = System.Drawing.Color.Black;
            this.lblHoras.Location = new System.Drawing.Point(20, 130);
            this.lblHoras.Name = "lblHoras";
            this.lblHoras.Size = new System.Drawing.Size(109, 17);
            this.lblHoras.TabIndex = 2;
            this.lblHoras.Text = "Horas realizadas:";
            // 
            // lblEstudiante
            // 
            this.lblEstudiante.AutoSize = true;
            this.lblEstudiante.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstudiante.ForeColor = System.Drawing.Color.Black;
            this.lblEstudiante.Location = new System.Drawing.Point(430, 30);
            this.lblEstudiante.Name = "lblEstudiante";
            this.lblEstudiante.Size = new System.Drawing.Size(71, 17);
            this.lblEstudiante.TabIndex = 1;
            this.lblEstudiante.Text = "Estudiante:";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.ForeColor = System.Drawing.Color.Black;
            this.lblCodigo.Location = new System.Drawing.Point(20, 30);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(123, 17);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código de registro:";
            // 
            // pnlHorasRequeridas
            // 
            this.pnlHorasRequeridas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlHorasRequeridas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHorasRequeridas.Controls.Add(this.lblHorasRequeridas);
            this.pnlHorasRequeridas.Controls.Add(this.lblTituloRequeridas);
            this.pnlHorasRequeridas.Location = new System.Drawing.Point(20, 390);
            this.pnlHorasRequeridas.Name = "pnlHorasRequeridas";
            this.pnlHorasRequeridas.Size = new System.Drawing.Size(260, 75);
            this.pnlHorasRequeridas.TabIndex = 5;
            // 
            // lblHorasRequeridas
            // 
            this.lblHorasRequeridas.BackColor = System.Drawing.Color.Transparent;
            this.lblHorasRequeridas.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorasRequeridas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblHorasRequeridas.Location = new System.Drawing.Point(0, 30);
            this.lblHorasRequeridas.Name = "lblHorasRequeridas";
            this.lblHorasRequeridas.Size = new System.Drawing.Size(258, 38);
            this.lblHorasRequeridas.TabIndex = 1;
            this.lblHorasRequeridas.Text = "0";
            this.lblHorasRequeridas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloRequeridas
            // 
            this.lblTituloRequeridas.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloRequeridas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloRequeridas.Location = new System.Drawing.Point(0, 5);
            this.lblTituloRequeridas.Name = "lblTituloRequeridas";
            this.lblTituloRequeridas.Size = new System.Drawing.Size(258, 25);
            this.lblTituloRequeridas.TabIndex = 0;
            this.lblTituloRequeridas.Text = "Horas requeridas";
            this.lblTituloRequeridas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHorasAcumuladas
            // 
            this.pnlHorasAcumuladas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlHorasAcumuladas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHorasAcumuladas.Controls.Add(this.lblHorasAcumuladas);
            this.pnlHorasAcumuladas.Controls.Add(this.lblTituloAcumuladas);
            this.pnlHorasAcumuladas.Location = new System.Drawing.Point(310, 390);
            this.pnlHorasAcumuladas.Name = "pnlHorasAcumuladas";
            this.pnlHorasAcumuladas.Size = new System.Drawing.Size(260, 75);
            this.pnlHorasAcumuladas.TabIndex = 6;
            // 
            // lblHorasAcumuladas
            // 
            this.lblHorasAcumuladas.BackColor = System.Drawing.Color.Transparent;
            this.lblHorasAcumuladas.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorasAcumuladas.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblHorasAcumuladas.Location = new System.Drawing.Point(0, 30);
            this.lblHorasAcumuladas.Name = "lblHorasAcumuladas";
            this.lblHorasAcumuladas.Size = new System.Drawing.Size(258, 38);
            this.lblHorasAcumuladas.TabIndex = 1;
            this.lblHorasAcumuladas.Text = "0";
            this.lblHorasAcumuladas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloAcumuladas
            // 
            this.lblTituloAcumuladas.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloAcumuladas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloAcumuladas.Location = new System.Drawing.Point(0, 5);
            this.lblTituloAcumuladas.Name = "lblTituloAcumuladas";
            this.lblTituloAcumuladas.Size = new System.Drawing.Size(258, 25);
            this.lblTituloAcumuladas.TabIndex = 0;
            this.lblTituloAcumuladas.Text = "Horas acumuladas";
            this.lblTituloAcumuladas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHorasPendientes
            // 
            this.pnlHorasPendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.pnlHorasPendientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHorasPendientes.Controls.Add(this.lblHorasPendientes);
            this.pnlHorasPendientes.Controls.Add(this.lblTituloPendientes);
            this.pnlHorasPendientes.Location = new System.Drawing.Point(600, 390);
            this.pnlHorasPendientes.Name = "pnlHorasPendientes";
            this.pnlHorasPendientes.Size = new System.Drawing.Size(260, 75);
            this.pnlHorasPendientes.TabIndex = 7;
            // 
            // lblHorasPendientes
            // 
            this.lblHorasPendientes.BackColor = System.Drawing.Color.Transparent;
            this.lblHorasPendientes.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorasPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.lblHorasPendientes.Location = new System.Drawing.Point(0, 30);
            this.lblHorasPendientes.Name = "lblHorasPendientes";
            this.lblHorasPendientes.Size = new System.Drawing.Size(258, 38);
            this.lblHorasPendientes.TabIndex = 1;
            this.lblHorasPendientes.Text = "0";
            this.lblHorasPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloPendientes
            // 
            this.lblTituloPendientes.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloPendientes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloPendientes.Location = new System.Drawing.Point(0, 5);
            this.lblTituloPendientes.Name = "lblTituloPendientes";
            this.lblTituloPendientes.Size = new System.Drawing.Size(258, 25);
            this.lblTituloPendientes.TabIndex = 0;
            this.lblTituloPendientes.Text = "Horas pendientes";
            this.lblTituloPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(665, 480);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(195, 35);
            this.btnEliminar.TabIndex = 18;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnEditar.Location = new System.Drawing.Point(450, 480);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(195, 35);
            this.btnEditar.TabIndex = 17;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(235, 480);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(195, 35);
            this.btnRegistrar.TabIndex = 16;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.Gainsboro;
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnNuevo.Location = new System.Drawing.Point(20, 480);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(195, 35);
            this.btnNuevo.TabIndex = 15;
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
            this.btnBuscar.Location = new System.Drawing.Point(720, 532);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(140, 32);
            this.btnBuscar.TabIndex = 21;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(145, 535);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(560, 25);
            this.txtBuscar.TabIndex = 20;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(20, 540);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(99, 17);
            this.lblBuscar.TabIndex = 19;
            this.lblBuscar.Text = "Buscar registro:";
            // 
            // dgvSeguimiento
            // 
            this.dgvSeguimiento.AllowUserToAddRows = false;
            this.dgvSeguimiento.AllowUserToDeleteRows = false;
            this.dgvSeguimiento.AllowUserToResizeColumns = false;
            this.dgvSeguimiento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSeguimiento.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSeguimiento.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSeguimiento.ColumnHeadersHeight = 35;
            this.dgvSeguimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSeguimiento.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRegistro,
            this.colEstudiante,
            this.colFecha,
            this.colActividad,
            this.colHoras,
            this.colEstado});
            this.dgvSeguimiento.EnableHeadersVisualStyles = false;
            this.dgvSeguimiento.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvSeguimiento.Location = new System.Drawing.Point(20, 580);
            this.dgvSeguimiento.MultiSelect = false;
            this.dgvSeguimiento.Name = "dgvSeguimiento";
            this.dgvSeguimiento.ReadOnly = true;
            this.dgvSeguimiento.RowHeadersVisible = false;
            this.dgvSeguimiento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeguimiento.Size = new System.Drawing.Size(840, 150);
            this.dgvSeguimiento.TabIndex = 22;
            // 
            // colRegistro
            // 
            this.colRegistro.FillWeight = 60F;
            this.colRegistro.HeaderText = "Código";
            this.colRegistro.Name = "colRegistro";
            this.colRegistro.ReadOnly = true;
            // 
            // colEstudiante
            // 
            this.colEstudiante.FillWeight = 130F;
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
            // colActividad
            // 
            this.colActividad.FillWeight = 180F;
            this.colActividad.HeaderText = "Actividad";
            this.colActividad.Name = "colActividad";
            this.colActividad.ReadOnly = true;
            // 
            // colHoras
            // 
            this.colHoras.FillWeight = 60F;
            this.colHoras.HeaderText = "Horas";
            this.colHoras.Name = "colHoras";
            this.colHoras.ReadOnly = true;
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
            // FrmSeguimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(884, 749);
            this.Controls.Add(this.dgvSeguimiento);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.pnlHorasPendientes);
            this.Controls.Add(this.pnlHorasAcumuladas);
            this.Controls.Add(this.pnlHorasRequeridas);
            this.Controls.Add(this.gbxDatosSeguimiento);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmSeguimiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "Seguimiento";
            this.Text = "Seguimiento y Registro de Horas Prácticas";
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.gbxDatosSeguimiento.ResumeLayout(false);
            this.gbxDatosSeguimiento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHoras)).EndInit();
            this.pnlHorasRequeridas.ResumeLayout(false);
            this.pnlHorasAcumuladas.ResumeLayout(false);
            this.pnlHorasPendientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeguimiento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbxDatosSeguimiento;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblAsignacion;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.Label lblActividad;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.TextBox txtActividad;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.ComboBox cmbAsignacion;
        private System.Windows.Forms.ComboBox cmbEstudiante;
        private System.Windows.Forms.NumericUpDown nudHoras;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Panel pnlHorasRequeridas;
        private System.Windows.Forms.Panel pnlHorasAcumuladas;
        private System.Windows.Forms.Panel pnlHorasPendientes;
        private System.Windows.Forms.Label lblHorasRequeridas;
        private System.Windows.Forms.Label lblTituloRequeridas;
        private System.Windows.Forms.Label lblHorasAcumuladas;
        private System.Windows.Forms.Label lblTituloAcumuladas;
        private System.Windows.Forms.Label lblHorasPendientes;
        private System.Windows.Forms.Label lblTituloPendientes;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.DataGridView dgvSeguimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegistro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActividad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoras;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}