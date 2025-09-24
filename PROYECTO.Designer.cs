namespace Vinyl_deformation_analizer
{
    partial class PROYECTO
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
            this.btnCatalogo = new System.Windows.Forms.Button();
            this.btnVenom = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCatalogo
            // 
            this.btnCatalogo.Location = new System.Drawing.Point(12, 43);
            this.btnCatalogo.Name = "btnCatalogo";
            this.btnCatalogo.Size = new System.Drawing.Size(160, 64);
            this.btnCatalogo.TabIndex = 0;
            this.btnCatalogo.Text = "CATALOGO";
            this.btnCatalogo.UseVisualStyleBackColor = true;
            this.btnCatalogo.Click += new System.EventHandler(this.btnCatalogo_Click);
            // 
            // btnVenom
            // 
            this.btnVenom.Location = new System.Drawing.Point(217, 43);
            this.btnVenom.Name = "btnVenom";
            this.btnVenom.Size = new System.Drawing.Size(160, 64);
            this.btnVenom.TabIndex = 1;
            this.btnVenom.Text = "PROYECTO VENOM";
            this.btnVenom.UseVisualStyleBackColor = true;
            this.btnVenom.Click += new System.EventHandler(this.btnVenom_Click);
            // 
            // PROYECTO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 155);
            this.ControlBox = false;
            this.Controls.Add(this.btnVenom);
            this.Controls.Add(this.btnCatalogo);
            this.Name = "PROYECTO";
            this.Text = "PROYECTO";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PROYECTO_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PROYECTO_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCatalogo;
        private System.Windows.Forms.Button btnVenom;
    }
}