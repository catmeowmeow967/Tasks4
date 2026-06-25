using System;
using System.Windows.Forms;

namespace TasksApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            textBoxOutput.Clear();

            // ЗАДАЧА 1
            textBoxOutput.AppendText("Задача 1:\r\n");

            Book b1 = new Book { title = "Война и мир", pages = 1200 };
            Book b2 = new Book { title = "1984", pages = 300 };
            Book b3 = new Book { pages = 500 };

            b1.GetInfo(textBoxOutput);
            b2.GetInfo(textBoxOutput);
            b3.GetInfo(textBoxOutput);

            textBoxOutput.AppendText("\r\n");

            // ЗАДАЧА 2
            textBoxOutput.AppendText("Задача 2:\r\n");

            Student s1 = new Student();
            Student s2 = new Student("Мария");
            Student s3 = new Student("Алексей", 20);

            s1.PrintInfo(textBoxOutput);
            s2.PrintInfo(textBoxOutput);
            s3.PrintInfo(textBoxOutput);

            textBoxOutput.AppendText("\r\n");

            // ЗАДАЧА 3
            textBoxOutput.AppendText("Задача 3:\r\n");

            Car c1 = new Car { brand = "Toyota", model = "Camry", year = 2020 };
            Car c2 = new Car { brand = "BMW", model = "X5", year = 2022 };
            Car c3 = new Car { brand = "Lada", model = "Vesta" };

            c1.PrintInfo(textBoxOutput);
            c2.PrintInfo(textBoxOutput);
            c3.PrintInfo(textBoxOutput);

            textBoxOutput.AppendText("\r\n");

            // ЗАДАЧА 4
            textBoxOutput.AppendText("Задача 4:\r\n");

            Triangle t1 = new Triangle(3, 4, 5);
            Triangle t2 = new Triangle(1, 2, 4);

            t1.PrintSides(textBoxOutput);
            textBoxOutput.AppendText("Valid: " + t1.IsValid() + "\r\n");

            t2.PrintSides(textBoxOutput);
            textBoxOutput.AppendText("Valid: " + t2.IsValid() + "\r\n");

            textBoxOutput.AppendText("\r\n");

            // ЗАДАЧА 5
            textBoxOutput.AppendText("Задача 5:\r\n");

            Point p1 = new Point(10, 20);
            (int x, int y) = p1;
            textBoxOutput.AppendText($"Point1: X={x}, Y={y}\r\n");

            Point p2 = new Point(5, 7);
            (_, int onlyY) = p2;
            textBoxOutput.AppendText($"Point2 Y: {onlyY}\r\n");
        }
    }

    class Book
    {
        public string title = "Неизвестно";
        public int pages;

        public void GetInfo(TextBox box)
        {
            box.AppendText($"Книга: {title}, страниц: {pages}\r\n");
        }
    }

    class Student
    {
        public string name;
        public int age;

        public Student() : this("Иван", 18) { }

        public Student(string name) : this(name, 18) { }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void PrintInfo(TextBox box)
        {
            box.AppendText($"Имя: {name}, Возраст: {age}\r\n");
        }
    }

    class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        public Car() { }

        public void PrintInfo(TextBox box)
        {
            box.AppendText($"Авто: {brand} {model}, год: {year}\r\n");
        }
    }

    class Triangle
    {
        public double a, b, c;

        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public bool IsValid()
        {
            return a + b > c && a + c > b && b + c > a;
        }

        public void PrintSides(TextBox box)
        {
            box.AppendText($"Стороны: {a}, {b}, {c}\r\n");
        }
    }

    class Point
    {
        public int X = 0;
        public int Y = 0;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Deconstruct(out int x, out int y)
        {
            x = X;
            y = Y;
        }
    }
}