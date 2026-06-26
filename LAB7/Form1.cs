using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB7
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {

            string[] linesd = File.ReadAllLines(@"Resources\dict.txt");

            string[] linesp = File.ReadAllLines(@"Resources\pal.txt");

            int[][] ints = new int[38][];
            ints[0] = new int[26];
            ints[1] = new int[26];
            ints[2] = new int[26];
            ints[3] = new int[26];
            ints[4] = new int[26];
            ints[5] = new int[26];
            ints[6] = new int[26];
            ints[7] = new int[26];
            ints[8] = new int[26];
            ints[9] = new int[26];
            ints[10] = new int[26];
            ints[11] = new int[26];
            ints[12] = new int[26];
            ints[13] = new int[26];
            ints[14] = new int[26];
            ints[15] = new int[26];
            ints[16] = new int[26];
            ints[17] = new int[26];
            ints[18] = new int[26];
            ints[19] = new int[26];
            ints[20] = new int[26];
            ints[21] = new int[26];
            ints[22] = new int[26];
            ints[23] = new int[26];
            ints[24] = new int[26];
            ints[25] = new int[26];
            ints[26] = new int[26];
            ints[27] = new int[26];
            ints[28] = new int[26];
            ints[29] = new int[26];
            ints[30] = new int[26];
            ints[31] = new int[26];
            ints[32] = new int[26];
            ints[33] = new int[26];
            ints[34] = new int[26];
            ints[35] = new int[26];
            ints[36] = new int[26];
            ints[37] = new int[26];
            Histo.Histogram.CreateHistogram(ints[0], linesd[0]);
            Histo.Histogram.CreateHistogram(ints[1], linesd[1]);
            Histo.Histogram.CreateHistogram(ints[2], linesd[2]);
            Histo.Histogram.CreateHistogram(ints[3], linesd[3]);
            Histo.Histogram.CreateHistogram(ints[4], linesd[4]);
            Histo.Histogram.CreateHistogram(ints[5], linesd[5]);
            Histo.Histogram.CreateHistogram(ints[6], linesd[6]);
            Histo.Histogram.CreateHistogram(ints[7], linesd[7]);
            Histo.Histogram.CreateHistogram(ints[8], linesd[8]);
            Histo.Histogram.CreateHistogram(ints[9], linesd[9]);
            Histo.Histogram.CreateHistogram(ints[10], linesd[10]);
            Histo.Histogram.CreateHistogram(ints[11], linesd[11]);
            Histo.Histogram.CreateHistogram(ints[12], linesd[12]);
            Histo.Histogram.CreateHistogram(ints[13], linesd[13]);
            Histo.Histogram.CreateHistogram(ints[14], linesd[14]);
            Histo.Histogram.CreateHistogram(ints[15], linesd[15]);
            Histo.Histogram.CreateHistogram(ints[16], linesd[16]);
            Histo.Histogram.CreateHistogram(ints[17], linesp[0]);
            Histo.Histogram.CreateHistogram(ints[18], linesp[1]);
            Histo.Histogram.CreateHistogram(ints[19], linesp[2]);
            Histo.Histogram.CreateHistogram(ints[20], linesp[3]);
            Histo.Histogram.CreateHistogram(ints[21], linesp[4]);
            Histo.Histogram.CreateHistogram(ints[22], linesp[5]);
            Histo.Histogram.CreateHistogram(ints[23], linesp[6]);
            Histo.Histogram.CreateHistogram(ints[24], linesp[7]);
            Histo.Histogram.CreateHistogram(ints[25], linesp[8]);
            Histo.Histogram.CreateHistogram(ints[26], linesp[9]);
            Histo.Histogram.CreateHistogram(ints[27], linesp[10]);
            Histo.Histogram.CreateHistogram(ints[28], linesp[11]);
            Histo.Histogram.CreateHistogram(ints[29], linesp[12]);
            Histo.Histogram.CreateHistogram(ints[30], linesp[13]);
            Histo.Histogram.CreateHistogram(ints[31], linesp[14]);
            Histo.Histogram.CreateHistogram(ints[32], linesp[15]);
            Histo.Histogram.CreateHistogram(ints[33], linesp[16]);
            Histo.Histogram.CreateHistogram(ints[34], linesp[17]);
            Histo.Histogram.CreateHistogram(ints[35], linesp[18]);
            Histo.Histogram.CreateHistogram(ints[36], linesp[19]);
            Histo.Histogram.CreateHistogram(ints[37], linesp[20]);
            for (int i = 0; i <= 16; i++)
            {


                for (int j = 0; j <= 20; j++)
                {
                    bool check = true;
                    for (int k = 0; k <= 25; k++)
                    {
                        if (ints[i][k] != ints[j + 17][k])
                        {
                            check = false;
                        }


                    }
                    if (check)
                    {
                        TxtBox1.Text += linesd[i] + " -----> " + linesp[j] + "\n";
                    }
                }

            }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
