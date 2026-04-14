using System;
using System.IO;

class Aluno 
{
    private int matricula_Aluno;
    private string nome_Aluno;
    private int idade;

    public int Matricula_Aluno
    {
        get { return matricula_Aluno; }
        set { matricula_Aluno = value; }
    }

    public string Nome_Aluno
    {
        get { return nome_Aluno; }
        set { nome_Aluno = value; }
    }

    public int Idade
    {
        get { return idade; }
        set { idade = value; }
    }
}

class Disciplina 
{
    private int cod_Disciplina;
    private string nome_Disciplina;
    private double nota_Minima;

    public int Cod_Disciplina
    {
        get { return cod_Disciplina; }
        set { cod_Disciplina = value; }
    }

    public string Nome_Disciplina
    {
        get { return nome_Disciplina; }
        set { nome_Disciplina = value; }
    }

    public double Nota_Minima
    {
        get { return nota_Minima; }
        set { nota_Minima = value; }
    }
}

class Matricula 
{
    private int cod_Disciplina;
    private int matricula_Aluno;
    private double nota1;
    private double nota2;

    public int Cod_Disciplina
    {
        get { return cod_Disciplina; }
        set { cod_Disciplina = value; }
    }

    public int Matricula_Aluno
    {
        get { return matricula_Aluno; }
        set { matricula_Aluno = value; }
    }

    public double Nota1
    {
        get { return nota1; }
        set { nota1 = value; }
    }

    public double Nota2
    {
        get { return nota2; }
        set { nota2 = value; }
    }
}

class Program
{
    // Armazenamento em memória para rápida manipulação durante a execução.
    // Os contadores 'qtd' controlam o número de posições efetivamente ocupadas.
    static Aluno[] vetorAlunos = new Aluno[100];
    static int qtdAlunos = 0;
    
    static Disciplina[] vetorDisciplinas = new Disciplina[100];
    static int qtdDisciplinas = 0;
    
    // O limite de matrículas é maior para permitir a relação N para N (Vários alunos em várias disciplinas)
    static Matricula[] vetorMatriculas = new Matricula[300];
    static int qtdMatriculas = 0;

    static void Main(string[] args)
    {
        // Popula os vetores em memória a partir da base de dados antes de iniciar a interação
        CarregarDados();

        bool rodando = true;

        // Mantém o menu principal ativo em loop até que o usuário opte por encerrar o sistema
        while (rodando)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA ESCOLAR ===");
            Console.WriteLine("1 - Consultas");
            Console.WriteLine("2 - Cadastros");
            Console.WriteLine("3 - Salvar");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opcao: ");
            
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    SubMenuConsultas();
                    break;
                case "2":
                    SubMenuCadastros();
                    break;
                case "3":
                    SalvarDados();
                    Console.WriteLine("Dados salvos com sucesso!");
                    Console.ReadKey();
                    break;
                case "4":
                    // Garante a persistência dos dados recém-manipulados antes do encerramento final
                    SalvarDados();
                    rodando = false;
                    break;
                default:
                    Console.WriteLine("Opcao invalida!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void SubMenuConsultas()
    {
        Console.Clear();
        Console.WriteLine("=== CONSULTAS ===");
        Console.WriteLine("1 - Alunos");
        Console.WriteLine("2 - Disciplinas");
        Console.WriteLine("3 - Alunos das Disciplinas");
        Console.WriteLine("4 - Disciplinas do Aluno");
        Console.WriteLine("5 - Voltar");
        Console.Write("Escolha uma opcao: ");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                ListarAlunos();
                break;
            case "2":
                ListarDisciplinas();
                break;
            case "3":
                ListarAlunosPorDisciplina();
                break;
            case "4":
                ListarDisciplinasPorAluno();
                break;
            case "5":
                break;
            default:
                Console.WriteLine("Opcao invalida!");
                Console.ReadKey();
                break;
        }
    }

    static void SubMenuCadastros()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTROS ===");
        Console.WriteLine("1 - Alunos");
        Console.WriteLine("2 - Disciplinas");
        Console.WriteLine("3 - Matriculas");
        Console.WriteLine("4 - Atribuir Nota a Aluno");
        Console.WriteLine("5 - Voltar");
        Console.Write("Escolha uma opcao: ");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                CadastrarAluno();
                break;
            case "2":
                CadastrarDisciplina();
                break;
            case "3":
                CadastrarMatricula();
                break;
            case "4":
                AtribuirNota();
                break;
            case "5":
                break;
            default:
                Console.WriteLine("Opcao invalida!");
                Console.ReadKey();
                break;
        }
    }

    static void CadastrarAluno()
    {
        // Validação de segurança para não ultrapassar a capacidade máxima definida para o sistema
        if (qtdAlunos >= 100)
        {
            Console.WriteLine("Erro: Limite maximo de alunos atingido!");
            Console.ReadKey();
            return; 
        }

        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        int idade = LerInt("Digite a idade: ");

        // Geração de ID sequencial e único: baseia-se no ID do último aluno cadastrado
        int novaMatricula = 1;
        if (qtdAlunos > 0)
        {
            novaMatricula = vetorAlunos[qtdAlunos - 1].Matricula_Aluno + 1;
        }

        Aluno a = new Aluno();
        a.Matricula_Aluno = novaMatricula;
        a.Nome_Aluno = nome;
        a.Idade = idade;

        vetorAlunos[qtdAlunos] = a;
        qtdAlunos++; 

        Console.WriteLine($"Aluno cadastrado com sucesso! Matricula: {novaMatricula}");
        Console.ReadKey();
    }

    static void CadastrarDisciplina()
    {
        // Validação de segurança do limite de disciplinas
        if (qtdDisciplinas >= 100)
        {
            Console.WriteLine("Erro: Limite maximo de disciplinas atingido!");
            Console.ReadKey();
            return;
        }

        Console.Write("Digite o nome da disciplina: ");
        string nome = Console.ReadLine();
        double notaMinima = LerDouble("Digite a nota minima: ");

        // Geração de ID sequencial e único para a disciplina
        int novoCodigo = 1;
        if (qtdDisciplinas > 0)
        {
            novoCodigo = vetorDisciplinas[qtdDisciplinas - 1].Cod_Disciplina + 1;
        }

        Disciplina d = new Disciplina();
        d.Cod_Disciplina = novoCodigo;
        d.Nome_Disciplina = nome;
        d.Nota_Minima = notaMinima;

        vetorDisciplinas[qtdDisciplinas] = d;
        qtdDisciplinas++;

        Console.WriteLine($"Disciplina cadastrada com sucesso! Codigo: {novoCodigo}");
        Console.ReadKey();
    }

    static void CadastrarMatricula()
    {
        if (qtdMatriculas >= 300)
        {
            Console.WriteLine("Erro: Limite maximo de matriculas atingido!");
            Console.ReadKey();
            return;
        }

        // Restrição de negócio: Só permite matricular se o aluno existir na base de dados
        Aluno aluno = null;
        while (aluno == null)
        {
            Console.Write("Digite a matricula ou nome do aluno: ");
            string buscaAluno = Console.ReadLine();
            aluno = BuscarAluno(buscaAluno);
            if (aluno == null)
            {
                Console.WriteLine("Aluno nao encontrado. Tente novamente.");
            }
        }

        // Restrição de negócio: Só permite matricular se a disciplina existir na base de dados
        Disciplina disciplina = null;
        while (disciplina == null)
        {
            Console.Write("Digite o codigo ou nome da disciplina: ");
            string buscaDisciplina = Console.ReadLine();
            disciplina = BuscarDisciplina(buscaDisciplina);
            if (disciplina == null)
            {
                Console.WriteLine("Disciplina nao encontrada. Tente novamente.");
            }
        }

        // Regra de validação: Impede que o mesmo aluno seja matriculado em duplicidade na mesma disciplina
        for (int i = 0; i < qtdMatriculas; i++)
        {
            Matricula existente = vetorMatriculas[i];
            if (existente.Matricula_Aluno == aluno.Matricula_Aluno && existente.Cod_Disciplina == disciplina.Cod_Disciplina)
            {
                Console.WriteLine("Este aluno ja esta matriculado nesta disciplina.");
                Console.ReadKey();
                return;
            }
        }

        Matricula m = new Matricula();
        m.Matricula_Aluno = aluno.Matricula_Aluno;
        m.Cod_Disciplina = disciplina.Cod_Disciplina;
        m.Nota1 = 0;
        m.Nota2 = 0;

        vetorMatriculas[qtdMatriculas] = m;
        qtdMatriculas++;

        Console.WriteLine("Matricula cadastrada com sucesso!");
        Console.ReadKey();
    }

    static void AtribuirNota()
    {
        Console.Clear();

        // Identificação dos vínculos para atribuição correta das notas
        Aluno aluno = null;
        while (aluno == null)
        {
            Console.Write("Digite a matricula ou nome do aluno: ");
            string buscaAluno = Console.ReadLine();
            aluno = BuscarAluno(buscaAluno);
            if (aluno == null)
            {
                Console.WriteLine("Aluno nao encontrado. Tente novamente.");
            }
        }

        Disciplina disciplina = null;
        while (disciplina == null)
        {
            Console.Write("Digite o codigo ou nome da disciplina: ");
            string buscaDisciplina = Console.ReadLine();
            disciplina = BuscarDisciplina(buscaDisciplina);
            if (disciplina == null)
            {
                Console.WriteLine("Disciplina nao encontrada. Tente novamente.");
            }
        }

        // Busca o registro de matrícula exato que estabelece a relação entre o aluno e a disciplina escolhidos
        Matricula matricula = null;
        for (int i = 0; i < qtdMatriculas; i++)
        {
            if (vetorMatriculas[i].Matricula_Aluno == aluno.Matricula_Aluno && vetorMatriculas[i].Cod_Disciplina == disciplina.Cod_Disciplina)
            {
                matricula = vetorMatriculas[i];
                break;
            }
        }

        // Bloqueio de inconsistência: Não permite lançar notas se não houver matrícula formalizada
        if (matricula == null)
        {
            Console.WriteLine("Aluno nao esta matriculado nesta disciplina.");
            Console.ReadKey();
            return;
        }

        matricula.Nota1 = LerDouble("Digite a nota 1: ");
        matricula.Nota2 = LerDouble("Digite a nota 2: ");

        Console.WriteLine($"Notas atribuidas para {aluno.Nome_Aluno} na disciplina {disciplina.Nome_Disciplina}.");
        Console.ReadKey();
    }

    static void ListarAlunos()
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE ALUNOS ===");
        if (qtdAlunos == 0)
        {
            Console.WriteLine("Nenhum aluno cadastrado.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < qtdAlunos; i++)
        {
            Aluno a = vetorAlunos[i];
            Console.WriteLine($"Matricula: {a.Matricula_Aluno} | Nome: {a.Nome_Aluno} | Idade: {a.Idade}");
        }
        Console.ReadKey();
    }

    static void ListarDisciplinas()
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE DISCIPLINAS ===");
        if (qtdDisciplinas == 0)
        {
            Console.WriteLine("Nenhuma disciplina cadastrada.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < qtdDisciplinas; i++)
        {
            Disciplina d = vetorDisciplinas[i];
            Console.WriteLine($"Codigo: {d.Cod_Disciplina} | Nome: {d.Nome_Disciplina} | Nota minima: {d.Nota_Minima}");
        }
        Console.ReadKey();
    }

    static void ListarAlunosPorDisciplina()
    {
        Console.Clear();
        Disciplina disciplina = null;
        while (disciplina == null)
        {
            Console.Write("Digite o codigo ou nome da disciplina: ");
            string buscaDisciplina = Console.ReadLine();
            disciplina = BuscarDisciplina(buscaDisciplina);
            if (disciplina == null)
            {
                Console.WriteLine("Disciplina nao encontrada. Tente novamente.");
            }
        }

        Console.WriteLine($"=== ALUNOS MATRICULADOS EM {disciplina.Nome_Disciplina} ===");
        bool encontrou = false;

        // Relacionamento inverso: Fixa a disciplina e mapeia todos os alunos contidos nela através das matrículas
        for (int i = 0; i < qtdMatriculas; i++)
        {
            if (vetorMatriculas[i].Cod_Disciplina == disciplina.Cod_Disciplina)
            {
                Aluno aluno = BuscarAluno(vetorMatriculas[i].Matricula_Aluno.ToString());
                if (aluno != null)
                {
                    // Regra de aprovação escolar: Calcula a média do aluno nesta matrícula específica
                    // e compara com o critério mínimo estabelecido no cadastro da disciplina.
                    double media = (vetorMatriculas[i].Nota1 + vetorMatriculas[i].Nota2) / 2.0;
                    string status = (media >= disciplina.Nota_Minima) ? "APROVADO" : "REPROVADO";
                    Console.WriteLine($"Matricula: {aluno.Matricula_Aluno} | Nome: {aluno.Nome_Aluno} | Nota1: {vetorMatriculas[i].Nota1} | Nota2: {vetorMatriculas[i].Nota2} | Media: {media} | Status: {status}");
                    encontrou = true;
                }
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Nenhum aluno matriculado nesta disciplina.");
        }
        Console.ReadKey();
    }

    static void ListarDisciplinasPorAluno()
    {
        Console.Clear();
        Aluno aluno = null;
        while (aluno == null)
        {
            Console.Write("Digite a matricula ou nome do aluno: ");
            string buscaAluno = Console.ReadLine();
            aluno = BuscarAluno(buscaAluno);
            if (aluno == null)
            {
                Console.WriteLine("Aluno nao encontrado. Tente novamente.");
            }
        }

        Console.WriteLine($"=== DISCIPLINAS MATRICULADAS POR {aluno.Nome_Aluno} ===");
        bool encontrou = false;

        // Relacionamento direto: Fixa o aluno e mapeia todas as disciplinas em que ele está inscrito
        for (int i = 0; i < qtdMatriculas; i++)
        {
            if (vetorMatriculas[i].Matricula_Aluno == aluno.Matricula_Aluno)
            {
                Disciplina disciplina = BuscarDisciplina(vetorMatriculas[i].Cod_Disciplina.ToString());
                if (disciplina != null)
                {
                    // Repete a regra de avaliação escolar sob a ótica do histórico do aluno
                    double media = (vetorMatriculas[i].Nota1 + vetorMatriculas[i].Nota2) / 2.0;
                    string status = (media >= disciplina.Nota_Minima) ? "APROVADO" : "REPROVADO";
                    Console.WriteLine($"Codigo: {disciplina.Cod_Disciplina} | Nome: {disciplina.Nome_Disciplina} | Nota1: {vetorMatriculas[i].Nota1} | Nota2: {vetorMatriculas[i].Nota2} | Media: {media} | Status: {status}");
                    encontrou = true;
                }
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Nenhuma disciplina encontrada para este aluno.");
        }
        Console.ReadKey();
    }

    // --- LÓGICA DE BUSCA ---

    static Disciplina BuscarDisciplina(string busca)
    {
        // Implementa busca híbrida: identifica automaticamente se a entrada do usuário é um ID numérico 
        // ou uma string (nome do registro), tornando o sistema tolerante a diferentes métodos de pesquisa.
        bool ehNumero = int.TryParse(busca, out int codigoBuscado);

        for (int i = 0; i < qtdDisciplinas; i++)
        {
            Disciplina d = vetorDisciplinas[i];
            if (ehNumero)
            {
                if (d.Cod_Disciplina == codigoBuscado) return d;
            }
            else
            {
                if (d.Nome_Disciplina.Equals(busca, StringComparison.OrdinalIgnoreCase)) return d;
            }
        }
        return null;
    }

    static int LerInt(string mensagem)
    {
        // Garante a integridade dos dados impedindo que o fluxo prossiga com valores inválidos (Ex: texto no lugar da idade)
        while (true)
        {
            Console.Write(mensagem);
            string entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor)) return valor;
            Console.WriteLine("Valor invalido. Digite um numero inteiro.");
        }
    }

    static double LerDouble(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string entrada = Console.ReadLine();
            if (double.TryParse(entrada, out double valor)) return valor;
            Console.WriteLine("Valor invalido. Digite um numero valido.");
        }
    }

    static Aluno BuscarAluno(string busca)
    {
        // Replica a mesma lógica híbrida de pesquisa por ID/Texto utilizada nas disciplinas.
        bool ehNumero = int.TryParse(busca, out int matriculaBuscada);

        for (int i = 0; i < qtdAlunos; i++)
        {
            Aluno a = vetorAlunos[i];

            if (ehNumero) 
            {
                if (a.Matricula_Aluno == matriculaBuscada) return a;
            }
            else 
            {
                if (a.Nome_Aluno.Equals(busca, StringComparison.OrdinalIgnoreCase)) return a;
            }
        }
        return null; 
    }

    // --- LÓGICA DE PERSISTÊNCIA ---

    static void CarregarDados()
    {
        CarregarAlunos();
        CarregarDisciplinas();
        CarregarMatriculas();
    }

    static void CarregarAlunos()
    {
        if (File.Exists("Alunos.dat"))
        {
            try
            {
                using (StreamReader sr = new StreamReader("Alunos.dat"))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        // Deserialização de texto plano para objetos C# 
                        // com validação de estrutura da linha (3 atributos) para evitar corrupção de dados
                        string[] dados = linha.Split(';');
                        if (dados.Length == 3)
                        {
                            Aluno a = new Aluno();
                            a.Matricula_Aluno = int.Parse(dados[0]);
                            a.Nome_Aluno = dados[1];
                            a.Idade = int.Parse(dados[2]);

                            vetorAlunos[qtdAlunos] = a;
                            qtdAlunos++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar alunos: {ex.Message}");
            }
        }
    }

    static void CarregarDisciplinas()
    {
        if (File.Exists("Disciplinas.dat"))
        {
            try
            {
                using (StreamReader sr = new StreamReader("Disciplinas.dat"))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        // Reconstrução do banco de disciplinas a partir do .dat
                        string[] dados = linha.Split(';');
                        if (dados.Length == 3)
                        {
                            Disciplina d = new Disciplina();
                            d.Cod_Disciplina = int.Parse(dados[0]);
                            d.Nome_Disciplina = dados[1];
                            d.Nota_Minima = double.Parse(dados[2]);

                            vetorDisciplinas[qtdDisciplinas] = d;
                            qtdDisciplinas++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar disciplinas: {ex.Message}");
            }
        }
    }

    static void CarregarMatriculas()
    {
        if (File.Exists("Matriculas.dat"))
        {
            try
            {
                using (StreamReader sr = new StreamReader("Matriculas.dat"))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        // Reconstrução dos vínculos entre Alunos e Disciplinas (espera 4 atributos no arquivo)
                        string[] dados = linha.Split(';');
                        if (dados.Length == 4)
                        {
                            Matricula m = new Matricula();
                            m.Cod_Disciplina = int.Parse(dados[0]);
                            m.Matricula_Aluno = int.Parse(dados[1]);
                            m.Nota1 = double.Parse(dados[2]);
                            m.Nota2 = double.Parse(dados[3]);

                            vetorMatriculas[qtdMatriculas] = m;
                            qtdMatriculas++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar matriculas: {ex.Message}");
            }
        }
    }

    static void SalvarDados()
    {
        SalvarAlunos();
        SalvarDisciplinas();
        SalvarMatriculas();
    }

    static void SalvarAlunos()
    {
        using (StreamWriter sw = new StreamWriter("Alunos.dat"))
        {
            // Serialização em formato CSV customizado (delimitado por ;) para facilitar a leitura futura
            for (int i = 0; i < qtdAlunos; i++)
            {
                Aluno a = vetorAlunos[i];
                sw.WriteLine($"{a.Matricula_Aluno};{a.Nome_Aluno};{a.Idade}");
            }
        }
    }

    static void SalvarDisciplinas()
    {
        using (StreamWriter sw = new StreamWriter("Disciplinas.dat"))
        {
            for (int i = 0; i < qtdDisciplinas; i++)
            {
                Disciplina d = vetorDisciplinas[i];
                sw.WriteLine($"{d.Cod_Disciplina};{d.Nome_Disciplina};{d.Nota_Minima}");
            }
        }
    }

    static void SalvarMatriculas()
    {
        using (StreamWriter sw = new StreamWriter("Matriculas.dat"))
        {
            for (int i = 0; i < qtdMatriculas; i++)
            {
                Matricula m = vetorMatriculas[i];
                sw.WriteLine($"{m.Cod_Disciplina};{m.Matricula_Aluno};{m.Nota1};{m.Nota2}");
            }
        }
    }
}