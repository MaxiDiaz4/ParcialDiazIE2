using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParcialDiazIE2
{
    public partial class frmVentadeEquipos : Form
    {
        public frmVentadeEquipos()
        {
            InitializeComponent();
        }
        clsArchivoInsumos x = new clsArchivoInsumos();
        private void frmVentadeEquipos_Load(object sender, EventArgs e)
        {
            x.CargarRubros(cmbRubros);
            cmdConsultar.Enabled = false;
            cmdExportarDatos.Enabled = false;
            cmdImprimir.Enabled = false;
        }

        private void cmdConsultar_Click(object sender, EventArgs e)
        {
            x.ListarArticulos(dgvArticulos, cmbRubros.Text);

            lblCantidad.Text = x.CantArticulos.ToString();
            lblTotal.Text = x.TotalVStock.ToString("C");

            cmdExportarDatos.Enabled = true;
            cmdImprimir.Enabled = true;
        }

        private void cmdExportarDatos_Click(object sender, EventArgs e)
        {
            sfdGuarda.FileName = "ReporteArticulos_" + cmbRubros.Text + ".csv";
            sfdGuarda.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            sfdGuarda.Title = "Guardar reporte de artículos";

            if (sfdGuarda.ShowDialog() == DialogResult.OK)
            {
                x.ExportarRubro(cmbRubros.Text, sfdGuarda.FileName);
                MessageBox.Show("Archivo correctamente exportado", "Exportación");
            }


        }

        private void cmdImprimir_Click(object sender, EventArgs e)
        {
            prtVentana.Document = prtDocumento;

            if (prtVentana.ShowDialog() == DialogResult.OK)
            {
                prtDocumento.PrinterSettings = prtVentana.PrinterSettings;
                prtDocumento.Print();
                MessageBox.Show("Reporte correctamente impreso", "Impresión");
            }


        }

        private void prtDocumento_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            x.Imprimir(e, dgvArticulos, cmbRubros.Text);
        }

        private void cmbRubros_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRubros.Text != "")
            {
                cmdConsultar.Enabled = true;
            }
            else
            {
                cmdConsultar.Enabled = false;
            }
        }

        private void lblCantlabel_Click(object sender, EventArgs e)
        {

        }

        private void lblInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(" Analista de Sistemas\n" +
                            "Laboratorio de Programación 2\n" +
                            "IE2º Instancia Evaluativa\n" +
                            "Información del Alumno\n" +
                            "DNI:40205701 – Maximiliano Diaz");
        }
    }
}
