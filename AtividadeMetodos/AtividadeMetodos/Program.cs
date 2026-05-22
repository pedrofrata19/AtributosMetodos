using System;
class Program
{
    static void Main()
    {

        // 1. Solicite  ao usuario tres numeros inteiros e exiba a soma deles utilizando o método SomarTresNumeros.
        Console.WriteLine("1. Digite 3 numeros inteiros para exibir a soma: ");
        int n1 = int.Parse(Console.ReadLine());
        int n2 = int.Parse(Console.ReadLine());
        int n3 = int.Parse(Console.ReadLine());

        Console.WriteLine("Soma = " + SomarTresNumeros(n1, n2, n3));

        // 2. Peça ao usuario seu nome e exiba uma mensagem de saudacao personalizada com o método Saudacao.
        Console.WriteLine("2. Digite o seu nome: ");
        string nome = Console.ReadLine();

        Saudacao(nome);

        // 3. Solicite um numero inteiro e verifique se ele é multiplo de 5, exibindo "Sim" ou "Não" com base no retorno do método EhMultiploDeCinco.
        Console.WriteLine("3. Digite um numero inteiro para vertificar se é multiplo de 5: ");
        int num = int.Parse(Console.ReadLine());

        EhMultiploDeCinco(num);
    }

    public static int SomarTresNumeros(int n1, int n2, int n3)
    {
        return n1 + n2 + n3;
    }

    public static void Saudacao(string nome)
    {
        Console.WriteLine("Olá, " + nome + "! Seja bem-vindo ao C#.");
    }

    public static void EhMultiploDeCinco(int num)
    {
        if (num % 5 == 0)
        {
            Console.WriteLine("Sim");
        }
        else
        {
            Console.WriteLine("Não");
        }
    }

}