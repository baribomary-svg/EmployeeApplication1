using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EmployeeInterface
{
public interface Employee
    {
      string FirstName { get; set; }
        string LastName { get; set; }
        string Department { get; set; }
        string JobTitle { get; set; }
        double BasicSalary { get;}

        void ComputeSalary(int hoursWorked, double ratePerHour);
        

    }
}
