namespace ProjetoAssociacoes.ProdutoDescricao;

public sealed class DescricaoDetalhada
{
    public string Texto { get; }

    public DescricaoDetalhada(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("A descrição não pode ser vazia.", nameof(texto));

        Texto = texto;
    }

    public override string ToString() => Texto;
}
