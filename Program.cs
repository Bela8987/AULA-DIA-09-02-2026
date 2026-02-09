// using System.Runtime.CompilerServices;

// Console.WriteLine("Digite seu nome");
// string nome1 = Console.ReadLine();

// Console.WriteLine("Digite sua idade");
// int idade1 = int.Parse(Console.ReadLine());

// Console.WriteLine("Digite seu nome");
// string nome2 = Console.ReadLine();

// Console.WriteLine("Digite sua idade");
// int idade2 = int.Parse(Console.ReadLine());

// if  (idade1 > idade2)
// {
//     Console.WriteLine($"A pessoa mais velha é {nome1} com {idade1} anos");
// }
// else if (idade2 > idade1)
// {
//     Console.WriteLine($"A pessoa mais velha é {nome2} com {idade2} anos");
// }

//  Console.WriteLine("Entre com o usuário");
//  string usuario = Console.ReadLine();

//  Console.WriteLine("Entre com a senha");
//  string senha = Console.ReadLine();

//  if (usuario == "admin" && senha == "senai1234")
//  {
//      Console.WriteLine("Usuário logado, bem-vindo!!");
//  }

//  else
//  {
//      for (int i = 0; i < 2; i++)
//      {
//          Console.WriteLine("Credências inválias, tente novamente");

//          Console.WriteLine("Entre com o usuário");
//          usuario = Console.ReadLine();
//          Console.WriteLine("Entre com a senha");
//          senha = Console.ReadLine();

//          if (usuario == "admin" && senha == "senai1234")
//          {
//              Console.WriteLine("Usuário logado, bem-vindo!!");
//             break;
//         }

//     }
// }

//--1
//--A
// Console.WriteLine("Entre com o primeiro número");
// double n1 = double.Parse(Console.ReadLine());

// Console.WriteLine("Entre com o segundo número");
// double n2 = double.Parse(Console.ReadLine());

// double S = n1 + n2;
// double Sub = n1 - n2;
// double M = n1 * n2;
// double D = n1 / n2;

// Console.WriteLine($"A soma dos numeros é {S}, a subtração é {Sub}, a multiplição é {M} e a divisão é {D}");

//--B
// Console.WriteLine("Entre com o número");
// double N = double.Parse(Console.ReadLine());

// double dobro = N * 2;
// double triplo = N * 3;

// Console.WriteLine($"O dobro do número é {dobro} e o triplo é {triplo}");

//--C
// Console.WriteLine("Entre com seu nome");
// string nome = Console.ReadLine();

// Console.WriteLine($"Olá {nome}, seja bem-vindo!!");

//--D
// Console.WriteLine("Entre com a sua idade atual");
// int idade = int.Parse(Console.ReadLine());

// int idadeFut = idade + 10;

// Console.WriteLine($"Daqui 10 anos você terá {idadeFut} anos");



// --2
//--A
// Console.WriteLine("Digite um número");
// double numero = double.Parse(Console.ReadLine());

// if(numero % 2 == 0)
// {
//     Console.WriteLine("O número é par");
// }
// else
// {
//     Console.WriteLine("O número é ímpar");
// }

//--B
// Console.WriteLine("Digite um número");
// double numero1 = double.Parse(Console.ReadLine());

// Console.WriteLine("Digite um número");
// double numero2 = double.Parse(Console.ReadLine());

// if (numero1 > numero2)
// {
//     Console.WriteLine($"O número {numero1} é o maior ");
// }
// else if (numero2 > numero1)
// {
//     Console.WriteLine($"O número {numero2} é o maior");
// }
// else
// {
//     Console.WriteLine("Os números são iguais");
// }

//--C
// Console.WriteLine("Digite a nota do aluno");
// double nota = double.Parse(Console.ReadLine());

// if (nota >= 7)
// {
//     Console.WriteLine("Aluno aprovado!!");
// }
// else
// {
//     Console.WriteLine("Aluno reprovado!!");
// }

//--D
// Console.WriteLine("Digite sua idade");
// int idade = int.Parse(Console.ReadLine());

// if (idade <= 17)
// {
//     Console.WriteLine("Você é menor de idade");
// }
// else if (idade < 60)
// {
//     Console.WriteLine("Você é maior de idade");
// }

// else 
// {
//     Console.WriteLine("Você é um idoso");
// }

//--E
// Console.WriteLine("Escreva um número");
// double numero = double.Parse(Console.ReadLine());

// if (numero > 0)
// {
//     Console.WriteLine("Seu número é positivo");
// }
// else if (numero < 0)
// {
//     Console.WriteLine("Seu número é negativo");
// }
// else
// {
//     Console.WriteLine("Seu número é zero");
// }


//--3
//--A
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }

//--B
// for (int i = 1; i <= 50; i++)
// {
//     if (i % 2 == 0)
//     {
//         Console.WriteLine(i);
//     }
// }

//--C
// Console.WriteLine("Escreva um número");
// double numero = double.Parse(Console.ReadLine());

// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine($"{numero} x {i} = {numero * i}");
// }

//--D
// int numero;
// int soma = 0;

// Console.WriteLine("Digite números para somar (digite 0 para encerrar):");
// numero = int.Parse(Console.ReadLine());

// while (numero != 0)
//         {
//             soma += numero;

//             Console.Write("Digite um número (0 para sair): ");
//             numero = int.Parse(Console.ReadLine());
//         }

//         Console.WriteLine("A soma dos números digitados é: " + soma);

//--E
// int positivos = 0;

//         for (int i = 1; i <= 5; i++)
//         {
//             Console.Write($"Digite o {i}º número: ");
//             int numero = int.Parse(Console.ReadLine());

//             if (numero > 0)
//             {
//                 positivos++;
//             }
//         }

//         Console.WriteLine("Quantidade de números positivos: " + positivos);


//--4
//--A
//   Console.WriteLine("MENU");
//         Console.WriteLine("1 - Somar");
//         Console.WriteLine("2 - Subtrair");
//         Console.WriteLine("3 - Multiplicar");
//         Console.WriteLine("4 - Dividir");
//         Console.Write("Escolha uma opção: ");

//         int opcao = int.Parse(Console.ReadLine());

//         Console.Write("Digite o primeiro número: ");
//         double n1 = double.Parse(Console.ReadLine());

//         Console.Write("Digite o segundo número: ");
//         double n2 = double.Parse(Console.ReadLine());

//         switch (opcao)
//         {
//             case 1:
//                 Console.WriteLine("Resultado: " + (n1 + n2));
//                 break;

//             case 2:
//                 Console.WriteLine("Resultado: " + (n1 - n2));
//                 break;

//             case 3:
//                 Console.WriteLine("Resultado: " + (n1 * n2));
//                 break;

//             case 4:
//                 if (n2 != 0)
//                 {
//                     Console.WriteLine("Resultado: " + (n1 / n2));
//                 }
//                 else
//                 {
//                     Console.WriteLine("Não é possível dividir por zero.");
//                 }
//                 break;

//             default:
//                 Console.WriteLine("Opção inválida.");
//                 break;
//         }


//--B
// Console.WriteLine("Escolha um número entre 1 e 7 ");
// int semana = int.Parse(Console.ReadLine());

// switch (semana)
// {
//    case 1:               
//    Console.WriteLine("Domingo");
//     break;

//     case 2:               
//    Console.WriteLine("Segunda");
//     break;

//     case 3:               
//    Console.WriteLine("Terça");
//     break;

//     case 4:               
//    Console.WriteLine("Quarta");
//     break;

//     case 5:               
//    Console.WriteLine("Quinta");
//     break;

//     case 6:               
//    Console.WriteLine("Sexta");
//     break;

//     case 7:               
//    Console.WriteLine("Sábado");
//     break;
// }

//--C
// Console.WriteLine("Digite o codigo de 1 a 3");
// int codigo = int.Parse(Console.ReadLine());

// switch (codigo)
// {
//    case 1:               
//    Console.WriteLine("Categoria: Alimento");
//     break;

//     case 2:               
//    Console.WriteLine("Categoria: Bebida");
//     break;

//     case 3:               
//    Console.WriteLine("Categoria: Limpeza");
//     break;
// }

//--5
//--A
// int soma = 0;
// int maior = 0;
// int numero;

//         for (int i = 1; i <= 10; i++)
//         {
//             Console.Write($"Digite o {i}º número: ");
//             numero = int.Parse(Console.ReadLine());

//             soma += numero; 
//             if (numero > maior)
//             {
//                 maior = numero; 
//             }
//         }

//         double media = soma / 10.0; 

//         Console.WriteLine($"\nSoma: {soma}");
//         Console.WriteLine($"Média: {media}");
//         Console.WriteLine($"Maior número: {maior}");

//--B
// int soma = 0;
// int idade;
// int contador = 0;
//         Console.Write("Digite outra idade (valor negativo para sair): ");
//        idade = int.Parse(Console.ReadLine());

//         while (idade >= 0)
//         {
//             soma += idade;     
//             contador++;        

//             Console.Write("Digite outra idade (valor negativo para sair): ");
//             idade = int.Parse(Console.ReadLine());
//         }

//         if (contador > 0)
//         {
//             double media = soma / (double)contador;
//             Console.WriteLine($"\nMédia das idades: {media}");
//         }
//         else
//         {
//             Console.WriteLine("Nenhuma idade válida foi digitada.");
//         }

//--C
// int numero;
// int pares = 0;
// int impares = 0;

//     Console.Write("Digite um número (0 para sair): ");
//     numero = int.Parse(Console.ReadLine());

//     while (numero != 0)
//     {
//         if (numero % 2 == 0)
//         {
//             pares++;
//         }
//         else
//         {
//             impares++;
//         }

//         Console.Write("Digite outro número (0 para sair): ");
//         numero = int.Parse(Console.ReadLine());
//     }

//     Console.WriteLine($"\nQuantidade de números pares: {pares}");
//     Console.WriteLine($"Quantidade de números ímpares: {impares}");

//--6
//--A
//  Console.Write("Digite um número: ");
//         int numero = int.Parse(Console.ReadLine());

//         if (numero < 2)
//         {
//             Console.WriteLine("O número não é primo.");
//             return;
//         }

//         bool primo = true;

//         for (int i = 2; i <= numero; i++)
//         {
//             if (numero % i == 0)
//             {
//                 primo = false;
//                 break;
//             }
//         }

//         if (primo)
//         {
//             Console.WriteLine("O número é primo.");
//         }
//         else
//         {
//             Console.WriteLine("O número não é primo.");
//         }

//--B
// long fatorial = 1;

// Console.WriteLine("Digite um número");
// int numero = int.Parse(Console.ReadLine());

// for (int i = 1; i <= numero; i++)
// {
//     fatorial *= i;
// }
// Console.WriteLine($"Fatorial de {numero} é {fatorial}");
