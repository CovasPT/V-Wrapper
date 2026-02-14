using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
 

namespace Projeto1
{
     class Program
    {
        static string NomeCompleto = "Tiago Covas";
        enum Cores { Azul, Verde, Amarelo, Vermelho }
        enum Opcao {Criar = 1, Apagar, Editar, Mostrar, Atualizar }
        static void Main(string[] args)
        {
            /*Comentários
              Continua
             

            //Declarar variaveis
            int segundaGuerraMundial = 1942;
            string cor_Favorita = "Preto";
            float Velocidade = 294.48f;
            bool segundaGuerraMundialAconteceu = true;

            //Outro Tipo de declarar variavies
            var amor = "Milena";
            dynamic anoCurso = 2;

            //Escrever
            Console.WriteLine("Eu amo a Milena! <3 <3");
            Console.WriteLine("O meu nome é Tiago");
            Console.WriteLine(segundaGuerraMundial);
            Console.WriteLine(cor_Favorita);
            Console.WriteLine(Velocidade);
            Console.WriteLine(segundaGuerraMundialAconteceu);
            Console.WriteLine(amor); 
            Console.WriteLine(anoCurso);

            Velocidade = 348.21f;
            anoCurso = "segundo ano";
            Console.WriteLine(Velocidade);
            Console.WriteLine(anoCurso);
            Console.ReadLine();
            

            // usado para usar valores fixos
            const float PI = 3.1415151f;
            
            // Capturar dados do utilizador
            String nome = "";
            Console.WriteLine("Insira o seu nome: ");
            nome = Console.ReadLine();
            Console.WriteLine("O seu nome é:");
            Console.WriteLine(nome);
            Console.ReadLine();
            

            //  Operadores aritimétricos
            int numeroQualquer = 20 + 209 - 80;
            int numeroMult = 10 * 20;
            float numDiv = 99.5f / 10;
            int teste = (4 + 4) * 20 / 2 + 12;
            Console.WriteLine(numeroQualquer);
            Console.WriteLine(numeroMult);
            Console.WriteLine(numDiv);
            Console.WriteLine(teste);
            

            //Condições
            int a = 10;
            int b = 20;
            int c = 200;

            if (a < b || a > c) // Se
            {
                Console.WriteLine("É verdade!");
            }
            else if (a > c)
            {
                   Console.WriteLine("Executou-se o else if");
            }
            else  //Se não
            {
                Console.WriteLine("É mentira!");
            }
            

            //Operadores lógicos
            Console.WriteLine("Digita a tua idade:");
            int idade = int.Parse(Console.ReadLine());

            if (idade >= 0 && idade <= 11 )
            {
                Console.WriteLine("Você é uma criança");
            }
            else if (idade >= 12 && idade <= 18 ) 
            {
                Console.WriteLine("Você é um adolescente");
            }
            else if(idade >= 19 && idade <= 60 ) 
            {
                Console.WriteLine("Você é um adulto");
            }
            else 
            {
                Console.WriteLine("Você é um idoso");
            }
            

            /*
            GerarPreco(60,"Teclado");
            GerarPreco(30,"Rato");
            GerarPreco(20,"Fones");
            GerarPreco(-20,"Pagar");
          

            //ExibirMsg();

            int soma1 = Somar(1, 2, 3);
            int soma2 =Somar(10,20, 30);
             int soma3 = Somar(100, 200, 300);

            Console.WriteLine(soma1);
            Console.WriteLine(soma2);
            Console.WriteLine(soma3);

            string valor = Console.ReadLine();
            Console.WriteLine(valor);   
            Console.ReadLine();
             
            //Arrays
            string[] produtos = new string[5] {
            "Sea of thieves", //0
            "Fifa", //1
            "Minecraft", //2
            "Portal 2", //3
            "CS2" //4
            };

            int[] valores = { 10, 20, 30, 40, 50 };
            Console.WriteLine(valores[0]);

            produtos[1] = "Fifa 24";
            Console.WriteLine(String.Join (",",produtos.Skip(1))); // Para imprimir mais que uma coisa no array
              

            //Switches serrve tanto para int como para string (Nao podemos trabalhar com operadores aritémitcos);
            String cor = "Verde";
            switch (cor)
            {
                case "Vermelho":
                    Console.WriteLine("A sua cor favorita é Vermelho");
                    break;
                case "Amarelo":
                    Console.WriteLine("A sua cor favorita é Amarelo");
                    break;
                case "Preto":
                    Console.WriteLine("A sua cor favorita é Preto");
                    break;
                case "Rosa":
                    Console.WriteLine("A sua cor favorita é Rosa");
                    break;
                default:
                    Console.WriteLine("A sua cor favorita é: " + cor);
                    break;  
            }
         

            //ENUM
            Cores corFavorita = Cores.Vermelho;
            Cores corFavorita1 = Cores.Azul;

            Console.WriteLine((int)corFavorita1);
            Console.WriteLine((Cores)2);
            Console.WriteLine(corFavorita1);
             
            //Enum com switch
            Console.WriteLine("Seleciona uma das opções abaixo: ");
            Console.WriteLine(" 1-Criar \n 2-Apagar \n 3-Editar \n 4-Mostrar \n 5-Atualizar ");
            int index = int.Parse(Console.ReadLine()); //Transformar string em inteiro
            Opcao opcaoSelecionada = (Opcao)index;

            switch(opcaoSelecionada) 
            {
                case Opcao.Criar:
                    Console.WriteLine("Voce quer criar algo");
                    break;
                case Opcao.Apagar:
                    Console.WriteLine("Voce quer apagar algo");
                    break;
                case Opcao.Editar:
                    Console.WriteLine("Voce quer editar algo");
                    break;
                case Opcao.Mostrar:
                    Console.WriteLine("Voce quer mostrar algo");
                    break;
                case Opcao.Atualizar:
                    Console.WriteLine("Voce quer atualizar algo");
                    break;
                default:
                    Console.WriteLine("Opção nao encontrada");
                    break ;
            }
           


            //while
            int contador = 0;
            while(contador < 10)  //enquanto for verdade faz o codigo
            {
                Console.WriteLine(contador++);
                Console.WriteLine("Rodando o while");
                //contador = contador + 1;    
                //contador += 1;
                //contador++;

            }

            //do
            int contador2 = 0;
            do
            {
                Console.WriteLine("do while");
                contador2++;
            } while ( contador2 < 20);


             
            //foreach (mais pratico para trabalhar com arrays)
            
            foreach(string palavra in palavras) // Para cada palavra no array palavras, repita o bloco de codigo
            { 
                Console.WriteLine(palavra);
            } 
           
            string[] palavras = { "Tiago", "Covas", "Introsys", "Milena", "C#", "Castelo Branco" };

            //for 
            for (int i = 0; i < palavras.Length ; i++)
            {
                Console.WriteLine(i);
                Console.WriteLine(palavras[i]);
            }
            Console.WriteLine("====================================");
            for (int i2 = palavras.Length-1; i2 >= 0 ; i2--) 
            {
                Console.WriteLine(i2);
                Console.WriteLine(palavras[i2]);
            }

            Console.WriteLine("Fim da linha!");
             */
            Console.WriteLine(NomeCompleto);
            Console.ReadLine();

        }
        //Funções
        static void ExibirMsg()
        {
            Console.WriteLine("Esse Sistema é top");
            Console.WriteLine("Estou a usar funções");
            Console.WriteLine("Bem vindo");
        }

        static void GerarPreco (int preco, string nome) 
         {
            int precoabs = Math.Abs(preco);
            Console.WriteLine("O nome do produto é: " + nome);
            Console.WriteLine("O preço do produto é: " + precoabs);
            Console.WriteLine(NomeCompleto);
            
            int valorFinal = precoabs + (2 * precoabs);
            Console.WriteLine("Valor final: " + valorFinal);
         }

        static int Somar (int a, int b, int c)
        {
            Console.WriteLine(NomeCompleto);
            int resultadofinal = a + b + c;
            return resultadofinal;
            //tudo o que estiver abaixo do returno não é executado
           
        }
    }
}
