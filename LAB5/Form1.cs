using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace LAB5
{
    public partial class Form1 : Form
    {
        private bool checkBox1_Checked;
        double R1, R2, R3, V1, V2, V3, I, Volt, r23;
        public Form1()
        {
            
            InitializeComponent();
            pictureBox1.Image = Properties.Resources.Circuit1;

        }
      
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            R1 = Double.Parse(textBox1.Text);
            R2 = Double.Parse(textBox5.Text);
            R3 = Double.Parse(textBox6.Text);
            Volt = trackBar1.Value;
            if (R3 > 0)
            {
                r23 = (R2 * R3) / (R2 + R3);
            }
            else
            {
                r23 = R2;
            }
            double rTotal = R1 + r23;
            double iTotal = Volt / rTotal;
            double V1 = iTotal * R1;
            double V2 = (iTotal * R2 * R1) / (R1 + R2);
            double V3 = (R3 > 0) ? iTotal * R3 : 0;
            textBoxV1.Text = V1.ToString();
            textBoxV2.Text = V2.ToString();
            textBoxV3.Text = V3.ToString();
            textBoxI.Text = iTotal.ToString();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (chkbxRemoveR3.Checked)
            {
                pictureBox1.Image = Properties.Resources.Circuit2;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.Circuit1;
            }
            if (chkbxRemoveR3.Checked)
            {
                label3.Visible = false;
                label4.Visible = false;
                textBox6.Visible = false;
                textBoxV3.Visible = false;
                textBox6.Text = "0";
            }
            else
            {
                label3.Visible = true;
                label4.Visible = true;
                textBox6.Visible = true;
                textBoxV3.Visible = true;
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            Volt = trackBar1.Value;
            textBox8.Text = Volt.ToString();
            R1 = Double.Parse(textBox1.Text);
            R2 = Double.Parse(textBox5.Text);
            R3 = Double.Parse(textBox6.Text);
            if (R3 > 0)
            {
                r23 = (R2 * R3) / (R2 + R3);
            }
            else
            {
                r23 = R2;
            }
            double rTotal = R1 + r23;
            double iTotal = Volt / rTotal;
            double V1 = iTotal * R1;
            double V2 = (iTotal * R2 * R1) / (R1 + R2);
            double V3 = (R3 > 0) ? iTotal * R3 : 0;
            textBoxV1.Text = V1.ToString();
            textBoxV2.Text = V2.ToString();
            textBoxV3.Text = V3.ToString();
            textBoxI.Text = iTotal.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
