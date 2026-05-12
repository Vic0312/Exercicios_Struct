namespace Struct;

public struct JogadorFutebolS{

    public string nome;
    public int idade;
    public string posicao;
    public int numeroCamisa;

    public int numeroCartoesAmarelos;
    public int numeroCartoesVermelhos;

    public string clube;
    public bool possuiVinculoClube;

    public double salario;
    public string nacionalidade;

    public JogadorFutebolS(string nome, int idade, string posicao, int numeroCamisa, int numeroCartoesAmarelos, int numeroCartoesVermelhos, string clube, double salario, string nacionalidade)
    {
        this.nome = nome;
        this.idade = idade;
        this.posicao = posicao;
        this.numeroCamisa = numeroCamisa;
        this.numeroCartoesAmarelos = numeroCartoesAmarelos;
        this.numeroCartoesVermelhos = numeroCartoesVermelhos;
        this.clube = clube;
        this.salario = salario;
        this.nacionalidade = nacionalidade;
    }

    public void registrarNumeroCartoesAmarelos(){
        numeroCartoesAmarelos++;
    }

    public void registrarNumeroCartoesVermelhos(){
        numeroCartoesVermelhos++;
    }

    public bool verificarVinculoClube(){
        if(clube != "")
        {
            possuiVinculoClube = true;
        }
        else
        {
            possuiVinculoClube = false;
        }

        return possuiVinculoClube;
    }

    public string imprimir(){
        return "\n Nome: "+ this.nome +
               "\n Idade: "+ this.idade+
               "\n Posição: " +this.posicao+
               "\n Numero camisa: " + this.numeroCamisa+
               "\n Número de cartões amarelos: " + this.numeroCartoesAmarelos +
               "\n Número de cartões vermelhos: " + this.numeroCartoesVermelhos +
               "\n Clube: " + this.clube+
               "\n Possui vinculo com clubes: " + verificarVinculoClube()+
               "\n Salario: " + this.salario+
               "\n Nacionalidade: " + this.nacionalidade;
    }

}