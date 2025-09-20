using System.ComponentModel.DataAnnotations;
namespace KitapOzetiOnline.Models
{
    public class ContactViewModel
    {
        [Required, StringLength(80)] public string Name { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(4000)] public string Message { get; set; } = "";
    }
}
