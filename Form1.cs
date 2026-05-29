using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labtest_1___Admiral_Homestay___D032410347
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<string> info = new List<string>();

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void NoncheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (NoncheckBox.Checked)
            {
                nationalityLbl.Visible = true;
                nationalityBox.Visible = true;
                passportLbl.Visible = true;
                passportBox.Visible = true;
            }
           
            else
            {
                nationalityLbl.Visible = false;
                nationalityBox.Visible = false;
                passportLbl.Visible = false;
                passportBox.Visible = false;
            }
        }

        private void AddressBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void nameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void nextBtn_Click(object sender, EventArgs e)
        {
            if (nameBox.Text == "")
            {
                MessageBox.Show("Please enter your Name");
            }
            else if (AddressBox.Text == string.Empty)
            {
                MessageBox.Show("Please enter your Address");
            }
            else if (NumBox.Text == string.Empty)
            {
                MessageBox.Show("Please enter your phone number");
            }
            else
            {
                
                info.Clear();

              
                info.Add(nameBox.Text);
                info.Add(AddressBox.Text);
                info.Add(NumBox.Text);
                info.Add(CarBox.Text);

                if (NoncheckBox.Checked)
                {
                    if (nationalityBox.Text == string.Empty)
                    {
                        MessageBox.Show("Please enter your nationality");
                    }
                    else if (passportBox.Text == string.Empty)
                    {
                        MessageBox.Show("Please enter your passport");
                    }
                    else
                    {
                        info.Add(nationalityBox.Text);
                        info.Add(passportBox.Text);

                        AdmiralHomestay form2 = new AdmiralHomestay(info);
                        form2.Show();
                        this.Hide();
                    }
                }
                else
                {
                   
                    AdmiralHomestay form2 = new AdmiralHomestay(info);
                    form2.Show();
                    this.Hide();
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Title_Click(object sender, EventArgs e)
        {

        }

        private void O_Click(object sender, EventArgs e)
        {

        }

        private void M_Click(object sender, EventArgs e)
        {

        }

        private void S_Click(object sender, EventArgs e)
        {

        }

        private void T_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void NumBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void CarBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void nationalityBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passportBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passportLbl_Click(object sender, EventArgs e)
        {

        }
    }
}
