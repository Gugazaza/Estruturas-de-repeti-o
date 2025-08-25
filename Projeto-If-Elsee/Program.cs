public class Program
{
    public static void Main(string[] args)
    {
        const string password = "password";
        string senha_digitada;

        Console.WriteLine("Digite uma senha:");
        senha_digitada = Console.ReadLine();

        if (senha_digitada == password)
        {
            Console.WriteLine("Está senha está correta!");
        }
        else
        {
            Console.WriteLine("Senha incorreta");
        }
    }
}