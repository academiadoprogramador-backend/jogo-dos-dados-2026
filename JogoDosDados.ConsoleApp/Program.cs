/*
    Regras do Jogo
        1. O jogo ocorre em uma pista com um limite de 30 casas.
        2. O jogador e o computador jogam alternadamente.
        3. Cada turno, um dado é sorteado (valores entre 1 e 6) para determinar o avanço.
        4. Eventos especiais ocorrem em determinadas posições:
            - Avanço extra (+3 casas):
                - Posições: 5, 10, 15, 25

            - Recuo (-2 casas):
                - Posições: 7, 13, 20

        5. O primeiro a alcançar ou ultrapassar a linha de chegada vence.
*/

using System.Security.Cryptography;

const int limiteLinhaChegada = 30;
const int bonusAvancoExtra = 3;
const int penalidadeRecuo = 2;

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

        Console.WriteLine($"Você está na posição: {posicaoJogador} de {limiteLinhaChegada}.");

        if (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 || posicaoJogador == 25)
        {
            Console.WriteLine($"\nEvento: Avanço de {bonusAvancoExtra} casas!");

            posicaoJogador += bonusAvancoExtra;

            Console.WriteLine($"\nVocê está na posição: {posicaoJogador} de {limiteLinhaChegada}.");
        }

        else if (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 20)
        {
            Console.WriteLine($"\nEvento: Recuo de {penalidadeRecuo} casas!");

            posicaoJogador -= penalidadeRecuo;

            Console.WriteLine($"\nVocê está na posição: {posicaoJogador} de {limiteLinhaChegada}.");
        }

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