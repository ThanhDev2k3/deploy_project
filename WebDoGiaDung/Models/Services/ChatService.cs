using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDoGiaDung.Models.EF;
using WebDoGiaDung.Models;

namespace WebDoGiaDung.Services
{
    // Chat gợi ý sản phẩm nội bộ (không gọi AI).
    public class ChatService
    {
        public Task<string> GetAnswerFromAI(string userMessage)
        {
            // Dùng lại tên hàm cũ để không phải sửa controller/front-end.
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return Task.FromResult("Bạn vui lòng mô tả sản phẩm hoặc nhu cầu (ví dụ: \"nồi chiên không dầu\", \"tủ lạnh 2 cánh\").");
            }

            var keywords = ExtractKeywords(userMessage);

            using (var db = new ApplicationDbContext())
            {
                var query = db.Products.Where(p => p.IsActive);

                if (keywords.Any())
                {
                    foreach (var kw in keywords)
                    {
                        var k = kw;
                        query = query.Where(p =>
                            p.Title.Contains(k) ||
                            p.Alias.Contains(k) ||
                            p.ProductCode.Contains(k) ||
                            p.ProductCategory.Title.Contains(k));
                    }
                }

                var items = query
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(5)
                    .ToList();

                if (!items.Any())
                {
                    items = db.Products.Where(p => p.IsActive)
                        .OrderByDescending(p => p.CreatedDate)
                        .Take(5)
                        .ToList();
                }

                var sb = new StringBuilder();
                if (items.Any())
                {
                    sb.AppendLine("<div class='chat-suggest-title'>Mình gợi ý vài sản phẩm cho bạn:</div>");
                    sb.AppendLine("<div class='chat-suggest-list'>");
                    foreach (var p in items)
                    {
                        var price = p.Price.ToString("n0") + " đ";
                        var sale = (p.PriceSale.HasValue && p.PriceSale > 0) ? $"{p.PriceSale.Value:n0} đ" : "";
                        var link = $"/chi-tiet/{(string.IsNullOrEmpty(p.Alias) ? p.Title : p.Alias)}-p{p.Id}";
                        var img = p.ProductImage.FirstOrDefault(i => i.IsDefault)?.Image ?? p.Image ?? "/Content/assets/images/product_1.png";

                        sb.AppendLine("<div class='chat-suggest-card'>");
                        sb.AppendLine($"  <a href='{link}' class='chat-suggest-thumb'><img src='{img}' alt='{p.Title}' loading='lazy'/></a>");
                        sb.AppendLine("  <div class='chat-suggest-info'>");
                        sb.AppendLine($"    <a class='chat-suggest-name' href='{link}'>{p.Title}</a>");
                        sb.AppendLine($"    <div class='chat-suggest-price'>Giá: {price}</div>");
                        if (!string.IsNullOrEmpty(sale))
                        {
                            sb.AppendLine($"    <div class='chat-suggest-sale'>KM: {sale}</div>");
                        }
                        sb.AppendLine("  </div>");
                        sb.AppendLine("</div>");
                    }
                    sb.AppendLine("</div>");
                    sb.AppendLine("<div class='chat-suggest-footer'>Bạn cần mình lọc thêm theo giá hoặc danh mục nào không?</div>");
                }
                else
                {
                    sb.AppendLine("Hiện chưa tìm thấy sản phẩm phù hợp. Bạn thử mô tả rõ hơn nhé.");
                }

                return Task.FromResult(sb.ToString().Trim());
            }
        }

        private List<string> ExtractKeywords(string message)
        {
            var separators = new[] { ' ', ',', '.', ';', ':', '/', '\\', '-', '_' };
            return message
                .ToLowerInvariant()
                .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => x.Length >= 2)
                .Distinct()
                .Take(5)
                .ToList();
        }
    }
}
