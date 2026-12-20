namespace HayvanOtomasyonSistemi
{
    partial class Form13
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
            this.label1 = new System.Windows.Forms.Label();
            this.flpIlanlar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnIlanVer = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.label1.Location = new System.Drawing.Point(285, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "KAYIP PATİLER";
            // 
            // flpIlanlar
            // 
            this.flpIlanlar.AutoScroll = true;
            this.flpIlanlar.Location = new System.Drawing.Point(28, 49);
            this.flpIlanlar.Name = "flpIlanlar";
            this.flpIlanlar.Size = new System.Drawing.Size(739, 351);
            this.flpIlanlar.TabIndex = 1;
            // 
            // btnIlanVer
            // 
            this.btnIlanVer.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIlanVer.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.btnIlanVer.Location = new System.Drawing.Point(663, 9);
            this.btnIlanVer.Name = "btnIlanVer";
            this.btnIlanVer.Size = new System.Drawing.Size(104, 34);
            this.btnIlanVer.TabIndex = 2;
            this.btnIlanVer.Text = "İLAN VER";
            this.btnIlanVer.UseVisualStyleBackColor = true;
            this.btnIlanVer.Click += new System.EventHandler(this.btnIlanVer_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(28, 407);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(53, 31);
            this.button1.TabIndex = 3;
            this.button1.Text = "←";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form13
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(799, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnIlanVer);
            this.Controls.Add(this.flpIlanlar);
            this.Controls.Add(this.label1);
            this.Name = "Form13";
            this.Text = "İlan Görüntüleri";
            this.Load += new System.EventHandler(this.Form13_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpIlanlar;
        private System.Windows.Forms.Button btnIlanVer;
        private System.Windows.Forms.Button button1;
    }
}