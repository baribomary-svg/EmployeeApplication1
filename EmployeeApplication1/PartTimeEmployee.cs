using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeInterface;

namespace EmployeeApplication1
{
    internal class PartTimeEmployee : Employee
    {
        private string firstname;
        private string lastname;
        private string department;
        private string jobTitle;
        private double basicSalary;

        public PartTimeEmployee(string fname, string lname, string dept, string job)
        {
           firstname = fname;
            lastname = lname;
           department = dept;
            jobTitle = job;
        }

        public string FirstName
        {
            get
            {
                return firstname;
            }
            set
            {
                firstname = value;

            }
        }

            public string LastName
        {
            get
            {
                return lastname;
            }
            set
            {
                lastname = value;
            }
        }
        public string Department
        {
            get
            {
                return department;
            }
            set
            {
                department = value;
            }
        }

            public string JobTitle
        {
            get
            {
                return jobTitle;
            }
            set
            {
                jobTitle = value;
            }
        }
            public double BasicSalary
        {
            get
            {
                return basicSalary;
            }
           
        
        }


        public void ComputeSalary(int hoursWorked, double ratePerHour)
        {
            basicSalary = hoursWorked * ratePerHour;

        }
        public double getSalary()
        {
            return basicSalary;
        }



    }
}
