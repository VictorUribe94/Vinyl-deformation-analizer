namespace Vinyl_deformation_analizer
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.cmbPuerto = new System.Windows.Forms.ComboBox();
            this.lblPuerto = new System.Windows.Forms.Label();
            this.btnConectar = new System.Windows.Forms.Button();
            this.txtActual = new System.Windows.Forms.TextBox();
            this.txtMayor = new System.Windows.Forms.TextBox();
            this.txtMenor = new System.Windows.Forms.TextBox();
            this.btnSet = new System.Windows.Forms.Button();
            this.lblMenor = new System.Windows.Forms.Label();
            this.lblMayor = new System.Windows.Forms.Label();
            this.lblActual = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.refreshSerial = new System.Windows.Forms.Timer(this.components);
            this.timerStart = new System.Windows.Forms.Timer(this.components);
            this.timerMedicion = new System.Windows.Forms.Timer(this.components);
            this.lblDelta = new System.Windows.Forms.Label();
            this.txtDelta = new System.Windows.Forms.TextBox();
            this.chartDeformacion = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.prgB = new System.Windows.Forms.ProgressBar();
            this.lblGraficando = new System.Windows.Forms.Label();
            this.timerDatos = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.configuraciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.idiomaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.españolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inglesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.valoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarValoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerDuracion = new System.Windows.Forms.Timer(this.components);
            this.lblTiempo = new System.Windows.Forms.Label();
            this.lblTiempoText = new System.Windows.Forms.Label();
            this.lblDeformacion = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblVariacion = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblRepVal = new System.Windows.Forms.Label();
            this.lblRep = new System.Windows.Forms.Label();
            this.timerDeformacion = new System.Windows.Forms.Timer(this.components);
            this.lblAvg = new System.Windows.Forms.Label();
            this.txtAvg = new System.Windows.Forms.TextBox();
            this.lblEspesor = new System.Windows.Forms.Label();
            this.nUDEsp = new System.Windows.Forms.NumericUpDown();
            this.lblAjustada = new System.Windows.Forms.Label();
            this.txtAjustada = new System.Windows.Forms.TextBox();
            this.btnAB = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAvgB = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDeltaB = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMenorB = new System.Windows.Forms.TextBox();
            this.txtMayorB = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pRENSADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hORADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mATERIALDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deformaciónDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pROYECTODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tURNODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mAXADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mAXBDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aVGADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aVGBDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fECHAREGISTRODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sALESORDERDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mUESTRADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vINYLrecordsdeformationregBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tCMXParosDataSet1 = new Vinyl_deformation_analizer.TCMXParosDataSet();
            this.tCMXParosDataSet = new Vinyl_deformation_analizer.TCMXParosDataSet();
            this.vINYL_records_deformation_regTableAdapter = new Vinyl_deformation_analizer.TCMXParosDataSetTableAdapters.VINYL_records_deformation_regTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.chartDeformacion)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDEsp)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vINYLrecordsdeformationregBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tCMXParosDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tCMXParosDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbPuerto
            // 
            this.cmbPuerto.FormattingEnabled = true;
            this.cmbPuerto.Location = new System.Drawing.Point(22, 313);
            this.cmbPuerto.Name = "cmbPuerto";
            this.cmbPuerto.Size = new System.Drawing.Size(121, 21);
            this.cmbPuerto.TabIndex = 0;
            this.cmbPuerto.DropDown += new System.EventHandler(this.cmbPuerto_DropDown);
            // 
            // lblPuerto
            // 
            this.lblPuerto.AutoSize = true;
            this.lblPuerto.Location = new System.Drawing.Point(19, 288);
            this.lblPuerto.Name = "lblPuerto";
            this.lblPuerto.Size = new System.Drawing.Size(151, 13);
            this.lblPuerto.TabIndex = 1;
            this.lblPuerto.Text = "Seleccion el puerto de arduino";
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(183, 311);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(75, 23);
            this.btnConectar.TabIndex = 2;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // txtActual
            // 
            this.txtActual.Enabled = false;
            this.txtActual.Location = new System.Drawing.Point(22, 40);
            this.txtActual.Name = "txtActual";
            this.txtActual.Size = new System.Drawing.Size(100, 20);
            this.txtActual.TabIndex = 3;
            // 
            // txtMayor
            // 
            this.txtMayor.Enabled = false;
            this.txtMayor.Location = new System.Drawing.Point(13, 32);
            this.txtMayor.Name = "txtMayor";
            this.txtMayor.Size = new System.Drawing.Size(100, 20);
            this.txtMayor.TabIndex = 4;
            // 
            // txtMenor
            // 
            this.txtMenor.Enabled = false;
            this.txtMenor.Location = new System.Drawing.Point(13, 82);
            this.txtMenor.Name = "txtMenor";
            this.txtMenor.Size = new System.Drawing.Size(100, 20);
            this.txtMenor.TabIndex = 5;
            // 
            // btnSet
            // 
            this.btnSet.Location = new System.Drawing.Point(141, 33);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(75, 23);
            this.btnSet.TabIndex = 6;
            this.btnSet.Text = "Set 0 point";
            this.btnSet.UseVisualStyleBackColor = true;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // lblMenor
            // 
            this.lblMenor.AutoSize = true;
            this.lblMenor.Location = new System.Drawing.Point(10, 66);
            this.lblMenor.Name = "lblMenor";
            this.lblMenor.Size = new System.Drawing.Size(40, 13);
            this.lblMenor.TabIndex = 7;
            this.lblMenor.Text = "Minimo";
            // 
            // lblMayor
            // 
            this.lblMayor.AutoSize = true;
            this.lblMayor.Location = new System.Drawing.Point(10, 16);
            this.lblMayor.Name = "lblMayor";
            this.lblMayor.Size = new System.Drawing.Size(43, 13);
            this.lblMayor.TabIndex = 8;
            this.lblMayor.Text = "Maximo";
            // 
            // lblActual
            // 
            this.lblActual.AutoSize = true;
            this.lblActual.Location = new System.Drawing.Point(19, 24);
            this.lblActual.Name = "lblActual";
            this.lblActual.Size = new System.Drawing.Size(82, 13);
            this.lblActual.TabIndex = 9;
            this.lblActual.Text = "Medición actual";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(141, 66);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(134, 23);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Comenzar medición";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // refreshSerial
            // 
            this.refreshSerial.Interval = 1000;
            this.refreshSerial.Tick += new System.EventHandler(this.refreshSerial_Tick);
            // 
            // timerStart
            // 
            this.timerStart.Interval = 30;
            this.timerStart.Tick += new System.EventHandler(this.timerStart_Tick);
            // 
            // timerMedicion
            // 
            this.timerMedicion.Interval = 30;
            this.timerMedicion.Tick += new System.EventHandler(this.timerMedicion_Tick);
            // 
            // lblDelta
            // 
            this.lblDelta.AutoSize = true;
            this.lblDelta.Location = new System.Drawing.Point(129, 66);
            this.lblDelta.Name = "lblDelta";
            this.lblDelta.Size = new System.Drawing.Size(32, 13);
            this.lblDelta.TabIndex = 12;
            this.lblDelta.Text = "Delta";
            // 
            // txtDelta
            // 
            this.txtDelta.Enabled = false;
            this.txtDelta.Location = new System.Drawing.Point(132, 82);
            this.txtDelta.Name = "txtDelta";
            this.txtDelta.Size = new System.Drawing.Size(100, 20);
            this.txtDelta.TabIndex = 11;
            // 
            // chartDeformacion
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDeformacion.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDeformacion.Legends.Add(legend1);
            this.chartDeformacion.Location = new System.Drawing.Point(9, 255);
            this.chartDeformacion.Name = "chartDeformacion";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Deformacion";
            this.chartDeformacion.Series.Add(series1);
            this.chartDeformacion.Size = new System.Drawing.Size(1293, 294);
            this.chartDeformacion.TabIndex = 13;
            this.chartDeformacion.Text = "Deformación";
            this.chartDeformacion.Visible = false;
            // 
            // prgB
            // 
            this.prgB.Location = new System.Drawing.Point(226, 391);
            this.prgB.Name = "prgB";
            this.prgB.Size = new System.Drawing.Size(188, 16);
            this.prgB.TabIndex = 14;
            this.prgB.Visible = false;
            // 
            // lblGraficando
            // 
            this.lblGraficando.AutoSize = true;
            this.lblGraficando.Location = new System.Drawing.Point(223, 369);
            this.lblGraficando.Name = "lblGraficando";
            this.lblGraficando.Size = new System.Drawing.Size(68, 13);
            this.lblGraficando.TabIndex = 15;
            this.lblGraficando.Text = "Graficando...";
            this.lblGraficando.Visible = false;
            // 
            // timerDatos
            // 
            this.timerDatos.Interval = 1000;
            this.timerDatos.Tick += new System.EventHandler(this.timerDatos_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuraciónToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1334, 24);
            this.menuStrip1.TabIndex = 16;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // configuraciónToolStripMenuItem
            // 
            this.configuraciónToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.idiomaToolStripMenuItem,
            this.valoresToolStripMenuItem});
            this.configuraciónToolStripMenuItem.Name = "configuraciónToolStripMenuItem";
            this.configuraciónToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.configuraciónToolStripMenuItem.Text = "Configuración";
            // 
            // idiomaToolStripMenuItem
            // 
            this.idiomaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.españolToolStripMenuItem,
            this.inglesToolStripMenuItem});
            this.idiomaToolStripMenuItem.Name = "idiomaToolStripMenuItem";
            this.idiomaToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
            this.idiomaToolStripMenuItem.Text = "Idioma";
            // 
            // españolToolStripMenuItem
            // 
            this.españolToolStripMenuItem.Name = "españolToolStripMenuItem";
            this.españolToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.españolToolStripMenuItem.Text = "Español";
            this.españolToolStripMenuItem.Click += new System.EventHandler(this.españolToolStripMenuItem_Click);
            // 
            // inglesToolStripMenuItem
            // 
            this.inglesToolStripMenuItem.Name = "inglesToolStripMenuItem";
            this.inglesToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.inglesToolStripMenuItem.Text = "Ingles";
            this.inglesToolStripMenuItem.Click += new System.EventHandler(this.inglesToolStripMenuItem_Click);
            // 
            // valoresToolStripMenuItem
            // 
            this.valoresToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cambiarValoresToolStripMenuItem});
            this.valoresToolStripMenuItem.Name = "valoresToolStripMenuItem";
            this.valoresToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
            this.valoresToolStripMenuItem.Text = "Valores";
            // 
            // cambiarValoresToolStripMenuItem
            // 
            this.cambiarValoresToolStripMenuItem.Name = "cambiarValoresToolStripMenuItem";
            this.cambiarValoresToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.cambiarValoresToolStripMenuItem.Text = "Cambiar valores";
            this.cambiarValoresToolStripMenuItem.Click += new System.EventHandler(this.cambiarValoresToolStripMenuItem_Click);
            // 
            // timerDuracion
            // 
            this.timerDuracion.Interval = 1000;
            this.timerDuracion.Tick += new System.EventHandler(this.timerDuracion_Tick);
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(1256, 204);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(34, 13);
            this.lblTiempo.TabIndex = 17;
            this.lblTiempo.Text = "00:00";
            this.lblTiempo.Visible = false;
            // 
            // lblTiempoText
            // 
            this.lblTiempoText.AutoSize = true;
            this.lblTiempoText.Location = new System.Drawing.Point(1148, 204);
            this.lblTiempoText.Name = "lblTiempoText";
            this.lblTiempoText.Size = new System.Drawing.Size(105, 13);
            this.lblTiempoText.TabIndex = 18;
            this.lblTiempoText.Text = "Tiempo de medición:";
            this.lblTiempoText.Visible = false;
            // 
            // lblDeformacion
            // 
            this.lblDeformacion.AutoSize = true;
            this.lblDeformacion.Location = new System.Drawing.Point(1148, 185);
            this.lblDeformacion.Name = "lblDeformacion";
            this.lblDeformacion.Size = new System.Drawing.Size(67, 13);
            this.lblDeformacion.TabIndex = 19;
            this.lblDeformacion.Text = "Deformación";
            this.lblDeformacion.Visible = false;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblResultado.Location = new System.Drawing.Point(1238, 185);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(64, 13);
            this.lblResultado.TabIndex = 20;
            this.lblResultado.Text = "Aceptable";
            this.lblResultado.Visible = false;
            // 
            // lblVariacion
            // 
            this.lblVariacion.AutoSize = true;
            this.lblVariacion.Location = new System.Drawing.Point(1104, 144);
            this.lblVariacion.Name = "lblVariacion";
            this.lblVariacion.Size = new System.Drawing.Size(51, 13);
            this.lblVariacion.TabIndex = 21;
            this.lblVariacion.Text = "Exactitud";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(1104, 163);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(68, 13);
            this.lblInfo.TabIndex = 22;
            this.lblInfo.Text = "+/-  ~0.1 mm";
            // 
            // lblRepVal
            // 
            this.lblRepVal.AutoSize = true;
            this.lblRepVal.Location = new System.Drawing.Point(1202, 163);
            this.lblRepVal.Name = "lblRepVal";
            this.lblRepVal.Size = new System.Drawing.Size(56, 13);
            this.lblRepVal.TabIndex = 24;
            this.lblRepVal.Text = "+/-  0.15%";
            // 
            // lblRep
            // 
            this.lblRep.AutoSize = true;
            this.lblRep.Location = new System.Drawing.Point(1202, 144);
            this.lblRep.Name = "lblRep";
            this.lblRep.Size = new System.Drawing.Size(68, 13);
            this.lblRep.TabIndex = 23;
            this.lblRep.Text = "Repetibilidad";
            // 
            // timerDeformacion
            // 
            this.timerDeformacion.Interval = 200;
            this.timerDeformacion.Tick += new System.EventHandler(this.timerDeformacion_Tick);
            // 
            // lblAvg
            // 
            this.lblAvg.AutoSize = true;
            this.lblAvg.Location = new System.Drawing.Point(129, 17);
            this.lblAvg.Name = "lblAvg";
            this.lblAvg.Size = new System.Drawing.Size(51, 13);
            this.lblAvg.TabIndex = 27;
            this.lblAvg.Text = "Promedio";
            // 
            // txtAvg
            // 
            this.txtAvg.Enabled = false;
            this.txtAvg.Location = new System.Drawing.Point(132, 33);
            this.txtAvg.Name = "txtAvg";
            this.txtAvg.Size = new System.Drawing.Size(100, 20);
            this.txtAvg.TabIndex = 26;
            // 
            // lblEspesor
            // 
            this.lblEspesor.AutoSize = true;
            this.lblEspesor.Location = new System.Drawing.Point(317, 40);
            this.lblEspesor.Name = "lblEspesor";
            this.lblEspesor.Size = new System.Drawing.Size(45, 13);
            this.lblEspesor.TabIndex = 28;
            this.lblEspesor.Text = "Espesor";
            // 
            // nUDEsp
            // 
            this.nUDEsp.DecimalPlaces = 2;
            this.nUDEsp.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nUDEsp.Location = new System.Drawing.Point(372, 35);
            this.nUDEsp.Name = "nUDEsp";
            this.nUDEsp.Size = new System.Drawing.Size(42, 20);
            this.nUDEsp.TabIndex = 30;
            this.nUDEsp.Value = new decimal(new int[] {
            16,
            0,
            0,
            65536});
            // 
            // lblAjustada
            // 
            this.lblAjustada.AutoSize = true;
            this.lblAjustada.Location = new System.Drawing.Point(19, 62);
            this.lblAjustada.Name = "lblAjustada";
            this.lblAjustada.Size = new System.Drawing.Size(93, 13);
            this.lblAjustada.TabIndex = 32;
            this.lblAjustada.Text = "Medición ajustada";
            // 
            // txtAjustada
            // 
            this.txtAjustada.Enabled = false;
            this.txtAjustada.Location = new System.Drawing.Point(22, 78);
            this.txtAjustada.Name = "txtAjustada";
            this.txtAjustada.Size = new System.Drawing.Size(100, 20);
            this.txtAjustada.TabIndex = 31;
            // 
            // btnAB
            // 
            this.btnAB.Location = new System.Drawing.Point(222, 32);
            this.btnAB.Name = "btnAB";
            this.btnAB.Size = new System.Drawing.Size(36, 23);
            this.btnAB.TabIndex = 33;
            this.btnAB.Text = "B";
            this.btnAB.UseVisualStyleBackColor = true;
            this.btnAB.Click += new System.EventHandler(this.btnAB_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(264, 32);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(47, 23);
            this.btnReset.TabIndex = 34;
            this.btnReset.Text = "New";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(132, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 42;
            this.label1.Text = "Promedio";
            // 
            // txtAvgB
            // 
            this.txtAvgB.Enabled = false;
            this.txtAvgB.Location = new System.Drawing.Point(135, 33);
            this.txtAvgB.Name = "txtAvgB";
            this.txtAvgB.Size = new System.Drawing.Size(100, 20);
            this.txtAvgB.TabIndex = 41;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(132, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 40;
            this.label2.Text = "Delta";
            // 
            // txtDeltaB
            // 
            this.txtDeltaB.Enabled = false;
            this.txtDeltaB.Location = new System.Drawing.Point(135, 82);
            this.txtDeltaB.Name = "txtDeltaB";
            this.txtDeltaB.Size = new System.Drawing.Size(100, 20);
            this.txtDeltaB.TabIndex = 39;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 38;
            this.label3.Text = "Maximo";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 37;
            this.label4.Text = "Minimo";
            // 
            // txtMenorB
            // 
            this.txtMenorB.Enabled = false;
            this.txtMenorB.Location = new System.Drawing.Point(9, 82);
            this.txtMenorB.Name = "txtMenorB";
            this.txtMenorB.Size = new System.Drawing.Size(100, 20);
            this.txtMenorB.TabIndex = 36;
            // 
            // txtMayorB
            // 
            this.txtMayorB.Enabled = false;
            this.txtMayorB.Location = new System.Drawing.Point(9, 32);
            this.txtMayorB.Name = "txtMayorB";
            this.txtMayorB.Size = new System.Drawing.Size(100, 20);
            this.txtMayorB.TabIndex = 35;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblAvg);
            this.groupBox1.Controls.Add(this.txtAvg);
            this.groupBox1.Controls.Add(this.lblDelta);
            this.groupBox1.Controls.Add(this.txtDelta);
            this.groupBox1.Controls.Add(this.lblMayor);
            this.groupBox1.Controls.Add(this.lblMenor);
            this.groupBox1.Controls.Add(this.txtMenor);
            this.groupBox1.Controls.Add(this.txtMayor);
            this.groupBox1.Location = new System.Drawing.Point(9, 114);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(248, 125);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Side A";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtAvgB);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtDeltaB);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtMenorB);
            this.groupBox2.Controls.Add(this.txtMayorB);
            this.groupBox2.Location = new System.Drawing.Point(274, 114);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(247, 124);
            this.groupBox2.TabIndex = 44;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Side B";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(308, 66);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Guardar";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Vinyl_deformation_analizer.Properties.Resources.Vantiva_logo;
            this.pictureBox1.Location = new System.Drawing.Point(1098, 40);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(228, 82);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.pRENSADataGridViewTextBoxColumn,
            this.hORADataGridViewTextBoxColumn,
            this.mATERIALDataGridViewTextBoxColumn,
            this.deformaciónDataGridViewTextBoxColumn,
            this.pROYECTODataGridViewTextBoxColumn,
            this.tURNODataGridViewTextBoxColumn,
            this.mAXADataGridViewTextBoxColumn,
            this.mAXBDataGridViewTextBoxColumn,
            this.aVGADataGridViewTextBoxColumn,
            this.aVGBDataGridViewTextBoxColumn,
            this.fECHAREGISTRODataGridViewTextBoxColumn,
            this.sALESORDERDataGridViewTextBoxColumn,
            this.mUESTRADataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.vINYLrecordsdeformationregBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(547, 24);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(545, 214);
            this.dataGridView1.TabIndex = 45;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // pRENSADataGridViewTextBoxColumn
            // 
            this.pRENSADataGridViewTextBoxColumn.DataPropertyName = "PRENSA";
            this.pRENSADataGridViewTextBoxColumn.HeaderText = "PRENSA";
            this.pRENSADataGridViewTextBoxColumn.Name = "pRENSADataGridViewTextBoxColumn";
            this.pRENSADataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // hORADataGridViewTextBoxColumn
            // 
            this.hORADataGridViewTextBoxColumn.DataPropertyName = "HORA";
            this.hORADataGridViewTextBoxColumn.HeaderText = "HORA";
            this.hORADataGridViewTextBoxColumn.Name = "hORADataGridViewTextBoxColumn";
            this.hORADataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // mATERIALDataGridViewTextBoxColumn
            // 
            this.mATERIALDataGridViewTextBoxColumn.DataPropertyName = "MATERIAL";
            this.mATERIALDataGridViewTextBoxColumn.HeaderText = "MATERIAL";
            this.mATERIALDataGridViewTextBoxColumn.Name = "mATERIALDataGridViewTextBoxColumn";
            this.mATERIALDataGridViewTextBoxColumn.ReadOnly = true;
            this.mATERIALDataGridViewTextBoxColumn.Width = 200;
            // 
            // deformaciónDataGridViewTextBoxColumn
            // 
            this.deformaciónDataGridViewTextBoxColumn.DataPropertyName = "Deformación";
            this.deformaciónDataGridViewTextBoxColumn.HeaderText = "Deformación";
            this.deformaciónDataGridViewTextBoxColumn.Name = "deformaciónDataGridViewTextBoxColumn";
            this.deformaciónDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // pROYECTODataGridViewTextBoxColumn
            // 
            this.pROYECTODataGridViewTextBoxColumn.DataPropertyName = "PROYECTO";
            this.pROYECTODataGridViewTextBoxColumn.HeaderText = "PROYECTO";
            this.pROYECTODataGridViewTextBoxColumn.Name = "pROYECTODataGridViewTextBoxColumn";
            this.pROYECTODataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tURNODataGridViewTextBoxColumn
            // 
            this.tURNODataGridViewTextBoxColumn.DataPropertyName = "TURNO";
            this.tURNODataGridViewTextBoxColumn.HeaderText = "TURNO";
            this.tURNODataGridViewTextBoxColumn.Name = "tURNODataGridViewTextBoxColumn";
            this.tURNODataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // mAXADataGridViewTextBoxColumn
            // 
            this.mAXADataGridViewTextBoxColumn.DataPropertyName = "MAX_A";
            this.mAXADataGridViewTextBoxColumn.HeaderText = "MAX_A";
            this.mAXADataGridViewTextBoxColumn.Name = "mAXADataGridViewTextBoxColumn";
            this.mAXADataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // mAXBDataGridViewTextBoxColumn
            // 
            this.mAXBDataGridViewTextBoxColumn.DataPropertyName = "MAX_B";
            this.mAXBDataGridViewTextBoxColumn.HeaderText = "MAX_B";
            this.mAXBDataGridViewTextBoxColumn.Name = "mAXBDataGridViewTextBoxColumn";
            this.mAXBDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // aVGADataGridViewTextBoxColumn
            // 
            this.aVGADataGridViewTextBoxColumn.DataPropertyName = "AVG_A";
            this.aVGADataGridViewTextBoxColumn.HeaderText = "AVG_A";
            this.aVGADataGridViewTextBoxColumn.Name = "aVGADataGridViewTextBoxColumn";
            this.aVGADataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // aVGBDataGridViewTextBoxColumn
            // 
            this.aVGBDataGridViewTextBoxColumn.DataPropertyName = "AVG_B";
            this.aVGBDataGridViewTextBoxColumn.HeaderText = "AVG_B";
            this.aVGBDataGridViewTextBoxColumn.Name = "aVGBDataGridViewTextBoxColumn";
            this.aVGBDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fECHAREGISTRODataGridViewTextBoxColumn
            // 
            this.fECHAREGISTRODataGridViewTextBoxColumn.DataPropertyName = "FECHA_REGISTRO";
            this.fECHAREGISTRODataGridViewTextBoxColumn.HeaderText = "FECHA_REGISTRO";
            this.fECHAREGISTRODataGridViewTextBoxColumn.Name = "fECHAREGISTRODataGridViewTextBoxColumn";
            this.fECHAREGISTRODataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sALESORDERDataGridViewTextBoxColumn
            // 
            this.sALESORDERDataGridViewTextBoxColumn.DataPropertyName = "SALES_ORDER";
            this.sALESORDERDataGridViewTextBoxColumn.HeaderText = "SALES_ORDER";
            this.sALESORDERDataGridViewTextBoxColumn.Name = "sALESORDERDataGridViewTextBoxColumn";
            this.sALESORDERDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // mUESTRADataGridViewTextBoxColumn
            // 
            this.mUESTRADataGridViewTextBoxColumn.DataPropertyName = "MUESTRA";
            this.mUESTRADataGridViewTextBoxColumn.HeaderText = "MUESTRA";
            this.mUESTRADataGridViewTextBoxColumn.Name = "mUESTRADataGridViewTextBoxColumn";
            this.mUESTRADataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // vINYLrecordsdeformationregBindingSource
            // 
            this.vINYLrecordsdeformationregBindingSource.DataMember = "VINYL_records_deformation_reg";
            this.vINYLrecordsdeformationregBindingSource.DataSource = this.tCMXParosDataSet1;
            // 
            // tCMXParosDataSet1
            // 
            this.tCMXParosDataSet1.DataSetName = "TCMXParosDataSet";
            this.tCMXParosDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tCMXParosDataSet
            // 
            this.tCMXParosDataSet.DataSetName = "TCMXParosDataSet";
            this.tCMXParosDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vINYL_records_deformation_regTableAdapter
            // 
            this.vINYL_records_deformation_regTableAdapter.ClearBeforeFill = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1334, 561);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAB);
            this.Controls.Add(this.lblAjustada);
            this.Controls.Add(this.txtAjustada);
            this.Controls.Add(this.nUDEsp);
            this.Controls.Add(this.lblEspesor);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblRepVal);
            this.Controls.Add(this.lblRep);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblVariacion);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblDeformacion);
            this.Controls.Add(this.lblTiempoText);
            this.Controls.Add(this.lblTiempo);
            this.Controls.Add(this.lblGraficando);
            this.Controls.Add(this.prgB);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblActual);
            this.Controls.Add(this.btnSet);
            this.Controls.Add(this.txtActual);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.lblPuerto);
            this.Controls.Add(this.cmbPuerto);
            this.Controls.Add(this.chartDeformacion);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MaximumSize = new System.Drawing.Size(1800, 600);
            this.MinimumSize = new System.Drawing.Size(1350, 600);
            this.Name = "Form1";
            this.Text = "  ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartDeformacion)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDEsp)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vINYLrecordsdeformationregBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tCMXParosDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tCMXParosDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbPuerto;
        private System.Windows.Forms.Label lblPuerto;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.TextBox txtActual;
        private System.Windows.Forms.TextBox txtMayor;
        private System.Windows.Forms.TextBox txtMenor;
        private System.Windows.Forms.Button btnSet;
        private System.Windows.Forms.Label lblMenor;
        private System.Windows.Forms.Label lblMayor;
        private System.Windows.Forms.Label lblActual;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Timer refreshSerial;
        private System.Windows.Forms.Timer timerStart;
        private System.Windows.Forms.Timer timerMedicion;
        private System.Windows.Forms.Label lblDelta;
        private System.Windows.Forms.TextBox txtDelta;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDeformacion;
        private System.Windows.Forms.ProgressBar prgB;
        private System.Windows.Forms.Label lblGraficando;
        private System.Windows.Forms.Timer timerDatos;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem configuraciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem idiomaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem españolToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inglesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem valoresToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarValoresToolStripMenuItem;
        private System.Windows.Forms.Timer timerDuracion;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Label lblTiempoText;
        private System.Windows.Forms.Label lblDeformacion;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblVariacion;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblRepVal;
        private System.Windows.Forms.Label lblRep;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timerDeformacion;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.TextBox txtAvg;
        private System.Windows.Forms.Label lblEspesor;
        private System.Windows.Forms.NumericUpDown nUDEsp;
        private System.Windows.Forms.Label lblAjustada;
        private System.Windows.Forms.TextBox txtAjustada;
        private System.Windows.Forms.Button btnAB;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAvgB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDeltaB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMenorB;
        private System.Windows.Forms.TextBox txtMayorB;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dataGridView1;
        private TCMXParosDataSet tCMXParosDataSet;
        private TCMXParosDataSetTableAdapters.VINYL_records_deformation_regTableAdapter vINYL_records_deformation_regTableAdapter;
        private TCMXParosDataSet tCMXParosDataSet1;
        private System.Windows.Forms.BindingSource vINYLrecordsdeformationregBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn pRENSADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hORADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mATERIALDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deformaciónDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pROYECTODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tURNODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mAXADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mAXBDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aVGADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aVGBDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fECHAREGISTRODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sALESORDERDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mUESTRADataGridViewTextBoxColumn;
    }
}

