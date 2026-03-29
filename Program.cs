using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int numeroSecreto = random.Next(0, 101);
        int palpite;

        Console.WriteLine("--- Jogo de Adivinhação ---");
        Console.WriteLine("Tente adivinhar o número entre 0 e 101.");
        do
        {
            Console.Write("Digite seu palpite: ");
            
            if (int.TryParse(Console.ReadLine(), out palpite))
            {
                if (palpite < numeroSecreto)
                {
                    Console.WriteLine("O número secreto é MAIOR.");
                }
                else if (palpite > numeroSecreto)
                {
                    Console.WriteLine("O número secreto é MENOR.");
                }
                else
                {
                    Console.WriteLine("Você acertou!!!");
                }
            }
            else
            {
                Console.WriteLine("Insira um número válido.");
            }

        } while (palpite != numeroSecreto);
        Console.WriteLine("Fim do jogo. Pressione qualquer tecla para sair.");
        Console.ReadKey();    
    }
}

