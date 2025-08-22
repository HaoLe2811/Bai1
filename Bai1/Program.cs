internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Nhap day so!");
        string input = Console.ReadLine();
        if(int.TryParse(input,out int n))
        {
            int[] so;
            int i = 0;
            int kq = 0;
            while (n > 0)
            {
                i++;
                kq=Math.Max(n % 10, kq);
                n = n / 10;
            }
            Console.WriteLine(kq);
        }
        else
        {
            Console.WriteLine("Phan tu khong hop le.");
        }
    }
}