using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vinyl_deformation_analizer
{
    public partial class PROYECTO : Form
    {
        Data objData;
        public PROYECTO()
        {
            InitializeComponent();
        }

        public PROYECTO(Data objDataW)
        {
            InitializeComponent();
            objData = objDataW;
            this.TopMost = true;
            this.BringToFront();
            this.Focus();
        }

        private void btnCatalogo_Click(object sender, EventArgs e)
        {
            

            DialogResult result = MessageBox.Show(
             "Seleccionaste la opción CATALOGO, deseas continuar?",
             "Confirmation",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                objData.strProyecto = "CATALOGO";
                objData.projectChange();
                this.Close();
            }
            else
            {

            }
        }

        private void btnVenom_Click(object sender, EventArgs e)
        {
            

            DialogResult result = MessageBox.Show(
             "Seleccionaste la opción VENOM, deseas continuar?",
             "Confirmation",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                objData.strProyecto = "VENOM";
                objData.projectChange();
                this.Close();
            }
            else
            {
                
            }

            
        }

        private void PROYECTO_FormClosing(object sender, FormClosingEventArgs e)
        {
            objData.Enabled = true;
        }

        private void PROYECTO_FormClosed(object sender, FormClosedEventArgs e)
        {
            objData.Enabled = true;
        }
    }
}
