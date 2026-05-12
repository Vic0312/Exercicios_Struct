using System;
using Struct;

namespace TAD {

    class Program {
        
        static void Main(string[] args)
        {
            //JOGADOR DE FUTEBOL
            JogadorFutebolS jogador1 = new();

            jogador1.nome = "Neymar";
            jogador1.idade = 33;
            jogador1.posicao = "Atacante";
            jogador1.numeroCamisa = 10;
            jogador1.numeroCartoesAmarelos = 2;
            jogador1.numeroCartoesVermelhos = 1;
            jogador1.clube = "Santos";
            jogador1.salario = 5000000;
            jogador1.nacionalidade = "Brasileiro";

            jogador1.registrarNumeroCartoesAmarelos();
            jogador1.registrarNumeroCartoesVermelhos();

            Console.WriteLine("---------- DADOS DO JOGADOR ----------");
            Console.WriteLine(jogador1.imprimir());


            //EQUIPE DE ESPORTS
            EquipeEsports equipe1 = new();

            equipe1.nomeEquipe = "Furia";
            equipe1.jogoPrincipal = "CS2";
            equipe1.numeroJogadores = 5;
            equipe1.anoEstreia = 2017;
            equipe1.patrocinador = "Red Bull";
            equipe1.pais = "Brasil";

            equipe1.registrarCampeonatoVencido(50000.00);
            equipe1.registrarCampeonatoVencido(25000.00);

            Console.WriteLine("\n---------- DADOS DA EQUIPE ESPORTS ----------");
            Console.WriteLine(equipe1.imprimir());


            //PRODUTO
            ProdutoS produto1 = new();

            produto1.codigo = 101;
            produto1.nome = "Teclado Mecânico";
            produto1.preco = 350.00;
            produto1.quantidadeEstoque = 15;
            produto1.categoria = "Periféricos";
            produto1.marca = "Logitech";

            produto1.aplicarCupomDescontoPorcentagem(10);

            Console.WriteLine("\n---------- DADOS DO PRODUTO ----------");
            Console.WriteLine(produto1.imprimir());


            //PROFESSOR
            ProfessorS professor1 = new();

            professor1.nome = "João Silva";
            professor1.salario = 4500.00;
            professor1.cargaHoraria = 40;
            professor1.disciplina = "Estrutura de Dados";
            professor1.titulacao = "Mestre";

            professor1.aumentarCargaHorariaDeTrabalho(10, 50.00);
            
            professor1.descontoSalarialPorFaltaEmValor(150.00);

            Console.WriteLine("\n---------- DADOS DO PROFESSOR ----------");
            Console.WriteLine(professor1.imprimir());
            
            Console.ReadKey();
        }
    }
}