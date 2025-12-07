using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;
using System.Diagnostics;

namespace FashionShop.Web.Services
{
    /// <summary>
    /// Triển khai giả cho IEmailSender.
    /// Trong môi trường Production, lớp này sẽ được thay thế bằng dịch vụ gửi email thực tế
    /// như SendGrid, MailKit hoặc AWS SES.
    /// </summary>
    public class EmailSender : IEmailSender
    {
        // IEmailSender chỉ yêu cầu triển khai một phương thức duy nhất: SendEmailAsync
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Để kiểm tra, ta ghi thông tin email ra cửa sổ Debug/Console
            Debug.WriteLine("================================================");
            Debug.WriteLine($"EMAIL SENDER MOCK - To: {email}");
            Debug.WriteLine($"Subject: {subject}");
            // Chỉ hiển thị một phần nội dung để tránh log quá dài
            Debug.WriteLine($"Body Snippet: {htmlMessage.Substring(0, System.Math.Min(htmlMessage.Length, 150))}...");
            Debug.WriteLine("================================================");

            // Trả về Task hoàn thành để báo hiệu tác vụ gửi email (giả định) đã xong
            return Task.CompletedTask;
        }
    }
}