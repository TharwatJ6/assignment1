namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("enter a number between 1 to 10");
            n = Convert.ToInt32(Console.ReadLine());
            if(n>=1 && n<=10)
            {
                Console.WriteLine("you entered " + n);
            }
            else
            {
                Console.WriteLine("invalid number");
            }
        }
    }
}
