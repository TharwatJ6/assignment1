namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n ;
            Console.WriteLine("Enter the number");
            n = Convert.ToInt32(Console.ReadLine());
            if (n % 2 == 0)
            {
                Console.WriteLine("The number is even");
            }
            else
            {
                Console.WriteLine("The number is odd");
            }
        }
    }
}
