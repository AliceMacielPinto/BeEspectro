namespace BeEspectro.Models
{
    public class Login2FARequest
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class SendTwoFactorCodeRequest
    {
        public string Email { get; set; } = "";
    }

    public class VerifyTwoFactorCodeRequest
    {
        public string Email { get; set; } = "";
        public string Code { get; set; } = "";
    }
}
