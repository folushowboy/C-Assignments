// See https://aka.ms/new-console-template for more information
using C__Assignments;

//Console.WriteLine("Hello, World!");

List<Student> studentsInfo = new List<Student>();
studentsInfo.Add(new Student { StudentId = 1, FullName = "Odusina Tolulope", Age = 20, Gender = "Male", Department = "Chemistry", Score = 75, Email = "odusinat8@gmail.com" });
studentsInfo.Add(new Student { StudentId = 2, FullName = "Adedeji Deborah", Age = 18, Gender = "Female", Department = "Yoruba", Score = 55, Email = "adedejideborah.com" });
studentsInfo.Add(new Student { StudentId = 3, FullName = "Falaj Ayo", Age = 25, Gender = "Male", Department = "English", Score = 60, Email = "falajayo@gmail.com" });
studentsInfo.Add(new Student { StudentId = 4, FullName = "Oke Emma", Age = 22, Gender = "Male", Department = "Econimics", Score = 45, Email = "okeemaa@gmail.com" });
studentsInfo.Add(new Student { StudentId = 5, FullName = "Aina John", Age = 15, Gender = "Male", Department = "Insurance", Score = 58, Email = "ainajohn@gmail.com" });
studentsInfo.Add(new Student { StudentId = 6, FullName = "Enola Holmes", Age = 10, Gender = "Female", Department = "Creative Art", Score = 80, Email = "enolaholmes@gmail.com" });
studentsInfo.Add(new Student { StudentId = 7, FullName = "Adebayo Rofiat", Age = 30, Gender = "Female", Department = "Elect elect", Score = 66, Email = "adebayorofiat@gmail.com" });
studentsInfo.Add(new Student { StudentId = 8, FullName = "Aguda Blessing", Age = 28, Gender = "Female", Department = "Building", Score = 38, Email = "agudabelssing@gmail.com" });
studentsInfo.Add(new Student { StudentId = 9, FullName = "Oladapo Kemi", Age = 26, Gender = "Female", Department = "Architectural Science", Score = 47, Email = "oladapokemi@gmail.com" });
studentsInfo.Add(new Student { StudentId = 10, FullName = "Nmerole Ben", Age = 14, Gender = "Male", Department = "Zology", Score = 77, Email = "nmerolben@gmail.com" });
studentsInfo.Add(new Student { StudentId = 11, FullName = "Oladipo Ajibola", Age = 29, Gender = "Male", Department = "Botany", Score = 70, Email = "oladipoajibola@gmail.com" });
studentsInfo.Add(new Student { StudentId = 12, FullName = "Aduroja Peace", Age = 27, Gender = "Female", Department = "Physics", Score = 63, Email = "adurojapeace@gmail.com" });
studentsInfo.Add(new Student { StudentId = 13, FullName = "Abioye Newton", Age = 22, Gender = "Male", Department = "Mathimatics", Score = 86, Email = "abioyenewton@gmail.com" });
studentsInfo.Add(new Student { StudentId = 14, FullName = "Oke paul", Age = 16, Gender = "Male", Department = "Statistics", Score = 75, Email = "okepaul@gmail.com" });
studentsInfo.Add(new Student { StudentId = 15, FullName = "Silas Jude", Age = 18, Gender = "Male", Department = "Computer Science", Score = 58, Email = "silajude@gmail.com" });
studentsInfo.Add(new Student { StudentId = 16, FullName = "Adeola Mordecai", Age = 20, Gender = "Male", Department = "Accounting", Score = 61, Email = "eniolamordy@gmail.com" });
studentsInfo.Add(new Student { StudentId = 17, FullName = "Olu Victor", Age = 28, Gender = "Male", Department = "Acturial Science", Score = 77, Email = "oluvictor@gmail.com" });
studentsInfo.Add(new Student { StudentId = 18, FullName = "Isreal Jerry", Age = 30, Gender = "Male", Department = "HKE", Score = 33, Email = "isrealjerry@gmail.com" });
studentsInfo.Add(new Student { StudentId = 19, FullName = "Musa OLa", Age = 12, Gender = "Male", Department = "Guidance and Councelling", Score = 69, Email = "odusinat8@gmail.com" });
studentsInfo.Add(new Student { StudentId = 20, FullName = "Eri Ife", Age = 25, Gender = "Male", Department = "Food Nutrition", Score = 79, Email = "eriife@gmail.com" });

//Student.DisplayNameDeptScore(studentsInfo);
//Student.DisplayStudentAboveSeventy(studentsInfo);
//Student.DisplayStudentBelowFifty(studentsInfo);
//Student.DisplayScoreInDescending(studentsInfo);
//Student.DisplayNameInAsscending(studentsInfo);
Student.DisplayHighestScore(studentsInfo);
Student.DisplayLowestscore(studentsInfo);
Student.DisplayAveragescore(studentsInfo);
Student.DisplayTotalscore(studentsInfo);
Student.DisplayStudentCount(studentsInfo);
Student.DisplayStudentAges(studentsInfo);