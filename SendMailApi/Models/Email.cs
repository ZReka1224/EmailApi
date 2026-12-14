using System.ComponentModel.DataAnnotations;

namespace SendMailApi.Models
{
    public class Email
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string To { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Body { get; set; } = string.Empty;

        public DateTime SentDate { get; set; } = DateTime.Now;
    }
}
