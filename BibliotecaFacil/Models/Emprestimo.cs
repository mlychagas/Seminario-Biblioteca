using System.ComponentModel.DataAnnotations;

namespace BibliotecaFacil.Models;

public class Emprestimo : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um livro.")]
    [Display(Name = "Livro")]
    public int LivroId { get; set; }

    public Livro? Livro { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um leitor.")]
    [Display(Name = "Leitor")]
    public int LeitorId { get; set; }

    public Leitor? Leitor { get; set; }

    [Required(ErrorMessage = "A data do empréstimo é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data do empréstimo")]
    public DateTime DataEmprestimo { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "A data prevista de devolução é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data prevista de devolução")]
    public DateTime DataPrevistaDevolucao { get; set; } = DateTime.Today.AddDays(7);

    [DataType(DataType.Date)]
    [Display(Name = "Data de devolução")]
    public DateTime? DataDevolucao { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = StatusEmprestimo.EmAndamento;

    public bool EstaAtrasado =>
        Status == StatusEmprestimo.EmAndamento && DataPrevistaDevolucao.Date < DateTime.Today;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DataPrevistaDevolucao.Date < DataEmprestimo.Date)
        {
            yield return new ValidationResult(
                "A data prevista de devolução não pode ser anterior à data do empréstimo.",
                [nameof(DataPrevistaDevolucao)]);
        }

        if (DataDevolucao.HasValue && DataDevolucao.Value.Date < DataEmprestimo.Date)
        {
            yield return new ValidationResult(
                "A data de devolução não pode ser anterior à data do empréstimo.",
                [nameof(DataDevolucao)]);
        }
    }
}
