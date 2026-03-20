namespace _00_MonteCarlo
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDelta = new System.Windows.Forms.TextBox();
            this.txtT = new System.Windows.Forms.TextBox();
            this.txtTau = new System.Windows.Forms.TextBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtBeta = new System.Windows.Forms.TextBox();
            this.txtSteps = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.chartData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnInfo = new System.Windows.Forms.Button();
            this.checkA = new System.Windows.Forms.CheckBox();
            this.checkTau = new System.Windows.Forms.CheckBox();
            this.checkT = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chartEnergy = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartData)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEnergy)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Initial A:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Initial τ:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Initial T:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(170, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Random step %:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Beta:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 285);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Number of steps:";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtDelta
            // 
            this.txtDelta.Location = new System.Drawing.Point(188, 195);
            this.txtDelta.Name = "txtDelta";
            this.txtDelta.Size = new System.Drawing.Size(100, 31);
            this.txtDelta.TabIndex = 6;
            this.txtDelta.Text = "5";
            // 
            // txtT
            // 
            this.txtT.Location = new System.Drawing.Point(188, 147);
            this.txtT.Name = "txtT";
            this.txtT.Size = new System.Drawing.Size(100, 31);
            this.txtT.TabIndex = 7;
            this.txtT.Text = "80";
            // 
            // txtTau
            // 
            this.txtTau.Location = new System.Drawing.Point(188, 97);
            this.txtTau.Name = "txtTau";
            this.txtTau.Size = new System.Drawing.Size(100, 31);
            this.txtTau.TabIndex = 8;
            this.txtTau.Text = "100";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(188, 48);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(100, 31);
            this.txtA.TabIndex = 9;
            this.txtA.Text = "1,0";
            // 
            // txtBeta
            // 
            this.txtBeta.Location = new System.Drawing.Point(188, 242);
            this.txtBeta.Name = "txtBeta";
            this.txtBeta.Size = new System.Drawing.Size(100, 31);
            this.txtBeta.TabIndex = 10;
            this.txtBeta.Text = "0,5";
            // 
            // txtSteps
            // 
            this.txtSteps.Location = new System.Drawing.Point(188, 285);
            this.txtSteps.Name = "txtSteps";
            this.txtSteps.Size = new System.Drawing.Size(100, 31);
            this.txtSteps.TabIndex = 11;
            this.txtSteps.Text = "1000";
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(172, 50);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 50);
            this.btnLoad.TabIndex = 12;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(17, 338);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(140, 50);
            this.btnStart.TabIndex = 13;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(194, 338);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(140, 50);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // chartData
            // 
            chartArea1.Name = "ChartArea1";
            this.chartData.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartData.Legends.Add(legend1);
            this.chartData.Location = new System.Drawing.Point(405, 36);
            this.chartData.Name = "chartData";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartData.Series.Add(series1);
            this.chartData.Size = new System.Drawing.Size(1192, 805);
            this.chartData.TabIndex = 15;
            this.chartData.Text = "chart1";
            this.chartData.Click += new System.EventHandler(this.chartData_Click);
            // 
            // btnInfo
            // 
            this.btnInfo.Location = new System.Drawing.Point(38, 50);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(100, 50);
            this.btnInfo.TabIndex = 17;
            this.btnInfo.Text = "Info";
            this.btnInfo.UseVisualStyleBackColor = true;
            this.btnInfo.Click += new System.EventHandler(this.btnInfo_Click);
            // 
            // checkA
            // 
            this.checkA.AutoSize = true;
            this.checkA.Checked = true;
            this.checkA.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkA.Location = new System.Drawing.Point(306, 50);
            this.checkA.Name = "checkA";
            this.checkA.Size = new System.Drawing.Size(28, 27);
            this.checkA.TabIndex = 18;
            this.checkA.UseVisualStyleBackColor = true;
            // 
            // checkTau
            // 
            this.checkTau.AutoSize = true;
            this.checkTau.Checked = true;
            this.checkTau.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkTau.Location = new System.Drawing.Point(306, 100);
            this.checkTau.Name = "checkTau";
            this.checkTau.Size = new System.Drawing.Size(28, 27);
            this.checkTau.TabIndex = 19;
            this.checkTau.UseVisualStyleBackColor = true;
            // 
            // checkT
            // 
            this.checkT.AutoSize = true;
            this.checkT.Checked = true;
            this.checkT.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkT.Location = new System.Drawing.Point(306, 152);
            this.checkT.Name = "checkT";
            this.checkT.Size = new System.Drawing.Size(28, 27);
            this.checkT.TabIndex = 20;
            this.checkT.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtSteps);
            this.groupBox1.Controls.Add(this.checkT);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.checkTau);
            this.groupBox1.Controls.Add(this.btnReset);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnStart);
            this.groupBox1.Controls.Add(this.checkA);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtDelta);
            this.groupBox1.Controls.Add(this.txtT);
            this.groupBox1.Controls.Add(this.txtTau);
            this.groupBox1.Controls.Add(this.txtA);
            this.groupBox1.Controls.Add(this.txtBeta);
            this.groupBox1.Location = new System.Drawing.Point(38, 169);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(348, 408);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Fitting Paramters              ";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // chartEnergy
            // 
            chartArea2.Name = "ChartArea1";
            this.chartEnergy.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartEnergy.Legends.Add(legend2);
            this.chartEnergy.Location = new System.Drawing.Point(38, 870);
            this.chartEnergy.Name = "chartEnergy";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartEnergy.Series.Add(series2);
            this.chartEnergy.Size = new System.Drawing.Size(1559, 613);
            this.chartEnergy.TabIndex = 22;
            this.chartEnergy.Text = "chart1";
            this.chartEnergy.Click += new System.EventHandler(this.chart1_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1644, 1516);
            this.Controls.Add(this.chartEnergy);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnInfo);
            this.Controls.Add(this.chartData);
            this.Controls.Add(this.btnLoad);
            this.Name = "Form1";
            this.Text = "Monte Carlo Fitting";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartData)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEnergy)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDelta;
        private System.Windows.Forms.TextBox txtT;
        private System.Windows.Forms.TextBox txtTau;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtBeta;
        private System.Windows.Forms.TextBox txtSteps;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartData;
        private System.Windows.Forms.Button btnInfo;
        private System.Windows.Forms.CheckBox checkA;
        private System.Windows.Forms.CheckBox checkTau;
        private System.Windows.Forms.CheckBox checkT;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEnergy;
    }
}

