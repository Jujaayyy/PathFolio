namespace OOP_FINAL_PROJECT
{
    partial class MainPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainPage));
            this.select2_btn = new System.Windows.Forms.Button();
            this.select1_btn = new System.Windows.Forms.Button();
            this.profile2 = new System.Windows.Forms.Label();
            this.profile1 = new System.Windows.Forms.Label();
            this.pathfolio_hdr = new System.Windows.Forms.Label();
            this.logout_btn = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // select2_btn
            // 
            this.select2_btn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.select2_btn.Location = new System.Drawing.Point(641, 572);
            this.select2_btn.Name = "select2_btn";
            this.select2_btn.Size = new System.Drawing.Size(112, 33);
            this.select2_btn.TabIndex = 12;
            this.select2_btn.Text = "SELECT";
            this.select2_btn.UseVisualStyleBackColor = false;
            this.select2_btn.Click += new System.EventHandler(this.select2_btn_Click);
            // 
            // select1_btn
            // 
            this.select1_btn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.select1_btn.Location = new System.Drawing.Point(309, 572);
            this.select1_btn.Name = "select1_btn";
            this.select1_btn.Size = new System.Drawing.Size(112, 33);
            this.select1_btn.TabIndex = 11;
            this.select1_btn.Text = "SELECT";
            this.select1_btn.UseVisualStyleBackColor = false;
            this.select1_btn.Click += new System.EventHandler(this.select1_btn_Click);
            // 
            // profile2
            // 
            this.profile2.AutoSize = true;
            this.profile2.BackColor = System.Drawing.Color.Transparent;
            this.profile2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.profile2.Location = new System.Drawing.Point(604, 480);
            this.profile2.Name = "profile2";
            this.profile2.Size = new System.Drawing.Size(186, 25);
            this.profile2.TabIndex = 10;
            this.profile2.Text = "Deocampo, Jason";
            // 
            // profile1
            // 
            this.profile1.AutoSize = true;
            this.profile1.BackColor = System.Drawing.Color.Transparent;
            this.profile1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.profile1.Location = new System.Drawing.Point(285, 480);
            this.profile1.Name = "profile1";
            this.profile1.Size = new System.Drawing.Size(159, 25);
            this.profile1.TabIndex = 9;
            this.profile1.Text = "Arañador, Julia";
            // 
            // pathfolio_hdr
            // 
            this.pathfolio_hdr.AutoSize = true;
            this.pathfolio_hdr.BackColor = System.Drawing.Color.Transparent;
            this.pathfolio_hdr.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pathfolio_hdr.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pathfolio_hdr.Location = new System.Drawing.Point(225, 93);
            this.pathfolio_hdr.Name = "pathfolio_hdr";
            this.pathfolio_hdr.Size = new System.Drawing.Size(615, 32);
            this.pathfolio_hdr.TabIndex = 8;
            this.pathfolio_hdr.Text = "PATHFOLIO: YOUR PATH IN A PORTFOLIO";
            // 
            // logout_btn
            // 
            this.logout_btn.AutoSize = true;
            this.logout_btn.BackColor = System.Drawing.Color.Transparent;
            this.logout_btn.LinkColor = System.Drawing.Color.Black;
            this.logout_btn.Location = new System.Drawing.Point(972, 20);
            this.logout_btn.Name = "logout_btn";
            this.logout_btn.Size = new System.Drawing.Size(66, 16);
            this.logout_btn.TabIndex = 7;
            this.logout_btn.TabStop = true;
            this.logout_btn.Text = "LOG OUT";
            this.logout_btn.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.logout_btn_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(110, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(847, 80);
            this.label1.TabIndex = 23;
            this.label1.Text = resources.GetString("label1.Text");
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1062, 673);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.select2_btn);
            this.Controls.Add(this.select1_btn);
            this.Controls.Add(this.profile2);
            this.Controls.Add(this.profile1);
            this.Controls.Add(this.pathfolio_hdr);
            this.Controls.Add(this.logout_btn);
            this.DoubleBuffered = true;
            this.Name = "MainPage";
            this.Text = "PathFolio: Your Path in a Portfolio";
            this.Load += new System.EventHandler(this.MainPage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button select2_btn;
        private System.Windows.Forms.Button select1_btn;
        private System.Windows.Forms.Label profile2;
        private System.Windows.Forms.Label profile1;
        private System.Windows.Forms.Label pathfolio_hdr;
        private System.Windows.Forms.LinkLabel logout_btn;
        private System.Windows.Forms.Label label1;
    }
}