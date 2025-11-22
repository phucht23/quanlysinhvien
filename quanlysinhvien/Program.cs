using System;
using System.Collections.Generic;
using System.Linq; // Cần có để sử dụng LINQ

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Tạo danh sách sinh viên
        List<Student> studentList = new List<Student>();
        bool exit = false;

        // Vòng lặp Menu
        while (!exit)
        {
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Xuất/Hiển thị danh sách sinh viên");
            // Các chức năng bổ sung (Bài tập 2B)
            Console.WriteLine("3. Xuất DS SV thuộc khoa 'CNTT'");
            Console.WriteLine("4. Xuất DS SV có điểm TB >= 5.0");
            Console.WriteLine("5. Sắp xếp DS SV theo điểm TB tăng dần");
            Console.WriteLine("6. Xuất DS SV có ĐTB >= 5.0 VÀ thuộc khoa 'CNTT'");
            Console.WriteLine("7. Xuất DS SV có ĐTB cao nhất VÀ thuộc khoa 'CNTT'");
            Console.WriteLine("8. Thống kê số lượng theo Xếp loại");
            Console.WriteLine("0. Thoát");

            Console.Write("Chọn chuc nang (0-8): ");

            string choice = Console.ReadLine();
            Console.WriteLine(); // Xuống dòng cho đẹp

            switch (choice)
            {
                case "1":
                    AddStudent(studentList);
                    break;
                case "2":
                    DisplayStudentList(studentList);
                    break;
                case "3":
                    DisplayStudentsByFaculty(studentList, "CNTT");
                    break;
                case "4":
                    DisplayStudentsWithHighAverageScore(studentList, 5);
                    break;
                case "5":
                    SortStudentsByAverageScore(studentList);
                    break;
                case "6":
                    DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5);
                    break;
                case "7":
                    DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                    break;
                case "8":
                    CountStudentsByGrade(studentList);
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("Kết thúc chương trình.");
                    break;
                default:
                    Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại.");
                    break;
            }
            Console.WriteLine();
        }
    }

    // === CÁC HÀM THỰC HIỆN CHỨC NĂNG ===

    static void AddStudent(List<Student> studentList)
    {
        Console.WriteLine("=== Nhập thông tin sinh viên ===");
        Student student = new Student();
        student.Input();
        studentList.Add(student);
        Console.WriteLine("Thêm sinh viên thành công!");
    }

    static void DisplayStudentList(IEnumerable<Student> students)
    {
        Console.WriteLine("=== Danh sách chi tiết thông tin sinh viên ===");
        if (!students.Any())
        {
            Console.WriteLine("Danh sách trống!");
            return;
        }

        foreach (Student student in students)
        {
            student.Show();
        }
    }

    // === CÁC HÀM SỬ DỤNG LINQ ===

    static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
    {
        Console.WriteLine($"=== Danh sách sinh viên thuộc khoa {faculty} ===");
        var students = studentList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));
        DisplayStudentList(students);
    }

    static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
    {
        Console.WriteLine($"=== Danh sách sinh viên có điểm TB >= {minDTB} ===");
        var students = studentList.Where(s => s.AverageScore >= minDTB);
        DisplayStudentList(students);
    }

    static void SortStudentsByAverageScore(List<Student> studentList)
    {
        Console.WriteLine("=== Danh sách sinh viên được sắp xếp theo điểm trung bình tăng dần ===");
        var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
        DisplayStudentList(sortedStudents);
    }

    static void DisplayStudentsByFacultyAndScore(List<Student> studentList, string faculty, float minDTB)
    {
        Console.WriteLine($"=== Danh sách sinh viên có điểm TB >= {minDTB} và thuộc khoa {faculty} ===");
        var students = studentList.Where(s => s.AverageScore >= minDTB
                                     && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
        DisplayStudentList(students);
    }

    static void DisplayStudentsWithHighestAverageScoreByFaculty(List<Student> studentList, string faculty)
    {
        Console.WriteLine($"=== Danh sách sinh viên khoa {faculty} có điểm TB cao nhất ===");

        var cNttStudents = studentList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));

        if (!cNttStudents.Any())
        {
            Console.WriteLine($"Không có sinh viên nào thuộc khoa {faculty}.");
            return;
        }

        var maxScore = cNttStudents.Max(s => s.AverageScore);
        var highestScorers = cNttStudents.Where(s => s.AverageScore == maxScore);

        DisplayStudentList(highestScorers);
    }

    static void CountStudentsByGrade(List<Student> studentList)
    {
        Console.WriteLine("=== Thống kê số lượng sinh viên theo Xếp loại ===");

        var gradeCounts = studentList
            .GroupBy(s => s.GetXepLoai())
            .Select(g => new
            {
                Grade = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(g => g.Count);

        foreach (var item in gradeCounts)
        {
            Console.WriteLine($"- {item.Grade}: {item.Count} sinh viên");
        }
    }
}