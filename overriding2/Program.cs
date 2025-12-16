using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace overriding2
{
    class Employee
    {
        public double grosssal;
        internal virtual void Calgrosssal(double basic)
        {
            double hra = 0.4 * basic;
            grosssal = basic + hra;
            Console.WriteLine("Employee gross sal is" + grosssal);
        }
    }
    class Manager : Employee
    {
        internal override void Calgrosssal(double basic)
        {
            double hra = 0.4 * basic;
            double da = 0.3 * basic;
            base.grosssal = basic + hra + da;
            Console.WriteLine("Manager gross sal is" + grosssal);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.Calgrosssal(10000);
        }
    }
}
