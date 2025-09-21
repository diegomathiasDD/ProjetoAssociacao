namespace ProjetoAssociacoes.LivroCapa;

public sealed class Livro
{
    public string Titulo { get; }
    public string Autor { get; }
    public Capa Capa { get; } // 1:1 obrigatório

    public Livro(string titulo, string autor, Capa capa)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título é obrigatório.", nameof(titulo));
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("O autor é obrigatório.", nameof(autor));
        Capa = capa ?? throw new ArgumentNullException(nameof(capa));

        Titulo = titulo;
        Autor = autor;
    }

    public override string ToString() => $"{Titulo} — {Autor} (Capa: {Capa})";
}
