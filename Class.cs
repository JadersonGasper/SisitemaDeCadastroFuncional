using System;

class Produto
{
    private static List<Produto> produtos = new List<Produto>();

    static void Main(string[] args)
    {

        string comandoEscolhido = "";

        do
        {

            Console.WriteLine("Olá! Escolha uma das opções abaixo:");
            Console.WriteLine(" 1 - Cadastrar produto");
            Console.WriteLine(" 2 - Listar produto");
            Console.WriteLine(" S - Sair");

            comandoEscolhido = Console.ReadKey().KeyChar.ToString().ToUpper();
        } while (comandoEscolhido != "S");
    }
}