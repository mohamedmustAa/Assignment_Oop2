using System.Drawing;

namespace Assignment_Oop2
{
  
    public class Class1
    {
        #region question1
        //struct Person
        //{
        //    public string Name;
        //    public int Age;
        //} 
        #endregion
        #region question2
        //struct Point
        //{
        //    public double X;
        //    public double Y;
        //}

        #endregion
        #region question3
        //struct Person
        //{
        //    public string Name;
        //    public int Age;
        //}
        #endregion
        #region question4
        //struct Rectangle
        //{
        //    private double width;
        //    private double height;

        //    public double Width
        //    {
        //        get { return width; }
        //        set
        //        {
        //            if (value < 0)
        //                Console.WriteLine("❌ Width cannot be negative!");
        //            else
        //                width = value;
        //        }
        //    }

        //    public double Height
        //    {
        //        get { return height; }
        //        set
        //        {
        //            if (value < 0)
        //                Console.WriteLine("❌ Height cannot be negative!");
        //            else
        //                height = value;
        //        }
        //    }

        //    public double Area
        //    {
        //        get { return width * height; }
        //    }

        //    public void DisplayInfo()
        //    {
        //        Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
        //    }
        //}
        #endregion
        static void Main(string[] args)
        {
            #region question1
            //Person[] persons = new Person[3];

            //persons[0].Name = "Ali";
            //persons[0].Age = 25;

            //persons[1].Name = "Sara";
            //persons[1].Age = 30;

            //persons[2].Name = "Omar";
            //persons[2].Age = 22;

            //Console.WriteLine("List of Persons:");
            //foreach (var p in persons)
            //{
            //    Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
            //} 
            #endregion
            #region question2
            //Point p1, p2;

            //Console.Write("Enter X for Point 1: ");
            //p1.X = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter Y for Point 1: ");
            //p1.Y = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter X for Point 2: ");
            //p2.X = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter Y for Point 2: ");
            //p2.Y = Convert.ToDouble(Console.ReadLine());

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"Distance between points = {distance:F2}");
            #endregion
            #region question3
          
        //Person[] persons = new Person[3];

        //for (int i = 0; i< 3; i++)
        //{
        //    Console.Write($"Enter Name of person {i + 1}: ");
        //    persons[i].Name = Console.ReadLine();

        //    Console.Write($"Enter Age of person {i + 1}: ");
        //    persons[i].Age = Convert.ToInt32(Console.ReadLine());
        //}

        //Person oldest = persons[0];

        //for (int i = 1; i<persons.Length; i++)
        //{
        //    if (persons[i].Age > oldest.Age)
        //    {
        //        oldest = persons[i];
        //    }
        //}

        Console.WriteLine($"\nOldest Person: {oldest.Name}, Age: {oldest.Age}");
            #endregion
            #region question4
            //Rectangle rect = new Rectangle();

            //rect.Width = 10;
            //rect.Height = 5;

            //rect.DisplayInfo();

            //rect.Width = -3;
            #endregion
        }
    }
}
