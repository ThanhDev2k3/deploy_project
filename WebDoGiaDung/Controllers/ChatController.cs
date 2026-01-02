using System.Threading.Tasks;
using System.Web.Mvc;
using WebDoGiaDung.Services;

namespace WebDoGiaDung.Controllers
{
    public class ChatController : Controller
    {
        // Service gọi AI
        private readonly ChatService _chatService = new ChatService();

        // POST: /Chat/GetResponse
        [HttpPost]
        public async Task<ActionResult> GetResponse(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return Json(new { Response = "Lỗi: Server nhận được câu hỏi rỗng." });
            }

            var aiAnswer = await _chatService.GetAnswerFromAI(prompt);
            return Json(new { Response = aiAnswer });
        }
    }
}
