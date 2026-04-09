/*
    Regras do Jogo
        1. O jogo ocorre em uma pista com um limite de 30 casas.
        2. O jogador e o computador jogam alternadamente.
        3. Cada turno, um dado é sorteado (valores entre 1 e 6) para determinar o avanço.
        4. Eventos especiais ocorrem em determinadas posições:
*/

using System.Security.Cryptography;

const int limiteLinhaChegada = 30;

while (true)
{
    int posicaoJogador = 0;

    while (true)
    {
        Console.Clear();
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Jogo dos Dados");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Rodada do Jogador");
        Console.WriteLine("--------------------------------------");

        Console.Write("Pressione ENTER para lançar um dado...");
        Console.ReadLine();

        int resultadoJogador = RandomNumberGenerator.GetInt32(1, 7);

        posicaoJogador += resultadoJogador;

        Console.WriteLine("--------------------------------------");
        Console.WriteLine("O número sorteado foi: " + resultadoJogador);
        Console.WriteLine("--------------------------------------");

        Console.WriteLine($"Você está na posição: {posicaoJogador} de {limiteLinhaChegada}");

        if (posicaoJogador >= limiteLinhaChegada)
        {
            Console.WriteLine($"Parabéns! Você alcançou a linha de chegada.");
            Console.WriteLine("--------------------------------------");
            Console.Write("Pressione ENTER para continuar...");
            Console.ReadLine();

            break;
        }

        Console.WriteLine("--------------------------------------");
        Console.Write("Pressione ENTER para continuar...");
        Console.ReadLine();
    }

    Console.WriteLine("--------------------------------------");
    Console.Write("Deseja continuar? (s/N): ");
    string? opcaoContinuar = Console.ReadLine()?.ToUpper();

    if (opcaoContinuar != "S")
        break;
}