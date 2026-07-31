// int i = 0;
// while (i < 30)
// {
//     Console.WriteLine(i);
//     i += 1;
// }

//Calcule e exiba a tabuada do 2 do 0 até o 20;

// 2 x 0 = 0
// 2 x 1 = 2
// 2 x 2 = 4
//...
// 2 x 20 = 40

int tabuada = 0;

while (tabuada <= 20)
{
    Console.WriteLine($"2 x {tabuada} = {tabuada * 2}");
    tabuada++;
}

//Crie um validador de entrada de dados
// enquanto o usuario não digitar um número de entre 1 e 10
// peça para ele digitar novamente e indique opção errada

// Console.WriteLine("Digite um número de 1 a 10: ");
// int numero = int.Parse(Console.ReadLine());
// while (numero < 1 || numero > 10)
// {
//     Console.WriteLine ("Opção errada, digite novamente.");
//     numero = int.Parse(Console.ReadLine());
// }

// {
//     Console.WriteLine($"O número escolhido foi {numero}");
// }

//validação completa de input

Console.WriteLine("Digite um número:");
bool ehNumero = int.TryParse(Console.ReadLine(), out int num);

while (!ehNumero)
{
    Console.WriteLine("Valor inválido, digite novamente:");
    ehNumero = int.TryParse(Console.ReadLine(), out num);
}

Console.WriteLine($"O número digitado foi {num}");