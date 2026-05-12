namespace Struct;

public struct ProdutoS {
    public int codigo;
    public string nome;
    public double preco;
    public int quantidadeEstoque;
    public string categoria;
    public string marca;
    public bool possuiDesconto;

    public ProdutoS(int codigo, string nome, double preco, int quantidadeEstoque, string categoria, string marca) {
        this.codigo = codigo;
        this.nome = nome;
        this.preco = preco;
        this.quantidadeEstoque = quantidadeEstoque;
        this.categoria = categoria;
        this.marca = marca;
        this.possuiDesconto = false;
    }

    public void aplicarCupomDescontoValor(double valorDesconto) {
        this.preco -= valorDesconto;
        this.possuiDesconto = true;
    }

    public void aplicarCupomDescontoPorcentagem(double porcentagem) {
        this.preco -= (this.preco * (porcentagem / 100));
        this.possuiDesconto = true;
    }

    public int verificarQuantidadeEmEstoque() {
        return this.quantidadeEstoque;
    }

    public string imprimir() {
        return "\n Código: " + this.codigo +
               "\n Produto: " + this.nome +
               "\n Preço: R$ " + this.preco +
               "\n Quantidade em Estoque: " + this.quantidadeEstoque +
               "\n Categoria: " + this.categoria +
               "\n Marca: " + this.marca +
               "\n Possui Desconto: " + this.possuiDesconto;
    }
}