using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label12.Text = From.Fname;
            label13.Text = From.Lname;
            label14.Text = From.gmail;
            bool sms = From.sms;
            bool report = From.report;
            bool treport = From.trepotr;

            if (sms == true)
            {
                label5.Text = "V";
            }
            if (report == true) 
            {
                label6.Text = "V";
            }
            if (treport == true)
            {
                label7.Text = "V";
            }



        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void Form2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Space)
            {
                this.Close();
                
            }
        }
    }
}
