using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parameterized_Constructor_StudentClass_Program
{
    class Student
    {
        int Sid;
        string Sname;
        double Smarks;


        public Student()
        {
            Sid = 1;
            Sname = "Ravi";
            Smarks = 450;
        }


        public Student(int sid, string sname, double smarks)
        {
            Sid = sid;
            Sname = sname;
            Smarks = smarks;
        }


        public void StudentDetails()
        {
            Console.WriteLine("Student Id is: " + Sid);
            Console.WriteLine("Student Name is: " + Sname);
            Console.WriteLine("Student Marks are: " + Smarks);
        }
    }

    internal class student
    {
        static void Main(string[] args)
        {

            Student s = new Student();
            s.StudentDetails();

            Console.WriteLine();


            Student stu = new Student(101, "Anil", 490);
            stu.StudentDetails();

            Console.ReadLine();
        }
    }
}


