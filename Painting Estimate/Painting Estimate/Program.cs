// Andrew Stein
// 2/26/2024
// this program is meant to demonstrate the use of methods in C#. Paint the Kitchen


class Program
{
    static double MyMethod(double dblLength, double dblWidth)
    {
        const int intHEIGHT = 9;
        const double dblCOSTPERSQFOOT = 6.0;
        double dblSqFootage = (dblLength * intHEIGHT + dblWidth * intHEIGHT)*2;
        double dblPrice = dblSqFootage * dblCOSTPERSQFOOT;
        return (dblPrice);
    }

    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Please enter your rooms Length: ");
            double dblLength = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Please enter your rooms Width: ");
            double dblWidth = Convert.ToDouble(Console.ReadLine());
            if (dblLength > 0 && dblWidth > 0)
            { 
                double dblReturnedPrice = MyMethod(dblLength, dblWidth);
                Console.WriteLine("The cost for painting your room is: " + dblReturnedPrice.ToString("C2"));
            }
            else
            {
                Console.WriteLine("Please enter valid inputs for length and width");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Please enter valid inputs for length and width");
        }

    }
}