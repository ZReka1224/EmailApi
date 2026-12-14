using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailApi.Models.DTOs;
using SendMailApi.Services.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace SendMailApi.Models
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }
        [HttpPost]
        public  async Task<IActionResult> SendMail(SendMailDto sendMailDto)
        {
           await send.SendMail(sendMailDto);
            var result = await send.SaveEmail(sendMailDto);
           return StatusCode(201, new { message = "Sikeres küldés", data = result});
        }
        
    }
}
