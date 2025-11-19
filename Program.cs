using Wk4.Wk4;
using System;

class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student();

        student1.name = "Kunal";
        student1.age = 20;
        student1.major = "IT";

        Student.studentCount++;

        Student student2 = new Student();

        student2.name = "Shaolin";
        student2.age = 22;
        student2.major = "IT";

        Student.studentCount++;

        Console.WriteLine("Student 1:");
        Console.WriteLine($"Name: {student1.name}, Age: {student1.age}, Major: {student1.major}");

        Console.WriteLine("Student 2:");
        Console.WriteLine($"Name: {student2.name}, Age: {student2.age}, Major: {student2.major}");

        Console.WriteLine($"Total number of students: {Student.studentCount}");

        Console.WriteLine("\n--- Calculator Operations ---");

        Calculator calculator = new Calculator();

        calculator.PrintWelcome();

        int additionResult = calculator.Add(18, 8);
        Console.WriteLine($"Addition of 10 and 5: {additionResult}");

        int multiplicationResult1 = calculator.Multiply(11, 6);
        Console.WriteLine($"Multiplication of 10 and 5: {multiplicationResult1}");

        int multiplicationResult2 = calculator.Multiply(19);
        Console.WriteLine($"Multiplication of 10 and 1 (default): {multiplicationResult2}");

        Console.WriteLine("\n--- Parameter Demo Operations ---");

        ParameterDemo paramDemo = new ParameterDemo();

        int number = 26;
        Console.WriteLine($"Original number: {number}");
        paramDemo.Increase(ref number);
        Console.WriteLine($"After Increase (ref parameter): {number}");

        // Demonstrate out parameter - GetFullName method
        string fullName;
        paramDemo.GetFullName(out fullName);
        Console.WriteLine($"Full Name (out parameter): {fullName}");

        // Demonstrate params parameter - SumAll method with different number of arguments
        int sum1 = paramDemo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine($"Sum of 1, 2, 3, 4, 5: {sum1}");

        int sum2 = paramDemo.SumAll(10, 20, 30);
        Console.WriteLine($"Sum of 10, 20, 30: {sum2}");

        int sum3 = paramDemo.SumAll(100);
        Console.WriteLine($"Sum of 100: {sum3}");

        Console.WriteLine("\n--- Player Constructor Demo ---");

        Console.WriteLine("Creating Player 1 with default constructor:");
        Player player1 = new Player();

        player1.playerName = "Karan";
        player1.level = 1;
        player1.health = 100;

        Console.WriteLine($"Player 1 - Name: {player1.playerName}, Level: {player1.level}, Health: {player1.health}");

        Console.WriteLine("\nCreating Player 2 with parameterized constructor:");
        Player player2 = new Player("WarriorKing", 25, 500);

        Console.WriteLine($"Player 2 - Name: {player2.playerName}, Level: {player2.level}, Health: {player2.health}");

        Console.WriteLine("\n--- Enum DayType Demo ---");

        Console.Write("Enter a day (e.g., Sunday, Monday, etc.): ");
        string? userInput = Console.ReadLine();

        if (userInput != null)
        {
            string day = userInput.Trim();
            DayType dayType;

            if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine($"It is: {dayType}");
        }

        Console.WriteLine("\n--- Record Book Demo ---");

        Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 15.99);
        Console.WriteLine($"Book 1 - Title: {book1.title}, Author: {book1.author}, Price: ${book1.price}");

        Book book2 = book1 with { title = "1984", price = 12.99 };

        Console.WriteLine($"\nBook 1 (original) - Title: {book1.title}, Author: {book1.author}, Price: ${book1.price}");

        var (title, author, price) = book2;
        Console.WriteLine($"\nBook 2 (deconstructed variables):");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: ${price}");

        Console.WriteLine("\n--- Debugging Exercise: Percentage Calculation ---");

        Console.Write("Enter marks obtained: ");
        string? marksInput = Console.ReadLine();

        Console.Write("Enter total marks: ");
        string? totalInput = Console.ReadLine();

        int marks = 0;
        int total = 0;
        bool isMarksValid = int.TryParse(marksInput, out marks);
        bool isTotalValid = int.TryParse(totalInput, out total);

        if (isMarksValid && isTotalValid && total != 0)
        {
                double percentage = marks / total * 100;

             Console.WriteLine($"Percentage: {percentage}%");

            Console.WriteLine("\n--- CORRECTED VERSION ---");
            double correctPercentage = (double)marks / total * 100;
            Console.WriteLine($"Correct Percentage: {correctPercentage}%");
        }
        else
        {
            Console.WriteLine("Invalid input! Please enter valid integers and ensure total is not zero.");
        }
    }
}