using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
 
namespace StudentManagementApp
{
    // Stores the details of one student.
    class Student
    {
        public int StudentID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Course { get; set; }
    }
 
    class Program
    {
        // In-memory storage for student records.
        private static List<Student> students = new List<Student>();
        private static readonly string logFile = "student_log.txt";
 
        static void Main(string[] args)
        {
            bool running = true;
 
            Console.WriteLine("====================================");
            Console.WriteLine("     STUDENT MANAGEMENT SYSTEM");
            Console.WriteLine("====================================");
 
            while (running)
            {
                ShowMenu();
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
 
                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        ViewStudents();
                        break;
                    case "3":
                        SearchStudent();
                        break;
                    case "4":
                        UpdateStudent();
                        break;
                    case "5":
                        DeleteStudent();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Thank you. Program closed.");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please select 1 to 6.");
                        break;
                }
            }
        }
 
        // Displays the available operations.
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student by ID");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Exit");
        }
 
        // Reads a positive integer and keeps asking until input is valid.
        static int ReadPositiveInteger(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out number) && number > 0)
                    return number;
 
                Console.WriteLine("Please enter a valid positive number.");
            }
        }
 
        // Writes an activity message to the log file.
        static void WriteLog(string message)
        {
            try
            {
                File.AppendAllText(
                    logFile,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    " - " + message + Environment.NewLine
                );
            }
            catch (IOException ex)
            {
                Console.WriteLine("Logging error: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Cannot write to log file: " + ex.Message);
            }
        }
 
        // CREATE: Adds a new student record.
        static void AddStudent()
        {
            int id = ReadPositiveInteger("Enter Student ID: ");
 
            if (students.Any(s => s.StudentID == id))
            {
                Console.WriteLine("A student with this ID already exists.");
                return;
            }
 
            Console.Write("Enter Name: ");
            string name = (Console.ReadLine() ?? "").Trim();
 
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }
 
            int age = ReadPositiveInteger("Enter Age: ");
 
            Console.Write("Enter Course: ");
            string course = (Console.ReadLine() ?? "").Trim();
 
            if (string.IsNullOrWhiteSpace(course))
            {
                Console.WriteLine("Course cannot be empty.");
                return;
            }
 
            Student student = new Student
            {
                StudentID = id,
                Name = name,
                Age = age,
                Course = course
            };
 
            students.Add(student);
            Console.WriteLine("Student record added successfully.");
            WriteLog("Created student record. ID: " + id);
        }
 
        // READ: Displays all records.
        static void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student records found.");
                return;
            }
 
            Console.WriteLine();
            Console.WriteLine("{0,-12} {1,-20} {2,-8} {3,-20}",
                "Student ID", "Name", "Age", "Course");
            Console.WriteLine(new string('-', 62));
 
            foreach (Student student in students)
            {
                Console.WriteLine("{0,-12} {1,-20} {2,-8} {3,-20}",
                    student.StudentID, student.Name, student.Age, student.Course);
            }
        }
 
        // READ: Finds and displays one record using its ID.
        static void SearchStudent()
        {
            int id = ReadPositiveInteger("Enter Student ID to search: ");
            Student student = students.FirstOrDefault(s => s.StudentID == id);
 
            if (student == null)
            {
                Console.WriteLine("Student record not found.");
                return;
            }
 
            Console.WriteLine("Student ID : " + student.StudentID);
            Console.WriteLine("Name       : " + student.Name);
            Console.WriteLine("Age        : " + student.Age);
            Console.WriteLine("Course     : " + student.Course);
        }
 
        // UPDATE: Changes the details of an existing student.
        static void UpdateStudent()
        {
            int id = ReadPositiveInteger("Enter Student ID to update: ");
            Student student = students.FirstOrDefault(s => s.StudentID == id);
 
            if (student == null)
            {
                Console.WriteLine("Student record not found.");
                return;
            }
 
            Console.Write("Enter new name: ");
            string name = (Console.ReadLine() ?? "").Trim();
 
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Update cancelled.");
                return;
            }
 
            int age = ReadPositiveInteger("Enter new age: ");
 
            Console.Write("Enter new course: ");
            string course = (Console.ReadLine() ?? "").Trim();
 
            if (string.IsNullOrWhiteSpace(course))
            {
                Console.WriteLine("Course cannot be empty. Update cancelled.");
                return;
            }
 
            student.Name = name;
            student.Age = age;
            student.Course = course;
 
            Console.WriteLine("Student record updated successfully.");
            WriteLog("Updated student record. ID: " + id);
        }
 
        // DELETE: Removes a student record using its ID.
        static void DeleteStudent()
        {
            int id = ReadPositiveInteger("Enter Student ID to delete: ");
            Student student = students.FirstOrDefault(s => s.StudentID == id);
 
            if (student == null)
            {
                Console.WriteLine("Student record not found.");
                return;
            }
 
            students.Remove(student);
            Console.WriteLine("Student record deleted successfully.");
            WriteLog("Deleted student record. ID: " + id);
        }
    }
}