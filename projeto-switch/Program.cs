public class program
{
    public static void Main(string[] args)
    {
        int dia = 0;

        Console.WriteLine("Digite um dia:");
        dia = int.Parse(Console.ReadLine());

        switch(dia)
        {
            case 1:
                Console.WriteLine("É domingo.");
                break;
            case 2:
                Console.WriteLine("É segunda.");
                break;
            case 3:
                Console.WriteLine("É terça.");
                break;
            case 4:
                Console.WriteLine("É quarta.");
                break;
            case 5:
                Console.WriteLine("É quinta.");
                break;
            case 6:
                Console.WriteLine("É sexta.");
                break;
            case 7:
                Console.WriteLine("É sábado.");
                break;
        }
    }
}