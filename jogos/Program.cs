public class Program
{
    public static void Main(string[] args)
    {
        string[,] tabuleiro = new string[3, 3];
        int posicaolinha, posicaocoluna, qtddJogadas;
        string jogadordavez, jogador1, jogador2;
        bool vencedor, contraMaquina;

        do
        {
            // inicializando
            qtddJogadas = 1;
            jogadordavez = "X";
            vencedor = false;
            LimparTabuleiro(tabuleiro);

            // nomes
            Console.WriteLine("Digite o nome do jogador 1 (X): ");
            jogador1 = Console.ReadLine();

            Console.WriteLine("Deseja jogar contra a máquina? (sim/não)");
            string escolhaMaquina = Console.ReadLine().ToLower();
            if (escolhaMaquina == "sim")
            {
                jogador2 = "Máquina";
                contraMaquina = true;
            }
            else
            {
                Console.WriteLine("Digite o nome do jogador 2 (O): ");
                jogador2 = Console.ReadLine();
                contraMaquina = false;
            }

            // quem começa
            Console.WriteLine("Quem começa jogando?");
            Console.WriteLine("1 - " + jogador1 + " (X) ");
            Console.WriteLine("2 - " + jogador2 + " (O) ");
            string escolha = Console.ReadLine();

            jogadordavez = escolha == "1" ? "X" : "O";

            MostrarTabuleiro(tabuleiro);

            do
            {
                if (jogadordavez == "X" || !contraMaquina)
                {
                    // Jogador humano
                    Console.WriteLine("Jogador " + (jogadordavez == "X" ? jogador1 : jogador2) + " escolha a linha (1-3): ");
                    posicaolinha = int.Parse(Console.ReadLine()) - 1;

                    Console.WriteLine("Jogador " + (jogadordavez == "X" ? jogador1 : jogador2) + " escolha a coluna (1-3): ");
                    posicaocoluna = int.Parse(Console.ReadLine()) - 1;
                }
                else
                {
                    // Jogada da máquina
                    Random rnd = new Random();
                    do
                    {
                        posicaolinha = rnd.Next(0, 3);
                        posicaocoluna = rnd.Next(0, 3);
                    } while (tabuleiro[posicaolinha, posicaocoluna] != " ");
                    Console.WriteLine("Máquina jogou na linha " + (posicaolinha + 1) + " e coluna " + (posicaocoluna + 1));
                }

                if (posicaolinha < 0 || posicaolinha > 2 || posicaocoluna < 0 || posicaocoluna > 2)
                {
                    Console.WriteLine("Posição inválida. Tente novamente.");
                }
                else if (tabuleiro[posicaolinha, posicaocoluna] != " ")
                {
                    Console.WriteLine("Posição já ocupada, escolha outra!");
                }
                else
                {
                    // Jogada válida
                    tabuleiro[posicaolinha, posicaocoluna] = jogadordavez;
                    qtddJogadas++;

                    Console.Clear();
                    MostrarTabuleiro(tabuleiro);

                    if (VerificarVencedor(tabuleiro, jogadordavez))
                    {
                        Console.WriteLine("===== FIM DE JOGO =====");
                        Console.WriteLine("O jogador " + (jogadordavez == "X" ? jogador1 : jogador2) + " venceu!");
                        vencedor = true;
                        break;
                    }

                    // troca jogador
                    jogadordavez = (jogadordavez == "X") ? "O" : "X";
                }
            } while (qtddJogadas <= 9);

            if (!vencedor)
            {
                Console.WriteLine("Deu velha! Empate!");
            }

            Console.WriteLine("Deseja jogar novamente? (sim/não)");
        } while (Console.ReadLine().ToLower() == "sim");
    }

    private static void MostrarTabuleiro(string[,] tabuleiro)
    {
        Console.WriteLine("{0} | {1} | {2}", tabuleiro[0, 0], tabuleiro[0, 1], tabuleiro[0, 2]);
        Console.WriteLine("--+---+--");
        Console.WriteLine("{0} | {1} | {2}", tabuleiro[1, 0], tabuleiro[1, 1], tabuleiro[1, 2]);
        Console.WriteLine("--+---+--");
        Console.WriteLine("{0} | {1} | {2}", tabuleiro[2, 0], tabuleiro[2, 1], tabuleiro[2, 2]);
    }

    private static void LimparTabuleiro(string[,] tabuleiro)
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                tabuleiro[i, j] = " ";
    }

    private static bool VerificarVencedor(string[,] tabuleiro, string jogador)
    {
        // linhas
        for (int i = 0; i < 3; i++)
            if (tabuleiro[i, 0] == jogador && tabuleiro[i, 1] == jogador && tabuleiro[i, 2] == jogador)
                return true;

        // colunas
        for (int i = 0; i < 3; i++)
            if (tabuleiro[0, i] == jogador && tabuleiro[1, i] == jogador && tabuleiro[2, i] == jogador)
                return true;

        // diagonais
        if (tabuleiro[0, 0] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 2] == jogador)
            return true;

        if (tabuleiro[0, 2] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 0] == jogador)
            return true;

        return false;
    }
}