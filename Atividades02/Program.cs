using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades02
{
    internal class Program
    {
        //2
        public class Livro
        {
            public string autor { get; set; }
            public string titulo { get; set; }

            public void ExibirInformacoes()
            {
                Console.WriteLine("O livro " + titulo + " é do autor(a) " + autor);
            }

        }

        //3
        public class Filme
        {
            public string nome { get; set; }
            public int anoLancamento { get; set; }

            public void MostrarDetalhes()
            {
                Console.WriteLine("Nome do Filme: " + nome + " / Ano de Lançamento: " + anoLancamento);
            }
        }

        //4
        public class Cidade
        {
            public string nome { get; set; }
            public string estado { get; set; }

            public void ExibirCidade()
            {
                Console.WriteLine("Cidede de " + nome + " do Estado de " + estado);
            }
        }

        //5
        public class Musica
        {
            public string titulo { get; set; }
            public string cantor { get; set; }

            public void Tocar()
            {
                Console.WriteLine($"Tocando agora: {titulo} por {cantor}");
            }
        }

        //6
        public class Pessoa
        {
            public string nome { get; set; }
            public int idade { get; set; }

            public void Apresentar()
            {
                Console.WriteLine("Olá, eu sou " + nome + ", e tenho " + idade + " anos");
            }
        }
        
        //7
        public class Produto
        {
            public string nome { get; set; }
            public double preco { get; set; }

            public void ExibirProduto()
            {
                Console.WriteLine($"Produto: {nome} | Preço: R$ {preco:F1}");
            }
        }

        //8
        public class Aluno
        {
            public string nome { get; set; }
            public double nota { get; set; }

            public void MostrarNota()
            {
                Console.WriteLine($"Aluno(a): {nome} | Nota final: {nota}");
            }
        }

        //9
        public class Retangulo
        {
            public double Base { get; set; }
            public double Altura { get; set; }

            public double CalcularArea()
            {
                return Base * Altura;
            }
        }

        //10
        public class Mensagem
        {
            public void EnviarSaudacao(string nome)
            {
                Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo(a) ao sistema!");
            }
        }

        static void Main(string[] args)
        {
            /*1. Explique com suas palavras o que significa instanciar um objeto.
            Instanciar um objeto seria que, um objeto de uma classe reservaria um espaço na memoria do computador
            e com isso ele faz que a classe seja util, ou seja o objeto passa a dar uma utilidade a uma classe
            para ser aplicada, a partir de atributos e metodos que poderão ser aplicados a partir de um instanciamento
            , sendo que cada objeto é independende de cada um.*/

            //2
            Livro livro = new Livro();
            Console.WriteLine("Digite o título do livro: ");
            livro.titulo = Console.ReadLine();
            Console.WriteLine("Digite o autor do livro: ");
            livro.autor = Console.ReadLine();
            livro.ExibirInformacoes();

            Console.WriteLine("=======================================================================");

            //3 
            Filme filme = new Filme();
            Console.WriteLine("Digite o nome do filme: ");
            filme.nome = Console.ReadLine();
            Console.WriteLine("Digite o ano de lançamento: ");
            filme.anoLancamento = Convert.ToInt32(Console.ReadLine());
            filme.MostrarDetalhes();

            Console.WriteLine("=======================================================================");

            //4
            Cidade cidade1 = new Cidade { nome = "Frutal", estado = "MG"};
            cidade1.ExibirCidade();
            Cidade cidade2 = new Cidade { nome = "Guaíra", estado = "SP"};
            cidade2.ExibirCidade();

            Console.WriteLine("=======================================================================");

            //5
            Musica musica = new Musica();
                Console.WriteLine("Digite o título da música:");
                musica.titulo = Console.ReadLine();
                Console.WriteLine("Digite o nome do cantor(a):");
                musica.cantor = Console.ReadLine();
                musica.Tocar();

            Console.WriteLine("=======================================================================");

            //6
            Pessoa pessoa1 = new Pessoa { nome = "Maria", idade = 25};
            pessoa1.Apresentar();

            Console.WriteLine("=======================================================================");

            //7
            Produto produto = new Produto { nome = "Maçã"};
            Console.WriteLine("Digite o preço do produto: ");
            produto.preco = Convert.ToDouble(Console.ReadLine());
            produto.ExibirProduto();

            Console.WriteLine("=======================================================================");

            //8
            Aluno aluno = new Aluno();
            Console.WriteLine("Digite o nome do aluno: ");
            aluno.nome = Console.ReadLine();
            Console.WriteLine("Digite a nota do aluno: ");
            aluno.nota = Convert.ToDouble(Console.ReadLine());
            aluno.MostrarNota();

            Console.WriteLine("=======================================================================");

            //9
            Retangulo retangulo = new Retangulo();
            Console.WriteLine("Digite a base: ");
            retangulo.Base = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a altura: ");
            retangulo.Altura = Convert.ToDouble(Console.ReadLine());
            double resultado = retangulo.CalcularArea();
            Console.WriteLine($"A área do retângulo é: {resultado}");

            Console.WriteLine("=======================================================================");

            //10
            Mensagem mensagem = new Mensagem();
            Console.WriteLine("Qual o seu nome? ");
            string nomeDigitado = Console.ReadLine();
            mensagem.EnviarSaudacao(nomeDigitado);
        }
    }
}
