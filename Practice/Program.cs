using System;
using System.IO;

namespace StudentGradeManagementSystem
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                UI.DrawHeader();
                UI.DrawLine();

                Console.WriteLine("1. Create a New Record of Student");
                Console.WriteLine("2. Enter Marks for Student Record");
                Console.WriteLine("3. Update Marks for Student Record");
                Console.WriteLine("4. Display a Student Record");
                Console.WriteLine("5. Quit the Program");

                UI.DrawLine();
                Console.Write("Choose an option.(1 to 5): ");

                try
                {
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            StudentService.CreateNewRecord();
                            break;
                        case 2:
                            StudentService.EnterMarks();
                            break;
                        case 3:
                            StudentService.UpdateMarks();
                            break;
                        case 4:
                            StudentService.DisplayRecord();
                            break;
                        case 5:
                            return;
                        default:
                            Console.WriteLine("Invalid menu choice.");
                            UI.Pause();
                            break;
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid choice. Please enter a number from 1 to 5 only");
                    Console.ReadKey();
                }
            }
        }
    }

    // ========================= STUDENT CLASS =========================
    class Student
    {
        public int StudentNumber { get; set; }
        public string StudentName { get; set; }

        public string FilePath => StudentNumber + ".txt";

        public void SaveBasicInfo()
        {
            using (StreamWriter writer = new StreamWriter(FilePath))
            {
                writer.WriteLine("Student Name : " + StudentName);
                writer.WriteLine("Student Number : " + StudentNumber);
                writer.WriteLine();
            }
        }

        public void SaveMarks(float[] marks, float average, string result, bool isUpdate)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                string label = isUpdate ? "Updated Marks : " : "Marks : ";
                writer.WriteLine(label + string.Join(", ", marks));
                writer.WriteLine("Average : " + average.ToString("0.00"));
                writer.WriteLine("Result : " + result);
                writer.WriteLine();
            }
        }

        public static bool Exists(int studentNumber)
        {
            return File.Exists(studentNumber + ".txt");
        }

        public static string GetFilePath(int studentNumber)
        {
            return studentNumber + ".txt";
        }
    }

    // ========================= SERVICE CLASS =========================
    class StudentService
    {
        public static void CreateNewRecord()
        {
            Console.Clear();
            UI.DrawHeader();
            UI.DrawLine();

            string name;
            do
            {
                Console.Write("Enter Name of Student: ");
                name = Console.ReadLine().Trim();
            }
            while (string.IsNullOrWhiteSpace(name) || !IsValidName(name));

            Random rnd = new Random();
            int studentNumber;
            string file;

            do
            {
                studentNumber = rnd.Next(10000000, 99999999);
                file = studentNumber + ".txt";
            }
            while (File.Exists(file));

            Student student = new Student
            {
                StudentName = name,
                StudentNumber = studentNumber
            };

            student.SaveBasicInfo();

            Console.WriteLine("\nStudent record has been created successfully.");
            Console.WriteLine("Student Name : " + name);
            Console.WriteLine("Student Number : " + studentNumber);

            UI.Pause();
        }

        public static void EnterMarks()
        {
            Console.Clear();
            UI.DrawHeader();
            UI.DrawLine();

            Console.Write("Please enter student number: ");
            int studentNumber = int.Parse(Console.ReadLine());

            if (!Student.Exists(studentNumber))
            {
                Console.WriteLine("Invalid student number....");
                UI.Pause();
                return;
            }

            float[] marks = GetMarks();
            float average = CalculateAverage(marks);
            string result = CalculateResult(marks);

            Student student = new Student { StudentNumber = studentNumber };
            student.SaveMarks(marks, average, result, false);

            Console.WriteLine("\nAll marks have been saved.");
            UI.Pause();
        }

        public static void UpdateMarks()
        {
            Console.Clear();
            UI.DrawHeader();
            UI.DrawLine();

            Console.Write("Please enter student number: ");
            int studentNumber = int.Parse(Console.ReadLine());

            if (!Student.Exists(studentNumber))
            {
                Console.WriteLine("Invalid student number....");
                UI.Pause();
                return;
            }

            float[] marks = GetMarks();
            float average = CalculateAverage(marks);
            string result = CalculateResult(marks);

            Student student = new Student { StudentNumber = studentNumber };
            student.SaveMarks(marks, average, result, true);

            Console.WriteLine("\nAll marks have been updated.");
            UI.Pause();
        }

        public static void DisplayRecord()
        {
            Console.Clear();
            UI.DrawHeader();
            UI.DrawLine();

            Console.Write("Please enter Student Number: ");
            int studentNumber = int.Parse(Console.ReadLine());

            string file = Student.GetFilePath(studentNumber);

            if (!File.Exists(file))
            {
                Console.WriteLine("Student record not found.");
                UI.Pause();
                return;
            }

            Console.Clear();
            UI.DrawHeader();
            UI.DrawLine();

            Console.WriteLine(File.ReadAllText(file));

            UI.DrawLine();
            UI.Pause();
        }

        private static float[] GetMarks()
        {
            float[] marks = new float[6];

            for (int i = 0; i < 6; i++)
            {
                while (true)
                {
                    Console.Write($"Enter mark for subject {i + 1} (0-100): ");

                    if (float.TryParse(Console.ReadLine(), out float input) &&
                        input >= 0 && input <= 100)
                    {
                        marks[i] = input;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Please enter marks between 0 and 100.");
                    }
                }
            }

            return marks;
        }

        private static float CalculateAverage(float[] marks)
        {
            float total = 0;
            foreach (float m in marks) total += m;
            return total / 6.0f;
        }

        private static string CalculateResult(float[] marks)
        {
            foreach (float m in marks)
            {
                if (m < 40) return "Fail";
            }
            return "Pass";
        }

        private static bool IsValidName(string name)
        {
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                    return false;
            }
            return true;
        }
    }

    // ========================= UI CLASS =========================
    class UI
    {
        public static void DrawHeader()
        {
            Console.WriteLine("*************************************");
            Console.WriteLine("*  STUDENT GRADE MANAGEMENT SYSTEM  *");
            Console.WriteLine("*************************************");
        }

        public static void DrawLine()
        {
            Console.WriteLine("------------------------------------");
        }

        public static void Pause()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
    }
}