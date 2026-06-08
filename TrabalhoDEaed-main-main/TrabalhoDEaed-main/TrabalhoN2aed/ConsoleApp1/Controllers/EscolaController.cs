using System;
using SistemaEscolar.Models;
using SistemaEscolar.Views;

namespace SistemaEscolar.Controllers
{
    // O Controller atua como o "maestro" na arquitetura MVC, 
    // orquestrando a comunicação entre a interface do usuário (View) e as Estruturas de Dados (Model).
    public class EscolaController
    {
        private BancoDeDados _db;
        private EscolaView _view;

        public EscolaController()
        {
            // Inicialização das camadas e carga dos dados persistidos para a memória dinâmica (Listas)
            _db = new BancoDeDados();
            _view = new EscolaView();
            _db.CarregarDados();
        }

        public void Iniciar()
        {
            // Máquina de estados principal: mantém o ciclo de vida da aplicação ativo 
            // até que o usuário dispare a condição de parada (rodando = false).
            bool rodando = true;
            while (rodando)
            {
                string opcao = _view.MostrarMenuPrincipal();

                switch (opcao)
                {
                    case "1": SubMenuConsultas(); break;
                    case "2": SubMenuCadastros(); break;
                    case "3":
                        // Solicita ao Model a serialização das listas encadeadas para os arquivos
                        _db.SalvarDados();
                        _view.MostrarMensagem("Dados salvos com sucesso!");
                        break;
                    case "4":
                        // Garante a persistência do estado final da memória antes de encerrar o processo
                        _db.SalvarDados();
                        rodando = false;
                        break;
                    default:
                        _view.MostrarMensagem("Opcao invalida!");
                        break;
                }
            }
        }

        private void SubMenuConsultas()
        {
            string opcao = _view.MostrarMenuConsultas();
            switch (opcao)
            {
                case "1": ListarAlunos(); break;
                case "2": ListarDisciplinas(); break;
                case "3": ListarAlunosPorDisciplina(); break;
                case "4": ListarDisciplinasPorAluno(); break;
                case "5": break;
                default: _view.MostrarMensagem("Opcao invalida!"); break;
            }
        }

        private void SubMenuCadastros()
        {
            string opcao = _view.MostrarMenuCadastros();
            switch (opcao)
            {
                case "1": CadastrarAluno(); break;
                case "2": CadastrarDisciplina(); break;
                case "3": CadastrarMatricula(); break;
                case "4": AtribuirNota(); break;
                case "5": break;
                default: _view.MostrarMensagem("Opcao invalida!"); break;
            }
        }

        private void CadastrarAluno()
        {
            string nome = _view.LerString("Digite o nome do aluno: ");
            int idade = _view.LerInt("Digite a idade: ");

            // Algoritmo de travessia para autoincremento: 
            // Como usamos alocação dinâmica, precisamos percorrer a lista até a Cauda (Tail) 
            // em complexidade O(N) para descobrir o último ID utilizado e gerar o próximo.
            int novaMatricula = 1;
            if (_db.listaAlunos.Head != null)
            {
                Nodo<Aluno> atual = _db.listaAlunos.Head;
                while (atual.Proximo != null)
                {
                    atual = atual.Proximo; // Avança o ponteiro pela estrutura
                }
                novaMatricula = atual.Valor.Matricula_Aluno + 1;
            }

            // Instancia o objeto e delega a inserção na lista encadeada para a camada Model
            Aluno a = new Aluno { Matricula_Aluno = novaMatricula, Nome_Aluno = nome, Idade = idade };
            _db.listaAlunos.Adicionar(a);

            _view.MostrarMensagem($"Aluno cadastrado com sucesso! Matricula: {novaMatricula}");
        }

        private void CadastrarDisciplina()
        {
            string nome = _view.LerString("Digite o nome da disciplina: ");
            double notaMinima = _view.LerDouble("Digite a nota minima: ");

            // Mesma lógica de autoincremento O(N) aplicada à estrutura de Disciplinas
            int novoCodigo = 1;
            if (_db.listaDisciplinas.Head != null)
            {
                Nodo<Disciplina> atual = _db.listaDisciplinas.Head;
                while (atual.Proximo != null)
                {
                    atual = atual.Proximo;
                }
                novoCodigo = atual.Valor.Cod_Disciplina + 1;
            }

            Disciplina d = new Disciplina { Cod_Disciplina = novoCodigo, Nome_Disciplina = nome, Nota_Minima = notaMinima };
            _db.listaDisciplinas.Adicionar(d);

            _view.MostrarMensagem($"Disciplina cadastrada com sucesso! Codigo: {novoCodigo}");
        }

        private void CadastrarMatricula()
        {
            Aluno aluno = null;
            // Validação de Integridade: Garante que o usuário só prossiga se selecionar um aluno válido.
            while (aluno == null)
            {
                string busca = _view.LerString("Digite a matricula ou nome do aluno: ");
                aluno = BuscarAluno(busca);
                if (aluno == null) _view.MostrarMensagem("Aluno nao encontrado.", false);
            }

            Disciplina disciplina = null;
            while (disciplina == null)
            {
                string busca = _view.LerString("Digite o codigo ou nome da disciplina: ");
                disciplina = BuscarDisciplina(busca);
                if (disciplina == null) _view.MostrarMensagem("Disciplina nao encontrada.", false);
            }

            // Regra de Negócio Crítica: Prevenção de duplicidade de vínculos.
            // O algoritmo realiza uma busca linear O(N) na lista de matrículas ativas comparando 
            // a combinação de chaves estrangeiras (Matricula_Aluno + Cod_Disciplina).
            Nodo<Matricula> atualM = _db.listaMatriculas.Head;
            while (atualM != null)
            {
                // Se o vínculo já existir na memória, a transação é abortada para manter a consistência.
                if (atualM.Valor.Matricula_Aluno == aluno.Matricula_Aluno && atualM.Valor.Cod_Disciplina == disciplina.Cod_Disciplina)
                {
                    _view.MostrarMensagem("Este aluno ja esta matriculado nesta disciplina.");
                    return;
                }
                atualM = atualM.Proximo;
            }
            
            // Inserção bem-sucedida: Cria o vínculo relacional com notas zeradas por padrão.
            Matricula m = new Matricula { Matricula_Aluno = aluno.Matricula_Aluno, Cod_Disciplina = disciplina.Cod_Disciplina, Nota1 = 0, Nota2 = 0 };
            _db.listaMatriculas.Adicionar(m);

            _view.MostrarMensagem("Matricula cadastrada com sucesso!");
        }

        private void AtribuirNota()
        {
            _view.LimparTela();
            Aluno aluno = BuscarAluno(_view.LerString("Digite a matricula/nome do aluno: "));
            Disciplina disciplina = BuscarDisciplina(_view.LerString("Digite o codigo/nome da disciplina: "));

            if (aluno == null || disciplina == null)
            {
                _view.MostrarMensagem("Aluno ou Disciplina nao encontrados.");
                return;
            }

            // Travessia de Busca: Localiza o nó exato (referência de memória) da matrícula 
            // correspondente ao par Aluno/Disciplina para atualizar seu estado interno (mutabilidade).
            Matricula matricula = null;
            Nodo<Matricula> atualM = _db.listaMatriculas.Head;
            while (atualM != null)
            {
                if (atualM.Valor.Matricula_Aluno == aluno.Matricula_Aluno && atualM.Valor.Cod_Disciplina == disciplina.Cod_Disciplina)
                {
                    matricula = atualM.Valor;
                    break; // Otimização: interrompe a travessia assim que encontra o alvo
                }
                atualM = atualM.Proximo;
            }

            if (matricula == null)
            {
                _view.MostrarMensagem("Aluno nao esta matriculado nesta disciplina.");
                return;
            }

            // Atualiza os dados diretamente no objeto referenciado pelo nó
            matricula.Nota1 = _view.LerDouble("Digite a nota 1: ");
            matricula.Nota2 = _view.LerDouble("Digite a nota 2: ");
            _view.MostrarMensagem($"Notas atribuidas para {aluno.Nome_Aluno}.");
        }

        private void ListarAlunos()
        {
            _view.LimparTela();
            _view.MostrarMensagem("=== LISTA DE ALUNOS ===", false);

            Nodo<Aluno> atual = _db.listaAlunos.Head;
            if (atual == null) _view.MostrarMensagem("Nenhum aluno cadastrado.", false);

            // Travessia Completa de Leitura: Itera do primeiro nó (Head) até encontrar o ponteiro nulo (fim da lista)
            while (atual != null)
            {
                _view.MostrarMensagem($"Matricula: {atual.Valor.Matricula_Aluno} | Nome: {atual.Valor.Nome_Aluno} | Idade: {atual.Valor.Idade}", false);
                atual = atual.Proximo;
            }

            Console.ReadKey();
        }

        private void ListarDisciplinas()
        {
            _view.LimparTela();
            _view.MostrarMensagem("=== LISTA DE DISCIPLINAS ===", false);

            Nodo<Disciplina> atual = _db.listaDisciplinas.Head;
            if (atual == null) _view.MostrarMensagem("Nenhuma disciplina cadastrada.", false);

            while (atual != null)
            {
                _view.MostrarMensagem($"Codigo: {atual.Valor.Cod_Disciplina} | Nome: {atual.Valor.Nome_Disciplina} | Nota min: {atual.Valor.Nota_Minima}", false);
                atual = atual.Proximo;
            }

            Console.ReadKey();
        }

        private void ListarAlunosPorDisciplina()
        {
            _view.LimparTela();
            Disciplina disciplina = BuscarDisciplina(_view.LerString("Digite a disciplina: "));
            if (disciplina == null) { _view.MostrarMensagem("Disciplina nao encontrada."); return; }

            _view.MostrarMensagem($"=== ALUNOS EM {disciplina.Nome_Disciplina} ===", false);
            bool encontrou = false;

            // Operação de Filtragem: Percorre todas as matrículas buscando apenas aquelas 
            // que possuem a Chave Estrangeira correspondente à disciplina selecionada.
            Nodo<Matricula> atualM = _db.listaMatriculas.Head;
            while (atualM != null)
            {
                if (atualM.Valor.Cod_Disciplina == disciplina.Cod_Disciplina)
                {
                    // Relacionamento Inverso: usa o ID encontrado na matrícula para resgatar o objeto Aluno completo
                    Aluno aluno = BuscarAluno(atualM.Valor.Matricula_Aluno.ToString());
                    
                    // Lógica de avaliação acadêmica incorporada à exibição dos dados
                    double media = (atualM.Valor.Nota1 + atualM.Valor.Nota2) / 2.0;
                    string status = media >= disciplina.Nota_Minima ? "APROVADO" : "REPROVADO";
                    _view.MostrarMensagem($"{aluno.Nome_Aluno} | Media: {media} | {status}", false);
                    encontrou = true;
                }
                atualM = atualM.Proximo;
            }
            if (!encontrou) _view.MostrarMensagem("Nenhum aluno nesta disciplina.", false);
            Console.ReadKey();
        }

        private void ListarDisciplinasPorAluno()
        {
            _view.LimparTela();
            Aluno aluno = BuscarAluno(_view.LerString("Digite o aluno: "));
            if (aluno == null) { _view.MostrarMensagem("Aluno nao encontrado."); return; }

            _view.MostrarMensagem($"=== DISCIPLINAS DE {aluno.Nome_Aluno} ===", false);
            bool encontrou = false;

            // Relacionamento Direto: Varre as matrículas extraindo as disciplinas do aluno específico
            Nodo<Matricula> atualM = _db.listaMatriculas.Head;
            while (atualM != null)
            {
                if (atualM.Valor.Matricula_Aluno == aluno.Matricula_Aluno)
                {
                    Disciplina disciplina = BuscarDisciplina(atualM.Valor.Cod_Disciplina.ToString());
                    double media = (atualM.Valor.Nota1 + atualM.Valor.Nota2) / 2.0;
                    string status = media >= disciplina.Nota_Minima ? "APROVADO" : "REPROVADO";
                    _view.MostrarMensagem($"{disciplina.Nome_Disciplina} | Media: {media} | {status}", false);
                    encontrou = true;
                }
                atualM = atualM.Proximo;
            }
            if (!encontrou) _view.MostrarMensagem("Nenhuma disciplina para este aluno.", false);
            Console.ReadKey();
        }

        private Aluno BuscarAluno(string busca)
        {
            // Implementa uma Busca Linear O(N) adaptada para estruturas dinâmicas (listas encadeadas).
            // É um método híbrido: infere automaticamente se o termo buscado é uma chave primária (ID numérico) 
            // ou um atributo textual (Nome), flexibilizando a usabilidade do sistema.
            bool ehNumero = int.TryParse(busca, out int matricula);
            Nodo<Aluno> atual = _db.listaAlunos.Head;

            while (atual != null)
            {
                // Busca exata por ID Numérico
                if (ehNumero && atual.Valor.Matricula_Aluno == matricula) return atual.Valor;
                
                // Busca textual 'case-insensitive' (ignora diferenças entre maiúsculas e minúsculas)
                if (!ehNumero && atual.Valor.Nome_Aluno.Equals(busca, StringComparison.OrdinalIgnoreCase)) return atual.Valor;
                
                atual = atual.Proximo; // Move a referência para o próximo nó da memória
            }
            // Retorna nulo se o registro não constar na base de dados (lista exaurida)
            return null;
        }

        private Disciplina BuscarDisciplina(string busca)
        {
            bool ehNumero = int.TryParse(busca, out int codigo);
            Nodo<Disciplina> atual = _db.listaDisciplinas.Head;

            // Mesmo algoritmo de Busca Linear da classe Aluno, aplicado aos nós de Disciplinas
            while (atual != null)
            {
                if (ehNumero && atual.Valor.Cod_Disciplina == codigo) return atual.Valor;
                if (!ehNumero && atual.Valor.Nome_Disciplina.Equals(busca, StringComparison.OrdinalIgnoreCase)) return atual.Valor;
                atual = atual.Proximo;
            }
            return null;
        }
    }
}