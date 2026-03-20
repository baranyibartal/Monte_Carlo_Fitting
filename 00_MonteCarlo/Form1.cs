using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using System.Globalization;

namespace _00_MonteCarlo
{
    public partial class Form1 : Form
    {

        // Data arrays
        double[] X;          
        double[] Ydata;       
        double[] Yfit;

        // Fitting parameters
        double A = 1.0;
        double Tau = 100.0;
        double T = 80.0;
        double Beta = 0.5;
        double DeltaPercent = 5.0;

        double CurrentE = 0;
        Random rand = new Random();   

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Main chart
            chartData.Series.Clear();
            chartData.Series.Add("Data");
            chartData.Series.Add("Fit");
            chartData.Series["Data"].ChartType = SeriesChartType.Point;
            chartData.Series["Data"].Color = System.Drawing.Color.Blue;
            chartData.Series["Data"].MarkerSize = 4;
            chartData.Series["Fit"].ChartType = SeriesChartType.Line;
            chartData.Series["Fit"].Color = System.Drawing.Color.Red;
            chartData.Series["Fit"].BorderWidth = 2;

            // Energy chart (now it exists!)
            chartEnergy.Series.Clear();
            chartEnergy.Series.Add("Energy");
            chartEnergy.Series["Energy"].ChartType = SeriesChartType.Line;
            chartEnergy.Series["Energy"].Color = System.Drawing.Color.Black;

            chartData.ChartAreas[0].AxisX.Title = "Time (t)";
            chartData.ChartAreas[0].AxisY.Title = "Amplitude (Y)";
            chartEnergy.ChartAreas[0].AxisX.Title = "Step";
            chartEnergy.ChartAreas[0].AxisY.Title = "Energy E";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {

                // Load data from file
                ofd.Filter = "Text files (*.txt)|*.txt";
                if (ofd.ShowDialog() == DialogResult.OK)
                {

                    string[] lines = File.ReadAllLines(ofd.FileName);
                    int n = lines.Length;
                    X = new double[n];
                    Ydata = new double[n];
                    Yfit = new double[n];

                    for (int i = 0; i < n; i++)
                    {
                        string[] parts = lines[i].Split(new char[] { ' ', '\t' },
                            StringSplitOptions.RemoveEmptyEntries);

                        if (parts.Length < 2)
                            continue;   

                        X[i] = i;

                        Ydata[i] = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                    }

                    // Plot the loaded data
                    chartData.Series["Data"].Points.Clear();
                    for (int i = 0; i < n; i++)
                        chartData.Series["Data"].Points.AddXY(X[i], Ydata[i]);

                    
                    UpdateFitArray(A, Tau, T);
                    CurrentE = CalculateEnergy();
                    PlotCurrentFit();

                    MessageBox.Show($"Loaded {n} points!\nInitial Energy = {CurrentE:F3}\n\nClick Start to begin fitting", "Great success! 👍");
                }
            }
        }

        // Update the Yfit array based on the current parameters
        private void UpdateFitArray(double a, double tau, double period)
        {
            for (int i = 0; i < X.Length; i++)
            {
                double t = X[i];
                Yfit[i] = a * Math.Exp(-t / tau) * Math.Sin(2 * Math.PI * t / period);
            }
        }

        // Calculate the L1 energy between Ydata and Yfit
        private double CalculateEnergy()
        {
            double e = 0;
            for (int i = 0; i < Ydata.Length; i++)
                e += Math.Abs(Ydata[i] - Yfit[i]);
            return e;
        }

        private void PlotCurrentFit()
        {
            chartData.Series["Fit"].Points.Clear();
            for (int i = 0; i < X.Length; i++)
                chartData.Series["Fit"].Points.AddXY(X[i], Yfit[i]);
        }

        private void label5_Click(object sender, EventArgs e)
        {        }
        private void label3_Click(object sender, EventArgs e)
        {        }
        private void label1_Click(object sender, EventArgs e)
        {        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // Read current values from TextBoxes
            A = double.Parse(txtA.Text);
            Tau = double.Parse(txtTau.Text);
            T = double.Parse(txtT.Text);
            Beta = double.Parse(txtBeta.Text);
            DeltaPercent = double.Parse(txtDelta.Text);
            int maxSteps = int.Parse(txtSteps.Text);

            // Create a timestamped filename to avoid overwriting previous runs
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string filename = $"fit_history_{timestamp}.txt";

            using (StreamWriter sw = new StreamWriter(filename, false))
            {
                sw.WriteLine($"Step\tA\tTau\tT\tEnergy");

                chartEnergy.Series["Energy"].Points.Clear();
                chartEnergy.Series["Energy"].Points.AddXY(0, CurrentE);

                int stagnantCount = 0;

                // Metropolis algorithm
                for (int step = 1; step <= maxSteps; step++)
                {
                    double newA = A;
                    double newTau = Tau;
                    double newT = T;

                    // If checkboxes are checked, new parameters with random change
                    if (checkA.Checked) newA += A * (rand.NextDouble() - 0.5) * DeltaPercent / 50.0;
                    if (checkTau.Checked) newTau += Tau * (rand.NextDouble() - 0.5) * DeltaPercent / 50.0;
                    if (checkT.Checked) newT += T * (rand.NextDouble() - 0.5) * DeltaPercent / 50.0;

                    // Ensure parameters stay above zero
                    if (newTau <= 0.001) newTau = 0.001;
                    if (newT <= 0.01) newT = 0.01;

                    UpdateFitArray(newA, newTau, newT);
                    double newE = CalculateEnergy();


                    // Decide whether to accept the new parameters or not
                    double deltaE = newE - CurrentE;
                    bool accept = (deltaE < 0) || (rand.NextDouble() < Math.Exp(-Beta * deltaE));

                    if (accept)
                    {
                        A = newA;
                        Tau = newTau;
                        T = newT;
                        CurrentE = newE;

                        PlotCurrentFit();
                        chartEnergy.Series["Energy"].Points.AddXY(step, CurrentE);


                        // Save to file every step
                        sw.WriteLine($"{step}\t{A:F6}\t{Tau:F6}\t{T:F6}\t{CurrentE:F6}");

                        stagnantCount = 0;
                    }
                    else
                    {
                        stagnantCount++;
                    }

                    // Stoppin critierion: if energy hasn't improved for 100 steps, stop
                    if (stagnantCount >= 100)
                    {
                        MessageBox.Show($"Stopped early after {step} steps\nEnergy change was < 1e-6 for 100 consecutive steps.", "Stopping Criterion");
                        break;
                    }

                    // Refresh charts every 50 steps to keep UI responsive
                    if (step % 50 == 0)
                    {
                        chartData.Refresh();
                        chartEnergy.Refresh();
                        Application.DoEvents();
                    }

                }

                // Write the best parameters back to the TextBoxes
                txtA.Text = A.ToString("F3");
                txtTau.Text = Tau.ToString("F3");
                txtT.Text = T.ToString("F3");

                MessageBox.Show($"Finished {maxSteps} steps!\nFinal Energy = {CurrentE:F3}\n\nParameters updated in TextBoxes, data saved in 'fit_history.txt'\n\nClick Start again to continue!", "*Happy noises* 👍");
            }
        }

        // Reset parameters to default values
        private void btnReset_Click(object sender, EventArgs e)
        {
            A = 1.0;
            Tau = 100.0;
            T = 80.0;
            Beta = 0.5;
            DeltaPercent = 5.0;

            txtA.Text = "1,0";
            txtTau.Text = "100";
            txtT.Text = "80";
            txtBeta.Text = "0,5";
            txtDelta.Text = "5";
            txtSteps.Text = "1000";


            checkA.Checked = true;
            checkTau.Checked = true;
            checkT.Checked = true;

            UpdateFitArray(A, Tau, T);
            CurrentE = CalculateEnergy();
            PlotCurrentFit();

            chartEnergy.Series["Energy"].Points.Clear();
            chartEnergy.Series["Energy"].Points.AddXY(0, CurrentE);

            MessageBox.Show("Full reset to default values!", "Reset");
        }

        private void chart1_Click(object sender, EventArgs e)
        {        }

        private void chartData_Click(object sender, EventArgs e)
        {        }


        // Info button to explain the theory behind the algorithm and how to use it
        private void btnInfo_Click(object sender, EventArgs e)
        {
            string info = @"Monte Carlo - Metropolis Fitting

THEORETICAL BACKGROUND:
We want to fit the function:
    y(t) = A * e^(-t/τ) * sin(2πt/T)

to the measured data points Ydata.

We minimize the L1 energy:
    E = Σ |Ydata[i] - Yfit[i]|

Algorithm:
1. Start with current parameters θ = (A, τ, T)
2. Propose new parameters θ' by adding small random changes
3. Calculate new energy E'
4. Accept θ' if E' < E (always better)
   or with probability p = exp(-β * (E' - E)) even if worse

What is β?
• High β → 'cold' → almost only downhill moves (fast but can get stuck)
• Low β  → 'hot'  → accepts worse moves → explores more (can escape local minima)

Parameters you control:
• A, τ, T          → amplitude, decay time, period
• Random step %    → how big the random jumps are
• β (inverse temp) → controls exploration vs exploitation
• Number of steps  → number of iterations to run

Click 'Start' to run the algorithm. The red curve will try to fit the blue data points.";

            MessageBox.Show(info, "Monte Carlo Fitting - Theory");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }



        private void chart1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
