namespace Vinyl_deformation_analizer
{
    partial class Data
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
            this.lblPrensa = new System.Windows.Forms.Label();
            this.lblProductionDtae = new System.Windows.Forms.Label();
            this.lblCoinTest = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.lnlWeight = new System.Windows.Forms.Label();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblProyect = new System.Windows.Forms.Label();
            this.cmbPress = new System.Windows.Forms.ComboBox();
            this.dtpProductionDate = new System.Windows.Forms.DateTimePicker();
            this.rbPass = new System.Windows.Forms.RadioButton();
            this.rbReject = new System.Windows.Forms.RadioButton();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.txtNumOrder = new System.Windows.Forms.TextBox();
            this.txtProyect = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.rbK = new System.Windows.Forms.RadioButton();
            this.rbJ = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbColor = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPrensa
            // 
            this.lblPrensa.AutoSize = true;
            this.lblPrensa.Location = new System.Drawing.Point(29, 30);
            this.lblPrensa.Name = "lblPrensa";
            this.lblPrensa.Size = new System.Drawing.Size(36, 13);
            this.lblPrensa.TabIndex = 0;
            this.lblPrensa.Text = "Press:";
            // 
            // lblProductionDtae
            // 
            this.lblProductionDtae.AutoSize = true;
            this.lblProductionDtae.Location = new System.Drawing.Point(29, 60);
            this.lblProductionDtae.Name = "lblProductionDtae";
            this.lblProductionDtae.Size = new System.Drawing.Size(87, 13);
            this.lblProductionDtae.TabIndex = 1;
            this.lblProductionDtae.Text = "Production Date:";
            // 
            // lblCoinTest
            // 
            this.lblCoinTest.AutoSize = true;
            this.lblCoinTest.Location = new System.Drawing.Point(29, 119);
            this.lblCoinTest.Name = "lblCoinTest";
            this.lblCoinTest.Size = new System.Drawing.Size(55, 13);
            this.lblCoinTest.TabIndex = 2;
            this.lblCoinTest.Text = "Coin Test:";
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(29, 142);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(34, 13);
            this.lblColor.TabIndex = 3;
            this.lblColor.Text = "Color:";
            // 
            // lnlWeight
            // 
            this.lnlWeight.AutoSize = true;
            this.lnlWeight.Location = new System.Drawing.Point(29, 170);
            this.lnlWeight.Name = "lnlWeight";
            this.lnlWeight.Size = new System.Drawing.Size(44, 13);
            this.lnlWeight.TabIndex = 4;
            this.lnlWeight.Text = "Weight:";
            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Location = new System.Drawing.Point(29, 197);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(64, 13);
            this.lblOrder.TabIndex = 5;
            this.lblOrder.Text = "Num. Order:";
            // 
            // lblProyect
            // 
            this.lblProyect.AutoSize = true;
            this.lblProyect.Location = new System.Drawing.Point(29, 226);
            this.lblProyect.Name = "lblProyect";
            this.lblProyect.Size = new System.Drawing.Size(46, 13);
            this.lblProyect.TabIndex = 6;
            this.lblProyect.Text = "Proyect:";
            // 
            // cmbPress
            // 
            this.cmbPress.FormattingEnabled = true;
            this.cmbPress.Location = new System.Drawing.Point(161, 27);
            this.cmbPress.Name = "cmbPress";
            this.cmbPress.Size = new System.Drawing.Size(121, 21);
            this.cmbPress.TabIndex = 1;
            this.cmbPress.SelectedIndexChanged += new System.EventHandler(this.cmbPress_SelectedIndexChanged);
            // 
            // dtpProductionDate
            // 
            this.dtpProductionDate.Location = new System.Drawing.Point(161, 60);
            this.dtpProductionDate.Name = "dtpProductionDate";
            this.dtpProductionDate.Size = new System.Drawing.Size(200, 20);
            this.dtpProductionDate.TabIndex = 7;
            this.dtpProductionDate.ValueChanged += new System.EventHandler(this.dtpProductionDate_ValueChanged);
            // 
            // rbPass
            // 
            this.rbPass.AutoSize = true;
            this.rbPass.Location = new System.Drawing.Point(161, 115);
            this.rbPass.Name = "rbPass";
            this.rbPass.Size = new System.Drawing.Size(48, 17);
            this.rbPass.TabIndex = 10;
            this.rbPass.TabStop = true;
            this.rbPass.Text = "Pass";
            this.rbPass.UseVisualStyleBackColor = true;
            this.rbPass.CheckedChanged += new System.EventHandler(this.rbPass_CheckedChanged);
            // 
            // rbReject
            // 
            this.rbReject.AutoSize = true;
            this.rbReject.Location = new System.Drawing.Point(252, 115);
            this.rbReject.Name = "rbReject";
            this.rbReject.Size = new System.Drawing.Size(68, 17);
            this.rbReject.TabIndex = 11;
            this.rbReject.TabStop = true;
            this.rbReject.Text = "Rejected";
            this.rbReject.UseVisualStyleBackColor = true;
            // 
            // txtColor
            // 
            this.txtColor.Location = new System.Drawing.Point(161, 139);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(74, 20);
            this.txtColor.TabIndex = 12;
            this.txtColor.Visible = false;
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(161, 167);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(100, 20);
            this.txtWeight.TabIndex = 3;
            this.txtWeight.Text = "1";
            this.txtWeight.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWeight_KeyPress);
            // 
            // txtNumOrder
            // 
            this.txtNumOrder.Location = new System.Drawing.Point(161, 194);
            this.txtNumOrder.Name = "txtNumOrder";
            this.txtNumOrder.Size = new System.Drawing.Size(193, 20);
            this.txtNumOrder.TabIndex = 5;
            this.txtNumOrder.TextChanged += new System.EventHandler(this.txtNumOrder_TextChanged);
            this.txtNumOrder.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWeight_KeyPress);
            // 
            // txtProyect
            // 
            this.txtProyect.Location = new System.Drawing.Point(161, 219);
            this.txtProyect.Name = "txtProyect";
            this.txtProyect.Size = new System.Drawing.Size(193, 20);
            this.txtProyect.TabIndex = 6;
            this.txtProyect.Text = "CATALOGO";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(279, 263);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Production Date:";
            // 
            // rbK
            // 
            this.rbK.AutoSize = true;
            this.rbK.Location = new System.Drawing.Point(95, 6);
            this.rbK.Name = "rbK";
            this.rbK.Size = new System.Drawing.Size(32, 17);
            this.rbK.TabIndex = 9;
            this.rbK.TabStop = true;
            this.rbK.Text = "K";
            this.rbK.UseVisualStyleBackColor = true;
            // 
            // rbJ
            // 
            this.rbJ.AutoSize = true;
            this.rbJ.Location = new System.Drawing.Point(4, 6);
            this.rbJ.Name = "rbJ";
            this.rbJ.Size = new System.Drawing.Size(30, 17);
            this.rbJ.TabIndex = 8;
            this.rbJ.TabStop = true;
            this.rbJ.Text = "J";
            this.rbJ.UseVisualStyleBackColor = true;
            this.rbJ.CheckedChanged += new System.EventHandler(this.rbJ_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.groupBox1.Controls.Add(this.rbK);
            this.groupBox1.Controls.Add(this.rbJ);
            this.groupBox1.Location = new System.Drawing.Point(157, 84);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(143, 31);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            // 
            // cmbColor
            // 
            this.cmbColor.FormattingEnabled = true;
            this.cmbColor.Location = new System.Drawing.Point(161, 142);
            this.cmbColor.Name = "cmbColor";
            this.cmbColor.Size = new System.Drawing.Size(242, 21);
            this.cmbColor.TabIndex = 2;
            this.cmbColor.SelectedIndexChanged += new System.EventHandler(this.cmbColor_SelectedIndexChanged);
            // 
            // Data
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 296);
            this.Controls.Add(this.cmbColor);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtProyect);
            this.Controls.Add(this.txtNumOrder);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.rbReject);
            this.Controls.Add(this.rbPass);
            this.Controls.Add(this.dtpProductionDate);
            this.Controls.Add(this.cmbPress);
            this.Controls.Add(this.lblProyect);
            this.Controls.Add(this.lblOrder);
            this.Controls.Add(this.lnlWeight);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.lblCoinTest);
            this.Controls.Add(this.lblProductionDtae);
            this.Controls.Add(this.lblPrensa);
            this.Name = "Data";
            this.Text = "Data";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Data_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Data_FormClosed);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPrensa;
        private System.Windows.Forms.Label lblProductionDtae;
        private System.Windows.Forms.Label lblCoinTest;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lnlWeight;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Label lblProyect;
        private System.Windows.Forms.ComboBox cmbPress;
        private System.Windows.Forms.DateTimePicker dtpProductionDate;
        private System.Windows.Forms.RadioButton rbPass;
        private System.Windows.Forms.RadioButton rbReject;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.TextBox txtNumOrder;
        private System.Windows.Forms.TextBox txtProyect;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbK;
        private System.Windows.Forms.RadioButton rbJ;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbColor;
    }
}