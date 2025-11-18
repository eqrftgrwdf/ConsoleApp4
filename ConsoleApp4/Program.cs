namespace ConsoleApp4
{
    class Student
    {
        private string? _surname;
        private string? _name;
        private string? _patronymic;
        private string? _group;
        private uint _age;
        private List<int> _programming  = new List<int>();
        private List<int> _administration = new List<int>();
        private List<int> _designing = new List<int>();
        public Student()
        {
            string surname, name, patronymic, group;
            while (true)
            {
                Console.Clear();
                Console.Write("\nEnter student surname: ");
                surname = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(surname))
                {
                    Surname = surname;
                    break;
                }
            }
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"\nEnter student surname: {surname}");
                Console.Write("Enter student name: ");
                name = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(name))
                {
                    Name = name;
                    break;
                }
            }
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"\nEnter student surname: {surname}");
                Console.WriteLine($"Enter student name: {name}");
                Console.Write("Enter student patronymic: ");
                patronymic = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(patronymic))
                {
                    Patronymic = patronymic;
                    break;
                }
            }
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"\nEnter student surname: {surname}");
                Console.WriteLine($"Enter student name: {name}");
                Console.WriteLine($"Enter student patronymic: {patronymic}");
                Console.Write("Enter student group: ");
                group = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(group))
                {
                    Group = group;
                    break;
                }
            }
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"\nEnter student surname: {surname}");
                Console.WriteLine($"Enter student name: {name}");
                Console.WriteLine($"Enter student patronymic: {patronymic}");
                Console.WriteLine($"Enter student group: {group}");
                Console.Write("Enter age: ");
                string temp = Console.ReadLine()!;
                if (uint.TryParse(temp, out uint age))
                {
                    Age = age;
                    break;
                }

            }
            Console.Write("\n> ");
            Console.ReadLine();
        }
        private string Surname
        {
            get
            {
                if (string.IsNullOrEmpty(_surname)) return "None";
                return _surname;
            }
            set
            {
                if (string.IsNullOrEmpty(value)) throw new InvalidFieldValueException("Invalid value: field must contain text");
                _surname = value;
            }
        }
        private string Name
        {
            get
            {
                if (string.IsNullOrEmpty(_name)) return "None";
                return _name;
            }
            set
            {
                if (string.IsNullOrEmpty(value)) throw new InvalidFieldValueException("Invalid value: field must contain text");
                _name = value;
            }
        }
        private string Patronymic
        {
            get
            {
                if (string.IsNullOrEmpty(_patronymic)) return "None";
                return _patronymic;
            }
            set
            {
                if (string.IsNullOrEmpty(value)) throw new InvalidFieldValueException("Invalid value: field must contain text");
                _patronymic = value;
            }
        }
        private string Group
        {
            get
            {
                if (string.IsNullOrEmpty(_group)) return "None";
                return _group;
            }
            set
            {
                if (string.IsNullOrEmpty(value)) throw new InvalidFieldValueException("Invalid value: field must contain text");
                _group = value;
            }
        }
        private uint Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value < 0) throw new InvalidFieldValueException("Invalid value: the field must be at least zero");
                _age = value;
            }
        }
        private List<int> Programming
        {
            get
            {
                return _programming;
            }
            set
            {
                if (value == null) throw new InvalidFieldValueException("Invalid value: field list cannot be null");
                _programming = value;
            }
        }
        private List<int> Administration
        {
            get
            {
                return _administration;
            }
            set
            {
                if (value == null) throw new InvalidFieldValueException("Invalid value: field list cannot be null");
                _administration = value;
            }
        }
        private List<int> Designing
        {
            get
            {
                return _designing;
            }
            set
            {
                if (value == null) throw new InvalidFieldValueException("Invalid value: field list cannot be null");
                _designing = value;
            }
        }
        public void AddGrade()
        {
            Console.Clear();
            int choice;
            while (true)
            {
                while (true)
                {
                    Console.WriteLine("\n   Student_Menu\n");
                    Console.WriteLine("1. Programming");
                    Console.WriteLine("2. Administration");
                    Console.WriteLine("3. Designing");
                    Console.Write("\n> ");
                    string temp = Console.ReadLine()!;
                    if (int.TryParse(temp, out choice) && choice > 0 && choice <= 3) break;
                    Console.Clear();
                }
                if (choice == 1)
                {
                    int grade;
                    Console.Clear();
                    while (true)
                    {
                        Console.WriteLine("\nProgramming add grade:\n");
                        Console.Write("Grade(1-12): ");
                        string temp = Console.ReadLine()!;
                        if (int.TryParse(temp, out grade) && grade > 0 && grade <= 12) break;
                        Console.Clear();
                    }
                    _programming.Add(grade);
                    Console.Write("\n> ");
                    Console.ReadLine();
                    Console.Clear();
                    break;
                }
                else if (choice == 2)
                {
                    int grade;
                    Console.Clear();
                    while (true)
                    {
                        Console.WriteLine("\nAdministration add grade:\n");
                        Console.Write("Grade(1-12): ");
                        string temp = Console.ReadLine()!;
                        if (int.TryParse(temp, out grade) && grade > 0 && grade <= 12) break;
                        Console.Clear();
                    }
                    _administration.Add(grade);
                    Console.Write("\n> ");
                    Console.ReadLine();
                    Console.Clear();
                    break;
                }
                else if (choice == 3)
                {
                    int grade;
                    Console.Clear();
                    while (true)
                    {
                        Console.WriteLine("\nDesigning add grade:\n");
                        Console.Write("Grade(1-12): ");
                        string temp = Console.ReadLine()!;
                        if (int.TryParse(temp, out grade) && grade > 0 && grade <= 12) break;
                        Console.Clear();
                    }
                    _designing.Add(grade);
                    Console.Write("\n> ");
                    Console.ReadLine();
                    Console.Clear();
                    break;
                }
            }
            Console.Clear();
        }
        public void AddGrades()
        {
            Console.Clear();
            int choice;
            while (true)
            {
                while (true)
                {
                    Console.WriteLine("\n   Choose subject\n");
                    Console.WriteLine("1. Programming");
                    Console.WriteLine("2. Administration");
                    Console.WriteLine("3. Designing");
                    Console.Write("\n> ");
                    string temp = Console.ReadLine()!;
                    if (int.TryParse(temp, out choice) && choice > 0 && choice <= 3) break;
                    Console.Clear();
                }
                if (choice == 1)
                {
                    while (true)
                    {
                        int grade;
                        Console.Clear();
                        while (true)
                        {
                            Console.WriteLine($"\nProgramming add grades or enter \"exit\"\n");
                            Console.Write("Grade(1-12): ");
                            string temp = Console.ReadLine()!;
                            if (temp == "exit") break;
                            if (int.TryParse(temp, out grade) && grade > 0 && grade <= 12) _programming.Add(grade);
                            Console.Clear();
                        }
                    break;
                    }
                    break;
                }
                else if (choice == 2)
                {
                    while (true)
                    {
                        int grade;
                        Console.Clear();
                        while (true)
                        {
                            Console.WriteLine($"\nAdministration add grades or enter \"exit\"\n");
                            Console.Write("Grade(1-12): ");
                            string temp = Console.ReadLine()!;
                            if (temp == "exit") break;
                            if (int.TryParse(temp, out grade) && grade > 0 && grade <= 12) _administration.Add(grade);
                            Console.Clear();
                        }
                        break;
                    }
                    break;
                }
                else if (choice == 3)
                {
                    while (true)
                    {
                        int grade;
                        Console.Clear();
                        while (true)
                        {
                            Console.WriteLine($"\nDesigning add grades or enter \"exit\"\n");
                            Console.Write("Grade(1-12): ");
                            string temp = Console.ReadLine()!;
                            if (temp == "exit") break;
                            if (int.TryParse(temp, out grade) && grade > 0 && grade <= 12) _designing.Add(grade);
                            Console.Clear();
                        }
                        break;
                    }
                    break;
                }
            }
            Console.Clear();
        }
        public void AvgGradePrint()
        {
            Console.Clear();
            Console.WriteLine("\nAverage grades:\n");
            if (Programming.Count > 0) Console.WriteLine($"Programming: {Math.Round(Programming.Average())}");
            else Console.WriteLine("Programming: None");
            if (Administration.Count > 0) Console.WriteLine($"Administration: {Math.Round(Administration.Average())}");
            else Console.WriteLine("Administration: None");
            if (Designing.Count > 0) Console.WriteLine($"Designing: {Math.Round(Designing.Average())}");
            else Console.WriteLine("Designing: None");

            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        public void PrintStudent()
        {
            Console.Clear();
            Console.WriteLine($"\nSurname: {Surname}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Patronymic: {Patronymic}");
            Console.WriteLine($"Group: {Group}");
            Console.WriteLine($"Age: {Age}");
            Console.Write("Programming grades: ");
            foreach (int grade in Programming)
            {
                Console.Write($"{grade} ");
            }
            Console.WriteLine();

            Console.Write("Administration grades: ");
            foreach (int grade in Administration)
            {
                Console.Write($"{grade} ");
            }
            Console.WriteLine();

            Console.Write("Designing grades: ");
            foreach (int grade in Designing)
            {
                Console.Write($"{grade} ");
            }
            Console.WriteLine();

            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();
        }
        public void StudentMenu()
        {
            Console.Clear();
            int choice;
            while (true)
            {
                while (true)
                {
                    Console.WriteLine("\n   Student_Menu\n");
                    Console.WriteLine("1. Add grade");
                    Console.WriteLine("2. Add grades");
                    Console.WriteLine("3. Print avg grade");
                    Console.WriteLine("4. Print student info");
                    Console.WriteLine("5. Exit to main menu");
                    Console.Write("\n> ");
                    string temp = Console.ReadLine()!;
                    if (int.TryParse(temp, out choice) && choice > 0 && choice <= 5) break;
                    Console.Clear();
                }
                switch (choice)
                {
                    case 1:
                        AddGrade();
                        break;
                    case 2:
                        AddGrades();
                        break;
                    case 3:
                        AvgGradePrint();
                        break;
                    case 4:
                        PrintStudent();
                        break;
                    case 5:
                        Console.Clear();
                        return;
                }
            }
        }
    }
    public class InvalidFieldValueException : Exception
    {
        public InvalidFieldValueException() : base("Invalid field value") { }
        public InvalidFieldValueException(string message) : base(message) { }
    }
    internal class Program
    {
        static void Menu(ref List<Student> students)
        {
            int choice;
            while (true)
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("\n   Menu\n");
                    Console.WriteLine("1. Add student");
                    Console.WriteLine("2. Peek students");
                    Console.WriteLine("3. Delete student");
                    Console.WriteLine("4. Break App");
                    Console.Write("\n> ");
                    string temp = Console.ReadLine()!;
                    if (int.TryParse(temp, out choice) && choice > 0 && choice <= 4) break;
                }
                switch (choice)
                {
                    case 1:
                        Student student = new();
                        students.Add(student);
                        break;
                    case 2:
                        if (students.Count == 0)
                        {
                            Console.Clear();
                            Console.WriteLine("\nThere are no students");
                            Console.Write("\n> ");
                            Console.ReadLine();
                            Console.Clear();
                        }
                        else
                        {
                            while (true)
                            {
                                Console.Clear();
                                Console.WriteLine($"\nPeek student or enter \"exit\":\n");
                                for (int i = 0; i < students.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. Student{i + 1}");
                                }
                                int index;
                                Console.Write("\n> ");
                                string temp = Console.ReadLine()!;
                                if (temp == "exit") break;
                                if (int.TryParse(temp, out index))
                                {
                                    if (index >= 1 && index <= students.Count)
                                    {
                                        students[index - 1].StudentMenu();
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                    case 3:
                        if (students.Count == 0)
                        {
                            Console.Clear();
                            Console.WriteLine("\nThere are no students");
                            Console.Write("\n> ");
                            Console.ReadLine();
                            Console.Clear();
                        }
                        else
                        {
                            while (true)
                            {
                                Console.Clear();
                                Console.WriteLine($"\nEnter student to delete or enter \"exit\":\n");
                                for (int i = 0; i < students.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. Student{i + 1}");
                                }
                                int index;
                                Console.Write("\n> ");
                                string temp = Console.ReadLine()!;
                                if (temp == "exit") break;
                                if (int.TryParse(temp, out index))
                                {
                                    if (index >= 1 && index <= students.Count)
                                    {
                                        students.RemoveAt(index - 1);
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                    case 4:
                        return;
                }
            }
        }
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            Menu(ref students);
        }
    }
}