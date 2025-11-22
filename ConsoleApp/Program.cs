using DocumentFormat.OpenXml.Bibliography;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            decimal b = 10.3m;
            decimal c = (decimal)a;
            int d = (int)b;
            
            Student student = new Student();
            student .Age = 20;
            student.Name
            //Student student = new();
            //Person person = (Student)student;
            //Student student2 = (Person)person;

            //int reqem = 2;
            //switch (reqem)
            //{
            //    case (int)Cases.Found:
            //        Console.WriteLine("Found");
            //        break;
            //    case 2:
            //        Console.WriteLine("Not Found");
            //        break;
            //    case (int)Cases.Unknown:
            //        Console.WriteLine("Unknown");
            //        break;
            //    default:
            //        Console.WriteLine("Default case");
            //        break;
            //}


            int Weekday = Int32.Parse(Console.ReadLine());
            switch (Weekday)
            {
                case (int)WeekDays.Monday:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                case 7:
                    Console.WriteLine("Sunday");
                    break;
            }
            
        }


    //enum Cases
    //{
    //    Found = 1,
    //    NotFound,
    //    Unknown
    //}


    }
    public class NotAvailableException : Exception
    {
        public NotAvailableException(string message) : base(message) 
        {
        }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }

    public class Room
    {
        public int Id { get; }
        private int _id;
        public string Name { get; set; }
        public int Price { get; set; }
        public int PersonCapacity { get; set; }

        public Room(string name, int price, int personCapacity)
        {
            Name = name;
            Price = price;
            PersonCapacity = personCapacity;

        }

        
        public bool IsAvailable { get; set; } = true;
        public string ShowInfo()
        {
            return $"Room Id: {Id}, Name: {Name}, Price: {Price}, IsAvailable: {IsAvailable}";
        }

        public override string ToString()
        {
            return ShowInfo();
            //return $"Room Id: {Id}, Name: {Name}, Price: {Price}, IsAvailable: {IsAvailable}";
        }

        public Room()
        {
            Id = ++_id;
        }
    }
    class Student : Person
    {
        //  public int Id { get; set; }
        
        public  int Age { get; set; } 

        public string Address { get; set; }
        private int MyPropert;

        public int MyProperty { get { return MyPropert; } set { if (value > 10) MyPropert =  value; } }
    }

     class Person
    {

        public int Id { get; set; }
    }
    enum WeekDays
    {
        Monday = 1,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }
}
    


