using System;
using System.IO;

namespace SistemaEscolar.Models
{
    // O BancoDeDados atua como a camada de Persistência (Data Access Layer).
    public class BancoDeDados
    {
        // O sistema foi refatorado para utilizar Alocação Dinâmica de Memória.
        // A utilização da classe genérica ListaEncadeada<T> elimina a restrição de tamanho 
        // dos vetores estáticos, otimizando o uso da memória Heap sob demanda.
        public ListaEncadeada<Aluno> listaAlunos = new ListaEncadeada<Aluno>();
        public ListaEncadeada<Disciplina> listaDisciplinas = new ListaEncadeada<Disciplina>();
        public ListaEncadeada<Matricula> listaMatriculas = new ListaEncadeada<Matricula>();

        public void CarregarDados()
        {
            // --- PROCESSO DE DESERIALIZAÇÃO ---
            // Reconstrói as Listas Encadeadas na memória RAM a partir dos arquivos de texto plano.
            
            if (File.Exists("Alunos.dat"))
            {
                using (StreamReader sr = new StreamReader("Alunos.dat"))
                {
                    string linha;
                    // Leitura sequencial (O(N) em relação ao número de linhas do arquivo)
                    while ((linha = sr.ReadLine()) != null)
                    {
                        // O método Split atua como um parser, separando os atributos pelo delimitador ';'
                        string[] dados = linha.Split(';');
                        if (dados.Length == 3)
                        {
                            // Instancia o objeto e delega a criação do Nó (Nodo) para o método Adicionar da lista
                            Aluno a = new Aluno { Matricula_Aluno = int.Parse(dados[0]), Nome_Aluno = dados[1], Idade = int.Parse(dados[2]) };
                            listaAlunos.Adicionar(a);
                        }
                    }
                }
            }

            if (File.Exists("Disciplinas.dat"))
            {
                using (StreamReader sr = new StreamReader("Disciplinas.dat"))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        string[] dados = linha.Split(';');
                        if (dados.Length == 3)
                        {
                            Disciplina d = new Disciplina { Cod_Disciplina = int.Parse(dados[0]), Nome_Disciplina = dados[1], Nota_Minima = double.Parse(dados[2]) };
                            listaDisciplinas.Adicionar(d);
                        }
                    }
                }
            }

            if (File.Exists("Matriculas.dat"))
            {
                using (StreamReader sr = new StreamReader("Matriculas.dat"))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        string[] dados = linha.Split(';');
                        if (dados.Length == 4)
                        {
                            // Relacionamento NxN restaurado na memória dinâmica
                            Matricula m = new Matricula { Cod_Disciplina = int.Parse(dados[0]), Matricula_Aluno = int.Parse(dados[1]), Nota1 = double.Parse(dados[2]), Nota2 = double.Parse(dados[3]) };
                            listaMatriculas.Adicionar(m);
                        }
                    }
                }
            }
        }

        public void SalvarDados()
        {
            // --- PROCESSO DE SERIALIZAÇÃO ---
            // O algoritmo realiza uma Travessia (Traversal) completa O(N) nas listas encadeadas,
            // navegando pelos ponteiros de nó em nó para exportar o estado da memória para o disco rígido.

            // Salvando Alunos percorrendo a lista encadeada
            using (StreamWriter sw = new StreamWriter("Alunos.dat"))
            {
                // Inicializa o ponteiro de travessia na Cabeça (Head) da lista
                Nodo<Aluno> atual = listaAlunos.Head;
                
                // Itera até que o ponteiro encontre a Cauda (Tail), onde a referência é nula
                while (atual != null)
                {
                    sw.WriteLine($"{atual.Valor.Matricula_Aluno};{atual.Valor.Nome_Aluno};{atual.Valor.Idade}");
                    atual = atual.Proximo; // Move a referência para o próximo elo da corrente
                }
            }

            // Salvando Disciplinas percorrendo a lista encadeada
            using (StreamWriter sw = new StreamWriter("Disciplinas.dat"))
            {
                Nodo<Disciplina> atual = listaDisciplinas.Head;
                while (atual != null)
                {
                    sw.WriteLine($"{atual.Valor.Cod_Disciplina};{atual.Valor.Nome_Disciplina};{atual.Valor.Nota_Minima}");
                    atual = atual.Proximo;
                }
            }
            
            // Deserialização: Lê o arquivo de texto plano e converte de volta para objetos C#.
            // Os dados no arquivo estão separados por ponto e vírgula (;).
            
            // Salvando Matrículas percorrendo a lista encadeada
            using (StreamWriter sw = new StreamWriter("Matriculas.dat"))
            {
                Nodo<Matricula> atual = listaMatriculas.Head;
                while (atual != null)
                {
                    // Acessa o objeto envelopado dentro do Nó (atual.Valor) para gravar os atributos no CSV
                    sw.WriteLine($"{atual.Valor.Cod_Disciplina};{atual.Valor.Matricula_Aluno};{atual.Valor.Nota1};{atual.Valor.Nota2}");
                    atual = atual.Proximo;
                }
            }
        }
    }
}