using System;

namespace SistemaEscolar.Views
{
    // A classe EscolaView atua como a camada de Visão (View) no padrão arquitetural MVC.
    // Sua responsabilidade é estritamente lidar com a interface de Entrada e Saída (I/O).
    // Ela não contém nenhuma lógica de negócio, busca ou manipulação de estruturas de dados.
    public class EscolaView
    {
        public void LimparTela()
        {
            try
            {
                // Tenta interagir diretamente com o buffer do terminal do sistema operacional
                Console.Clear();
            }
            catch (System.IO.IOException)
            {
                // Tratamento de Exceção (Fallback): Se o terminal não suportar limpar a tela 
                // (como em alguns consoles de depuração de IDEs), imprime linhas em branco para separar visualmente.
                Console.WriteLine("\n\n===================================\n\n");
            }
        }
        
        // Método utilitário para padronizar a exibição de feedbacks do sistema.
        // O parâmetro opcional 'pausar' controla o fluxo de execução da thread principal da interface.
        public void MostrarMensagem(string msg, bool pausar = true)
        {
            Console.WriteLine(msg);
            if (pausar) Console.ReadKey();
        }

        // Os métodos de Menu encapsulam o desenho da interface (UI).
        // Eles apenas coletam a string bruta digitada pelo usuário e a repassam para o Controller,
        // que é o verdadeiro responsável por rotear a ação escolhida.
        public string MostrarMenuPrincipal()
        {
            LimparTela();
            Console.WriteLine("=== SISTEMA ESCOLAR ===");
            Console.WriteLine("1 - Consultas");
            Console.WriteLine("2 - Cadastros");
            Console.WriteLine("3 - Salvar");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opcao: ");
            return Console.ReadLine();
        }

        public string MostrarMenuConsultas()
        {
            LimparTela();
            Console.WriteLine("=== CONSULTAS ===");
            Console.WriteLine("1 - Alunos");
            Console.WriteLine("2 - Disciplinas");
            Console.WriteLine("3 - Alunos das Disciplinas");
            Console.WriteLine("4 - Disciplinas do Aluno");
            Console.WriteLine("5 - Voltar");
            Console.Write("Escolha uma opcao: ");
            return Console.ReadLine();
        }

        public string MostrarMenuCadastros()
        {
            LimparTela();
            Console.WriteLine("=== CADASTROS ===");
            Console.WriteLine("1 - Alunos");
            Console.WriteLine("2 - Disciplinas");
            Console.WriteLine("3 - Matriculas");
            Console.WriteLine("4 - Atribuir Nota a Aluno");
            Console.WriteLine("5 - Voltar");
            Console.Write("Escolha uma opcao: ");
            return Console.ReadLine();
        }

        public string LerString(string mensagem)
        {
            Console.Write(mensagem);
            return Console.ReadLine();
        }

        // --- MÉTODOS DE PROGRAMAÇÃO DEFENSIVA (FAIL-SAFE) ---

        public int LerInt(string mensagem)
        {
            // Implementa um loop de validação contínua para proteger a integridade do sistema.
            while (true)
            {
                Console.Write(mensagem);
                // O método TryParse tenta converter a string para inteiro sem lançar exceções (FormatException).
                // Se o usuário digitar letras ou símbolos, o programa não sofre "crash", 
                // apenas informa o erro e exige uma nova entrada válida.
                if (int.TryParse(Console.ReadLine(), out int valor)) return valor;
                Console.WriteLine("Valor invalido. Digite um numero inteiro.");
            }
        }

        public double LerDouble(string mensagem)
        {
            // Replica a mesma lógica de segurança do tipo Inteiro, mas adaptada para 
            // ponto flutuante (tratamento numérico contínuo como notas e médias).
            while (true)
            {
                Console.Write(mensagem);
                if (double.TryParse(Console.ReadLine(), out double valor)) return valor;
                Console.WriteLine("Valor invalido. Digite um numero valido.");
            }
        }
    }
}