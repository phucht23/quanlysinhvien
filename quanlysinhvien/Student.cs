using System;

public class Student
{
    // 1. Fields (Trường dữ liệu)
    private string studentID;
    private string fullName;
    private float averageScore;
    private string faculty;

    // 2. Properties (Thuộc tính)
    public string StudentID { get => studentID; set => studentID = value; }
    public string FullName { get => fullName; set => fullName = value; }
    public float AverageScore { get => averageScore; set => averageScore = value; }
    public string Faculty { get => faculty; set => faculty = value; }

    // 3. Constructors (Hàm khởi tạo)
    public Student()
    {
    }

    public Student(string studentID, string fullName, float averageScore, string faculty)
    {
        this.studentID = studentID;
        this.fullName = fullName;
        this.averageScore = averageScore;
        this.faculty = faculty;
    }

    // 4. Methods (Phương thức)
    public void Input()
    {
        Console.Write("Nhập MSSV:");
        StudentID = Console.ReadLine();
        Console.Write("Nhập Họ tên Sinh viên:");
        FullName = Console.ReadLine();
        Console.Write("Nhập Điểm TB:");
        // Ép kiểu sang float
        AverageScore = float.Parse(Console.ReadLine());
        Console.Write("Nhập Khoa:");
        Faculty = Console.ReadLine();
    }

    public void Show()
    {
        Console.WriteLine("MSSV:{0} Họ Tên:{1} Khoa:{2} ĐiêmTB:{3}", this.StudentID, this.fullName, this.Faculty, this.AverageScore);
    }

    // Phương thức bổ sung để lấy xếp loại
    public string GetXepLoai()
    {
        if (AverageScore >= 9.0) return "Xuất sắc";
        if (AverageScore >= 8.0) return "Giỏi";
        if (AverageScore >= 7.0) return "Khá";
        if (AverageScore >= 5.0) return "Trung bình";
        if (AverageScore >= 4.0) return "Yếu";
        return "Kém";
    }
}