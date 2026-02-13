
// System.Console.WriteLine("Enter Your Name: ");
// string name=Console.ReadLine();
// System.Console.WriteLine("Enter Your LastName: ");
// string lastname=Console.ReadLine();
// System.Console.WriteLine("Enter Your Age: ");
// int age=Convert.ToInt32(Console.ReadLine());

// var Person=new Person()
// {
//     FirstName=name,
//     LastName=lastname,
//     Age=age
// };

// Person.GetInfo();

// class Person
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;

//     public void GetInfo()
//     {
//         System.Console.WriteLine($"FirstName: {FirstName}");
//         System.Console.WriteLine($"LastName: {LastName}");
//         System.Console.WriteLine($"Age: {Age}");
//     }
// }

// -----------------------Task2------------------ \\

// System.Console.WriteLine("Text: ");
// string text=Console.ReadLine();
// System.Console.WriteLine("Likes: ");
// int likes=Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Commenst: ");
// List<string> comments=Console.ReadLine().Split(',').ToList();

// var Post=new Post();
// Post.SetPost(text);
// for(int i=0; i<likes; i++)
// {
//     Post.AddLike();
// }
// foreach(var c in comments)
// {
//     Post.AddComment(c);
// }

// System.Console.WriteLine();

// Post.GetInfo();

// class Post
// {
//     public string Text;
//     public int Likes;
//     public List<string> Comments;

//     public Post()
//     {
//         Comments=new List<string>();
//     }

//     public void SetPost(string text)
//     {
//         Text=text;
//     }

//     public void AddLike()
//     {
//         Likes++;
//     }

//     public void AddComment(string comments)
//     {
//         Comments.Add(comments);
//     }

//     public void GetInfo()
//     {
//         System.Console.WriteLine($"Text: {Text}");
//         System.Console.WriteLine($"Likes: {Likes}");
//         System.Console.WriteLine("Comments: ");
//         foreach(var c in Comments)
//         {
//             System.Console.WriteLine(c);
//         }
//     }
// }

// -----------------------------Task3------------------- \\

// using System.Diagnostics.Contracts;

// System.Console.Write("Enter player's name: ");
// string name=Console.ReadLine();
// System.Console.Write("Enter player's number: ");
// int number=Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Enter player's position: ");
// string position=Console.ReadLine();
// System.Console.Write("Enter player's team: ");
// string team=Console.ReadLine();

// var Player=new Player()
// {
//     Name=name,
//     Number=number,
//     Position=position,
//     Team=team
// };
// System.Console.WriteLine();
// Player.GetInfo();
// Player.ScoreGoal();
// Player.AssistGoal("Neymar.");


// class Player
// {
//     public string Name;
//     public int Number;
//     public string Position;
//     public string Team;

//     public void ScoreGoal()
//     {
//         System.Console.WriteLine($"{Name} scores a goal!");
//     }
//     public void AssistGoal(string playerName)
//     {
//         System.Console.WriteLine($"{Name} assist a goal for {playerName}.");
//     }

//     public void GetInfo()
//     {
//         System.Console.WriteLine($"Name: {Name}");
//         System.Console.WriteLine($"Number: {Number}");
//         System.Console.WriteLine($"Position: {Position}");
//         System.Console.WriteLine($"Team: {Team}");
//     }
// }
// ------------------------Task4---------------------- \\

// System.Console.Write("Enter employee's FirstName: ");
// string firstname=Console.ReadLine();
// System.Console.Write("Enter employee's LastName: ");
// string lastname=Console.ReadLine();
// System.Console.Write("Enter employee's Age: ");
// int age=Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Enter employee's Position: ");
// string position=Console.ReadLine();
// System.Console.Write("Enter employee's Salary: ");
// int salary=Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine();

// var Employee=new Employee()
// {
//     FirstName=firstname,
//     LastName=lastname,
//     Age=age,
//     Position=position,
//     Salary=salary
// };
// System.Console.WriteLine();
// Employee.GetInfo();
// Employee.GetSalary(50000);



// class Employee
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;
//     public string Position;
//     public int Salary;

//     public void SetSalary()
//     {
//         System.Console.WriteLine();
//     }
//     public void GetSalary()
//     {
//         System.Console.WriteLine($"Set a new Salary: {SetSalary}");
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"FirstName: {FirstName}");
//         System.Console.WriteLine($"LastName: {LastName}");
//         System.Console.WriteLine($"Age: {Age}");
//         System.Console.WriteLine($"Position: {Position}");
//         System.Console.WriteLine($"Salary: {Salary}");
//     }
// }


// ------------------------Homework------------------- \\


// System.Console.WriteLine("Enter Your Name: ");
// string name=Console.ReadLine();
// System.Console.WriteLine("Enter Your LastName: ");
// string lastname=Console.ReadLine();
// System.Console.WriteLine("Enter Your Age: ");
// int age=Convert.ToInt32(Console.ReadLine());

// var Person=new Person()
// {
//     FirstName=name,
//     LastName=lastname,
//     Age=age
// };

// Person.GetInfo();

// class Person
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;

//     public void GetInfo()
//     {
//         System.Console.WriteLine($"FirstName: {FirstName}");
//         System.Console.WriteLine($"LastName: {LastName}");
//         System.Console.WriteLine($"Age: {Age}");
//     }
// }

// ----------------------------Task2------------------- \\



// System.Console.Write("width = ");
// int width=Convert.ToInt32(Console.ReadLine());
// System.Console.Write("height = ");
// int height=Convert.ToInt32(Console.ReadLine());

// var Rectangle=new Rectangle()
// {
//  Width=width,
//  Height=height   
// };
// Rectangle.GetInfo();
// Rectangle.GetArea();
// class Rectangle
// {
//     public int Width;
//     public int Height;

//     public void GetArea()
//     {
//         System.Console.WriteLine($"Area = {Width*Height}");
//     }
// public void GetInfo()
//     {
//         System.Console.WriteLine($"Area: {GetArea}");
//     }
// }

// -------------------Task3------------------- \\


// class Student
// {
//     public string Name;
//     public int GradeLevel;
//     public int[] TestScores;
    
    
//     public double GetAverage()
//     {
//         if (TestScores == null || TestScores.Length == 0)
//             return 0;
            
//         int sum = 0;
//         foreach (int score in TestScores)
//         {
//             sum += score;
//         }
//         return (double)sum / TestScores.Length;
//     }
// }

// class Program
// {
//     static void Main()
//     {
       
//         Student[] students = new Student[5];
        
       
//         students[0] = new Student();
//         students[0].Name = "Shahrom Sharipov";
//         students[0].GradeLevel = 9;
//         students[0].TestScores = new int[] { 85, 78, 92, 88, 79 }; 
        
       
//         students[1] = new Student();
//         students[1].Name = "Abdulloh Abdulloev";
//         students[1].GradeLevel = 10;
//         students[1].TestScores = new int[] { 70, 75, 80, 68, 82 }; 
        
        
//         students[2] = new Student();
//         students[2].Name = "Nurullo Sulaymonov";
//         students[2].GradeLevel = 11;
//         students[2].TestScores = new int[] { 98, 95, 100, 92, 90 }; 
        
     
//         students[3] = new Student();
//         students[3].Name = "Alijoni Zabiri";
//         students[3].GradeLevel = 12;
//         students[3].TestScores = new int[] { 88, 92, 90, 94, 86 }; 
        
       
//         students[4] = new Student();
//         students[4].Name = "Olimjon Tojiev";
//         students[4].GradeLevel = 9;
//         students[4].TestScores = new int[] { 83, 87, 82, 89, 84 }; 
        
//         foreach (Student student in students)
//         {
//             double average = student.GetAverage();
            
//             if (average > 85)
//             {
//                 Console.WriteLine($"Congratulations {student.Name} on achieving above average scores ({average:F1}) in grade {student.GradeLevel}!");
//                 Console.WriteLine("Keep up the good work!");
//             }
//             else if (average < 70)
//             {
//                 Console.WriteLine($"{student.Name}, if you're having difficulties with your studies, don't hesitate to");
//                 Console.WriteLine("seek help. Your current average score is {average:F1} in grade {student.GradeLevel}.");
//             }
//             else 
//             {
//                 Console.WriteLine($"Congratulations {student.Name} on achieving an average score of {average:F1} in grade {student.GradeLevel}!");
//                 Console.WriteLine("Keep working hard for even better results!");
//             }
            
//             Console.WriteLine("------------------------------------------------");
//         }
//     }
// }

// -------------------------------Task4-------------------- \\


// class Car
// {
//     public string Make;
//     public string Model;
//     public int Year;
//     public double Mileage;
//     public double Fuel;
    
//     public Car(string make, string model, int year)
//     {
//         Make = make;
//         Model = model;
//         Year = year;
//         Mileage = 0;
//         Fuel = 0;
//     }
    
//     public void Drive(double miles)
//     {
//         double fuelNeeded = miles * 0.05;
        
//         if (Fuel < fuelNeeded)
//         {
//             Console.WriteLine($"Not enough fuel! You need {fuelNeeded} gallons but have {Fuel} gallons.");
//         }
//         else
//         {
//             Mileage += miles;
//             Fuel -= fuelNeeded;
//             Console.WriteLine($"You have driven {miles} miles. Current mileage: {Mileage} miles. Remaining fuel: {Fuel} gallons.");
//         }
//     }
    
//     public void AddFuel(double gallons)
//     {
//         Fuel += gallons;
//         Console.WriteLine($"Added {gallons} gallons of fuel. Current fuel level: {Fuel} gallons.");
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         Car myCar = new Car("Toyota", "Camry", 2022);
        
//         Console.WriteLine($"Make: {myCar.Make}");
//         Console.WriteLine($"Model: {myCar.Model}");
//         Console.WriteLine($"Year: {myCar.Year}");
//         Console.WriteLine($"Mileage: {myCar.Mileage} miles");
//         Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");
        
//         Console.WriteLine();
//         myCar.Drive(100);
        
//         Console.WriteLine();
//         myCar.AddFuel(10);
        
//         Console.WriteLine();
//         Console.WriteLine("After the trip and refueling:");
//         Console.WriteLine($"Mileage: {myCar.Mileage} miles");
//         Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");
//     }
// }