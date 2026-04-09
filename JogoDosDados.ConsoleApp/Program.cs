while (true)
{
    Console.Clear();
    Console.WriteLine("--------------------------------------");
    Console.WriteLine("Jogo dos Dados");
    Console.WriteLine("--------------------------------------");

    Console.Write("Deseja continuar? (s/N): ");
    string? opcaoContinuar = Console.ReadLine()?.ToUpper();

    if (opcaoContinuar != "S")
        break;
}