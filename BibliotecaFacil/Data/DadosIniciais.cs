using BibliotecaFacil.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFacil.Data;

public static class DadosIniciais
{
    public static void Popular(DbContext context)
    {
        var db = (BibliotecaContext)context;

        if (db.Livros.Any() || db.Leitores.Any())
        {
            return;
        }

        Adicionar(db);
        db.SaveChanges();
    }

    public static async Task PopularAsync(DbContext context, CancellationToken cancellationToken)
    {
        var db = (BibliotecaContext)context;

        if (await db.Livros.AnyAsync(cancellationToken) || await db.Leitores.AnyAsync(cancellationToken))
        {
            return;
        }

        Adicionar(db);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void Adicionar(BibliotecaContext db)
    {
        var hoje = DateTime.Today;

        var domCasmurro = new Livro
        {
            Titulo = "Dom Casmurro",
            ISBN = "9788500000011",
            Autor = "Machado de Assis",
            Editora = "Editora Exemplo",
            AnoPublicacao = 1899,
            QuantidadeTotal = 3,
            QuantidadeDisponivel = 2
        };

        var memoriasPostumas = new Livro
        {
            Titulo = "Memórias Póstumas de Brás Cubas",
            ISBN = "9788500000028",
            Autor = "Machado de Assis",
            Editora = "Editora Exemplo",
            AnoPublicacao = 1881,
            QuantidadeTotal = 2,
            QuantidadeDisponivel = 2
        };

        var oCortico = new Livro
        {
            Titulo = "O Cortiço",
            ISBN = "9788500000035",
            Autor = "Aluísio Azevedo",
            Editora = "Editora Exemplo",
            AnoPublicacao = 1890,
            QuantidadeTotal = 2,
            QuantidadeDisponivel = 2
        };

        var iracema = new Livro
        {
            Titulo = "Iracema",
            ISBN = "9788500000042",
            Autor = "José de Alencar",
            Editora = "Editora Exemplo",
            AnoPublicacao = 1865,
            QuantidadeTotal = 1,
            QuantidadeDisponivel = 0
        };

        var vidasSecas = new Livro
        {
            Titulo = "Vidas Secas",
            ISBN = "9788500000059",
            Autor = "Graciliano Ramos",
            Editora = "Editora Exemplo",
            AnoPublicacao = 1938,
            QuantidadeTotal = 2,
            QuantidadeDisponivel = 1
        };

        var ana = new Leitor
        {
            Nome = "Ana Souza",
            CPF = "111.222.333-01",
            Email = "ana.souza@exemplo.com",
            Telefone = "(69) 99999-0001",
            DataCadastro = hoje.AddMonths(-3)
        };

        var bruno = new Leitor
        {
            Nome = "Bruno Lima",
            CPF = "111.222.333-02",
            Email = "bruno.lima@exemplo.com",
            Telefone = "(69) 99999-0002",
            DataCadastro = hoje.AddMonths(-2)
        };

        var carla = new Leitor
        {
            Nome = "Carla Mendes",
            CPF = "111.222.333-03",
            Email = "carla.mendes@exemplo.com",
            Telefone = "(69) 99999-0003",
            DataCadastro = hoje.AddMonths(-2)
        };

        var daniel = new Leitor
        {
            Nome = "Daniel Rocha",
            CPF = "111.222.333-04",
            Email = "daniel.rocha@exemplo.com",
            Telefone = "(69) 99999-0004",
            DataCadastro = hoje.AddMonths(-1)
        };

        db.Livros.AddRange(domCasmurro, memoriasPostumas, oCortico, iracema, vidasSecas);
        db.Leitores.AddRange(ana, bruno, carla, daniel);

        db.Emprestimos.AddRange(
            new Emprestimo
            {
                Livro = domCasmurro,
                Leitor = ana,
                DataEmprestimo = hoje.AddDays(-5),
                DataPrevistaDevolucao = hoje.AddDays(2),
                Status = StatusEmprestimo.EmAndamento
            },
            new Emprestimo
            {
                Livro = vidasSecas,
                Leitor = bruno,
                DataEmprestimo = hoje.AddDays(-20),
                DataPrevistaDevolucao = hoje.AddDays(-6),
                Status = StatusEmprestimo.EmAndamento
            },
            new Emprestimo
            {
                Livro = oCortico,
                Leitor = carla,
                DataEmprestimo = hoje.AddDays(-30),
                DataPrevistaDevolucao = hoje.AddDays(-16),
                DataDevolucao = hoje.AddDays(-18),
                Status = StatusEmprestimo.Devolvido
            },
            new Emprestimo
            {
                Livro = iracema,
                Leitor = daniel,
                DataEmprestimo = hoje.AddDays(-3),
                DataPrevistaDevolucao = hoje.AddDays(11),
                Status = StatusEmprestimo.EmAndamento
            });
    }
}
