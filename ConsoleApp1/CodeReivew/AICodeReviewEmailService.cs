using ConsoleApp1.CodeReview;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Service for sending AI code review results via email.
    /// </summary>
    public class AICodeReviewEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _fromEmail;
        private readonly string _fromDisplayName;
        private readonly NetworkCredential _credentials;

        /// <summary>
        /// Initializes a new instance of the <see cref="AICodeReviewEmailService"/> class.
        /// </summary>
        /// <param name="smtpServer">The SMTP server address.</param>
        /// <param name="smtpPort">The SMTP port.</param>
        /// <param name="fromEmail">The sender email address.</param>
        /// <param name="fromDisplayName">The sender display name.</param>
        /// <param name="username">SMTP username (optional).</param>
        /// <param name="password">SMTP password (optional).</param>
        public AICodeReviewEmailService(
            string smtpServer,
            int smtpPort,
            string fromEmail,
            string fromDisplayName,
            string username = null,
            string password = null)
        {
            if (string.IsNullOrWhiteSpace(smtpServer))
            {
                throw new ArgumentException("SMTP server cannot be null or empty.", nameof(smtpServer));
            }

            if (string.IsNullOrWhiteSpace(fromEmail))
            {
                throw new ArgumentException("From email cannot be null or empty.", nameof(fromEmail));
            }

            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _fromEmail = fromEmail;
            _fromDisplayName = fromDisplayName ?? fromEmail;

            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                _credentials = new NetworkCredential(username, password);
            }
        }

        /// <summary>
        /// Sends an AI code review result via email.
        /// </summary>
        /// <param name="reviewResult">The AI code review result.</param>
        /// <param name="recipientEmail">The recipient email address.</param>
        /// <param name="recipientName">The recipient name (optional).</param>
        public void SendReview(AICodeReviewResult reviewResult, string recipientEmail, string recipientName = null)
        {
            if (reviewResult == null)
            {
                throw new ArgumentNullException(nameof(reviewResult));
            }

            if (string.IsNullOrWhiteSpace(recipientEmail))
            {
                throw new ArgumentException("Recipient email cannot be null or empty.", nameof(recipientEmail));
            }

            string subject = $"🤖 AI Code Review: {reviewResult.FileName} - Score: {reviewResult.OverallScore}/100";
            string body = GenerateEmailBody(reviewResult);

            SendEmail(recipientEmail, recipientName, subject, body);
        }

        private void SendEmail(string toEmail, string toName, string subject, string htmlBody)
        {
            using (var message = new MailMessage())
            {
                message.From = new MailAddress(_fromEmail, _fromDisplayName);
                message.To.Add(new MailAddress(toEmail, toName ?? toEmail));
                message.Subject = subject;
                message.Body = htmlBody;
                message.IsBodyHtml = true;
                message.Priority = MailPriority.Normal;

                using (var smtpClient = new SmtpClient(_smtpServer, _smtpPort))
                {
                    smtpClient.EnableSsl = true;

                    if (_credentials != null)
                    {
                        smtpClient.Credentials = _credentials;
                    }

                    smtpClient.Send(message);
                }
            }
        }

        private string GenerateEmailBody(AICodeReviewResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><body>");
            sb.AppendLine($"<h2>AI Code Review: {result.FileName}</h2>");
            sb.AppendLine($"<p><strong>Score:</strong> {result.OverallScore}/100</p>");
            sb.AppendLine($"<p><strong>Summary:</strong> {result.Summary}</p>");
            sb.AppendLine($"<h3>Issues Found: {result.Issues.Count}</h3>");
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }
    }
}