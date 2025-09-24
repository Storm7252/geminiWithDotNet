using System.Diagnostics;
using chatbotgemini.Models;
using Microsoft.AspNetCore.Mvc;

namespace chatbotgemini.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly GeminiChatService chatService;

        public HomeController(ILogger<HomeController> logger,GeminiChatService chatService)
        {
            _logger = logger;
            this.chatService = chatService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
       // [Route("/sendmessage")]
        public async Task<IActionResult> sendmessage([FromBody] MessageModel message)
        {
            var  response= await chatService.getchatresponse(message.Message);
            return Json(new { response });
        }

       

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public class MessageModel
        {
            public string Message { get; set; }
        }
    }
}
