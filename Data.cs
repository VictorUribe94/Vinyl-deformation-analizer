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
    
    public partial class Data : Form
    {
        PROYECTO objProyecto = new PROYECTO();
        Form1 form1;
        public String machine, turno;
        String machineLink;
        public String strProyecto;
        bool coinTest;
        List<string> measureData;
        Clases.CPressSelection objPress = new Clases.CPressSelection();
        Clases.COrders objOrders = new Clases.COrders();
        DataTable dtMachines = new DataTable();

        public Data()
        {
            InitializeComponent();
            fillMaquinas();

        }

        public Data(List<String> data, Form1 objForm)
        {
            
            measureData = data;
            form1 = objForm;
            InitializeComponent();
            dtpProductionDate.Value = fecha();
            fillMaquinas();
            rbJ.Select();
            rbPass.Select();
            if (form1.turnoFijo == "J")
                rbJ.Select();
            else if (form1.turnoFijo == "K")
                rbK.Select();
            cmbPress.Select();
           foreach(String str in form1.listColor)
            {
                cmbColor.Items.Add(str);
            }
           if(form1.blRejectA || form1.blRejectB)
                rbReject.Select();
           else
                rbPass.Select();

            objProyecto = new PROYECTO(this);
            objProyecto.Activate();
            objProyecto.Show();
            this.Enabled = false;
        }

        private void fillMaquinas()
        {
            dtMachines = objPress.maquinas();
            if(dtMachines.Rows.Count > 0)
            {
                foreach(DataRow dr in dtMachines.Rows)
                {
                    cmbPress.Items.Add(dr["numero_maquina"]);
                }
            }
        }

        private DateTime fecha()
        {
            DateTime fechaActual = DateTime.Now;
            if (fechaActual.Hour < 6)
                fechaActual = fechaActual.AddDays(-1);
            else if(fechaActual.Hour == 6 && fechaActual.Minute <= 45)
                fechaActual = fechaActual.AddDays(-1);
            return fechaActual;
        }

        private void txtWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cmbPress_SelectedIndexChanged(object sender, EventArgs e)
        {
            machineLink = "";
            
            machine = cmbPress.SelectedItem.ToString();
            foreach(DataRow dr in dtMachines.Rows)
            {
                if (machine == dr["numero_maquina"])
                {
                    machineLink = dr["intMLDMachineKey"].ToString();
                    break;
                } 
                    
            }

            orders();
            colors();

        }

        private void colors()
        {
            List<String> colors = new List<String>();
            colors = objOrders.ColorOrder(machineLink, dtpProductionDate.Value, turno, txtNumOrder.Text);
                if (!cmbColor.Items.Contains(colors[0]) && colors[0] != "" && !form1.listColor.Contains(colors[0]))
                form1.listColor.Add(colors[0]);
            txtWeight.Text = colors[1];
            cmbColor.Text = colors[0];
                
            
        }

        private void orders()
        {
            txtNumOrder.Text = "";
            if (dtpProductionDate.Value.DayOfYear == DateTime.Now.DayOfYear)
            {
                DataTable dt = objOrders.runingOrder(machineLink, dtpProductionDate.Value);
                if (dt.Rows.Count > 0)
                    foreach (DataRow dr in dt.Rows)
                    {
                        txtNumOrder.Text = dr["bintSalesOrder"].ToString();
                        break;
                    }
            }
            else if (dtpProductionDate.Value.DayOfYear != DateTime.Now.DayOfYear && turno != "")
            {
                DataTable dt = objOrders.order(machineLink, dtpProductionDate.Value,turno);
                if (dt.Rows.Count > 0)
                    foreach (DataRow dr in dt.Rows)
                    {
                        txtNumOrder.Text = dr["bintSalesOrder"].ToString();
                        break;
                    }
            }
        }

        private void Data_FormClosing(object sender, FormClosingEventArgs e)
        {
            form1.Enabled = true;
        }

        private void Data_FormClosed(object sender, FormClosedEventArgs e)
        {
            form1.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            if(machine != "" && turno != "" && cmbColor.Text != "" && txtWeight.Text != "" && txtNumOrder.Text != "" && txtProyect.Text != "")
            {
                String strColorData = "";
                if ((cmbColor.Text).Length > 50)
                    strColorData = (cmbColor.Text).Substring(0, 50);
                else
                    strColorData = (cmbColor.Text);
                form1.turnoFijo = turno;
                Clases.CRegister objRegister = new Clases.CRegister();
                List<String> mData = new List<String>();
                mData.Add(machine);
                mData.Add(turno);
                mData.Add(dtpProductionDate.Value.ToString("yyyy-MM-dd"));
                mData.Add(coinTest.ToString());
                mData.Add(strColorData);
                mData.Add(txtWeight.Text.Split('.')[0]);
                mData.Add(txtNumOrder.Text);
                mData.Add(txtProyect.Text);
                mData.Add(form1.strMaximo);
                mData.Add(form1.strMinimo);
                mData.Add(form1.strMaximoB);
                mData.Add(form1.strMinimoB);
                mData.Add(form1.strAvg);
                mData.Add(form1.strAvgB);
                if (!cmbColor.Items.Contains(cmbColor.Text))
                    form1.listColor.Add(cmbColor.Text);
                if (objRegister.DataRegister(mData))
                {
                    form1.nuevo();
                    this.Close();
                }
                
            }
            else
            {
                MessageBox.Show("Favor de comletar los datos");
            }
            
        }

        private void rbPass_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPass.Checked)
                coinTest = true;
            else 
                coinTest = false;
        }

        private void rbJ_CheckedChanged(object sender, EventArgs e)
        {
            if (rbJ.Checked)
                turno = "J";
            else
                turno = "K";
            if (cmbPress.Text != "")
            {
                orders();
                colors();
            }
            
        }

        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txtNumOrder_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpProductionDate_ValueChanged(object sender, EventArgs e)
        {
            form1.fecha = dtpProductionDate.Value;
            if(dtpProductionDate.Value > fecha())
            {
                MessageBox.Show("Elija una fecha Valida la fecha de producción actual es " + fecha().ToString("dd-MM-yyyy"));
                dtpProductionDate.Value = fecha();
            }
            else
            {
                orders();
                colors();
            }
                
        }

        public void projectChange()
        {
            txtProyect.Text = strProyecto;
        }
    }
}
