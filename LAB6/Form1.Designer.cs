namespace LAB6
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageParameters = new System.Windows.Forms.TabPage();
            this.lblC = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.tabPageBounds = new System.Windows.Forms.TabPage();
            this.txtNumPoints = new System.Windows.Forms.TextBox();
            this.lblNumPoints = new System.Windows.Forms.Label();
            this.txtMinY = new System.Windows.Forms.TextBox();
            this.txtMaxY = new System.Windows.Forms.TextBox();
            this.txtMinX = new System.Windows.Forms.TextBox();
            this.txtMaxX = new System.Windows.Forms.TextBox();
            this.lblYMin = new System.Windows.Forms.Label();
            this.lblYMax = new System.Windows.Forms.Label();
            this.lblXMin = new System.Windows.Forms.Label();
            this.lblXMax = new System.Windows.Forms.Label();
            this.tabPageDisplay = new System.Windows.Forms.TabPage();
            this.btnGen = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblEq = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageParameters.SuspendLayout();
            this.tabPageBounds.SuspendLayout();
            this.tabPageDisplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageParameters);
            this.tabControl1.Controls.Add(this.tabPageBounds);
            this.tabControl1.Controls.Add(this.tabPageDisplay);
            this.tabControl1.Location = new System.Drawing.Point(40, 34);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(677, 376);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageParameters
            // 
            this.tabPageParameters.Controls.Add(this.lblC);
            this.tabPageParameters.Controls.Add(this.lblB);
            this.tabPageParameters.Controls.Add(this.lblA);
            this.tabPageParameters.Controls.Add(this.txtC);
            this.tabPageParameters.Controls.Add(this.txtB);
            this.tabPageParameters.Controls.Add(this.txtA);
            this.tabPageParameters.Location = new System.Drawing.Point(4, 22);
            this.tabPageParameters.Name = "tabPageParameters";
            this.tabPageParameters.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageParameters.Size = new System.Drawing.Size(669, 350);
            this.tabPageParameters.TabIndex = 0;
            this.tabPageParameters.Text = "Equation Parameters";
            this.tabPageParameters.UseVisualStyleBackColor = true;
            // 
            // lblC
            // 
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(253, 199);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(17, 13);
            this.lblC.TabIndex = 5;
            this.lblC.Text = "C:";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(253, 154);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(17, 13);
            this.lblB.TabIndex = 4;
            this.lblB.Text = "B:";
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(253, 112);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(17, 13);
            this.lblA.TabIndex = 3;
            this.lblA.Text = "A:";
            // 
            // txtC
            // 
            this.txtC.Location = new System.Drawing.Point(276, 196);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(100, 20);
            this.txtC.TabIndex = 2;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(276, 151);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(100, 20);
            this.txtB.TabIndex = 1;
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(276, 109);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(100, 20);
            this.txtA.TabIndex = 0;
            // 
            // tabPageBounds
            // 
            this.tabPageBounds.Controls.Add(this.txtNumPoints);
            this.tabPageBounds.Controls.Add(this.lblNumPoints);
            this.tabPageBounds.Controls.Add(this.txtMinY);
            this.tabPageBounds.Controls.Add(this.txtMaxY);
            this.tabPageBounds.Controls.Add(this.txtMinX);
            this.tabPageBounds.Controls.Add(this.txtMaxX);
            this.tabPageBounds.Controls.Add(this.lblYMin);
            this.tabPageBounds.Controls.Add(this.lblYMax);
            this.tabPageBounds.Controls.Add(this.lblXMin);
            this.tabPageBounds.Controls.Add(this.lblXMax);
            this.tabPageBounds.Location = new System.Drawing.Point(4, 22);
            this.tabPageBounds.Name = "tabPageBounds";
            this.tabPageBounds.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBounds.Size = new System.Drawing.Size(669, 350);
            this.tabPageBounds.TabIndex = 1;
            this.tabPageBounds.Text = "Axis Bounds";
            this.tabPageBounds.UseVisualStyleBackColor = true;
            // 
            // txtNumPoints
            // 
            this.txtNumPoints.Location = new System.Drawing.Point(240, 253);
            this.txtNumPoints.Name = "txtNumPoints";
            this.txtNumPoints.Size = new System.Drawing.Size(100, 20);
            this.txtNumPoints.TabIndex = 9;
            // 
            // lblNumPoints
            // 
            this.lblNumPoints.AutoSize = true;
            this.lblNumPoints.Location = new System.Drawing.Point(182, 256);
            this.lblNumPoints.Name = "lblNumPoints";
            this.lblNumPoints.Size = new System.Drawing.Size(49, 13);
            this.lblNumPoints.TabIndex = 8;
            this.lblNumPoints.Text = "# Points:";
            // 
            // txtMinY
            // 
            this.txtMinY.Location = new System.Drawing.Point(240, 214);
            this.txtMinY.Name = "txtMinY";
            this.txtMinY.Size = new System.Drawing.Size(100, 20);
            this.txtMinY.TabIndex = 7;
            // 
            // txtMaxY
            // 
            this.txtMaxY.Location = new System.Drawing.Point(240, 174);
            this.txtMaxY.Name = "txtMaxY";
            this.txtMaxY.Size = new System.Drawing.Size(100, 20);
            this.txtMaxY.TabIndex = 6;
            // 
            // txtMinX
            // 
            this.txtMinX.Location = new System.Drawing.Point(240, 132);
            this.txtMinX.Name = "txtMinX";
            this.txtMinX.Size = new System.Drawing.Size(100, 20);
            this.txtMinX.TabIndex = 5;
            // 
            // txtMaxX
            // 
            this.txtMaxX.Location = new System.Drawing.Point(240, 85);
            this.txtMaxX.Name = "txtMaxX";
            this.txtMaxX.Size = new System.Drawing.Size(100, 20);
            this.txtMaxX.TabIndex = 4;
            // 
            // lblYMin
            // 
            this.lblYMin.AutoSize = true;
            this.lblYMin.Location = new System.Drawing.Point(173, 217);
            this.lblYMin.Name = "lblYMin";
            this.lblYMin.Size = new System.Drawing.Size(61, 13);
            this.lblYMin.TabIndex = 3;
            this.lblYMin.Text = "Y-Minimum:";
            // 
            // lblYMax
            // 
            this.lblYMax.AutoSize = true;
            this.lblYMax.Location = new System.Drawing.Point(170, 177);
            this.lblYMax.Name = "lblYMax";
            this.lblYMax.Size = new System.Drawing.Size(64, 13);
            this.lblYMax.TabIndex = 2;
            this.lblYMax.Text = "Y-Maximum:";
            // 
            // lblXMin
            // 
            this.lblXMin.AutoSize = true;
            this.lblXMin.Location = new System.Drawing.Point(170, 132);
            this.lblXMin.Name = "lblXMin";
            this.lblXMin.Size = new System.Drawing.Size(61, 13);
            this.lblXMin.TabIndex = 1;
            this.lblXMin.Text = "X-Minimum:";
            // 
            // lblXMax
            // 
            this.lblXMax.AutoSize = true;
            this.lblXMax.Location = new System.Drawing.Point(170, 88);
            this.lblXMax.Name = "lblXMax";
            this.lblXMax.Size = new System.Drawing.Size(64, 13);
            this.lblXMax.TabIndex = 0;
            this.lblXMax.Text = "X-Maximum:";
            // 
            // tabPageDisplay
            // 
            this.tabPageDisplay.Controls.Add(this.lblEq);
            this.tabPageDisplay.Controls.Add(this.btnGen);
            this.tabPageDisplay.Controls.Add(this.chart1);
            this.tabPageDisplay.Location = new System.Drawing.Point(4, 22);
            this.tabPageDisplay.Name = "tabPageDisplay";
            this.tabPageDisplay.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDisplay.Size = new System.Drawing.Size(669, 350);
            this.tabPageDisplay.TabIndex = 2;
            this.tabPageDisplay.Text = "Graph Display";
            this.tabPageDisplay.UseVisualStyleBackColor = true;
            // 
            // btnGen
            // 
            this.btnGen.Location = new System.Drawing.Point(59, 162);
            this.btnGen.Name = "btnGen";
            this.btnGen.Size = new System.Drawing.Size(82, 38);
            this.btnGen.TabIndex = 1;
            this.btnGen.Text = "Generate";
            this.btnGen.UseVisualStyleBackColor = true;
            this.btnGen.Click += new System.EventHandler(this.btnGen_Click);
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(179, 19);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea";
            series1.Legend = "Legend1";
            series1.Name = "Series";
            series2.ChartArea = "ChartArea";
            series2.Legend = "Legend1";
            series2.Name = "series";
            this.chart1.Series.Add(series1);
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(464, 300);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // lblEq
            // 
            this.lblEq.AutoSize = true;
            this.lblEq.Location = new System.Drawing.Point(56, 115);
            this.lblEq.Name = "lblEq";
            this.lblEq.Size = new System.Drawing.Size(70, 13);
            this.lblEq.TabIndex = 2;
            this.lblEq.Text = "y=ax^2+bx+c";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPageParameters.ResumeLayout(false);
            this.tabPageParameters.PerformLayout();
            this.tabPageBounds.ResumeLayout(false);
            this.tabPageBounds.PerformLayout();
            this.tabPageDisplay.ResumeLayout(false);
            this.tabPageDisplay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageParameters;
        private System.Windows.Forms.TabPage tabPageBounds;
        private System.Windows.Forms.TabPage tabPageDisplay;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtMinY;
        private System.Windows.Forms.TextBox txtMaxY;
        private System.Windows.Forms.TextBox txtMinX;
        private System.Windows.Forms.TextBox txtMaxX;
        private System.Windows.Forms.Label lblYMin;
        private System.Windows.Forms.Label lblYMax;
        private System.Windows.Forms.Label lblXMin;
        private System.Windows.Forms.Label lblXMax;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.TextBox txtNumPoints;
        private System.Windows.Forms.Label lblNumPoints;
        private System.Windows.Forms.Button btnGen;
        private System.Windows.Forms.Label lblEq;
    }
}

