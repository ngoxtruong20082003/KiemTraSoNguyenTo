namespace KiemTraSoNguyenTo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Enter a number: ");

            if (!int.TryParse(Console.ReadLine(), out num)) 
            { Console.WriteLine("Nhap loi"); return; }

            if (num < 2)
            {
                Console.WriteLine(num + " is not a prime");
            }
            else
            {
                int i = 2;
                bool check = true;
                while (i <= Math.Sqrt(num))
                {
                    if (num % i == 0)
                    {
                        check = false;
                        break;
                    }
                    i++;
                }
                if(check)
                {
                    Console.WriteLine(num + " is a prime");
                }
                else
                {
                    Console.WriteLine(num + " is not a prime");
                }
            }
        }
    }
}
