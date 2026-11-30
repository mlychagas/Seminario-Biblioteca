using System.ComponentModel.DataAnnotations;

namespace BibliotecaFacil.Models;

public class Livro : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo {1} caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [RegularExpression(@"^(\d{9}[\dXx]|97[89]\d{10})$", ErrorMessage = "Informe um ISBN válido com 10 ou 13 caracteres, somente números.")]
    [StringLength(13)]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(150, ErrorMessage = "O autor deve ter no máximo {1} caracteres.")]
    public string Autor { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "A editora deve ter no máximo {1} caracteres.")]
    public string? Editora { get; set; }

    [Range(1450, 2100, ErrorMessage = "O ano de publicação deve estar entre {1} e {2}.")]
    [Display(Name = "Ano de publicação")]
    public int AnoPublicacao { get; set; } = DateTime.Today.Year;

    [Range(0, 10000, ErrorMessage = "A quantidade total deve estar entre {1} e {2}.")]
    [Display(Name = "Quantidade total")]
    public int QuantidadeTotal { get; set; }

    [Range(0, 10000, ErrorMessage = "A quantidade disponível deve estar entre {1} e {2}.")]
    [Display(Name = "Quantidade disponível")]
    public int QuantidadeDisponivel { get; set; }

    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (QuantidadeDisponivel > QuantidadeTotal)
        {
            yield return new ValidationResult(
                "A quantidade disponível não pode ser maior que a quantidade total.",
                [nameof(QuantidadeDisponivel)]);
        }
    }
}
