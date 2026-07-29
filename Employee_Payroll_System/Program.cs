using System;
using System.Reflection;

namespace Employee_Payroll_System
{
    interface ICalculatedSalary
    {
        double CalculateSalary();
    }


    class FullTime : ICalculatedSalary
    {

        Double salary, da, hra;

        string emp_id, emp_name;

        public void getData()
        {

            Console.WriteLine("Enter emp Id : ");
            emp_id = Console.ReadLine();

            Console.WriteLine("Enter emp name : ");
            emp_name = Console.ReadLine();

            Console.WriteLine("Enter Basic Salary : ");
            salary = Convert.ToDouble(Console.ReadLine());
        }


        public double CalculateSalary()
        {
            da = salary * 0.20;   // 20% DA
            hra = salary * 0.10;  // 10% HRA

            salary = salary + da + hra;

            return salary;
        }
    }

    class PartTime : ICalculatedSalary
    {

        Double salary, da, hra;

        string emp_id, emp_name;

        public void getData()
        {

            Console.WriteLine("Enter emp Id : ");
            emp_id = Console.ReadLine();

            Console.WriteLine("Enter emp name : ");
            emp_name = Console.ReadLine();

            Console.WriteLine("Enter Basic Salary : ");
            salary = Convert.ToDouble(Console.ReadLine());


        }


        public double CalculateSalary()
        {
            return salary;
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;

            FullTime fullTime = new FullTime();
            PartTime partTime = new PartTime();


            Console.WriteLine("Enter 1) if you are Full time Employee ");
            Console.WriteLine("Enter 2) if you are Part Time Employee ");
            choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                fullTime.getData();

                ICalculatedSalary emp = fullTime;

                Console.WriteLine("\n===== FULL TIME EMPLOYEE =====");
                Console.WriteLine("Total Salary : " + emp.CalculateSalary());
            }
            else if (choice == 2)
            {
                partTime.getData();

                ICalculatedSalary emp = partTime;

                Console.WriteLine("\n===== PART TIME EMPLOYEE =====");
                Console.WriteLine("Total Salary : " + emp.CalculateSalary());
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }


        }

    }
}

