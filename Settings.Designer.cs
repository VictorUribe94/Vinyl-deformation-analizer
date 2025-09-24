namespace Vinyl_deformation_analizer
{
    partial class Settings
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
            this.lblVoltage = new System.Windows.Forms.Label();
            this.txtVolt = new System.Windows.Forms.TextBox();
            this.lblResist = new System.Windows.Forms.Label();
            this.txtResist = new System.Windows.Forms.TextBox();
            this.btnConfig = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblVoltage
            // 
            this.lblVoltage.AutoSize = true;
            this.lblVoltage.Location = new System.Drawing.Point(81, 27);
            this.lblVoltage.Name = "lblVoltage";
            this.lblVoltage.Size = new System.Drawing.Size(104, 13);
            this.lblVoltage.TabIndex = 0;
            this.lblVoltage.Text = "Voltaje de referencia";
            // 
            // txtVolt
            // 
            this.txtVolt.Enabled = false;
            this.txtVolt.Location = new System.Drawing.Point(84, 43);
            this.txtVolt.Name = "txtVolt";
            this.txtVolt.Size = new System.Drawing.Size(100, 20);
            this.txtVolt.TabIndex = 1;
            this.txtVolt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVolt_KeyPress);
            // 
            // lblResist
            // 
            this.lblResist.AutoSize = true;
            this.lblResist.Location = new System.Drawing.Point(81, 100);
            this.lblResist.Name = "lblResist";
            this.lblResist.Size = new System.Drawing.Size(99, 13);
            this.lblResist.TabIndex = 3;
            this.lblResist.Text = "Valor de resistencia";
            // 
            // txtResist
            // 
            this.txtResist.Enabled = false;
            this.txtResist.Location = new System.Drawing.Point(84, 116);
            this.txtResist.Name = "txtResist";
            this.txtResist.Size = new System.Drawing.Size(100, 20);
            this.txtResist.TabIndex = 4;
            this.txtResist.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtResist_KeyPress);
            // 
            // btnConfig
            // 
            this.btnConfig.Location = new System.Drawing.Point(42, 192);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(183, 23);
            this.btnConfig.TabIndex = 5;
            this.btnConfig.Text = "Guardar configuración";
            this.btnConfig.UseVisualStyleBackColor = true;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(281, 242);
            this.Controls.Add(this.btnConfig);
            this.Controls.Add(this.txtResist);
            this.Controls.Add(this.lblResist);
            this.Controls.Add(this.txtVolt);
            this.Controls.Add(this.lblVoltage);
            this.Name = "Settings";
            this.Text = "Configuración";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblVoltage;
        private System.Windows.Forms.TextBox txtVolt;
        private System.Windows.Forms.Label lblResist;
        private System.Windows.Forms.TextBox txtResist;
        private System.Windows.Forms.Button btnConfig;
    }
}