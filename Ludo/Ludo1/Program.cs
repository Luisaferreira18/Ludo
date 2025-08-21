using System.IO;
using System.Text;
namespace Ludo1
{
    class Peao
    {
        private string cor, id;
        private int posicao;
        private Trilha trilha;
        private bool estaNoJogo;

        public Peao(string cor, int posicao, int id)
        {
            this.cor = cor;
            this.posicao = posicao;
            this.trilha = new Trilha();
            this.id = cor + " " + id;
            this.estaNoJogo = false;
        }

        public void SetEstaNoJogo(bool estaNoJogo)
        {
            this.estaNoJogo = estaNoJogo;
        }
        public bool GetEstaNoJogo()
        {
            return this.estaNoJogo;
        }

        public string GetCor()
        {
            return this.cor;
        }

        public void SetPosicao(int posicao)
        {
            this.posicao = posicao;
        }

        public int GetPosicao()
        {
            return this.posicao;
        }

        public string GetId()
        {
            return this.id;
        }

        public Trilha GetTrilha()
        {
            return this.trilha;
        }

        public void SetTrilha(Trilha trilha)
        {
            this.trilha = trilha;
        }
    }

    class Jogador
    {
        private string cor, nome;
        private Peao[] peoes;
        private int peoesVencedores, peoesEmJogo;

        public Jogador(string cor, string nome)
        {
            this.cor = cor;
            this.nome = nome;
            this.peoes = new Peao[4];
            this.peoesVencedores = 0;
            this.peoesEmJogo = 0;

            for (int i = 0; i < peoes.Length; i++)
            {
                this.peoes[i] = new Peao(this.cor, 0, i);
            }
        }

        public string GetCor()
        {
            return this.cor;
        }

        public string GetNome()
        {
            return this.nome;
        }

        public Peao GetPeao(int i)
        {
            return this.peoes[i];
        }

        public Peao GetPeao(string Id)
        {
            for (int i = 0; i < peoes.Length; i++)
            {
                if (this.peoes[i].GetId() == Id)
                {
                    return this.peoes[i];
                }
            }
            return null;
        }

        public bool Vencedor()
        {
            if (peoesVencedores == peoes.Length)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void ColocaPeaoEmJogo()
        {
            this.peoesEmJogo++;
        }

        public int GetPeoesEmJogo()
        {
            return this.peoesEmJogo;
        }

        public void PeaoVencedor()
        {
            this.peoesVencedores++;
            this.peoesEmJogo--;
        }

        public Peao[] GetPeoes()
        {
            return this.peoes;
        }

        public int GetPeoesVencedores()
        {
            return this.peoesVencedores;
        }
    }

    class Casa
    {
        private int id;
        private bool pontoSeguro;
        private string[] conteudo;

        public Casa(int id)
        {
            this.id = id;
            this.pontoSeguro = false;
            this.conteudo = new string[16];
            for (int i = 0; i < conteudo.Length; i++)
            {
                this.conteudo[i] = " ";
            }
        }

        public void SetId(int id)
        {
            this.id = id;
        }

        public int GetId()
        {
            return this.id;
        }

        public void SetPontoSeguro(bool pontoSeguro)
        {
            this.pontoSeguro = pontoSeguro;
        }

        public bool GetPontoSeguro()
        {
            return this.pontoSeguro;
        }

        public string[] GetConteudo()
        {
            return this.conteudo;
        }

        public void SetConteudo(string conteudo)
        {
            for (int i = 0; i < this.conteudo.Length; i++)
            {
                if (this.conteudo[i] == " ")
                {
                    this.conteudo[i] = conteudo;
                    break;
                }
            }
        }

        public void LimpaConteudo(string peao)
        {
            for (int i = 0; i < this.conteudo.Length; i++)
            {
                if (this.conteudo[i] == peao)
                {
                    this.conteudo[i] = " ";
                    Console.WriteLine("Peão retirado da casa " + this.id);
                }
            }
        }
    }

    class Trilha
    {
        private Casa[] casas;
        private string cor, corProxTrilha;

        public Trilha(string[] cores, int i)
        {
            this.casas = new Casa[20];
            for (int j = 0; j < casas.Length; j++)
            {
                this.casas[j] = new Casa(j);
                if (j == 1 || j == 9)
                {
                    casas[j].SetPontoSeguro(true);
                }
            }

            this.cor = cores[i];
            if ((i + 1) < cores.Length)
            {
                this.corProxTrilha = cores[i + 1];
            }
            else
            {
                this.corProxTrilha = cores[0];
            }
        }

        public Trilha() { }

        public void NumeraCasas(int[] ids)
        {
            for (int i = 0; i < (casas.Length - 7); i++)
            {
                this.casas[i + 1].SetId(ids[i]);
            }
        }

        public string GetCorProximaTrilha()
        {
            return this.corProxTrilha;
        }

        public string GetCor()
        {
            return this.cor;
        }

        public int GetCasa(string IdPeao)
        {
            for (int i = 0; i < casas.Length; i++)
            {
                for (int j = 0; j < casas[i].GetConteudo().Length; j++)
                {
                    if (casas[i].GetConteudo()[j] == IdPeao)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        public Casa GetCasa(int indice)
        {
            return this.casas[indice];
        }

        public Casa[] GetCasas()
        {
            return this.casas;
        }
    }

    class Tabuleiro
    {
        private Trilha[] trilhas;

        public Tabuleiro(string[] cores)
        {
            this.trilhas = new Trilha[4];
            for (int i = 0; i < trilhas.Length; i++)
            {
                this.trilhas[i] = new Trilha(cores, i);
            }
        }

        public void NumeraTrilhas(int[] ids, int trilha)
        {
            this.trilhas[trilha].NumeraCasas(ids);
        }

        public Trilha GetTrilha(string cor)
        {
            for (int i = 0; i < trilhas.Length; i++)
            {
                if (this.trilhas[i].GetCor() == cor)
                {
                    return this.trilhas[i];
                }
            }
            return null;
        }

        public Trilha[] GetTrilhas()
        {
            return this.trilhas;
        }
    }

    class Jogo
    {
        private Tabuleiro tabuleiro;
        private Jogador[] jogadores;
        private Random dado;

        public Jogo(int quantidadeJogadores, string[] nomes, string[] cores)
        {
            this.jogadores = new Jogador[quantidadeJogadores];
            this.dado = new Random();
            this.tabuleiro = new Tabuleiro(cores);
            int contaCasas = 1;

            for (int i = 0; i < quantidadeJogadores; i++)
            {
                this.jogadores[i] = new Jogador(cores[i], nomes[i]);
            }

            for (int i = 0; i < quantidadeJogadores; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    this.jogadores[i].GetPeao(j).SetTrilha(this.tabuleiro.GetTrilha(cores[i]));
                    Trilha trilha = this.tabuleiro.GetTrilha(cores[i]);
                    trilha.GetCasa(0).SetConteudo(this.jogadores[i].GetPeao(j).GetId());
                }
            }

            for (int i = 0; i < 4; i++)
            {
                int[] ids = new int[13];
                for (int j = 0; j < 13; j++)
                {
                    ids[j] = contaCasas;
                    contaCasas++;
                }
                this.tabuleiro.NumeraTrilhas(ids, i);
            }
        }

        public Jogador[] GetJogadores()
        {
            return this.jogadores;
        }

        public Tabuleiro GetTabuleiro()
        {
            return this.tabuleiro;
        }

        public int RolaDado()
        {         
            return this.dado.Next(1, 7);
        }

        public int FimDoJogo()
        {
            for (int i = 0; i < jogadores.Length; i++)
            {
                if (jogadores[i].Vencedor())
                {
                    return i;
                }
            }
            return -1;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            const string caminhoArquivo = "logs.txt";
            int numeroJogo, quantidadeJogadores;
            Jogo jogo;
            string[] nomes, cores;

            Console.WriteLine("Bem vindo ao Ludo!");
            Console.WriteLine("Digite a quantidade de jogadores: ");
            quantidadeJogadores = int.Parse(Console.ReadLine());
            while (quantidadeJogadores < 2 || quantidadeJogadores > 4)
            {
                Console.WriteLine("Digite novamente (entre 2 e 4 jogadores): ");
                quantidadeJogadores = int.Parse(Console.ReadLine());
            }

            nomes = new string[quantidadeJogadores];
            cores = new string[] { "Vermelho", "Verde", "Amarelo", "Azul" };

            for (int i = 0; i < quantidadeJogadores; i++)
            {
                Console.WriteLine("Digite o nome do jogador " + (i + 1) + ": ");
                nomes[i] = Console.ReadLine();
            }

            jogo = new Jogo(quantidadeJogadores, nomes, cores);

            if (File.Exists(caminhoArquivo))
            {
                using (StreamReader r = File.OpenText(caminhoArquivo))
                {
                    numeroJogo = RetornaJogoAnterior(r) + 1;
                }
                using (StreamWriter w = File.AppendText(caminhoArquivo))
                {
                    w.Write("\r\nNovo Jogo: ");
                    w.WriteLine($"{DateTime.Now.ToLongTimeString()} {DateTime.Now.ToLongDateString()}");

                    ComecaJogo(w, jogo);

                    Log("Jogo " + numeroJogo, w);
                    w.WriteLine("-------------------------------");
                }
            }
            else
            {
                using (StreamWriter w = File.AppendText(caminhoArquivo))
                {
                    w.Write("\r\nNovo Jogo: ");
                    w.WriteLine($"{DateTime.Now.ToLongTimeString()} {DateTime.Now.ToLongDateString()}");

                    ComecaJogo(w, jogo);

                    numeroJogo = 1;
                    Log("Jogo " + numeroJogo, w);
                    w.WriteLine("-------------------------------");
                }
            }
        }

        public static void Log(string textoLog, TextWriter w)
        {
            w.WriteLine($": {textoLog}");
        }

        public static int RetornaJogoAnterior(StreamReader r)
        {
            string[] linhas = r.ReadToEnd().Split('\n');
            int jogo = int.Parse(linhas[((linhas.Length) - 3)].Substring(6));
            return jogo;
        }

        public static void ComecaJogo(TextWriter w, Jogo jogo)
        {

            for (int rodadas = 1; true; rodadas++)
            {

                Log("Rodada " + rodadas, w);
                Console.WriteLine("Rodada " + rodadas);

                ExibeJogo(jogo);

                for (int i = 0; i < jogo.GetJogadores().Length; i++)
                {
                    Log("Vez do jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ")", w);
                    Console.WriteLine("Vez do jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ")");

                    Jogada(jogo, i, w);

                }
                if (jogo.FimDoJogo() != -1)
                {
                    int i = jogo.FimDoJogo();
                    Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") venceu o jogo!");
                    Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") venceu o jogo!", w);
                    break;
                }
            }
        }

        public static int[] ResultadoDados(Jogo jogo, TextWriter w, int i)
        {
            int[] dados = new int[3];
            dados[0] = jogo.RolaDado();
            if (dados[0] == 6)
            {
                Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") rolou um 6 e pode jogar novamente", w);
                Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") rolou um 6 e pode jogar novamente");
                dados[1] = jogo.RolaDado();
                if (dados[1] == 6)
                {
                    Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") rolou um 6 e pode jogar novamente", w);
                    Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") rolou um 6 e pode jogar novamente");
                    dados[2] = jogo.RolaDado();
                    if (dados[2] == 6)
                    {
                        Log("Jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") rolou um 6 3 vezes seguidas e perdeu a vez!", w);
                        Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") roulou um 6 3 vezes seguidas e perdeu a vez!");
                        return null;
                    }
                }
            }

            ExibeDados(dados);

            return dados;
        }

        public static void ExibeDados(int[] dados)
        {
            Console.WriteLine("Resultado dos dados: ");
            for (int j = 0; j < dados.Length; j++)
            {
                if (dados[j] != 0)
                {
                    Console.Write(dados[j] + " ");
                }
            }
            Console.WriteLine();
        }

        public static void Jogada(Jogo jogo, int i, TextWriter w)
        {
            int[] dados = ResultadoDados(jogo, w, i);

            if (dados != null && dados[0] < 6 && jogo.GetJogadores()[i].GetPeoesEmJogo() > 0)
            {
                MovimentaPeao(jogo, i, dados[0], w);
            }
            else if (dados != null && dados[0] == 6 && dados[1] < 6)
            {

                if (jogo.GetJogadores()[i].GetPeoesEmJogo() > 0)
                {
                    for (int dadosUtilizados = 0; dadosUtilizados < 2; dadosUtilizados++)
                    {

                        if (jogo.GetJogadores()[i].GetPeoesEmJogo() < 4)
                        {

                            Console.WriteLine("O que deseja fazer?");
                            for (int j = 0; j < dados.Length; j++)
                            {
                                if (dados[j] == 6 && jogo.GetJogadores()[i].GetPeoesEmJogo() < 4)
                                {
                                    Console.WriteLine("1 - Colocar um peão em jogo");
                                    break;
                                }
                            }
                            Console.WriteLine("2 - Mover um peão");

                            int opcao = int.Parse(Console.ReadLine());

                            switch (opcao)
                            {
                                case 1:
                                    ColocaPeaoEmJogo(jogo, i, dados[1], w);
                                    dadosUtilizados = 2;
                                    break;
                                case 2:
                                    Console.WriteLine("Qual dado deseja utilizar para mover um peão?");
                                    for (int j = 0; j < dados.Length; j++)
                                    {
                                        if (dados[j] != 0)
                                        {
                                            Console.WriteLine("(" + (j + 1) + ") Dado: " + dados[j]);
                                        }
                                    }
                                    int dadoEscolhido = int.Parse(Console.ReadLine()) - 1;
                                    MovimentaPeao(jogo, i, dados[dadoEscolhido], w);
                                    dados[dadoEscolhido] = 0;
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Qual dado deseja utilizar para mover um peão?");
                            for (int j = 0; j < dados.Length; j++)
                            {
                                if (dados[j] != 0)
                                {
                                    Console.WriteLine("Dado " + (j + 1) + ": " + dados[j]);
                                }
                            }
                            int dadoEscolhido = int.Parse(Console.ReadLine()) - 1;
                            MovimentaPeao(jogo, i, dados[dadoEscolhido], w);
                            dados[dadoEscolhido] = 0;
                        }
                    }
                }
                else
                {
                    ColocaPeaoEmJogo(jogo, i, dados[1], w);
                }
            }

            else if (dados != null && dados[0] == 6 && dados[1] == 6 && dados[2] < 6)
            {

                for (int dadosUtilizados = 0; dadosUtilizados < 3; dadosUtilizados++)
                {
                    if (jogo.GetJogadores()[i].GetPeoesEmJogo() > 0)
                    {

                        if (jogo.GetJogadores()[i].GetPeoesEmJogo() < 4)
                        {

                            Console.WriteLine("O que deseja fazer?");
                            for (int j = 0; j < dados.Length; j++)
                            {
                                if (dados[j] == 6 && jogo.GetJogadores()[i].GetPeoesEmJogo() < 4)
                                {
                                    Console.WriteLine("1 - Colocar um peão em jogo");
                                    break;
                                }
                            }
                            Console.WriteLine("2 - Mover um peão");

                            int opcao = int.Parse(Console.ReadLine());
                            int dadoEscolhido;

                            switch (opcao)
                            {
                                case 1:
                                    Console.WriteLine("Qual dado deseja utilizar após colocar um peão em jogo?");
                                    for (int j = 0; j < dados.Length; j++)
                                    {
                                        if (dados[j] != 0)
                                        {
                                            Console.WriteLine("(" + (j + 1) + ") Dado: " + dados[j]);
                                        }
                                    }
                                    dadoEscolhido = int.Parse(Console.ReadLine()) - 1;
                                    ColocaPeaoEmJogo(jogo, i, dados[dadoEscolhido], w);
                                    dadosUtilizados++;
                                    dados[dadoEscolhido] = 0;
                                    dados[0] = 0;
                                    break;
                                case 2:
                                    Console.WriteLine("Qual dado deseja utilizar para mover um peão?");
                                    for (int j = 0; j < dados.Length; j++)
                                    {
                                        if (dados[j] != 0)
                                        {
                                            Console.WriteLine("(" + (j + 1) + ") Dado: " + dados[j]);
                                        }
                                    }
                                    dadoEscolhido = int.Parse(Console.ReadLine()) - 1;
                                    MovimentaPeao(jogo, i, dados[dadoEscolhido], w);
                                    dados[dadoEscolhido] = 0;
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Qual dado deseja utilizar para mover um peão?");
                            for (int j = 0; j < dados.Length; j++)
                            {
                                if (dados[j] != 0)
                                {
                                    Console.WriteLine("(" + (j + 1) + ") Dado: " + dados[j]);
                                }
                            }
                            int dadoEscolhido = int.Parse(Console.ReadLine()) - 1;
                            MovimentaPeao(jogo, i, dados[dadoEscolhido], w);
                            dados[dadoEscolhido] = 0;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Qual dado deseja utilizar após colocar um peão em jogo?");
                        for (int j = 1; j < dados.Length; j++)
                        {
                            if (dados[j] != 0)
                            {
                                Console.WriteLine("(" + (j + 1) + ") Dado: " + dados[j]);
                            }
                        }
                        int dadoEscolhido = int.Parse(Console.ReadLine()) - 1;
                        ColocaPeaoEmJogo(jogo, i, dados[dadoEscolhido], w);
                        dadosUtilizados++;
                        dados[dadoEscolhido] = 0;
                        dados[0] = 0;
                    }
                }
            }
            else if (dados != null)
            {
                Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") não possui peões em jogo e não pode jogar.", w);
                Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") não possui peões em jogo e não pode jogar.");
            }
        }


        public static void ColocaPeaoEmJogo(Jogo jogo, int i, int dado, TextWriter w)
        {
            Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") pode escolher um dos seguintes peões para entrar no jogo:");
            for (int j = 0; j < jogo.GetJogadores()[i].GetPeoes().Length; j++)
            {
                Peao peao = jogo.GetJogadores()[i].GetPeao(j);
                if (!peao.GetEstaNoJogo())
                {
                    Console.WriteLine(jogo.GetJogadores()[i].GetPeao(j).GetId());
                }
            }
            Console.WriteLine("Selecione o peão que deseja mover: ");
            string IdPeao = Console.ReadLine();

            for (int j = 0; j < jogo.GetJogadores()[i].GetPeoes().Length; j++)
            {
                Peao peao = jogo.GetJogadores()[i].GetPeao(j);
                if (IdPeao == peao.GetId())
                {
                    peao.SetPosicao(peao.GetPosicao() + dado + 1);
                    peao.SetTrilha(jogo.GetTabuleiro().GetTrilha(peao.GetCor()));
                    Trilha trilha = peao.GetTrilha();
                    int casaAnterior = trilha.GetCasa(peao.GetId());
                    int novaCasa = casaAnterior + dado + 1;
                    peao.GetTrilha().GetCasa(novaCasa).SetConteudo(peao.GetId());
                    jogo.GetTabuleiro().GetTrilha(peao.GetCor()).GetCasa(casaAnterior).LimpaConteudo(peao.GetId());
                    peao.SetEstaNoJogo(true);
                    jogo.GetJogadores()[i].ColocaPeaoEmJogo();
                    Log("O jogador " + jogo.GetJogadores()[i].GetCor() + "(" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!", w);
                    Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + "(" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!");
                    ComePeao(jogo, i, peao, trilha.GetCasa(novaCasa), w);
                }
            }
        }

        static void MovimentaPeao(Jogo jogo, int i, int dado, TextWriter w)
        {
            Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") pode movimentar um dos seguintes peões com o dado escolhido: ");

            Peao peao;
            bool podeSeMover = false;
            string IdPeao;

            for (int j = 0; j < jogo.GetJogadores()[i].GetPeoes().Length; j++)
            {
                peao = jogo.GetJogadores()[i].GetPeao(j);
                if (peao.GetEstaNoJogo() && (peao.GetPosicao() + dado) <= 57)
                {
                    Console.WriteLine(jogo.GetJogadores()[i].GetPeao(j).GetId());
                    podeSeMover = true;
                }
            }

            if (podeSeMover)
            {
                Console.WriteLine("Selecione o peão que deseja mover: ");
                IdPeao = Console.ReadLine();
                peao = jogo.GetJogadores()[i].GetPeao(IdPeao);
            }

            else
            {
                Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") não pode mover nenhum peão com o dado escolhido!");
                Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") não pode mover nenhum peão com o dado escolhido!", w);
                return;
            }

            while ((peao.GetPosicao() + dado) > 57)
            {
                Console.WriteLine("Movimento inválido! Selecione outro peão: ");
                IdPeao = Console.ReadLine();
            }

            for (int j = 0; j < jogo.GetJogadores()[i].GetPeoes().Length; j++)
            {
                peao = jogo.GetJogadores()[i].GetPeao(j);
                if (IdPeao == peao.GetId())
                {
                    peao.SetPosicao(peao.GetPosicao() + dado);
                    int movimento = peao.GetTrilha().GetCasa(peao.GetId()) + dado;

                    if (movimento > 12 && peao.GetCor() == peao.GetTrilha().GetCorProximaTrilha())
                    {
                        Trilha trilha = peao.GetTrilha();
                        int casaAnterior = trilha.GetCasa(peao.GetId());
                        Console.WriteLine("Peão saiu da trilha " + trilha.GetCor());
                        jogo.GetTabuleiro().GetTrilha(peao.GetTrilha().GetCor()).GetCasa(casaAnterior).LimpaConteudo(peao.GetId());
                        peao.SetTrilha(jogo.GetTabuleiro().GetTrilha(peao.GetCor()));
                        trilha = peao.GetTrilha();
                        Console.WriteLine("E entrou na trilha " + trilha.GetCor());
                        int novaCasa = movimento + 1;
                        peao.GetTrilha().GetCasa(novaCasa).SetConteudo(peao.GetId());
                        Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!", w);
                        Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!");

                        if (peao.GetPosicao() == 57)
                        {
                            PeaoVencedor(jogo, i, peao, w);
                        }

                        break;
                    }
                    else if (movimento > 13 && peao.GetPosicao() < 52)
                    {
                        Trilha trilha = peao.GetTrilha();
                        int casaAnterior = trilha.GetCasa(peao.GetId());
                        jogo.GetTabuleiro().GetTrilha(peao.GetTrilha().GetCor()).GetCasa(casaAnterior).LimpaConteudo(peao.GetId());
                        peao.SetTrilha(jogo.GetTabuleiro().GetTrilha(peao.GetTrilha().GetCorProximaTrilha()));
                        trilha = peao.GetTrilha();
                        int novaCasa = movimento - 13;
                        peao.GetTrilha().GetCasa(novaCasa).SetConteudo(peao.GetId());
                        Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!", w);
                        Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!");
                        ComePeao(jogo, i, peao, trilha.GetCasa(novaCasa), w);
                        break;
                    }
                    else
                    {
                        Trilha trilha = peao.GetTrilha();
                        int casaAnterior = trilha.GetCasa(peao.GetId());
                        jogo.GetTabuleiro().GetTrilha(peao.GetTrilha().GetCor()).GetCasa(casaAnterior).LimpaConteudo(peao.GetId());
                        int novaCasa = movimento;
                        peao.GetTrilha().GetCasa(novaCasa).SetConteudo(peao.GetId());
                        Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!", w);
                        Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") moveu um peão para a casa " + trilha.GetCasa(novaCasa).GetId() + "!");

                        if (peao.GetPosicao() == 57)
                        {
                            PeaoVencedor(jogo, i, peao, w);
                        }

                        else if (peao.GetPosicao() < 52)
                        {
                            ComePeao(jogo, i, peao, trilha.GetCasa(novaCasa), w);
                        }

                        break;
                    }
                }
            }
        }

        public static void ComePeao(Jogo jogo, int i, Peao peao, Casa casa, TextWriter w)
        {
            if (!casa.GetPontoSeguro())
            {
                for (int j = 0; j < casa.GetConteudo().Length; j++)
                {
                    if (peao.GetCor() != casa.GetConteudo()[j].Split(' ')[0] && casa.GetConteudo()[j] != " ")
                    {
                        string IdPeao = casa.GetConteudo()[j];
                        for (int jogadores = 0; jogadores < jogo.GetJogadores().Length; jogadores++)
                        {
                            Peao peaoComido = jogo.GetJogadores()[jogadores].GetPeao(IdPeao);
                            if (peaoComido != null)
                            {
                                peaoComido.SetPosicao(0);
                                Trilha trilha = peaoComido.GetTrilha();
                                int casaAnterior = trilha.GetCasa(peaoComido.GetId());
                                jogo.GetTabuleiro().GetTrilha(peaoComido.GetTrilha().GetCor()).GetCasa(casaAnterior).LimpaConteudo(peaoComido.GetId());
                                peaoComido.SetTrilha(jogo.GetTabuleiro().GetTrilha(peaoComido.GetCor()));
                                peaoComido.SetEstaNoJogo(false);
                                trilha = peaoComido.GetTrilha();
                                trilha.GetCasas()[0].SetConteudo(peaoComido.GetId());
                                Console.WriteLine("O peão " + peao.GetId() + " comeu o peão " + peaoComido.GetId() + "!");
                                Log("O peão " + peao.GetId() + " comeu o peão " + peaoComido.GetId() + "!", w);
                                break;
                            }
                        }
                        Console.WriteLine("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") pode jogar novamente!");
                        Log("O jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") pode jogar novamente!", w);
                        Jogada(jogo, i, w);
                    }
                }
            }
        }

        public static void PeaoVencedor(Jogo jogo, int i, Peao peao, TextWriter w)
        {
            jogo.GetJogadores()[i].PeaoVencedor();
            if (jogo.GetJogadores()[i].GetPeoesVencedores() < jogo.GetJogadores()[i].GetPeoes().Length)
            {
                Console.WriteLine("O peão " + peao.GetId() + " completou o circuito e o jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") pode jogar novamente!");
                Log("O peão " + peao.GetId() + " completou o circuito e o jogador " + jogo.GetJogadores()[i].GetCor() + " (" + jogo.GetJogadores()[i].GetNome() + ") pode jogar novamente!", w);
                Jogada(jogo, i, w);
            }
        }

        public static void ExibeJogo(Jogo jogo)
        {
            Trilha[] trilhas = jogo.GetTabuleiro().GetTrilhas();
            for (int i = 0; i < trilhas.Length; i++)
            {
                Trilha trilha = trilhas[i];
                Console.WriteLine("Conteúdo da base da cor " + trilha.GetCor());
                Casa primeiraCasa = trilha.GetCasa(0);
                for (int k = 0; k < primeiraCasa.GetConteudo().Length; k++)
                {
                    if (primeiraCasa.GetConteudo()[k] != " ")
                    {
                        Console.WriteLine(primeiraCasa.GetConteudo()[k]);
                    }
                }
                Console.WriteLine();
            }

            for (int i = 0; i < trilhas.Length; i++)
            {
                Trilha trilha = trilhas[i];
                for (int j = 1; j < (trilha.GetCasas().Length - 6); j++)
                {
                    Casa casa = trilha.GetCasa(j);
                    Console.WriteLine("Conteúdo da casa " + casa.GetId() + ":");
                    for (int k = 0; k < casa.GetConteudo().Length; k++)
                    {
                        if (casa.GetConteudo()[k] != " ")
                        {
                            Console.WriteLine(casa.GetConteudo()[k]);
                        }
                    }
                    Console.WriteLine();
                }
            }

            for (int i = 0; i < trilhas.Length; i++)
            {
                Trilha trilha = trilhas[i];
                Console.WriteLine("Conteúdo das casas finais da cor " + trilha.GetCor() + ":");
                for (int c = (trilha.GetCasas().Length - 6); c < trilha.GetCasas().Length; c++)
                {
                    Casa casa = trilha.GetCasa(c);
                    Console.WriteLine("Conteúdo da casa " + casa.GetId() + ":");
                    for (int k = 0; k < casa.GetConteudo().Length; k++)
                    {
                        if (casa.GetConteudo()[k] != " ")
                        {
                            Console.WriteLine(casa.GetConteudo()[k]);
                        }
                    }
                    Console.WriteLine();
                }
            }
        }
    }

}