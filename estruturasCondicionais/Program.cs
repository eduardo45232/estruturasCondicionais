//Entrada em balada
int idade;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);

char sexo;
Console.WriteLine("Digite seu sexo (M/F): ");
char.TryParse(Console.ReadLine().ToUpper(), out sexo);

Console.WriteLine("\n Verificação com If-Else:");

char ingresso;

Console.WriteLine("Possui ingresso? S ou N");
char.TryParse(Console.ReadLine().ToUpper(), out ingresso);

if (idade >= 18 && sexo == 'F' || ingresso == 'S' && idade >= 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você pode entrar na festa!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não pode entrar na festa.");
}

//Desconto no cinema

int id;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out id);

char estudante;
Console.WriteLine("É estudante? S ou N");
char.TryParse(Console.ReadLine().ToUpper(), out estudante);

if (id < 12 || estudante == 'S' && id >= 60)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você paga meia entrada!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não paga meia entrada.");
}

//acesso ao jogo online

int idade3;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade3);

char assinatura;
Console.WriteLine("É assinante? S ou N");
char.TryParse(Console.ReadLine().ToUpper(), out assinatura);

if (idade3 > 16 && assinatura == 'S' || idade3 > 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, pode jogar, boa partida!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, acesso negado.");
}

//Aprovado, Recuperação ou Reprovado

Console.WriteLine("Digite a primeira nota: ");
float nota1;
float.TryParse(Console.ReadLine(), out nota1);

Console.WriteLine("Digite a segunda nota: ");
float nota2;
float.TryParse(Console.ReadLine(), out nota2);

Console.WriteLine("Digite a terceira nota: ");
float nota3;
float.TryParse(Console.ReadLine(), out nota3);

float media = (nota1 + nota2 + nota3) / 3;
Console.WriteLine($"Média final: {media:F2}");

if (media >= 7)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Aluno aprovado.");
}
else if (media >= 5 && media < 7)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Aluno em recuperação.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Aluno reprovado.");
}