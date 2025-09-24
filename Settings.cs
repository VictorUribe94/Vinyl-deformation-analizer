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
    public partial class Settings : Form
    {
        String strIdioma, voltaje, resistencia, caption, message;
        Form1 frmPrincipal;
        public Settings()
        {
            InitializeComponent();
        }

        public Settings(String strIdioma, String voltaje, String resistencia, Form1 frmPrincipal)
        {
            InitializeComponent();
            this.strIdioma = strIdioma;
            this.voltaje = voltaje;
            this.resistencia = resistencia;
            this.frmPrincipal = frmPrincipal;
            seleccionarIdioma();
            completarDatos();
        }

        public void completarDatos()
        {
            txtResist.Text = resistencia;
            txtVolt.Text = voltaje;
        }

        private void txtVolt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtResist_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        public void seleccionarIdioma()
        {
            if (strIdioma == "Spanish")
            {
                this.Text = "Configuración";
                lblVoltage.Text = "Voltaje";
                lblResist.Text = "Resistencia (Ohms)";
                btnConfig.Text = "Cambiar configuración";
                caption = "Cambio de valores!";
            }
            else if(strIdioma == "English")
            {
                this.Text = "Settings";
                lblVoltage.Text = "Voltage";
                lblResist.Text = "Resistance (Ohms)";
                btnConfig.Text = "Change settings";
                caption = "Values changed!"; 
            }
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            if(strIdioma == "Spanish")
            {
                if (btnConfig.Text == "Cambiar configuración")
                {
                    txtVolt.Enabled = true;
                    txtResist.Enabled = true;
                    btnConfig.Text = "Guardar Configuración";
                }
                else if (btnConfig.Text == "Guardar Configuración")
                {
                    if(txtVolt.Text != "" && txtResist.Text != "")
                    {
                        DialogResult result;
                        message = "Esta seguro que desea cambiar los valores a:\nVoltaje = " + txtVolt.Text + " V\nResistencia = " + txtResist.Text + "Ohms";
                        MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                        result = MessageBox.Show(message, caption, buttons);

                        if(result == DialogResult.Yes)
                        {
                            txtVolt.Enabled = false;
                            txtResist.Enabled = false;
                            voltaje = txtVolt.Text;
                            resistencia = txtResist.Text;
                            frmPrincipal.cambiarValoresRyV(voltaje, resistencia);
                            btnConfig.Text = "Cambiar Configuración";
                        } 
                    }
                    
                }
            }
            else if(strIdioma == "English")
            {
                if (btnConfig.Text == "Change settings")
                {
                    txtVolt.Enabled = true;
                    txtResist.Enabled = true;
                    btnConfig.Text = "Save settings";
                }
                else if (btnConfig.Text == "Save settings")
                {
                    if (txtVolt.Text != "" && txtResist.Text != "")
                    {
                        DialogResult result;
                        message = "Are you sure that you want to change the values to:\nVoltage = " + txtVolt.Text + " V\nResistance = " + txtResist.Text + "Ohms";
                        MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                        result = MessageBox.Show(message, caption, buttons);

                        if (result == DialogResult.Yes)
                        {
                            txtVolt.Enabled = false;
                            txtResist.Enabled = false;
                            voltaje = txtVolt.Text;
                            resistencia = txtResist.Text;
                            frmPrincipal.cambiarValoresRyV(voltaje, resistencia);
                            btnConfig.Text = "Change settings";
                        }
                    }
                        
                }
            }
            
        }
    }
}
