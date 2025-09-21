namespace ProjetoAssociacoes.LivroCapa;

public sealed class Capa
{
    public string Cor { get; }
    public string Material { get; }

    public Capa(string cor, string material)
    {
        if (string.IsNullOrWhiteSpace(cor))
            throw new ArgumentException("A cor da capa é obrigatória.", nameof(cor));
        if (string.IsNullOrWhiteSpace(material))
            throw new ArgumentException("O material da capa é obrigatório.", nameof(material));

        Cor = cor;
        Material = material;
    }

    public override string ToString() => $"{Cor}/{Material}";
}
