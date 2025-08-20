namespace assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region first project 
            //Point3D P = new Point3D(10, 10, 10);
            //Console.WriteLine(P.ToString());

            //Console.Write("Enter X for P1: ");
            //int x1 = int.TryParse(Console.ReadLine(), out x1) ? x1 : 0;

            //Console.Write("Enter Y for P1: ");
            //int y1 = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Enter Z for P1: ");
            //int z1 = int.Parse(Console.ReadLine());

            //Point3D P1 = new Point3D(x1, y1, z1);

            //Console.Write("Enter X for P2: ");
            //int x2 = int.TryParse(Console.ReadLine(), out x2) ? x2 : 0;

            //Console.Write("Enter Y for P2: ");
            //int y2 = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Enter Z for P2: ");
            //int z2 = int.Parse(Console.ReadLine());

            //Point3D P2 = new Point3D(x2, y2, z2);
            //Console.WriteLine(P1 == P2 ? "P1 and P2 are Equal" : "P1 and P2 are Different");
            //Point3D[] points = {
            //    new Point3D(3, 8, 2),
            //    new Point3D(6, 3, 5),
            //    new Point3D(5, 2, 9),
            //    new Point3D(10, 4, 1)
            //};
            //Array.Sort(points);

            //Console.WriteLine("\nSorted Points:");
            //foreach (var point in points)
            //{
            //    Console.WriteLine(point);
            //}
            //Point3D cloned = (Point3D)P1.Clone();
            //Console.WriteLine($"\nCloned Point: {cloned}");
            #endregion

            #region  seconed project
            //int x = 6, y = 2;

            //Console.WriteLine("Addition: " + Maths.Add(x, y));
            //Console.WriteLine("Subtraction: " + Maths.Subtract(x, y));
            //Console.WriteLine("Multiplication: " + Maths.Multiply(x, y));
            //Console.WriteLine("Division: " + Maths.Divide(x, y));
            #endregion


            #region third project 
            //Console.Write("Enter your user type (Regular, Premium, Guest): ");
            //string userType = Console.ReadLine().Trim().ToLower();

            //User user;
            //switch (userType)
            //{
            //    case "regular":
            //        user = new RegularUser { Name = "Regular User" };
            //        break;
            //    case "premium":
            //        user = new PremiumUser { Name = "Premium User" };
            //        break;
            //    case "guest":
            //        user = new GuestUser { Name = "Guest User" };
            //        break;
            //    default:
            //        Console.WriteLine("Invalid user type. Defaulting to Guest.");
            //        user = new GuestUser { Name = "Guest User" };
            //        break;
            //}

            //Console.Write("Enter product price: ");
            //decimal price = decimal.Parse(Console.ReadLine());

            //Console.Write("Enter quantity: ");
            //int quantity = int.Parse(Console.ReadLine());

            //Discount discount = user.GetDiscount();
            //decimal discountAmount = 0;

            //if (discount != null)
            //{
            //    discountAmount = discount.CalculateDiscount(price, quantity);
            //    Console.WriteLine($"{discount.Name} applied: -${discountAmount}");
            //}
            //else
            //{
            //    Console.WriteLine("No discount ");
            //}

            //decimal total = (price * quantity) - discountAmount;
            //Console.WriteLine($"total Price: ${total}");
        
    
    #endregion
}
    }
}   

