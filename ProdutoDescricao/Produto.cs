namespace ProjetoAssociacoes.ProdutoDescricao;

public sealed class Produto
{
    public string Nome { get; }
    public decimal Preco { get; }
    public DescricaoDetalhada? Descricao { get; private set; } // 0..1

    public Produto(string nome, decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(nome));
        if (preco <= 0)
            throw new ArgumentException("O preço deve ser positivo.", nameof(preco));

        Nome = nome;
        Preco = preco;
    }

    public bool DefinirDescricao(DescricaoDetalhada descricao)
    {
        if (descricao is null) return false;
        if (Descricao != null) return false; // impede sobrescrita

        Descricao = descricao;
        return true;
    }

    public void RemoverDescricao() => Descricao = null;

    public override string ToString() =>
        $"{Nome} - R${Preco} {(Descricao != null ? $"(Desc: {Descricao.Texto})" : "(Sem descrição)")}";
}
