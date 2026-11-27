using System;

// Jogo da Adivinhação com Árvore Binária de Decisão.
// Nós internos guardam perguntas; folhas guardam palpites.
// Aresta esquerda = "Não", aresta direita = "Sim".
// Quando o computador erra, ele aprende: troca a folha por uma nova pergunta.

class No
{
    public string Texto;
    public No? Nao;
    public No? Sim;

    public No(string texto, No? nao = null, No? sim = null)
    {
        Texto = texto;
        Nao = nao;
        Sim = sim;
    }

    public bool Folha => Nao == null && Sim == null;
}

class Program
{
    static bool SimNao(string msg)
    {
        Console.Write(msg + " (s/n) ");
        string resposta = Console.ReadLine() ?? "";
        return resposta.Trim().ToLower() == "s";
    }

    static void Jogar(No raiz)
    {
        No? pai = null;
        bool ladoSim = false;
        No no = raiz;

        while (!no.Folha)
        {
            ladoSim = SimNao(no.Texto);
            pai = no;
            no = ladoSim ? no.Sim! : no.Nao!;
        }

        if (SimNao($"É {no.Texto}?"))
        {
            Console.WriteLine("Acertei!");
            return;
        }

        Console.Write("No que você pensou? ");
        string novo = Console.ReadLine() ?? "";
        Console.Write($"Pergunta que diferencia {novo} de {no.Texto}: ");
        string pergunta = Console.ReadLine() ?? "";

        No sub;
        if (SimNao($"Para {novo}, a resposta é sim?"))
            sub = new No(pergunta, nao: no, sim: new No(novo));
        else
            sub = new No(pergunta, nao: new No(novo), sim: no);

        if (ladoSim) pai!.Sim = sub;
        else pai!.Nao = sub;
    }

    static void Main()
    {
        No raiz = new No("É um mamífero?", nao: new No("cobra"), sim: new No("cachorro"));
        do
        {
            Jogar(raiz);
        } while (SimNao("Jogar de novo?"));
    }
}
