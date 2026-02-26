// // See https://aka.ms/new-console-template for more information
// // //Console.WriteLine("Hello, World!");

// // //texto
// // string nome = "Bel";
// // Console.WriteLine(nome);

// // nome = "Esabel";
// // Console.WriteLine(nome);

// // Console.WriteLine("Olá " + nome);
// // Console.WriteLine($"Olá{nome}");

// // nome = "   samuel   ";
// // // Console.WriteLine($"Olá{nome}");

// // string NomeTratado = nome.Trim();
// // // Console.WriteLine($"Olá {NomeTratado} ");

// // // Console.WriteLine(nome.Length);
// // // Console.WriteLine(NomeTratado.Length);

// // string frase = "bom dia SENAI";
// // string fraseModificada = frase.Replace("m dia", "a noite");
// // // Console.WriteLine(fraseModificada);

// // // Console.WriteLine(fraseModificada.Contains("mulher"));

// // bool palavraEncontrada = fraseModificada.Contains("noite");
// // // bool palavraEncontrada = fraseModificada.StartsWith("noite");
// // // bool palavraEncontrada = fraseModificada.EndsWith("noite");
// // //Console.WriteLine(palavraEncontrada);

// // Console.WriteLine($"DIgite um numero: ");
// // string? numero = Console.ReadLine();
// // Console.WriteLine(numero);


// // Console.WriteLine($"Digite seu nome: ");
// // string? Nome = Console.ReadLine();
// // Console.WriteLine($"seja bem vindo(a) {Nome}");



// // -------------------------------------NUMERICO
// //(inteiro)
// //  string idade = "20";
// //  int idade = 20;
// //  double altura = 1.70; // casa decimais- sempre usar . a , serve para separar atributo- ocupa mais espaço no sistema
// //  float temperatura = 25.1f; // o f significa q não precisa ocupar TANTO ESPAÇO- float. É uma conversão
// //  int x = 10;
// //  int y = 5;

// //  Console.WriteLine(x + y); //soma
// //  Console.WriteLine(x - y); // subtração
// //  Console.WriteLine(x * y); // multiplicação
// //  Console.WriteLine(x / y); // divisão inteira
// //  Console.WriteLine(x % y); // resto divisão

// //  Console.WriteLine(Math.Pow(10, 5)); // potencia
// //  Console.WriteLine(Math.Sqrt(25)); // raiz quadrada
// //  Console.WriteLine(Math.Round(3.6)); // arredonda
// //  Console.WriteLine(Math.Max(3,15)); // maximo
// //  Console.WriteLine(Math.Min(3,100)); // minimo


// //  Console.WriteLine($"DIgite um número");
// //  string numero = Console.ReadLine();
// // //  int numeroConvertido = int.Parse(numero);
// // int.TryParse( numero, out int numeroConvertido  );
// //  Console.WriteLine($"o rsultado da  mulplicação é: {numeroConvertido * 2}");

// //  bool maiorIdade = true;
// //  bool maiorIdade = false;

// //  Console.WriteLine($"Digite sua idade");

// //  int idade = int.Parse(Console.ReadLine());

// // // //  // se idade > 18
// // //  //mostrar "maior de idade"
// // //  // se não
// // //  // mostrar "menor de idade"

// // //  if (idade >= 18)
// // //  {
// // //     Console.WriteLine($"Maior de idade");

// // //  }else
// // // {
// // //     Console.WriteLine($"Menor de idade");

// // // }

// // // Console.WriteLine($"Informe sua nota");
// // // int Nota = int.Parse(Console.ReadLine());

// // // if (Nota >= 5)
// // // {
// // //     Console.WriteLine($"APROVADOOOO(AAAA)");

// // // }else
// // // {
// // //     Console.WriteLine($"vacilou mano(a) :(");

// // // }

// // //  if(idade <= 10)
// // // {
// // //     Console.WriteLine($"Nenenzinho");

// // // }else if(idade <= 18)
// // // {
// // //     Console.WriteLine($"Jovenzinho");

// // // }else
// // // {
// // //     Console.WriteLine($"Adultinho");

// // // }

// // Console.WriteLine($"Informe sua nota");
// // int Nota = int.Parse(Console.ReadLine());

// // if (Nota <= 5)
// // {
// //     Console.WriteLine($"tente novamente ano que vem :(");

// // }else if (Nota < 8)
// // {
// //     Console.WriteLine($"recuperação parceiro(a)");

// // }else
// // {
// //     Console.WriteLine($"ARRASOUU");

// // }

// // Console.WriteLine($"selecione um prato");
// // string prato = Console.ReadLine(); 

// // switch (prato)  //somente igualdade ==
// // {
// //     case "feijão":
// //     case "arroz":
// //     Console.WriteLine($"O valor é R$10,00");
// //     break;

// //     case "macarrão":
// //     Console.WriteLine($"Ovalor é R$18,00");
// //     break;

// //     default:
// //     Console.WriteLine($"Não temos esta opção");

// //     break;

// // }

// // peça um nmr de 1  a 7 e mostre os dias da semana

// Console.WriteLine($"selecione um dia da semana");

// string semana = Console.ReadLine();

// switch (semana)
// {
//     case "1":
//         Console.WriteLine($"Domingo");
//         break;

//     case "2":
//         Console.WriteLine($"Segunda");
//         break;

//     case "3":
//         Console.WriteLine($"Terça");
//         break;

//     case "4":
//         Console.WriteLine($"Quarta");
//         break;

//     case "5":
//         Console.WriteLine($"Quinta");
//         break;

//     case "6":
//         Console.WriteLine($"Sexta");
//         break;

//     case "7":
//         Console.WriteLine($"Sábado");
//         break;

//     default:

//         Console.WriteLine($"Este dia não existe");
//         break;
// }

// Console.WriteLine(DateTime.Now);
// DateTime agora = DateTime.Now;
// Console.WriteLine(agora.ToShortDateString());
// Console.WriteLine($"hoje é {agora.Day}");

// Console.WriteLine(DateTime.Now);
// DateTime Data = DateTime.Now;
// Console.WriteLine(Data.());
// Console.WriteLine($"hoje é {Data.Data}");

// string mes;
// switch (agora.Month)
// {
//     case 1:
//         mes = "janeiro";
//         break;

//     case 2:
//         mes = "fevereiro";
//         break;

//     case 3:
//         mes = "março";
//         break;

//     case 4:
//         mes = "abril";
//         break;

//     default:
//         mes = "erro";
//         break;
// }


// string semana;
// switch (agora.DayOfWeek.ToString())
// {
//     case "Wednesday":
//         semana = "quarta feira";
//         break;

//     default:
//         semana = "erro";
//         break;
// }



// Console.WriteLine($"Hoje é dia {agora.Day} de {mes}, {agora.Year}, {agora.DayOfWeek}e falatam {365 - agora.DayOfYear} dias para terminar o ano ");


// int numero = 10;
// Console.WriteLine($"{numero.ToString("c")}");


// Console.WriteLine($"{agora.ToString("dddd")}");


// // ---------------------ARRAY
// string[] nomes = new string[7];
// nomes[0] = "odirley";
// nomes[5] = "isabel";
// Console.WriteLine($"{nomes[5]}");

// bool[] seila = new bool[10];
// int[] valores = new int [5];
// int[] valores = {5, 8, 6, 0, 7};
// Console.WriteLine($"{valores[4]}");

// ------ ESTRUTURA DE REPETIÇÃO 
// ------FOR => REPETE UM NUMERO ESPECIFICO DE VEZES

// for (int i = 0; i < 10; i++)
// {
//     Console.WriteLine($"{i}");

// }

// int i = 0;
// if (i < 10)
// {
//     Console.WriteLine($"Bel");
//     i = i + 1; // i++

// }



// string[] nomes = new string[10];
// nomes[1] = "odirley";
// nomes[5] = "isabel";
// for (int i = 0; i < nomes.Length; i++)
// {
// Console.WriteLine($"{nomes[i]}");
// }

// 1 x 1 = 1
// 1 x 2 = 2
// 1 x 3 = 3

// for (int i = 1; i <= 10; i=i+2)
// {
//     Console.WriteLine($"1 x {i} = {1 * i}");

// // }



// // EXERCÍCIO
// string[] nomes = new string[5];
// for (int i = 0; i < nomes.Length; i++)
// {
//     Console.WriteLine($"digite um nome:");
//     nomes[i] = Console.ReadLine();
// }

// for (int i = 0; i < nomes.Length; i++)
// {
//     Console.WriteLine($"Nome digitado foi: {nomes[i]}");
// // }

// String[] nomes = new string[5];

// for (int i = 0; i < 5; i++)
// {

// Console.WriteLine($"Digite o nome {i + 1}");
// nomes[i] = Console.ReadLine();

// }



// for (int i = 0; i < 5; i++)
// {

// Console.WriteLine($"{nomes[i]}");
// }

//  -------------------------------  LIST
//string[] nomes = new string[5]   tipo array ( precisa informar o espaço definido)
// List<string> nomes = new List<string>(); // tipo list (tamanho flexivel, não precisa informar o tamanho)
// // para salvar a posição informa o lugar add. e coloca a info dentro dos ()
// nomes.Add("a");
// nomes.Add("b");
// nomes.Add("c");
// nomes.Add("d");
// nomes.Add("e");
// nomes.Add("f");
// nomes.Add("g");


// // para mostrar no console foreach, ele representa cada item da lista, "cada item dentro de uma coleção" => aqui nós substituimos para que puxe cada nome dentro da lista nomes
// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome); // como se fosse um "mostra cada um"

// }


// // nomes. remove é o inverso do .add, ele remove, aós isso é necessário solicitar que mostre novamente  alista editada(após remover um item)
// nomes.Remove("b");
// nomes.RemoveAt(1); //posição
// nomes.RemoveRange(1,3); // de um até outro

// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome); // ( os "foreach" vão mostrar a lista antes de editar e depois de ser mudada)

// }


// PEDE NOMES E SALVA DENTRO DA LIST

// List<string> nomes = new List<string>();

// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine($"DIgite o {i + 1}° nome ");
//     nomes.Add(Console.ReadLine());
// }
//  Console.WriteLine($"Os nomes digitados são:");
//  foreach (string n in nomes)
//  {
//     Console.WriteLine($"{n}");

//  }



//  List<string> nomes = new List<string>();
//  nomes.Add("Isabel");
//  nomes.Add("Ronalda");
//  nomes.Add("Debura");

//  Console.WriteLine(nomes.Find(x => x == "Ronalda")); // FIND: ENCONTRA ALGO DENTRO DA LISTA, O "==" ANALISA SE AQUILO É IGUAL, x se refere a cada item



// List<int> numeros = new List<int> {10, 15, 20, 25, 30};
// List<int> numerosFiltrados = numeros.FindAll(cadaItem => cadaItem > 15);

// foreach (int n in numerosFiltrados)
// {
//     Console.WriteLine($"{n}");

// }

string caracterDigitado = "a";

// while (caracterDigitado != "0")
// {
//     Console.WriteLine($"Digite um cararcter");
//     caracterDigitado = Console.ReadLine();
// }

// Console.WriteLine($"Digitou 0");


// do
// {
//     Console.WriteLine($"Digite um cararcter");
//     caracterDigitado = Console.ReadLine();

// } while (caracterDigitado != "0");
// Console.WriteLine($"Digitou 0");


 // SOLICITE UMA SENHA E CONTINUE SOLICITANDO ATÉ QUE ACERTE A SENHA - 1234

string senhaCerta = "x"; // a variavel precisa de um valor inicial, sem ele não funciona, nesse caso o valor é "X"

do
{
    Console.WriteLine($"Qual é a senha?");
    senhaCerta = Console.ReadLine();
    
} while (senhaCerta != "1234");
Console.WriteLine($"bem vindo");

