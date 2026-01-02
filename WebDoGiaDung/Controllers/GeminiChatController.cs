using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json; // Thư viện có sẵn trong MVC 5

namespace WebDoGiaDung.Controllers
{
    public class GeminiChatController : Controller
    {
        // 1. Thay API KEY của bạn vào đây
        private const string apiKey = "AIzaSyDkROomxv6CsfcYo6985YzskZmMW79zfKc";
        private const string apiUrl = "https://gemini.google.com/app/af8dd8cacb01b8e1?hl=vi";

        // GET: GeminiChat (Giao diện chat)
        public ActionResult Index()
        {
            return View();
        }

        // POST: Xử lý gửi tin nhắn sang Google Gemini
        [HttpPost]
        public async Task<ActionResult> SendMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return Json(new { success = false, response = "Vui lòng nhập nội dung." });
            }

            try
            {
                using (var client = new HttpClient())
                {
                    // 2. Cấu trúc JSON theo chuẩn của Google Gemini
                    var requestBody = new
                    {
                        contents = new[]
                        {
                            new
                            {
                                parts = new[]
                                {
                                    new { text = message }
                                }
                            }
                        }
                    };

                    var jsonContent = JsonConvert.SerializeObject(requestBody);
                    var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // 3. Gọi API
                    var response = await client.PostAsync(apiUrl + apiKey, httpContent);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // 4. Phân tích kết quả trả về
                        dynamic jsonResponse = JsonConvert.DeserializeObject(responseString);
                        string reply = jsonResponse.candidates[0].content.parts[0].text;

                        // Format lại xuống dòng cho đẹp (nếu có)
                        reply = reply.Replace("\n", "<br/>");

                        return Json(new { success = true, response = reply });
                    }
                    else
                    {
                        return Json(new { success = false, response = "Lỗi từ Google: " + response.StatusCode });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, response = "Lỗi Server: " + ex.Message });
            }
        }
    }
}