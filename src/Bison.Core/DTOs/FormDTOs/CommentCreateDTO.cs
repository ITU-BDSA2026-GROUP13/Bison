namespace Bison.Core.DTOs.Form;

using System.ComponentModel.DataAnnotations;

public class CommentCreateDTO
{
    [Required(ErrorMessage = "WRITE COMMENT!")]
    public string Text { get; set; }
}