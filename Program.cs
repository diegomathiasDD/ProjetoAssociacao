using System;
using ProjetoAssociacoes.LivroCapa;
using ProjetoAssociacoes.ProdutoDescricao;

class Program
{
    static void Main()
    {
        // ---- Teste Livro–Capa (1:1) ----
        var capa = new Capa("Azul", "Couro");
        var livro = new Livro("Dom Casmurro", "Machado de Assis", capa);
        Console.WriteLine("Livro criado: " + livro);

        // Tentativa inválida: livro sem capa
        try
        {
            var livroInvalido = new Livro("Livro sem capa", "Autor X", null!);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro esperado: " + ex.Message);
        }

        Console.WriteLine("------------------------------------------------");

        // ---- Teste Produto–Descrição (0..1) ----
        var produto = new Produto("Notebook", 4500m);
        Console.WriteLine("Produto inicial: " + produto);

        var desc = new DescricaoDetalhada("Notebook gamer com 16GB RAM e SSD.");
        Console.WriteLine("Descrição atribuída? " + produto.DefinirDescricao(desc));
        Console.WriteLine("Produto agora: " + produto);

        // Tentativa de sobrescrever descrição
        var outra = new DescricaoDetalhada("Notebook ultrafino");
        Console.WriteLine("Tentativa de sobrescrever: " + produto.DefinirDescricao(outra));

        // Removendo descrição
        produto.RemoverDescricao();
        Console.WriteLine("Depois de remover: " + produto);
    }
}
