using System;

namespace HayvanOtomasyonSistemi
{
    partial class Form7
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.pnlCard = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabBagis = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDevam = new System.Windows.Forms.Button();
            this.tlpAmounts = new System.Windows.Forms.TableLayoutPanel();
            this.btn500 = new System.Windows.Forms.Button();
            this.btn1000 = new System.Windows.Forms.Button();
            this.btn1500 = new System.Windows.Forms.Button();
            this.txtDiger = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button2 = new System.Windows.Forms.Button();
            this.btnDevamm = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn300 = new System.Windows.Forms.Button();
            this.btn400 = new System.Windows.Forms.Button();
            this.btnn500 = new System.Windows.Forms.Button();
            this.txtDigerr = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabBagis.SuspendLayout();
            this.tlpAmounts.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(770, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // pnlCard
            // 
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.tabControl1);
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(800, 455);
            this.pnlCard.TabIndex = 4;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabBagis);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ItemSize = new System.Drawing.Size(285, 35);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(770, 451);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;
            // 
            // tabBagis
            // 
            this.tabBagis.BackColor = System.Drawing.Color.MistyRose;
            this.tabBagis.Controls.Add(this.button1);
            this.tabBagis.Controls.Add(this.btnDevam);
            this.tabBagis.Controls.Add(this.tlpAmounts);
            this.tabBagis.Controls.Add(this.label1);
            this.tabBagis.Location = new System.Drawing.Point(4, 39);
            this.tabBagis.Name = "tabBagis";
            this.tabBagis.Padding = new System.Windows.Forms.Padding(3);
            this.tabBagis.Size = new System.Drawing.Size(762, 408);
            this.tabBagis.TabIndex = 0;
            this.tabBagis.Text = "Tek Seferlik Bağış";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(8, 363);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(59, 35);
            this.button1.TabIndex = 3;
            this.button1.Text = "←";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDevam
            // 
            this.btnDevam.BackColor = System.Drawing.Color.LightCoral;
            this.btnDevam.Location = new System.Drawing.Point(336, 297);
            this.btnDevam.Name = "btnDevam";
            this.btnDevam.Size = new System.Drawing.Size(125, 60);
            this.btnDevam.TabIndex = 2;
            this.btnDevam.Text = "Devam";
            this.btnDevam.UseVisualStyleBackColor = false;
            this.btnDevam.Click += new System.EventHandler(this.btnDevam_Click);
            // 
            // tlpAmounts
            // 
            this.tlpAmounts.ColumnCount = 2;
            this.tlpAmounts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAmounts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAmounts.Controls.Add(this.btn500, 0, 0);
            this.tlpAmounts.Controls.Add(this.btn1000, 1, 0);
            this.tlpAmounts.Controls.Add(this.btn1500, 0, 1);
            this.tlpAmounts.Controls.Add(this.txtDiger, 1, 1);
            this.tlpAmounts.Location = new System.Drawing.Point(215, 78);
            this.tlpAmounts.Name = "tlpAmounts";
            this.tlpAmounts.RowCount = 2;
            this.tlpAmounts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAmounts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAmounts.Size = new System.Drawing.Size(381, 192);
            this.tlpAmounts.TabIndex = 1;
            // 
            // btn500
            // 
            this.btn500.BackColor = System.Drawing.Color.RosyBrown;
            this.btn500.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn500.Location = new System.Drawing.Point(3, 3);
            this.btn500.Name = "btn500";
            this.btn500.Size = new System.Drawing.Size(184, 90);
            this.btn500.TabIndex = 0;
            this.btn500.Text = "500 TL";
            this.btn500.UseVisualStyleBackColor = false;
            this.btn500.Click += new System.EventHandler(this.btn500_Click);
            // 
            // btn1000
            // 
            this.btn1000.BackColor = System.Drawing.Color.RosyBrown;
            this.btn1000.Location = new System.Drawing.Point(193, 3);
            this.btn1000.Name = "btn1000";
            this.btn1000.Size = new System.Drawing.Size(185, 90);
            this.btn1000.TabIndex = 1;
            this.btn1000.Text = "1000 TL";
            this.btn1000.UseVisualStyleBackColor = false;
            this.btn1000.Click += new System.EventHandler(this.btn1000_Click);
            // 
            // btn1500
            // 
            this.btn1500.BackColor = System.Drawing.Color.RosyBrown;
            this.btn1500.Location = new System.Drawing.Point(3, 99);
            this.btn1500.Name = "btn1500";
            this.btn1500.Size = new System.Drawing.Size(184, 90);
            this.btn1500.TabIndex = 2;
            this.btn1500.Text = "1500 TL";
            this.btn1500.UseVisualStyleBackColor = false;
            this.btn1500.Click += new System.EventHandler(this.btn1500_Click);
            // 
            // txtDiger
            // 
            this.txtDiger.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtDiger.BackColor = System.Drawing.Color.RosyBrown;
            this.txtDiger.Font = new System.Drawing.Font("Palatino Linotype", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDiger.Location = new System.Drawing.Point(192, 98);
            this.txtDiger.Margin = new System.Windows.Forms.Padding(0);
            this.txtDiger.Multiline = true;
            this.txtDiger.Name = "txtDiger";
            this.txtDiger.Size = new System.Drawing.Size(186, 92);
            this.txtDiger.TabIndex = 3;
            this.txtDiger.Text = "                                                   ";
            this.txtDiger.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(263, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(330, 59);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bağış Miktarını Seçin";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.MistyRose;
            this.tabPage2.Controls.Add(this.button2);
            this.tabPage2.Controls.Add(this.btnDevamm);
            this.tabPage2.Controls.Add(this.tableLayoutPanel1);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Location = new System.Drawing.Point(4, 39);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(762, 408);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Aylık Bağış";
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.Location = new System.Drawing.Point(8, 363);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(59, 35);
            this.button2.TabIndex = 3;
            this.button2.Text = "←";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnDevamm
            // 
            this.btnDevamm.BackColor = System.Drawing.Color.LightCoral;
            this.btnDevamm.Location = new System.Drawing.Point(342, 297);
            this.btnDevamm.Name = "btnDevamm";
            this.btnDevamm.Size = new System.Drawing.Size(125, 60);
            this.btnDevamm.TabIndex = 2;
            this.btnDevamm.Text = "Devam";
            this.btnDevamm.UseVisualStyleBackColor = false;
            this.btnDevamm.Click += new System.EventHandler(this.btnDevamm_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btn300, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn400, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnn500, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtDigerr, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(215, 78);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(382, 192);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // btn300
            // 
            this.btn300.BackColor = System.Drawing.Color.RosyBrown;
            this.btn300.Location = new System.Drawing.Point(3, 3);
            this.btn300.Name = "btn300";
            this.btn300.Size = new System.Drawing.Size(185, 90);
            this.btn300.TabIndex = 0;
            this.btn300.Text = "300 TL";
            this.btn300.UseVisualStyleBackColor = false;
            this.btn300.Click += new System.EventHandler(this.btn300_Click);
            // 
            // btn400
            // 
            this.btn400.BackColor = System.Drawing.Color.RosyBrown;
            this.btn400.Location = new System.Drawing.Point(194, 3);
            this.btn400.Name = "btn400";
            this.btn400.Size = new System.Drawing.Size(185, 90);
            this.btn400.TabIndex = 1;
            this.btn400.Text = "400 TL";
            this.btn400.UseVisualStyleBackColor = false;
            this.btn400.Click += new System.EventHandler(this.btn400_Click);
            // 
            // btnn500
            // 
            this.btnn500.BackColor = System.Drawing.Color.RosyBrown;
            this.btnn500.Location = new System.Drawing.Point(3, 99);
            this.btnn500.Name = "btnn500";
            this.btnn500.Size = new System.Drawing.Size(185, 90);
            this.btnn500.TabIndex = 2;
            this.btnn500.Text = "500 TL";
            this.btnn500.UseVisualStyleBackColor = false;
            this.btnn500.Click += new System.EventHandler(this.btnn500_Click);
            // 
            // txtDigerr
            // 
            this.txtDigerr.BackColor = System.Drawing.Color.RosyBrown;
            this.txtDigerr.Font = new System.Drawing.Font("Palatino Linotype", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDigerr.Location = new System.Drawing.Point(194, 99);
            this.txtDigerr.Multiline = true;
            this.txtDigerr.Name = "txtDigerr";
            this.txtDigerr.Size = new System.Drawing.Size(185, 90);
            this.txtDigerr.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 16.2F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(263, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(357, 59);
            this.label2.TabIndex = 0;
            this.label2.Text = "Bağış Miktarını Seçin";
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 450);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form7";
            this.Text = "Bağış Ekranı";
            this.Load += new System.EventHandler(this.Form7_Load);
            this.pnlCard.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabBagis.ResumeLayout(false);
            this.tlpAmounts.ResumeLayout(false);
            this.tlpAmounts.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void Form7_Load(object sender, EventArgs e)
        {
           
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
           
        }



        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBagis;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TableLayoutPanel tlpAmounts;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn500;
        private System.Windows.Forms.Button btn1000;
        private System.Windows.Forms.Button btn1500;
        private System.Windows.Forms.TextBox txtDiger;
        private System.Windows.Forms.Button btnDevam;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDevamm;
        private System.Windows.Forms.Button btn300;
        private System.Windows.Forms.Button btn400;
        private System.Windows.Forms.Button btnn500;
        private System.Windows.Forms.TextBox txtDigerr;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}