using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace BeEspectro.Services
{
	public class SmtpSettings
	{
		public string Host { get; set; } = "";
		public int Port { get; set; }
		public bool EnableSsl { get; set; }
		public string User { get; set; } = "";
		public string Password { get; set; } = "";
		public string From { get; set; } = "";
	}

	public interface IEmailService
	{
		Task SendAsync(string to, string subject, string htmlBody);
	}

	public class EmailService : IEmailService
	{
		private readonly SmtpSettings _cfg;
		public EmailService(IOptions<SmtpSettings> cfg) => _cfg = cfg.Value;

		public async Task SendAsync(string to, string subject, string htmlBody)
		{
			using var client = new SmtpClient(_cfg.Host, _cfg.Port)
			{
				EnableSsl = _cfg.EnableSsl,
				Credentials = new NetworkCredential(_cfg.User, _cfg.Password)
			};

			var mail = new MailMessage
			{
				From = new MailAddress(_cfg.From),
				Subject = subject,
				Body = htmlBody,
				IsBodyHtml = true
			};
			mail.To.Add(new MailAddress(to));

			await client.SendMailAsync(mail);
		}
	}
}
