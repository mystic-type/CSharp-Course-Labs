using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LAB6
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            lblEq.Visible = false;
        }

        private void btnGen_Click(object sender, EventArgs e)
        {
            
            double a = Convert.ToDouble(txtA.Text);
            double b = Convert.ToDouble(txtB.Text);
            double c = Convert.ToDouble(txtC.Text);
            double minX = Convert.ToDouble(txtMinX.Text);
            double maxX = Convert.ToDouble(txtMaxX.Text);
            double minY = Convert.ToDouble(txtMinY.Text);
            double maxY = Convert.ToDouble(txtMaxY.Text);
            int numPoints = Convert.ToInt32(txtNumPoints.Text);
            lblEq.Text = "y=" + a + "x^2 + " + b + "x + " + c;
            lblEq.Visible = true;

            // Create chart
            chart1.Series.Clear();
            chart1.Series.Add("Parabola");
            chart1.Series["Parabola"].ChartType = SeriesChartType.Line;
            chart1.Series["Parabola"].Color = Color.Blue;

            // Calculate x and y values
            double[] xValues = new double[numPoints];
            double[] yValues = new double[numPoints];
            double x = minX;
            double xStep = (maxX - minX) / (numPoints - 1);
            for (int i = 0; i < numPoints; i++)
            {
                xValues[i] = x;
                yValues[i] = a * x * x + b * x + c;
                x += xStep;
            }

            // Set chart axes
            chart1.ChartAreas[0].AxisX.Minimum = minX;
            chart1.ChartAreas[0].AxisX.Maximum = maxX;
            chart1.ChartAreas[0].AxisY.Minimum = minY;
            chart1.ChartAreas[0].AxisY.Maximum = maxY;

            // Add data to chart
            chart1.Series["Parabola"].Points.DataBindXY(xValues, yValues);
        }
    }
}
