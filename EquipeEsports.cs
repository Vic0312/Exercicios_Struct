namespace Struct;

public struct EquipeEsports{

    public string nomeEquipe;
    public string jogoPrincipal;
    public int numeroJogadores;
    public int numeroCampeonatosVencidos;
    public double valorTotalPremiacoes;
    public int anoEstreia;
    public string patrocinador;
    public string pais;

    public EquipeEsports(string nomeEquipe, string jogoPrincipal, int numeroJogadores, int anoEstreia, string patrocinador, string pais) {
        this.nomeEquipe = nomeEquipe;
        this.jogoPrincipal = jogoPrincipal;
        this.numeroJogadores = numeroJogadores;
        this.anoEstreia = anoEstreia;
        this.patrocinador = patrocinador;
        this.pais = pais;
        this.numeroCampeonatosVencidos = 0;
        this.valorTotalPremiacoes = 0.0;
    }

    public void registrarCampeonatoVencido(double valorPremio) {
        this.numeroCampeonatosVencidos++;
        atualizarValorTotalPremiacoes(valorPremio);
    }

    public void atualizarValorTotalPremiacoes(double valor) {
        this.valorTotalPremiacoes += valor;
    }

    public string verificarAnoEstreia() {
        int anoAtual = 2026; 
        if (this.anoEstreia == anoAtual) {
            return "Novata";
        } else {
            return "Veterana";
        }
    }

    public string imprimir() {
        return "\n Nome da Equipe: " + this.nomeEquipe +
               "\n Jogo Principal: " + this.jogoPrincipal +
               "\n Número de Jogadores: " + this.numeroJogadores +
               "\n Campeonatos Vencidos: " + this.numeroCampeonatosVencidos +
               "\n Total em Premiações: R$ " + this.valorTotalPremiacoes +
               "\n Ano de Estreia: " + this.anoEstreia +
               "\n Status: " + verificarAnoEstreia() +
               "\n Patrocinador: " + this.patrocinador +
               "\n País: " + this.pais;
    }

    

}