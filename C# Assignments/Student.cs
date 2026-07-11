using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Assignments
{
    internal class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Department { get; set; }
        public int Score { get; set; }
        public string Email { get; set; }

        public static void DisplayNameDeptScore(List<Student> student)
        {
            foreach(Student info in student)
            {
                Console.WriteLine($"FullName: {info.FullName}. Dept: {info.Department}. Score: {info.Score}");
            }
        }

        public static void DisplayStudentAboveSeventy(List<Student> student)
        {
            var studentAboveSeventy = from x in student
                                      where x.Score >= 70
                                      select x;
            foreach (Student info in studentAboveSeventy)
            {
                Console.WriteLine($"{info.FullName} scored {info.Score}");
            }
        }

        public static void DisplayStudentBelowFifty(List<Student> student)
        {
            var studentBelowFifty = from x in student
                                    where x.Score <= 50
                                    select x;
            foreach (Student info in studentBelowFifty)
            {
                Console.WriteLine($"{info.FullName} scored {info.Score}");
            }
        }

        public static void DisplayScoreInDescending(List<Student> student)
        {
            var scoreInDescending = student.OrderByDescending( x => x.Score);
            foreach (Student info in scoreInDescending)
            {
                Console.WriteLine($"{info.FullName} scored {info.Score}");
            }
        }

        public static void DisplayNameInAsscending(List<Student> student)
        {
            var nameInAsscending = student.OrderBy(x => x.FullName);
            foreach (Student info in nameInAsscending)
            {
                Console.WriteLine($"{info.FullName} scored {info.Score}");
            }
        }

        //public static void DisplayHighestscore(List<Student> student)
        //{
        //    var highestScore = student.Max(x => x.Score);
        //    Console.WriteLine($"{highestScore}");
        //}

        public static void DisplayHighestScore(List<Student> students)
        {
            int highestScore = students.Max(x => x.Score);

            var topStudents = students.Where(x => x.Score == highestScore);

            foreach (Student info in topStudents)
            {
                Console.WriteLine($"{info.FullName} had the Highest score {info.Score}");
            }
        }

        //public static void DisplayLowestscore(List<Student> student)
        //{
        //    var highestScore = student.Min(x => x.Score);
        //    Console.WriteLine($"{highestScore}");
        //}


        public static void DisplayLowestscore(List<Student> students)
        {
            int lowestScore = students.Min(x => x.Score);

            var leastStudents = students.Where(x => x.Score == lowestScore);

            foreach (Student info in leastStudents)
            {
                Console.WriteLine($"{info.FullName} had the Lowest score {info.Score}");
            }
        }

        public static void DisplayAveragescore(List<Student> student)
        {
            var AverageScore = student.Average(x => x.Score);
            Console.WriteLine($"{AverageScore}");
        }

        public static void DisplayTotalscore(List<Student> student)
        {
            var totalScore = student.Sum(x => x.Score);
            Console.WriteLine($"{totalScore}");
        }

        public static void DisplayStudentCount(List<Student> student)
        {
            var studentCount = student.Count();
            Console.WriteLine($"{studentCount}");
        }

        public static void DisplayStudentAges(List<Student> student)
        {
            var StudentAges = student.Where(x => x.Age >= 18 && x.Age <= 25);
            foreach(var studentAge in StudentAges)
            {
                Console.WriteLine($"{studentAge.FullName} is {studentAge.Age} years old");
            }
        }
    }


}
