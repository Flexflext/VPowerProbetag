namespace VPowerProbetag.Models
{
    public class UserEditModel
    {
        /// <summary>0 bei einem neuen Benutzer.</summary>
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? PasswordConfirm { get; set; }
    }
}
