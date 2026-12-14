using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using SendMailApi.Models;
using SendMailApi.Models.DTOs;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public Send(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<object> SaveEmail(SendMailDto sendMailDto)
        {
            var newEmail = new Email
            {
                To = sendMailDto.To,
                Subject = sendMailDto.Subject,
                Body = sendMailDto.Body,
                SentDate = DateTime.Now
            };

            await _context.Emails.AddAsync(newEmail);
            await _context.SaveChangesAsync();

            return new
            {
                message = "Sikeres mentés az adatbázisba!",
                result = newEmail
            };
        }

        
        public async Task SendMail(SendMailDto sendMailDto)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSetting:EmailUserName").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDto.To));
            email.Subject = sendMailDto.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDto.Body };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_configuration.GetSection("EmailSetting:EmailHost").Value!, 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_configuration.GetSection("EmailSetting:EmailUserName").Value!, _configuration.GetSection("EmailSetting:EmailPassword").Value!);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

             
            await SaveEmail(sendMailDto);
        }
    }
}
