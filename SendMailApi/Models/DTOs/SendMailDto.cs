using System.ComponentModel.DataAnnotations;

namespace SendMailApi.Models.DTOs
{
    public class SendMailDto
    {
        [Required]
        [EmailAddress]
        public string To { get; set; } = string.Empty;
        [Required]
        public string Subject { get; set; } = string.Empty;
        [Required]
        public string Body { get; set; } = string.Empty;

    }
}
