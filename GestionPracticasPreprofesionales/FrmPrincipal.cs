using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionPracticasPreprofesionales
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void AbrirFormulario(Form formulario)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            pnlBienvenida.Visible = false;
            pnlEncabezado.Visible = false;

            foreach (ToolStripItem opcion in mnuPrincipal.Items)
            {
                opcion.Enabled = true;

                if (opcion.Text == formulario.Tag?.ToString())
                {
                    opcion.Enabled = false;
                }
            }

            formulario.MdiParent = this;
            formulario.WindowState = FormWindowState.Maximized;
            formulario.AutoScroll = true;

            formulario.FormClosed += (s, e) =>
            {
                pnlBienvenida.Visible = true;
                pnlEncabezado.Visible = true;

                foreach (ToolStripItem opcion in mnuPrincipal.Items)
                {
                    opcion.Enabled = true;
                }
            };

            formulario.Show();
        }
        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void pnlBienvenida_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnConvenios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConvenios());
        }

        private void btnEstudiantes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmEstudiantes());
        }

        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmAsignaciones());
        }

        private void btnSeguimiento_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSeguimiento());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReportes());
        }

        private void btnValidacion_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmValidacion());
        }

        private void mnuInicio_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            pnlBienvenida.Visible = true;
        }

        private void mnuConvenios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConvenios());
        }

        private void mnuEstudiantes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmEstudiantes());
        }

        private void mnuAsignaciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmAsignaciones());
        }

        private void mnuSeguimiento_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSeguimiento());
        }

        private void mnuReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReportes());
        }

        private void mnuValidacion_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmValidacion());
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del sistema?",
    "Confirmar salida",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
