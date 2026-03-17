internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Numeros positivos y negativos");
        //variables
        int num;
        num = Convert.ToInt32(Console.ReadLine());
        if (num >= 0)
            Console.WriteLine("Soy un numero positivo");
        else 
            Console.WriteLine("Soy un numero negativo");
         
        
        
    }
}