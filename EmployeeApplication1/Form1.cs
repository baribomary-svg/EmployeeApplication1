using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication1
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

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            try
            {
                PartTimeEmployee partTimeEmployee = new PartTimeEmployee(
                    txtFirstname.Text,
                    txtLastname.Text,
                    txtDepartment.Text,
                    txtJobTitle.Text);

                int hoursWorked = Convert.ToInt32(txtTotalHoursWorked.Text);
                double ratePerHour = Convert.ToDouble(txtRatePerHour.Text);
                partTimeEmployee.ComputeSalary(hoursWorked, ratePerHour);

                lblFirstName.Text = partTimeEmployee.FirstName;
                lblLastName.Text = partTimeEmployee.LastName;
                lblBasicSalary.Text = partTimeEmployee.getSalary().ToString("N2");
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter valid numeric values for hours worked and rate per hour.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }
    }
}
