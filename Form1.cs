using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.PerformanceData;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Vinyl_deformation_analizer
{
    public partial class Form1 : Form
    {

        Data objData = new Data();
        System.Windows.Forms.Timer loopArduino, loopDatos, loopSerialPorts;
        String strPuerto = "COM3";
        SerialPort puerto;
        bool arduinoConectado = false, bandMedicion = false, inicioConexion = false;
        String strIdioma = "Spanish";
        String strDatos, strSensorValue;
        public DateTime fecha = DateTime.Now;
        public String turnoFijo = "";
        public String strMaximo, strMinimo, strDelta, strAvg, strMaximoB, strMinimoB, strDeltaB, strAvgB;
        public List<String> listColor = new List<String>();
        String strDistancia, strSetPoint;
        double distanciaAjustada;
        Double sensorValue, oper1, oper2, oper3, oper4, oper5, oper6, distancia, bandDistancia, distanciaTruncate, band2Distancia;
        Double distanciaActual;
        Double setPoint = 27.88;
        Double resistencia = 150;
        Double distAjustadaFlag = 0;
        Double voltaje = 1.1;
        Double constSensor = 0, difAmp = 16, difDistan = 130;
        Double maximo, minimo, delta;
        Double duracionMedicion = 0;
        Double distOrigen = 0.85;
        string side = "A";
        List<Double> mediciones = new List<Double>();
        int contadorDatos = 0, estabilizacionDatos = 0;
        int counterRep = 0;
        public bool blRejectA = false;
        public bool blRejectB = false;

        private void timerDeformacion_Tick(object sender, EventArgs e)
        {
            //if (delta <= 1.3)
            double mayor = Convert.ToDouble(txtDelta.Text.Split(' ')[0]);
            if(txtMayorB.Text != "")
            if (mayor < Convert.ToDouble(txtMayorB.Text.Split(' ')[0]))
                mayor = Convert.ToDouble(txtMayorB.Text.Split(' ')[0]);
            if (mayor<1.3)
            {
                if (strIdioma == "Spanish")
                    lblResultado.Text = "Aceptable";
                else if (strIdioma == "English")
                    lblResultado.Text = "Acceptable";

                lblResultado.ForeColor = Color.ForestGreen;
                if(btnAB.Text == "B")
                    blRejectA = false;
                else
                    blRejectB = false;
            }
            // else if (delta > 1.3 && delta <= 1.5)
            else if (mayor > 1.4 && mayor <= 1.9)
            {
                if (strIdioma == "Spanish")
                    lblResultado.Text = "En el limite";
                else if (strIdioma == "English")
                    lblResultado.Text = "On limit";

                lblResultado.ForeColor = Color.Orange;
                if (btnAB.Text == "B")
                    blRejectA = false;
                else
                    blRejectB = false;
            }
            //else if (delta > 1.5)
            else if (mayor > 1.9)
                    {
                if (strIdioma == "Spanish")
                    lblResultado.Text = "No aceptable";
                else if (strIdioma == "English")
                    lblResultado.Text = "No acceptable";

                lblResultado.ForeColor = Color.Red;
                if (btnAB.Text == "B")
                    blRejectA = true;
                else
                    blRejectB = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'tCMXParosDataSet1.VINYL_records_deformation_reg' table. You can move, or remove it, as needed.
            refreshDataTable();
            // TODO: This line of code loads data into the 'tCMXParosDataSet.VINYL_records_deformation_reg' table. You can move, or remove it, as needed.
            this.vINYL_records_deformation_regTableAdapter.Fill(this.tCMXParosDataSet.VINYL_records_deformation_reg);


        }



        private void btnAB_Click(object sender, EventArgs e)
        {

            if(btnAB.Text == "A")
            {
                side = "A";
                btnAB.Text = "B";
            }
            else
            {
                side= "B";
                btnAB.Text = "A";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            nuevo();
        }

        public void nuevo()
        {
            refreshDataTable();
            btnAB.Text = "B";
            side = "A";
            txtMayorB.Text = "0 mm";
            txtMayor.Text = "0 mm";
            txtMenor.Text = "0 mm";
            txtMenorB.Text = "0 mm";
            txtDelta.Text = "0 mm";
            txtDeltaB.Text = "0 mm";
            txtAvg.Text = "0 mm";
            txtAvgB.Text = "0 mm";
        }

        private void refreshDataTable()
        {
            this.vINYL_records_deformation_regTableAdapter.Fill(this.tCMXParosDataSet1.VINYL_records_deformation_reg);
            dataGridView1.Refresh();
            int y = 0;
            foreach(DataGridViewRow row in dataGridView1.Rows)
            {
                DataGridViewRow dgr = dataGridView1.Rows[y];
                if (Convert.ToDouble(row.Cells[3].Value.ToString()) >= 2)
                    dgr.Cells[3].Style.BackColor = Color.Red;
                else if (Convert.ToDouble(row.Cells[3].Value.ToString()) < 1)
                    dgr.Cells[3].Style.BackColor = Color.LimeGreen;
                else
                    dgr.Cells[3].Style.BackColor = Color.Orange;
                y++;
            }
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            refreshDataTable();
            if (txtMayor.Text != "0 mm" && txtMayorB.Text != "0 mm" && txtDeltaB.Text != "")
            {
                btnStart.Select();
                List<String> dataMeasure = new List<String>();
                dataMeasure.Add(strMinimo);
                dataMeasure.Add(strMaximo);
                dataMeasure.Add(strDelta);
                dataMeasure.Add(strAvg);
                
                dataMeasure.Add(strMinimoB);
                dataMeasure.Add(strMaximoB);
                dataMeasure.Add(strDeltaB);
                dataMeasure.Add(strAvgB);
                objData = new Data(dataMeasure,this);
                objData.Activate();
                objData.Show();
                this.Enabled = false;
            }
            else
                MessageBox.Show("Favor de realizar ambas mediciones antes de guardar");
        }

        Settings FormSettings;

        private void timerDuracion_Tick(object sender, EventArgs e)
        {
            duracionMedicion++;
            lblTiempo.Text = TimeSpan.FromSeconds(duracionMedicion).ToString("c");
        }

        private void inglesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            strIdioma = "English";
            cambiarIdioma();
        }

        private void cambiarValoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSettings = new Settings(strIdioma, Convert.ToString(voltaje), Convert.ToString(resistencia), this);
            FormSettings.Show();
            this.Enabled = false;
            FormSettings.Owner = this;
            FormSettings.FormClosed += FormSettings_FormClosed;
        }

        private void FormSettings_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Enabled = true;
        }

        private void españolToolStripMenuItem_Click(object sender, EventArgs e)
        {
            strIdioma = "Spanish";
            cambiarIdioma();
        }

        private void cambiarIdioma()
        {
            if(strIdioma == "Spanish")
            {
                this.Text = "Analizador de deformación";
                configuraciónToolStripMenuItem.Text = "Configuración";
                idiomaToolStripMenuItem.Text = "Idioma";
                valoresToolStripMenuItem.Text = "Valores";
                españolToolStripMenuItem.Text = "Español";
                españolToolStripMenuItem.Font = new Font(españolToolStripMenuItem.Font, FontStyle.Bold);
                inglesToolStripMenuItem.Text = "Ingles";
                inglesToolStripMenuItem.Font = new Font(inglesToolStripMenuItem.Font, FontStyle.Regular);
                cambiarValoresToolStripMenuItem.Text = "Cambiar valores";
                lblActual.Text = "Medición actual";
                lblAjustada.Text = "Medición Ajustada";
                lblMayor.Text = "Maximo";
                lblMenor.Text = "Minimo";
                btnSet.Text = "Poner a 0";
                btnSave.Text = "Guardar";
                if (btnStart.Text == "Comenzar medición" || btnStart.Text == "Start measurement")
                    btnStart.Text = "Comenzar medición";
                else if (btnStart.Text == "Detener medición" || btnStart.Text == "Stop measurement")
                    btnStart.Text = "Detener medición";
                lblPuerto.Text = "Seleccione el puerto de arduino";
                btnConectar.Text = "Conectar";
                lblGraficando.Text = "Graficando...";
                lblTiempoText.Text = "Tiempo de medición:";
                lblDeformacion.Text = "Deformación";
                if (lblResultado.Text == "Aceptable" || lblResultado.Text == "Acceptable")
                    lblResultado.Text = "Aceptable";
                else if (lblResultado.Text == "En el limite" || lblResultado.Text == "On limit")
                    lblResultado.Text = "En el limite";
                else if (lblResultado.Text == "No aceptable" || lblResultado.Text == "No acceptable")
                    lblResultado.Text = "No aceptable";
                lblVariacion.Text = "Exactitud";
                lblRep.Text = "Repetibilidad";
                lblAvg.Text = "Promedio";
                lblEspesor.Text = "Espesor";
                chartDeformacion.Series[0].LegendText = "Deformación (mm)";
                chartDeformacion.ChartAreas[0].AxisX.Title = "Tiempo";
                chartDeformacion.ChartAreas[0].AxisY.Title = "Deformación";
            }
            else if(strIdioma == "English")
            {
                this.Text = "Deformation analizer";
                configuraciónToolStripMenuItem.Text = "Settings";
                idiomaToolStripMenuItem.Text = "Language";
                valoresToolStripMenuItem.Text = "Values";
                españolToolStripMenuItem.Text = "Spanish";
                españolToolStripMenuItem.Font = new Font(españolToolStripMenuItem.Font, FontStyle.Regular);
                inglesToolStripMenuItem.Text = "English";
                inglesToolStripMenuItem.Font = new Font(inglesToolStripMenuItem.Font, FontStyle.Bold);
                cambiarValoresToolStripMenuItem.Text = "Change values";
                lblActual.Text = "Actual measurement";
                lblAjustada.Text = "Adjusted measurement";
                lblMayor.Text = "Maximum";
                lblMenor.Text = "Minimum";
                btnSet.Text = "Set 0 point";
                btnSave.Text = "Save";
                if (btnStart.Text == "Comenzar medición" || btnStart.Text == "Start measurement")
                    btnStart.Text = "Start measurement";
                else if (btnStart.Text == "Detener medición" || btnStart.Text == "Stop measurement")
                    btnStart.Text = "Stop measurement";
                lblPuerto.Text = "Select the arduino port";
                btnConectar.Text = "Connect";
                lblGraficando.Text = "Graphing...";
                lblTiempoText.Text = "Measurement time:";
                lblDeformacion.Text = "Deformation";
                if (lblResultado.Text == "Aceptable" || lblResultado.Text == "Acceptable")
                    lblResultado.Text = "Acceptable";
                else if (lblResultado.Text == "En el limite" || lblResultado.Text == "On limit")
                    lblResultado.Text = "On limit";
                else if (lblResultado.Text == "No aceptable" || lblResultado.Text == "No acceptable")
                    lblResultado.Text = "No acceptable";
                lblVariacion.Text = "Accuracy";
                lblRep.Text = "Repeatability";
                lblAvg.Text = "Average";
                lblEspesor.Text = "Thickness";
                chartDeformacion.Series[0].LegendText = "Deformation (mm)";
                chartDeformacion.ChartAreas[0].AxisX.Title = "Time";
                chartDeformacion.ChartAreas[0].AxisY.Title = "Deformation";
            }
            
        }

        private void timerDatos_Tick(object sender, EventArgs e)
        {
            estabilizacionDatos++;
        }

        private void timerMedicion_Tick(object sender, EventArgs e)
        {
            
            bandDistancia = (distancia - setPoint) * (-1);

            band2Distancia = bandDistancia * 100;
            distanciaTruncate = Math.Truncate(band2Distancia);
            distanciaActual = (distanciaTruncate / 100);

            strDistancia = Convert.ToString(distanciaActual);
            txtActual.Text = strDistancia + " mm";
            txtAjustada.Text = distanciaAjustada.ToString() + " mm";


            if (!puerto.IsOpen)
            {
                conectarArduino();
            }
        }

        private void cmbPuerto_DropDown(object sender, EventArgs e)
        {
            refreshSerial.Stop();
        }

        public Form1()
        {
            InitializeComponent();
            cambiarIdioma();
            puerto = new SerialPort(strPuerto);
            puerto.BaudRate = 9600;
            puerto.Parity = Parity.None;
            puerto.StopBits = StopBits.One;
            puerto.DataBits = 8;
            constSensor = difAmp / difDistan;
            timerMedicion.Interval = 100;
            detectarArduino();
           
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            setPoint = distancia;
            strSetPoint = Convert.ToString(setPoint);
        }

        private void timerStart_Tick(object sender, EventArgs e)
        {

            distAjustadaFlag = Math.Round((distanciaActual - (Convert.ToDouble(nUDEsp.Value.ToString()) - distOrigen)), 2);

            if (distanciaAjustada == null)
                distanciaAjustada = distAjustadaFlag;
            if (distAjustadaFlag > distanciaAjustada + .03 && distAjustadaFlag < distanciaAjustada + .08 || distAjustadaFlag < distanciaAjustada - .03 && distAjustadaFlag > distanciaAjustada - .08)
            {
                counterRep = counterRep + 1;
            }
            else if (counterRep > 0 && distanciaAjustada == distAjustadaFlag)
            {
                counterRep = 0;
                distanciaAjustada = distAjustadaFlag;
            }
            else if (counterRep > 1)
            {
                counterRep = 0;
                distanciaAjustada = distAjustadaFlag;
            }
            else
                distanciaAjustada = distAjustadaFlag;

            if (!bandMedicion)
            {
                bandMedicion = true;
                maximo = distanciaAjustada;
                minimo = distanciaAjustada;
               // txtMayor.Text = "0 mm";
               // txtMenor.Text = "0 mm";
            } 
            if(distanciaAjustada > maximo)
            {
                maximo = distanciaAjustada;
            }
            if(distanciaAjustada < minimo)
            {
                minimo = distanciaAjustada;
            }
            delta = maximo - minimo;

            
            if (side == "A")
            {
                strMaximo = maximo.ToString();
                strMinimo = minimo.ToString();
                strDelta = Convert.ToString(delta);
                txtMayor.Text = strMaximo + " mm";
                txtMenor.Text = strMinimo + " mm";
                txtDelta.Text = strDelta + " mm";
            }
            else
            {
                strMaximoB = maximo.ToString();
                strMinimoB = minimo.ToString();
                strDeltaB = Convert.ToString(delta);
                txtMayorB.Text = strMaximoB + " mm";
                txtMenorB.Text = strMinimoB + " mm";
                txtDeltaB.Text = strDeltaB + " mm";
            }   
            

            mediciones.Add(distanciaAjustada);
            contadorDatos++;
            Double promedio = 0;
            foreach(Double dbl in mediciones)
            {
                promedio += dbl;
            }
            promedio = promedio / mediciones.Count;
            promedio = promedio * 100;
            promedio = Math.Truncate(promedio);
            promedio = promedio / 100;
            if(side == "A")
            {
                txtAvg.Text = Convert.ToString(promedio);
                strAvg = Convert.ToString(promedio);
            }
            else
            {
                txtAvgB.Text = Convert.ToString(promedio);
                strAvgB = Convert.ToString(promedio);
            }
            graficarValores(mediciones);
        }

        public void graficarValores(List<Double> mediciones)
        {
            if(mediciones.Count >= 20)
            {
                int datosMostrados = 0, i = 1;
                datosMostrados = mediciones.Count - 20;
                lblGraficando.Visible = false;
                prgB.Visible = false;
                chartDeformacion.Visible = true;
                chartDeformacion.ChartAreas[0].AxisY.Maximum = maximo + 1;
                chartDeformacion.ChartAreas[0].AxisX.Maximum = mediciones.Count;
                foreach (Series serie in chartDeformacion.Series)
                {
                    serie.Points.Clear();
                    foreach (Double dbl in mediciones)
                    { 
                        if (i >= datosMostrados+1)
                        {
                            serie.Points.AddXY(i, dbl);
                        }
                        i++;
                    }

                }
                
            }
            else
            {
                prgB.Increment(5);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if(strIdioma == "Spanish")
            {
                if (btnStart.Text == "Comenzar medición")
                {
                    btnSave.Enabled = false;
                    timerDeformacion.Start();
                    lblDeformacion.Visible = true;
                    lblResultado.Visible = true;
                    timerStart.Start();
                    duracionMedicion = 0;
                    timerDuracion.Start();
                    lblTiempoText.Visible = true;
                    lblTiempo.Visible = true;
                    timerMedicion.Interval = 30;
                    btnStart.Text = "Detener medición";
                    lblGraficando.Visible = true;
                    prgB.Value = 0;
                    prgB.Visible = true;
                    contadorDatos = 0;
                    mediciones.Clear();
                    chartDeformacion.Visible = false;
                    chartDeformacion.Series.Clear();
                    chartDeformacion.Series.Add("Deformacion (mm)");
                    chartDeformacion.Series[0].ChartType = SeriesChartType.Line;
                    chartDeformacion.Series[0].YValueType = ChartValueType.Double;
                    chartDeformacion.ChartAreas[0].AxisX.Maximum = 30;
                    chartDeformacion.ChartAreas[0].AxisY.Maximum = maximo + 1;
                    chartDeformacion.ChartAreas[0].AxisX.Title = "Tiempo";
                    chartDeformacion.ChartAreas[0].AxisY.Title = "Deformación";
                }
                else if (btnStart.Text == "Detener medición")
                {
                    btnSave.Enabled = true;
                    timerDeformacion.Stop();
                    timerDuracion.Stop();
                    timerMedicion.Interval = 100;
                    bandMedicion = false;
                    timerStart.Stop();
                    btnStart.Text = "Comenzar medición";
                    lblGraficando.Visible = false;
                    prgB.Visible = false;
                    if(btnAB.Text == "B")
                    {
                        strMinimo = "0";
                        strMaximo = (Math.Round(maximo - minimo, 2)).ToString();
                        strAvg = (Convert.ToDouble(strAvg) - minimo).ToString();
                        txtMenor.Text = "0 mm";
                        txtMayor.Text = strMaximo + " mm";
                        txtAvg.Text = strAvg + " mm";
                        decimal val = nUDEsp.Value + Convert.ToDecimal(minimo);
                        maximo = Math.Round(maximo -minimo,2);
                        minimo = 0;
                        if(nUDEsp.Value+val>=0 )
                        nUDEsp.Value = val ;
                        else
                        {
                            nuevo();
                            MessageBox.Show("Error al tomar medición, Repita medición");
                        }
                    }

                }
            }
            else if(strIdioma == "English")
            {
                if (btnStart.Text == "Start measurement")
                {
                    btnSave.Enabled = false;
                    timerDeformacion.Start();
                    lblDeformacion.Visible = true;
                    lblResultado.Visible = true;
                    duracionMedicion = 0;
                    timerDuracion.Start();
                    lblTiempoText.Visible = true;
                    lblTiempo.Visible = true;
                    timerMedicion.Interval = 30;
                    timerStart.Start();
                    btnStart.Text = "Stop measurement";
                    lblGraficando.Visible = true;
                    prgB.Value = 0;
                    prgB.Visible = true;
                    contadorDatos = 0;
                    mediciones.Clear();
                    chartDeformacion.Visible = false;
                    chartDeformacion.Series.Clear();
                    chartDeformacion.Series.Add("Deformation (mm)");
                    chartDeformacion.Series[0].ChartType = SeriesChartType.Line;
                    chartDeformacion.Series[0].YValueType = ChartValueType.Double;
                    chartDeformacion.ChartAreas[0].AxisX.Maximum = 30;
                    chartDeformacion.ChartAreas[0].AxisY.Maximum = maximo + 1;
                    chartDeformacion.ChartAreas[0].AxisX.Title = "Time";
                    chartDeformacion.ChartAreas[0].AxisY.Title = "Deformation";
                }
                else if (btnStart.Text == "Stop measurement")
                {
                    btnSave.Enabled = true;
                    timerDeformacion.Stop();
                    timerDuracion.Stop();
                    timerMedicion.Interval = 100;
                    bandMedicion = false;
                    timerStart.Stop();
                    btnStart.Text = "Start measurement";
                    lblGraficando.Visible = false;
                    prgB.Visible = false;
                    if (btnAB.Text == "B")
                    {

                        txtMenor.Text = "0";
                        txtMayor.Text = (maximo - minimo).ToString();
                        txtAvg.Text = (Convert.ToDouble(strAvg) - minimo).ToString();
                        txtDelta.Text = (delta - minimo).ToString();
                        decimal val = nUDEsp.Value + Convert.ToDecimal(minimo);
                        nUDEsp.Value = val;
                    }
                }
                
            }
            if ((btnStart.Text == "Detener medición" || btnStart.Text == "Stop measurement") && btnAB.Enabled == true)
                    btnAB.Enabled = false;
              
            else if (btnStart.Text == "Comenzar medición" || btnStart.Text == "Start measurement") 
            {
                if (btnAB.Enabled == false)
                    btnAB.Enabled = true;
                if (side == "A")
                {
                    side = "B";
                    btnAB.Text = "A";
                }
                else if (side == "B")
                {
                    side = "A";
                    btnAB.Text = "B";
                }
            }
                

        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            if(cmbPuerto.Text != "")
            {
                strPuerto = cmbPuerto.Text;
                puerto = new SerialPort(strPuerto);
                puerto.BaudRate = 9600;
                puerto.Parity = Parity.None;
                puerto.StopBits = StopBits.One;
                puerto.DataBits = 8;
                conectarArduino();
            }
            else
            {
                if(strIdioma == "Spanish")
                    MessageBox.Show("Seleccione un puerto!");
                else if(strIdioma == "English")
                    MessageBox.Show("Select a port!");
            }
        }

        public void mostrarConexion()
        {
            lblPuerto.Visible = true;
            cmbPuerto.Visible = true;
            btnConectar.Visible = true;
            lblActual.Visible = false;
            lblAjustada.Visible = false;
            lblMayor.Visible = false;
            lblMenor.Visible = false;
            lblDelta.Visible = false;
            txtActual.Visible = false;
            txtAjustada.Visible = false;
            txtMayor.Visible = false;
            txtMenor.Visible = false;
            txtDelta.Visible = false;
            btnSet.Visible = false;
            btnStart.Visible = false;
            bandMedicion = false;
            lblGraficando.Visible = false;
            prgB.Visible = false;
            chartDeformacion.Visible = false;

            refreshSerial.Start();
            timerMedicion.Stop();
            timerStart.Stop();
        }

        public void ocultarConexion()
        {
            lblPuerto.Visible = false;
            cmbPuerto.Visible = false;
            btnConectar.Visible = false;
            lblActual.Visible = true;
            lblAjustada.Visible = true;
            lblMayor.Visible = true;
            lblMenor.Visible = true;
            lblDelta.Visible = true;
            txtActual.Visible = true;
            txtAjustada.Visible = true;
            txtMayor.Visible = true;
            txtMenor.Visible = true;
            txtDelta.Visible = true;
            btnSet.Visible = true;
            btnStart.Visible = true;
            lblGraficando.Visible = false;
            prgB.Visible = false;
            chartDeformacion.Visible = false;

            refreshSerial.Stop();
            timerMedicion.Start();
        }

        public void conectarArduino()
        {
            if (!puerto.IsOpen)
            {
                try
                {
                    puerto.Open();
                    puerto.DataReceived += Puerto_DataReceived;
                    if (!inicioConexion)
                    {
                        estabilizacionDatos = 0;
                        timerDatos.Start();
                        inicioConexion = true;
                    }
                    arduinoConectado = true;
                    refreshSerial.Stop();
                    timerMedicion.Start();
                    ocultarConexion();
                }
                catch (Exception error)
                {
                    arduinoConectado = false;
                    refreshSerial.Start();
                    timerMedicion.Stop();
                    rellenarCmbSerial();
                    if(strIdioma == "Spanish")
                        MessageBox.Show("No se pudo establecer la conexion, seleccione el puerto correcto y vuelva a intentar!");
                    else if(strIdioma == "English")
                        MessageBox.Show("Connection can not be established, select the correct port and try again!");
                    mostrarConexion();

                }
            }
        }

        private void Puerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                strDatos = puerto.ReadLine();
                string[] substrings = strDatos.Split('/');
                if (estabilizacionDatos > 3)     
                {
                    timerDatos.Stop();
                    if (substrings.Length >= 2 && substrings[0] == "~")
                    {
                        strSensorValue = substrings[1];
                        sensorValue = Convert.ToInt16(strSensorValue);
                        if (sensorValue > 0)
                        {
                            oper1 = sensorValue / 1023;
                            oper2 = oper1 * voltaje;
                            oper3 = oper2 / resistencia;
                            oper4 = oper3 * 1000;
                            oper5 = oper4 - 4;
                            oper6 = oper5 / constSensor;
                            distancia = oper6 + 20;
                            /*bandDistancia = distancia * 10;
                            band2Distancia = Math.Truncate(bandDistancia);
                            distanciaTruncate = band2Distancia / 10;*/
                        }
                    }
                    else
                    {
                        puerto.Close();
                        if(strIdioma == "Spanish")
                            MessageBox.Show("Error con los datos recibidos, revisar puerto!\nPuerto actual: " + strPuerto + "\nUsar un puerto diferente!");
                        else if(strIdioma == "English")
                            MessageBox.Show("Error with data received, check port!\nActual port: " + strPuerto + "\nUse a different port!");
                        mostrarConexion();
                    }
                }
            }
            catch (Exception error)
            {
                puerto.Close();
                inicioConexion = false;
                if(strIdioma == "Spanish")
                    MessageBox.Show("Error con los datos recibidos" + "\nError:" + error.ToString());
                else if(strIdioma == "English")
                    MessageBox.Show("Error with data received" + "\nError:" + error.ToString());
                conectarArduino();
            }
        }

        private void refreshSerial_Tick(object sender, EventArgs e)
        {
            rellenarCmbSerial();
        }

        public void detectarArduino()
        {
            bool flag = false;
            String[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                if (port != "COM1" && port != "COM0" && port != "COM2")
                {
                    strPuerto = port;
                    flag = true;
                    break;
                }
            }
            if (!puerto.IsOpen)
            {
                if (!flag && cmbPuerto.Text != "")
                    strPuerto = cmbPuerto.Text;
                if (strPuerto != "")
                {
                    puerto = new SerialPort(strPuerto);
                    puerto.BaudRate = 9600;
                    puerto.Parity = Parity.None;
                    puerto.StopBits = StopBits.One;
                    puerto.DataBits = 8;
                    conectarArduino();
                }
                if (puerto.IsOpen)
                {
                    ocultarConexion();
                }

            }
        }
        public void rellenarCmbSerial()
        {
            cmbPuerto.Items.Clear();
            String[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                cmbPuerto.Items.Add(port);
            }
        }

        public void cambiarValoresRyV(String voltaje, String resistencia)
        {
            this.voltaje = Convert.ToDouble(voltaje);
            this.resistencia = Convert.ToDouble(resistencia);
        }
    }
}
