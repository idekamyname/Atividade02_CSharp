using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Atividade02
{
    //2
    public class Animal
    {
        public string Nome;
        public Animal(string nome)
        {
            this.Nome = nome;
        }

        public void ExibirNome()
        {
            Console.WriteLine($"O nome do animal é: {Nome}");
        }

    }

    //3
    public class Livro
    {
        public string Titulo;
        public string Autor;

        public Livro(string titulo, string autor)
        {
            Titulo = titulo;
            Autor = autor;
        }

        public void ExibirInfo()
        {
            Console.WriteLine($"Livro: {Titulo} | Autor: {Autor}");
        }
    }

    //4
    class Pessoa
    {
        public string nome { get; set; }
        public Pessoa(string nomeInformado)
        {
            nome = nomeInformado;
            Console.WriteLine(nome + " foi criada.");
        }
        ~Pessoa()
        {
            Console.WriteLine(nome + " está sendo destruída.");
        }
    }

    //5
    public class Produto
    {
        public string Nome;
        public double Preco;

        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }
        ~Produto()
        {
            Console.WriteLine($"O objeto do produto '{Nome}' foi descartado da memória.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Um construtor em C# é um método especial dentro de uma classe,
            //chamado automaticamente na criação (instanciação) de um objeto.
            //Ele serve para inicializar os campos da classe, validar dados iniciais
            //e configurar o estado do objeto para uso imediato, garantindo que ele
            //não comece com valores inválidos ou nulos.

            // 2. Testando Animal
            Animal meuPet = new Animal("Rex");
            meuPet.ExibirNome();

            // 3. Testando Livro
            Livro livro1 = new Livro("O Alquimista", "Paulo Coelho");
            livro1.ExibirInfo();

            // 4. Testando Pessoa
            Pessoa p = new Pessoa("Sergio");


            // 5. Testando Produto
            Produto prod = new Produto("Teclado", 150.00);
            Console.ReadKey();

        }
    }
}