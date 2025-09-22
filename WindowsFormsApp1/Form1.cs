using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class From : Form
    {
        public static string Fname;
        public static string Lname;
        public static string gmail;
        public static bool sms;
        public static bool report;
        public static bool trepotr;
        


        public From()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fname = textBox1.Text;
            Lname = textBox3.Text;
            gmail = textBox2.Text;
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                sms = true;
                label4.Text = "(Sms Charge May Be Applyed)";
            }
            else
            {
                sms = false;
                label4.Text = ".";
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                report = true;
            }
            else
            {
                report = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                trepotr = true;
                label2.Text = "(Sms Charge May Be Applyed)";
            }
            else
            {
                trepotr = false;
                label2.Text = ".";
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void From_Load(object sender, EventArgs e)
        {

        }
    }
}
