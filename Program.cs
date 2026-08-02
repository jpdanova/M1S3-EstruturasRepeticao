//Crie um menu de aplicação interativo e englobe os exercícios anteriores para selecionar qual será executado.
//1 - Tabuada
//2 - Input Validator
//3 - Fatorial
//4 - Sair

int opcao;

do
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("1 - Tabuada");
    Console.WriteLine("2 - Input Validator");
    Console.WriteLine("3 - Fatorial");
    Console.WriteLine("4 - Sair");
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:

            // Calcule e exiba a tabuada do 2 do 0 até o 20

            int tabuada = 0;

            while (tabuada <= 20)
            {
                Console.WriteLine($"2 x {tabuada} = {tabuada * 2}");
                tabuada++;
            }

            break;

        case 2:

            // Crie um validador de entrada de dados
            // enquanto o usuario não digitar um número entre 1 e 10
            // peça para ele digitar novamente

            Console.Write("Digite um número de 1 a 10: ");
            int numero = int.Parse(Console.ReadLine());

            while (numero < 1 || numero > 10)
            {
                Console.WriteLine("Opção errada, digite novamente.");
                numero = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"O número escolhido foi {numero}");

            break;

        case 3:

            // Calcule o fatorial de N

            Console.Write("Digite um número para calcular o fatorial: ");
            int fatorial = int.Parse(Console.ReadLine());

            // ---------- WHILE ----------

            int resultadoWhile = 1;
            int fatorialWhile = fatorial;

            while (fatorialWhile > 1)
            {
                resultadoWhile *= fatorialWhile;
                fatorialWhile--;
            }

            Console.WriteLine($"Resultado (while): {resultadoWhile}");

            // ---------- DO WHILE ----------

            int resultadoDoWhile = 1;
            int fatorialDoWhile = fatorial;

            do
            {
                resultadoDoWhile *= fatorialDoWhile;
                fatorialDoWhile--;

            } while (fatorialDoWhile > 1);

            Console.WriteLine($"Resultado (do while): {resultadoDoWhile}");

            // ---------- FOR ----------

            int resultadoFor = 1;

            for (int i = fatorial; i > 1; i--)
            {
                resultadoFor *= i;
            }

            Console.WriteLine($"Resultado (for): {resultadoFor}");

            break;

        case 4:

            Console.WriteLine("Programa encerrado.");

            break;

        default:

            Console.WriteLine("Opção inválida.");

            break;
    }

} while (opcao != 4);