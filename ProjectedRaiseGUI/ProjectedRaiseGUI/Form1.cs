using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectedRaiseGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            double currentSalary = Convert.ToDouble(salary.Text);

            double raise = currentSalary * 0.04;

            double nextSalary = currentSalary + raise;

            outputLabel.Text = "With a 4% increase, next year's salary would be $" + nextSalary;
        }
    }
}
