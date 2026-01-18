using System.ComponentModel.DataAnnotations;

namespace FruitablesFrontToBack.ViewModels.AccountVMs
{
    public class ResetPasswordVM
    {
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }


        public string UserId { get; set; }


        public string Token { get; set; }
    }
}
