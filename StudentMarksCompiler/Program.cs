using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StudentMarksCompiler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int iStudentNumber = 0;
            string sStudentName = "";
            int iStudentGrade = 0;
            string sDone = "";
            double iAverage = 0;
            double iSum = 0;
            string sAllStudents = "";
            string sSearch = "";
            
            List<String> Students = new List<string>();
            List<String> Grades = new List<string>();


            Console.WriteLine("1. Add Student\r\n2. View All Students\r\n3. Calculate Average Grade\r\n4. Search for a Student\r\n5. Exit");
            Console.Write("\nEnter your choice: ");
            int iOption = int.Parse(Console.ReadLine());

            do
            {
                switch (iOption)
                {
                    case 1:
                        do
                        {
                            Console.Write($"\nName of Student {iStudentNumber + 1}: ");
                            sStudentName = Console.ReadLine();

                            if (sStudentName != "")
                            {
                                Console.Write($"Please enter {sStudentName}'s Grade: ");
                                iStudentGrade = int.Parse(Console.ReadLine());

                                iStudentNumber++;
                                iSum += iStudentGrade;


                                while (iStudentGrade < 0 && iStudentGrade > 100)
                                {
                                    Console.WriteLine("\nPlease enter a valid Student Grade: ");
                                    iStudentGrade = int.Parse(Console.ReadLine());

                                    Students.Add(sStudentName);
                                    Grades.Add($"{iStudentGrade}");
                                }

                            }
                            else
                            {
                                Console.WriteLine("Enter a valid Student Name! ");
                            }

                            Console.WriteLine("\nPress Enter to add another student (type 'done' to exit)");
                            sDone = Console.ReadLine().ToLower();

                            StudentList(ref sStudentName, ref iStudentGrade, ref sAllStudents);

                        }
                        while (sDone != "done");

                        Average(iSum, iStudentNumber, ref iAverage);

                        Console.Clear();

                        break;


                    case 2:
                        Console.WriteLine("\nHere is a list of all the students and their grades: \n");
                        Console.WriteLine(sAllStudents + "\n");

                        break;

                    case 3:
                        Console.Write($"\nThe Average Mark was: {iAverage}\n\n");
                        break;

                    case 4:
                        Console.Write("\nStudent you want to search for: ");
                        sStudentName = Console.ReadLine();

                        SearchStudent(Students, Grades,sStudentName, ref sSearch);
                        Console.WriteLine(sSearch + "\n");
                        break;

                    default:
                        Console.WriteLine();

                        Console.WriteLine("\nInvalid Input Enterred!");
                        break;
                }

                Console.WriteLine("1. Add Student\r\n2. View All Students\r\n3. Calculate Average Grade\r\n4. Search for a Student\r\n5. Exit");
                Console.Write("Enter your choice: ");
                iOption = int.Parse(Console.ReadLine());

            }
            while (iOption != 5);

            Console.WriteLine("\nPress any key to exit... ");
            Console.ReadKey();

        }//Main Method
        static double Average(double _iSum, int _iNumberOfStudents, ref double _iAverage)
        {
            _iAverage = _iSum / _iNumberOfStudents;
            _iAverage = Math.Round(_iAverage, 2);

            return _iAverage;
        }
        static string StudentList(ref string _StudentName, ref int _StudentGrade, ref string _AllStudents)
        {
            _AllStudents += String.Format("Student: {0} \nGrade: {1}", _StudentName, $"{_StudentGrade}", "\n");
            _AllStudents += "\n\n";

            return _AllStudents;
        }
        static string SearchStudent(List<string> _Students, List<string> _Grades,string _sStudentName, ref string _sSearch)
        {
            int _iIndex = _Students.IndexOf(_sStudentName);
            if (_iIndex == -1)
            {
                string _sError = "Student doesn't exist in the datebase! \n";
                return _sError;
            }
            else
            {
                _sSearch = $"\nStudent Name: {_Students[_iIndex]} \nGrade: {_Grades[_iIndex]}";
                return _sSearch;
            }
        }
    }
}