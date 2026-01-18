using System.ComponentModel.DataAnnotations;

namespace FruitablesFrontToBack.ViewModels.AccountVMs
{
    public class ForgetPasswordVM
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
