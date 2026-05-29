namespace Labtest_1___Admiral_Homestay___D032410347
{
    partial class AdmiralHomestay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdmiralHomestay));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.NextBtn = new System.Windows.Forms.Button();
            this.previousBtn = new System.Windows.Forms.Button();
            this.listBox = new System.Windows.Forms.ListBox();
            this.startLbl = new System.Windows.Forms.Label();
            this.returnLbl = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.Total = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.price = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDays = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.imageListHomestay = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.MediumBlue;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(803, 352);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(57, 34);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(256, 256);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // NextBtn
            // 
            this.NextBtn.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.NextBtn.Location = new System.Drawing.Point(335, 315);
            this.NextBtn.Name = "NextBtn";
            this.NextBtn.Size = new System.Drawing.Size(75, 23);
            this.NextBtn.TabIndex = 2;
            this.NextBtn.Text = "Next > ";
            this.NextBtn.UseVisualStyleBackColor = false;
            this.NextBtn.Click += new System.EventHandler(this.NextBtn_Click);
            // 
            // previousBtn
            // 
            this.previousBtn.BackColor = System.Drawing.SystemColors.Window;
            this.previousBtn.Location = new System.Drawing.Point(24, 315);
            this.previousBtn.Name = "previousBtn";
            this.previousBtn.Size = new System.Drawing.Size(75, 23);
            this.previousBtn.TabIndex = 3;
            this.previousBtn.Text = "< Previous";
            this.previousBtn.UseVisualStyleBackColor = false;
            this.previousBtn.Click += new System.EventHandler(this.previousBtn_Click);
            // 
            // listBox
            // 
            this.listBox.FormattingEnabled = true;
            this.listBox.Location = new System.Drawing.Point(450, 34);
            this.listBox.Name = "listBox";
            this.listBox.ScrollAlwaysVisible = true;
            this.listBox.Size = new System.Drawing.Size(245, 95);
            this.listBox.TabIndex = 4;
            this.listBox.SelectedIndexChanged += new System.EventHandler(this.listBox_SelectedIndexChanged);
            // 
            // startLbl
            // 
            this.startLbl.AutoSize = true;
            this.startLbl.BackColor = System.Drawing.Color.MediumBlue;
            this.startLbl.ForeColor = System.Drawing.SystemColors.Info;
            this.startLbl.Location = new System.Drawing.Point(365, 169);
            this.startLbl.Name = "startLbl";
            this.startLbl.Size = new System.Drawing.Size(55, 13);
            this.startLbl.TabIndex = 5;
            this.startLbl.Text = "Date Start";
            this.startLbl.Click += new System.EventHandler(this.startLbl_Click);
            // 
            // returnLbl
            // 
            this.returnLbl.AutoSize = true;
            this.returnLbl.BackColor = System.Drawing.Color.MediumBlue;
            this.returnLbl.ForeColor = System.Drawing.SystemColors.Info;
            this.returnLbl.Location = new System.Drawing.Point(365, 203);
            this.returnLbl.Name = "returnLbl";
            this.returnLbl.Size = new System.Drawing.Size(65, 13);
            this.returnLbl.TabIndex = 6;
            this.returnLbl.Text = "Date Return";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(450, 163);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 7;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(450, 203);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker2.TabIndex = 8;
            this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // Total
            // 
            this.Total.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.Total.Location = new System.Drawing.Point(517, 270);
            this.Total.Name = "Total";
            this.Total.Size = new System.Drawing.Size(133, 47);
            this.Total.TabIndex = 9;
            this.Total.Text = "Total Amount, RM\r\n";
            this.Total.UseVisualStyleBackColor = false;
            this.Total.Click += new System.EventHandler(this.Totalll_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.MediumBlue;
            this.label1.ForeColor = System.Drawing.SystemColors.Info;
            this.label1.Location = new System.Drawing.Point(568, 241);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Daily Rental Rate, RM";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // price
            // 
            this.price.AutoSize = true;
            this.price.BackColor = System.Drawing.Color.MediumBlue;
            this.price.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price.ForeColor = System.Drawing.SystemColors.Info;
            this.price.Location = new System.Drawing.Point(685, 239);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(14, 16);
            this.price.TabIndex = 11;
            this.price.Text = "0";
            this.price.Click += new System.EventHandler(this.label2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.MediumBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(665, 279);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 31);
            this.label2.TabIndex = 12;
            this.label2.Text = "0";
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.BackColor = System.Drawing.Color.MediumBlue;
            this.lblDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDays.ForeColor = System.Drawing.SystemColors.Info;
            this.lblDays.Location = new System.Drawing.Point(665, 176);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(64, 24);
            this.lblDays.TabIndex = 13;
            this.lblDays.Text = "0 days";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.MediumBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Info;
            this.label3.Location = new System.Drawing.Point(189, 312);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 24);
            this.label3.TabIndex = 14;
            this.label3.Text = "rumah";
            // 
            // imageListHomestay
            // 
            this.imageListHomestay.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListHomestay.ImageStream")));
            this.imageListHomestay.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListHomestay.Images.SetKeyName(0, "BED.jpg");
            this.imageListHomestay.Images.SetKeyName(1, "BED 2.jpg");
            this.imageListHomestay.Images.SetKeyName(2, "BED 4.jpg");
            this.imageListHomestay.Images.SetKeyName(3, "189232217.jpg");
            // 
            // AdmiralHomestay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 352);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblDays);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.price);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Total);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.returnLbl);
            this.Controls.Add(this.startLbl);
            this.Controls.Add(this.listBox);
            this.Controls.Add(this.previousBtn);
            this.Controls.Add(this.NextBtn);
            this.Controls.Add(this.pictureBox1);
            this.Name = "AdmiralHomestay";
            this.Text = "AdmiralHomestay";
            this.Load += new System.EventHandler(this.AdmiralHomestay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button NextBtn;
        private System.Windows.Forms.Button previousBtn;
        private System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.Label startLbl;
        private System.Windows.Forms.Label returnLbl;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button Total;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label price;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ImageList imageListHomestay;
    }
}