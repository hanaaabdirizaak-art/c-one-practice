using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;using System;

using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace practice_chapter5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }


        private void btncalculater_Click(object sender, EventArgs e)
        {
            //creating variables
            string studentname;
            double programming, database, networking;
            //reading names
            studentname = txtstudentname.Text.Trim();
            if (studentname == "")
            {

                MessageBox.Show("please insert the full name");
                return;
            }
            try
            {
                programming = double.Parse(txtprogramming.Text);
                database = double.Parse(txtdatabase.Text);
                networking = double.Parse(txtnetworking.Text);
                //checking validation marks
                if (!validateMarks(programming, database, networking))
                {
                    MessageBox.Show("please ha udhaxeeyo 0-100");
                    return;
                }
                double sums = sum(programming, database, networking);
                lbltotal.Text = sums.ToString();
                //double averages=average(programming,database,networking);
                double avg = averagess(sums);
                lblaverageee.Text = avg.ToString("F2");
                //calculate grade
                string grade = grades(avg);
                lblgrade.Text = grade;
                string status = resultStatus(avg);
                lblresult.Text = status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxa loo ogolyhy double oo kaliya");

            }
        }
        //creating methods
        //Validation method= checking (marks >0<100)
        public bool validateMarks(double p, double d, double n)
        {
            //making decicion
            if (p < 0 || p > 100 && d < 0 || d > 100 && n < 0 || n > 100)
            {
                return false;
            }
            return true;
        }

        public double sum(double p, double d, double n)
        {
            //Create local variable to store sum
            double sum = p + d + n;
            return sum;
        }
        //Createfunction to calculate average
        //public double average(double p, double d, double n) { 
        //    double total= p + d + n;
        //    double average = total/3;
        //    return average;
        //}
        public double averagess(double total)
        {

            double average = total / 3.0;
            return average;
        }
        //calculate the grade
        public string grades(double grades)
        {
            if (grades >= 90)
            {
                return "A";
            }
            else if (grades >= 50)
            {
                return "Pass";
            }
            else
                return "Fail";

        }
        public string resultStatus(double avg)
        {
            if (avg >= 50)
                return "Pass";
            else
                return "Fail";
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click_1(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }

}
        
            
