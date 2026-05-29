using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Labtest_1___Admiral_Homestay___D032410347
{
    public partial class AdmiralHomestay : Form
    {
     
        List<string> prevdetails = new List<string>();
        public AdmiralHomestay(List<string> detail)
        {
            InitializeComponent();

            

            prevdetails = detail;

            foreach(var i in prevdetails)
            {
                listBox.Items.Add(i);
            }

        }
        int i = -1;
        private void Totalll_Click(object sender, EventArgs e)
        {

            TimeSpan selangHari = dateTimePicker2.Value.Date - dateTimePicker1.Value.Date;
            int jumlahHari = (int)selangHari.TotalDays;

            if (double.TryParse(price.Text, out double kadarSewa))
            {
                double total = jumlahHari * kadarSewa;

                label2.Text = total.ToString("N2"); 
                lblDays.Text = jumlahHari.ToString() + " Days";
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void AdmiralHomestay_Load(object sender, EventArgs e)
        {
            if (imageListHomestay.Images.Count > 0)
            {
                pictureBox2.Image = imageListHomestay.Images[0];
                label3.Text = namarumah[0];
                price.Text = pricelist[0].ToString("F2");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        int idx = 0;
        double[] pricelist = { 500.00, 450.00, 400.00, 350.00};
        string[] namarumah = { "rumah 1", "rumah 2", "rumah 3", "rumah 4"};
        private void NextBtn_Click(object sender, EventArgs e)
        {
            if (idx < imageListHomestay.Images.Count - 1)
            {
                idx++;

                pictureBox2.Image = imageListHomestay.Images[idx];
                label3.Text = namarumah[idx];
                price.Text = pricelist[idx].ToString("F2");
            }
        }

        private void previousBtn_Click(object sender, EventArgs e)
        {
            if (idx > 0)
            {
                idx--;
                pictureBox2.Image = imageListHomestay.Images[idx];
                label3.Text = namarumah[idx];
                price.Text = pricelist[idx].ToString("F2");
            }
        }
       

        private void listBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
          
        }

        private void startLbl_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
           
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
