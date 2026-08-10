// See https://aka.ms/new-console-template for more information
        Random random = new Random();
string[] nomesHerois =
{
    "Guerreiro",
    "Mago",
    "Arqueiro",
    "Paladino",
    "Ladino"
};
int[] forcaHerois =
{
   15,
   12,
   14,
   17,
   13
};
string[] nomeDesafios =
{
    "Dragão",
    "Labirinto",
    "Gigante",
    "Vulcão",
    "Caverna"
};
int[] dificuldades =
{
    18,
    15,
    16,
    20,
    14
};
string nomeJogador;
int vitorias = 0;
int derrotas  = 0;
int pontuacao  = 0;

Console.WriteLine("DESAFIO DOS HEROIS");

Console.WriteLine("Digite o nome do jogador: ");
nomeJogador = Console.ReadLine();
for (int rodada = 1; rodada <= 3 ; rodada++)
{
    Console.WriteLine();
    Console.WriteLine("DESAFIO " + rodada);
}
int desafio = random.Next(0, 5);
Console.WriteLine("Desafio " + nomeDesafios[desafio]);
Console.WriteLine("Dificuldade " + dificuldades[desafio]);
Console.WriteLine();
Console.WriteLine("Escolha seu Herói:");
for (int i = 0; i < 5; i ++) {
    Console.WriteLine((i + 1) + " - " + nomesHerois[i] + " | força: " + forcaHerois[i]);
}
Console.WriteLine();
int escolha  = 0;

while (escolha < 1 ||  escolha > 5)
{
    Console.WriteLine("Escolha: ");
    escolha = int.Parse(Console.ReadLine());
    if (escolha < 1 || escolha > 5)
    {
        Console.WriteLine("Escolha inválida! Digite um número de 1 a 5.");
    }
}
int heroi = escolha - 1;
int bonus  = random.Next(1, 6);
int forcafinal = forcaHerois[heroi] + bonus;
Console.WriteLine();
Console.WriteLine("Herói escolhido: " + nomesHerois[heroi]);
Console.WriteLine("Força: " + forcaHerois);
Console.WriteLine("Bônus: " + bonus);
Console.WriteLine("Força final: " + forcafinal);

if (forcafinal >= dificuldades[desafio])
{
    Console.WriteLine("VOCÊ VENCEU!");
    vitorias++;
    pontuacao+= 10;
}
else
{
    Console.WriteLine("VOCE PERDEU!");
    derrotas++;
}
Console.WriteLine("Resultado final: ");
Console.WriteLine("nome do jogador: " + nomeJogador);
Console.WriteLine("Vitórias: " + vitorias);
Console.WriteLine(" Derrotas: " +  derrotas);
Console.WriteLine("Pontuação" +  pontuacao);
if  (vitorias > derrotas)
{
    Console.WriteLine("Resultado da partida: VITÓRIA!");
}
else if  (vitorias < derrotas)
{
    Console.WriteLine("Resultado da partida: DERROTA!");
}
else
{
    Console.WriteLine("Resultado da partida: EMPATE!");
}
