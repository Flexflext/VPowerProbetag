namespace VPowerProbetag.Models
{
    public class UserEditModel
    {
        public string Login { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? PasswordConfirm { get; set; }
    }
}
