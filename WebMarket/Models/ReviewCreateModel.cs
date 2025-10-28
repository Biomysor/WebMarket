using System.ComponentModel.DataAnnotations;

public class ReviewCreateModel
{
    public int ProductId { get; set; }

    [Range(1, 5, ErrorMessage = "Рейтинг має бути від 1 до 5")]
    public int? Rating { get; set; }

    [Required(ErrorMessage = "Введіть текст відгуку")]
    [StringLength(1000)]
    public string ReviewText { get; set; } = null!;
}
