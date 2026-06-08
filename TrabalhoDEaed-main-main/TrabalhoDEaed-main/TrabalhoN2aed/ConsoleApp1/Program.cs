using SistemaEscolar.Controllers;

namespace SistemaEscolar
{
    // Classe principal (Entry Point) da aplicação.
    // Na arquitetura MVC, esta classe atua estritamente como um "Bootstrapper" (inicializador).
    // O objetivo é manter o Main o mais limpo possível, isolando as responsabilidades.
    class Program
    {
        static void Main(string[] args)
        {
            // Instancia o "Maestro" da aplicação. 
            // Neste momento, o construtor do EscolaController é acionado, alocando a View 
            // e o Model na memória, além de disparar a carga inicial das Listas Encadeadas.
            EscolaController app = new EscolaController();
            
            // Transfere o controle da thread principal (fluxo de execução do processador) 
            // para a máquina de estados do Controller, iniciando o loop do sistema.
            app.Iniciar();
        }
    }
}