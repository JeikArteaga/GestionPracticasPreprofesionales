namespace GestionPracticasPreprofesionales
{
    partial class FrmPrincipal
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
            this.mnuPrincipal = new System.Windows.Forms.MenuStrip();
            this.mnuInicio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConvenios = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEstudiantes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAsignaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeguimiento = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuValidacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlBienvenida = new System.Windows.Forms.Panel();
            this.btnValidacion = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnSeguimiento = new System.Windows.Forms.Button();
            this.btnAsignaciones = new System.Windows.Forms.Button();
            this.btnEstudiantes = new System.Windows.Forms.Button();
            this.btnConvenios = new System.Windows.Forms.Button();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.stsPrincipal = new System.Windows.Forms.StatusStrip();
            this.lblEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblVersion = new System.Windows.Forms.ToolStripStatusLabel();
            this.mnuPrincipal.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlBienvenida.SuspendLayout();
            this.stsPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuPrincipal
            // 
            this.mnuPrincipal.BackColor = System.Drawing.Color.White;
            this.mnuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuInicio,
            this.mnuConvenios,
            this.mnuEstudiantes,
            this.mnuAsignaciones,
            this.mnuSeguimiento,
            this.mnuReportes,
            this.mnuValidacion,
            this.mnuSalir});
            this.mnuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.mnuPrincipal.Name = "mnuPrincipal";
            this.mnuPrincipal.Size = new System.Drawing.Size(1265, 24);
            this.mnuPrincipal.TabIndex = 1;
            this.mnuPrincipal.Text = "menuStrip1";
            // 
            // mnuInicio
            // 
            this.mnuInicio.Name = "mnuInicio";
            this.mnuInicio.Size = new System.Drawing.Size(48, 20);
            this.mnuInicio.Text = "Inicio";
            this.mnuInicio.Click += new System.EventHandler(this.mnuInicio_Click);
            // 
            // mnuConvenios
            // 
            this.mnuConvenios.Name = "mnuConvenios";
            this.mnuConvenios.Size = new System.Drawing.Size(75, 20);
            this.mnuConvenios.Text = "Convenios";
            this.mnuConvenios.Click += new System.EventHandler(this.mnuConvenios_Click);
            // 
            // mnuEstudiantes
            // 
            this.mnuEstudiantes.Name = "mnuEstudiantes";
            this.mnuEstudiantes.Size = new System.Drawing.Size(79, 20);
            this.mnuEstudiantes.Text = "Estudiantes";
            this.mnuEstudiantes.Click += new System.EventHandler(this.mnuEstudiantes_Click);
            // 
            // mnuAsignaciones
            // 
            this.mnuAsignaciones.Name = "mnuAsignaciones";
            this.mnuAsignaciones.Size = new System.Drawing.Size(89, 20);
            this.mnuAsignaciones.Text = "Asignaciones";
            this.mnuAsignaciones.Click += new System.EventHandler(this.mnuAsignaciones_Click);
            // 
            // mnuSeguimiento
            // 
            this.mnuSeguimiento.Name = "mnuSeguimiento";
            this.mnuSeguimiento.Size = new System.Drawing.Size(86, 20);
            this.mnuSeguimiento.Text = "Seguimiento";
            this.mnuSeguimiento.Click += new System.EventHandler(this.mnuSeguimiento_Click);
            // 
            // mnuReportes
            // 
            this.mnuReportes.Name = "mnuReportes";
            this.mnuReportes.Size = new System.Drawing.Size(65, 20);
            this.mnuReportes.Text = "Reportes";
            this.mnuReportes.Click += new System.EventHandler(this.mnuReportes_Click);
            // 
            // mnuValidacion
            // 
            this.mnuValidacion.Name = "mnuValidacion";
            this.mnuValidacion.Size = new System.Drawing.Size(73, 20);
            this.mnuValidacion.Text = "Validación";
            this.mnuValidacion.Click += new System.EventHandler(this.mnuValidacion_Click);
            // 
            // mnuSalir
            // 
            this.mnuSalir.Name = "mnuSalir";
            this.mnuSalir.Size = new System.Drawing.Size(41, 20);
            this.mnuSalir.Text = "Salir";
            this.mnuSalir.Click += new System.EventHandler(this.mnuSalir_Click);
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.picLogo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 24);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1265, 100);
            this.pnlEncabezado.TabIndex = 2;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(142, 56);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(157, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Universidad de Guayaquil";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(140, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(379, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Gestión de Prácticas Preprofesionales";
            // 
            // picLogo
            // 
            this.picLogo.Image = global::GestionPracticasPreprofesionales.Properties.Resources.universidad_de_guayaquil_1_1024x10241;
            this.picLogo.Location = new System.Drawing.Point(22, 23);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(100, 50);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.Click += new System.EventHandler(this.picLogo_Click);
            // 
            // pnlBienvenida
            // 
            this.pnlBienvenida.Controls.Add(this.btnValidacion);
            this.pnlBienvenida.Controls.Add(this.btnReportes);
            this.pnlBienvenida.Controls.Add(this.btnSeguimiento);
            this.pnlBienvenida.Controls.Add(this.btnAsignaciones);
            this.pnlBienvenida.Controls.Add(this.btnEstudiantes);
            this.pnlBienvenida.Controls.Add(this.btnConvenios);
            this.pnlBienvenida.Controls.Add(this.lblDescripcion);
            this.pnlBienvenida.Controls.Add(this.lblBienvenida);
            this.pnlBienvenida.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBienvenida.Location = new System.Drawing.Point(0, 124);
            this.pnlBienvenida.Name = "pnlBienvenida";
            this.pnlBienvenida.Size = new System.Drawing.Size(1265, 340);
            this.pnlBienvenida.TabIndex = 3;
            this.pnlBienvenida.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBienvenida_Paint);
            // 
            // btnValidacion
            // 
            this.btnValidacion.BackColor = System.Drawing.Color.White;
            this.btnValidacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnValidacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValidacion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnValidacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnValidacion.Location = new System.Drawing.Point(580, 230);
            this.btnValidacion.Name = "btnValidacion";
            this.btnValidacion.Size = new System.Drawing.Size(230, 90);
            this.btnValidacion.TabIndex = 7;
            this.btnValidacion.Text = "Validación institucional";
            this.btnValidacion.UseVisualStyleBackColor = false;
            this.btnValidacion.Click += new System.EventHandler(this.btnValidacion_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.BackColor = System.Drawing.Color.White;
            this.btnReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnReportes.Location = new System.Drawing.Point(305, 230);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(230, 90);
            this.btnReportes.TabIndex = 6;
            this.btnReportes.Text = "Reportes de prácticas";
            this.btnReportes.UseVisualStyleBackColor = false;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // btnSeguimiento
            // 
            this.btnSeguimiento.BackColor = System.Drawing.Color.White;
            this.btnSeguimiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSeguimiento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeguimiento.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeguimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnSeguimiento.Location = new System.Drawing.Point(30, 230);
            this.btnSeguimiento.Name = "btnSeguimiento";
            this.btnSeguimiento.Size = new System.Drawing.Size(230, 90);
            this.btnSeguimiento.TabIndex = 5;
            this.btnSeguimiento.Text = "Seguimiento de horas";
            this.btnSeguimiento.UseVisualStyleBackColor = false;
            this.btnSeguimiento.Click += new System.EventHandler(this.btnSeguimiento_Click);
            // 
            // btnAsignaciones
            // 
            this.btnAsignaciones.BackColor = System.Drawing.Color.White;
            this.btnAsignaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAsignaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAsignaciones.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAsignaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnAsignaciones.Location = new System.Drawing.Point(580, 100);
            this.btnAsignaciones.Name = "btnAsignaciones";
            this.btnAsignaciones.Size = new System.Drawing.Size(230, 90);
            this.btnAsignaciones.TabIndex = 4;
            this.btnAsignaciones.Text = "Asignación de estudiantes";
            this.btnAsignaciones.UseVisualStyleBackColor = false;
            this.btnAsignaciones.Click += new System.EventHandler(this.btnAsignaciones_Click);
            // 
            // btnEstudiantes
            // 
            this.btnEstudiantes.BackColor = System.Drawing.Color.White;
            this.btnEstudiantes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEstudiantes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEstudiantes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEstudiantes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnEstudiantes.Location = new System.Drawing.Point(305, 100);
            this.btnEstudiantes.Name = "btnEstudiantes";
            this.btnEstudiantes.Size = new System.Drawing.Size(230, 90);
            this.btnEstudiantes.TabIndex = 3;
            this.btnEstudiantes.Text = "Registro de estudiantes";
            this.btnEstudiantes.UseVisualStyleBackColor = false;
            this.btnEstudiantes.Click += new System.EventHandler(this.btnEstudiantes_Click);
            // 
            // btnConvenios
            // 
            this.btnConvenios.BackColor = System.Drawing.Color.White;
            this.btnConvenios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConvenios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvenios.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvenios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.btnConvenios.Location = new System.Drawing.Point(30, 100);
            this.btnConvenios.Name = "btnConvenios";
            this.btnConvenios.Size = new System.Drawing.Size(230, 90);
            this.btnConvenios.TabIndex = 2;
            this.btnConvenios.Text = "Gestión de convenios";
            this.btnConvenios.UseVisualStyleBackColor = false;
            this.btnConvenios.Click += new System.EventHandler(this.btnConvenios_Click);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescripcion.Location = new System.Drawing.Point(30, 60);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(270, 17);
            this.lblDescripcion.TabIndex = 1;
            this.lblDescripcion.Text = "Seleccione el módulo que desea administrar.";
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblBienvenida.Location = new System.Drawing.Point(30, 20);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(262, 32);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Bienvenido al sistema";
            // 
            // stsPrincipal
            // 
            this.stsPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.stsPrincipal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stsPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblEstado,
            this.lblVersion});
            this.stsPrincipal.Location = new System.Drawing.Point(0, 727);
            this.stsPrincipal.Name = "stsPrincipal";
            this.stsPrincipal.Size = new System.Drawing.Size(1265, 22);
            this.stsPrincipal.SizingGrip = false;
            this.stsPrincipal.TabIndex = 5;
            this.stsPrincipal.Text = "statusStrip1";
            // 
            // lblEstado
            // 
            this.lblEstado.ForeColor = System.Drawing.Color.White;
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(1178, 17);
            this.lblEstado.Spring = true;
            this.lblEstado.Text = "Universidad de Guayaquil © 2026";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVersion
            // 
            this.lblVersion.ForeColor = System.Drawing.Color.White;
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(72, 17);
            this.lblVersion.Text = "Versión 1.0";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1265, 749);
            this.Controls.Add(this.stsPrincipal);
            this.Controls.Add(this.pnlBienvenida);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.mnuPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mnuPrincipal;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión de Prácticas Preprofesionales";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.mnuPrincipal.ResumeLayout(false);
            this.mnuPrincipal.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBienvenida.ResumeLayout(false);
            this.pnlBienvenida.PerformLayout();
            this.stsPrincipal.ResumeLayout(false);
            this.stsPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem mnuInicio;
        private System.Windows.Forms.ToolStripMenuItem mnuConvenios;
        private System.Windows.Forms.ToolStripMenuItem mnuEstudiantes;
        private System.Windows.Forms.ToolStripMenuItem mnuAsignaciones;
        private System.Windows.Forms.ToolStripMenuItem mnuSeguimiento;
        private System.Windows.Forms.ToolStripMenuItem mnuReportes;
        private System.Windows.Forms.ToolStripMenuItem mnuValidacion;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlBienvenida;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Button btnSeguimiento;
        private System.Windows.Forms.Button btnAsignaciones;
        private System.Windows.Forms.Button btnEstudiantes;
        private System.Windows.Forms.Button btnConvenios;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Button btnValidacion;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.StatusStrip stsPrincipal;
        private System.Windows.Forms.ToolStripStatusLabel lblEstado;
        private System.Windows.Forms.ToolStripStatusLabel lblVersion;
    }
}