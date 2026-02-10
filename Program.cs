// // // // //atividade 1

// // // // console.writelline("entre com um numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // console.writelline("entre com o segundo numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // int soma = numeroUm + numeroDois;
// // // // console.Readline("A Soma dos numeros foi:" + soma );
// // // // //
// // // // console.writelline("entre com um numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // console.writelline("entre com o segundo numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // int Subtraçao = numeroUm - numeroDois;
// // // // console.Readline("A Subtraçao dos numeros foi:" + Subtraçao );

// // // // //
// // // // console.writelline("entre com um numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // console.writelline("entre com o segundo numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // int Mutiplicaçao = numeroUm * numeroDois;
// // // // console.Readline("A multipliaçao dos numeros foi:" + Mutiplicaçao );
// // // // //

// // // // console.writelline("entre com um numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // console.writelline("entre com o segundo numero inteiro");
// // // // int numero = int.Parse(console.Readline());

// // // // int divisao = numeroUm / numeroDois;
// // // // console.Readline("A multipliaçao dos numeros foi:" + divisao );

// // // // //Leia um número e mostre o seu dobro e o seu triplo.
// // // // console.writelline("Entre com um numero");
// // // // int num = int.Parse(Console.ReadLine());

// // // // int numero = 10;
// // // // int dobro = numero * 2;

// // // // Console.writelline(dobro);


// // // // //Leia o nome de uma pessoa e exiba uma mensagem de boas-vindas personalizada.
// // // // Console.writelline("Digite seu nome: ");
// // // // string nome = Console.ReadLine();

// // // // Console.WriteLine($"Olá, {nome}! É um prazer te conhecer!");


// // // //Leia a idade de uma pessoa e informe quantos anos ela terá daqui a 10 anos.
// // // // Console.WriteLine("Digite sua idade:");
// // // // int idade = int.Parse(Console.ReadLine());

// // // // int idademais = idade + 10;

// // // // Console.WriteLine(" sua idade sera" + idademais + " daqui a 10anos");

// // // // // 2 Leia um número e informe se ele é par ou ímpar.

// // // Console.WriteLine("Digite um numero");
// // // int num = int.Parse(Console.ReadLine());


// // // if (num % 2 == 0)
// // // {
// // //     Console.WriteLine("Par");
// // // }
// // // else
// // // {
// // //     Console.WriteLine("impar");
// // // }

// // // // Leia dois números e mostre qual é o maior ou informe se são iguais.

// // Console.WriteLine("Digite um numero");
// // int numUm = int.Parse(Console.ReadLine());

// // Console.WriteLine("Digite outro numero");
// // int numeroDois = int.Parse(Console.ReadLine());

// // if (numUm > numeroDois)
// // {
// //     Console.ReadLine("O maior numero é:" + numUm);
// // }
// // else if (numeroDois > numUm)
// // {
// //     Console.ReadLine("O maior numero é:" + numeroDois);
// // }
// // else
// // {
// //     Console.WriteLine("Os numeros sao iguais");
// // }



// // // Leia a nota de um aluno e informe se ele está aprovado, em recuperação ou reprovado.

// Console.WriteLine("Digite sua nota");
// int notaUm = int.Parse(Console.ReadLine());

// if(notaUm >= 7)
// {
//     Console.WriteLine("Aprovado!");
// }
// else if(notaUm >=5)
// {
//       Console.WriteLine("Aluno em Recuperaçao");
// }
// else
// {
//     Console.WriteLine("Reprovado");
// }

//Leia a idade de uma pessoa e informe se ela é menor de idade, adulta ou idosa.
Console.WriteLine("Digite sua idade");
int idade = int.Parse(Console.ReadLine());

if (idade < 18)
{
    Console.WriteLine("Menor de Idade");
}
else if (idade >= 65)
{
    Console.WriteLine("Idoso");
}
else
{
    Console.WriteLine("Maior de idade");
}

// Leia um número e informe se ele é positivo, negativo ou zero

Console.Write("Digite um número: ");
double numero = double.Parse(Console.ReadLine());

if (numero > 0)
{
    Console.WriteLine("O número é positivo.");
}
else if (numero < 0)
{
    Console.WriteLine("O número é negativo.");
}
else
{
    Console.WriteLine("O número é zero.");
}


// 3. Estruturas de Repetição (for / while)
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}



// Mostre os números de 1 a 10 usando um laço.
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

// Mostre os números pares de 1 a 50.
for (int i = 1; i <= 50; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}

// Leia um número e mostre a tabuada dele.
Console.WriteLine("Digite um número: ");
int numero = int.Parse(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{numero} x {i} = {numero * i}");
}

// Leia vários números até que o usuário digite 0 e mostre a soma de todos.

int soma = 0;
int numero;

do
{
    Console.WriteLine("Digite um número (0 para sair): ");
    numero = int.Parse(Console.ReadLine());
    soma += numero;
}
while (numero != 0);

Console.WriteLine("A soma dos números é: " + soma);

// Leia 5 números e informe quantos são positivos.
int positivos = 0;

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Digite o " + i + " número: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero > 0)
    {
        positivos++;
    }
}

Console.WriteLine("Quantidade de números positivos: " + positivos);


// 4. Estrutura de Decisão Múltipla (switch / case)

// Crie um menu com as opções:

// 1 – Somar

// 2 – Subtrair

// 3 – Multiplicar

// 4 – Dividir

// O usuário escolhe a opção e informa dois números.

Console.WriteLine("Menu:");
Console.WriteLine("1 - Somar");
Console.WriteLine("2 - Subtrair");
Console.WriteLine("3 - Multiplicar");
Console.WriteLine("4 - Dividir");

Console.Write("Escolha uma opção: ");
int opcao = int.Parse(Console.ReadLine());

Console.Write("Digite o primeiro número: ");
double n1 = double.Parse(Console.ReadLine());

Console.Write("Digite o segundo número: ");
double n2 = double.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
        Console.WriteLine("Resultado: " + (n1 + n2));
        break;

    case 2:
        Console.WriteLine("Resultado: " + (n1 - n2));
        break;

    case 3:
        Console.WriteLine("Resultado: " + (n1 * n2));
        break;

    case 4:
        if (n2 != 0)
        {
            Console.WriteLine("Resultado: " + (n1 / n2));
        }
        else
        {
            Console.WriteLine("Não é possível dividir por zero.");
        }
        break;

    default:
        Console.WriteLine("Opção inválida.");
        break;
}
