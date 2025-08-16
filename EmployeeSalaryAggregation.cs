using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal class EmployeeSalaryAggregation
    {
        public   static Dictionary<string, int> CalculateTotalSalaries(List<WorkLog> logs)
        {
            return logs
                .GroupBy(log => log.EmployeeName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(log => log.HoursWorked * log.HourlyRate)
                );
        }







        public class WorkLog
        {
            public string EmployeeName { get; set; }
            public int HoursWorked { get; set; }
            public int HourlyRate { get; set; }
        }



    }
}
