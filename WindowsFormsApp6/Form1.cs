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

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            Series series = chart1.Series.Add("x^4+6*x^3+10*x^2-4x-6");
            int n = Convert.ToInt32(numericUpDown1.Value);
            series.BorderWidth = n;
            if (radioButton1.Checked)
            {
                series.ChartType = SeriesChartType.Spline;
            }

            if (radioButton2.Checked)
            {
                series.ChartType = SeriesChartType.Line;
            }

            if (radioButton3.Checked)
            {
                series.ChartType = SeriesChartType.Point;
            }

            if (radioButton4.Checked)
            {
                series.Color = Color.Red;
            }

            if (radioButton5.Checked)
            {
                series.Color = Color.Blue;
            }

            if (radioButton6.Checked)
            {
                series.Color = Color.Black;
            }

            if (radioButton7.Checked)
            {
                series.Color = Color.Green;
            }
            double xn = double.Parse(textBox1.Text);
            double xk = double.Parse(textBox2.Text);
            double xh = double.Parse(textBox3.Text);
            for (double x = xn; x <= xk; x += xh)
            {
                double y = Math.Pow(x, 4) + 6 * Math.Pow(x, 3) + 10 * Math.Pow(x, 2) - 4 * x - 6;
                series.Points.AddXY(x, y);
            }
        }
    }
}
