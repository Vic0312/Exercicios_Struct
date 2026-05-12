namespace Struct;

public struct ProfessorS {
    public string nome;
    public double salario;
    public int cargaHoraria;
    public string disciplina;
    public int faltas;
    public string titulacao;

    public ProfessorS(string nome, double salario, int cargaHoraria, string disciplina, string titulacao) {
        this.nome = nome;
        this.salario = salario;
        this.cargaHoraria = cargaHoraria;
        this.disciplina = disciplina;
        this.titulacao = titulacao;
        this.faltas = 0;
    }

    public void reajusteSalarialEmValor(double valor) {
        this.salario += valor;
    }

    public void reajusteSalarialEmPorcentagem(double porcentagem) {
        this.salario += (this.salario * (porcentagem / 100));
    }

    public void descontoSalarialPorFaltaEmValor(double valor) {
        this.salario -= valor;
        this.faltas++;
    }

    public void descontoSalarialPorFaltaEmPorcentagem(double porcentagem) {
        this.salario -= (this.salario * (porcentagem / 100));
        this.faltas++;
    }

    public void aumentarCargaHorariaDeTrabalho(int horasExtras, double valorPorHora) {
        this.cargaHoraria += horasExtras;
        reajusteSalarialEmValor(horasExtras * valorPorHora);
    }

    public string imprimir() {
        return "\n Nome do Professor: " + this.nome +
               "\n Disciplina: " + this.disciplina +
               "\n Titulação: " + this.titulacao +
               "\n Carga Horária: " + this.cargaHoraria + "h" +
               "\n Número de Faltas: " + this.faltas +
               "\n Salário Atual: R$ " + this.salario;
    }
}