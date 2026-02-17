namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, m;
            Console.WriteLine("Enter the 2 number");
            n = Convert.ToInt32(Console.ReadLine());
            m = Convert.ToInt32(Console.ReadLine());
            if (n > m)
            {
                Console.WriteLine("The greater number is " + n);
            }
            else if (m > n)
            {
                Console.WriteLine("The greater number is " + m);
            }
            else
            {
                Console.WriteLine("Both numbers are equal");
            }
        }
    }
}
