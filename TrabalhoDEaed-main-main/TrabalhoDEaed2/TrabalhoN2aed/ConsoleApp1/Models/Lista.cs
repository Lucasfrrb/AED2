namespace SistemaEscolar.Models
{
    // O "nó" que guarda o objeto e o ponteiro para o próximo elemento
    public class Nodo<T>
    {
        public T Valor { get; set; }
        public Nodo<T> Proximo { get; set; }

        public Nodo(T valor)
        {
            Valor = valor;
            Proximo = null;
        }
    }

    // A estrutura da Lista Encadeada criada do zero
    public class ListaEncadeada<T>
    {
        public Nodo<T> Head { get; private set; } // Primeiro elemento da lista
        public int Quantidade { get; private set; } // Contador dinâmico

        public ListaEncadeada()
        {
            Head = null;
            Quantidade = 0;
        }

        // Método para inserir no final da lista
        public void Adicionar(T valor)
        {
            Nodo<T> novoNodo = new Nodo<T>(valor);

            if (Head == null)
            {
                Head = novoNodo;
            }
            else
            {
                Nodo<T> atual = Head;
                while (atual.Proximo != null)
                {
                    atual = atual.Proximo;
                }
                atual.Proximo = novoNodo;
            }
            Quantidade++;
        }
    }
}