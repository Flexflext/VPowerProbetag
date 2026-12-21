using System.ComponentModel.DataAnnotations;

namespace VPowerProbetag.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Login fehlt oder existiert nicht.")]
        public string Login {  get; set; }

        [Required(ErrorMessage = "Passwort ist fehlerhaft")]
        public string Password {  get; set; }
    }
}
