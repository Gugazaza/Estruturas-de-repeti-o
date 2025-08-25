using System.ComponentModel.Design;

public class program
{
    public static void Main(string[] args)
    {
        char letra;

        Console.WriteLine("Escreva uma letra: ");
        letra = char.Parse(Console.ReadLine());

        if(letra == 'A')
        {
            Console.WriteLine("E uma vogal");
        }
        else if(letra == 'E') {
            Console.WriteLine("E uma vogal");
        }
        else if(letra == 'I')
        {
            Console.WriteLine("E uma vogal");
        }
        else if(letra == 'O')
        {
            Console.WriteLine("E uma vogal");
        }
        else if(letra == 'U')
        {
            Console.WriteLine("E uma vogal");
        }
        else
        {
            Console.WriteLine("A letra e uma consoante");
        }
    }
}
