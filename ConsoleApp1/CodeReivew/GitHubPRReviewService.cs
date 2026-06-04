using ConsoleApp1.CodeReview;
using ConsoleApp1.GitHub;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Service for performing AI-powered code reviews on GitHub pull requests.
    /// </summary>
    public class GitHubPRReviewService
    {
        private readonly GitHubService _githubService;
        private readonly AICodeReviewService _aiReviewService;
        private readonly AICodeReviewEmailService _emailService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GitHubPRReviewService"/> class.
        /// </summary>
        /// <param name="githubAccessToken">GitHub personal access token.</param>
        /// <param name="owner">Repository owner.</param>
        /// <param name="repo">Repository name.</param>
        /// <param name="openAIApiKey">OpenAI API key.</param>
        /// <param name="azureEndpoint">Azure OpenAI endpoint (optional).</param>
        /// <param name="model">AI model to use.</param>
        /// <param name="isAzure">Whether to use Azure OpenAI.</param>
        /// <param name="smtpServer">SMTP server address.</param>
        /// <param name="smtpPort">SMTP port.</param>
        /// <param name="fromEmail">Sender email address.</param>
        /// <param name="smtpUsername">SMTP username (optional).</param>
        /// <param name="smtpPassword">SMTP password (optional).</param>
        public GitHubPRReviewService(
            string githubAccessToken,
            string owner,
            string repo,
            string openAIApiKey,
            string azureEndpoint = null,
            string model = "gpt-4",
            bool isAzure = false,
            string smtpServer = "smtp.office365.com",
            int smtpPort = 587,
            string fromEmail = "codereview@yourcompany.com",
            string smtpUsername = null,
            string smtpPassword = null)
        {
            _githubService = new GitHubService(githubAccessToken, owner, repo);
            _aiReviewService = new AICodeReviewService(openAIApiKey, azureEndpoint, model, isAzure);
            _emailService = new AICodeReviewEmailService(smtpServer, smtpPort, fromEmail, "Maxwell AI Code Review", smtpUsername, smtpPassword);
        }

        /// <summary>
        /// Reviews a pull request with AI and posts comments to GitHub.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <param name="sendEmail">Whether to send email notification.</param>
        /// <param name="postToGitHub">Whether to post review to GitHub.</param>
        /// <returns>Review result.</returns>
        public PRReviewResult ReviewPullRequest(int prNumber, bool sendEmail = true, bool postToGitHub = true)
        {
            Console.WriteLine($"=== Reviewing Pull Request #{prNumber} ===");
            Console.WriteLine();

            // Get PR information
            Console.WriteLine("Fetching PR information...");
            var pr = _githubService.GetPullRequest(prNumber);
            Console.WriteLine($"PR: {pr.title}");
            Console.WriteLine($"Author: {pr.user.login}");
            Console.WriteLine($"Files changed: {pr.changed_files}");
            Console.WriteLine($"Additions: {pr.additions} | Deletions: {pr.deletions}");
            Console.WriteLine();

            // Get changed files
            Console.WriteLine("Fetching changed files...");
            var files = _githubService.GetPullRequestFiles(prNumber);
            var csharpFiles = files.Where(f => f.filename.EndsWith(".cs") && f.status != "removed").ToList();
            Console.WriteLine($"C# files to review: {csharpFiles.Count}");
            Console.WriteLine();

            var result = new PRReviewResult
            {
                PullRequestNumber = prNumber,
                PullRequestTitle = pr.title,
                Author = pr.user.login,
                AuthorEmail = pr.user.email,
                ReviewDate = DateTime.Now,
                FilesReviewed = csharpFiles.Count
            };

            // Review each C# file
            foreach (var file in csharpFiles)
            {
                try
                {
                    Console.WriteLine($"Reviewing: {file.filename}");

                    // Get file content
                    string code = _githubService.GetFileContent(file.filename, pr.head.sha);

                    // Build context
                    string context = BuildReviewContext(pr, file);

                    // Perform AI review
                    var fileReview = _aiReviewService.ReviewCode(code, file.filename, context);
                    result.AddFileReview(fileReview);

                    Console.WriteLine($"  Issues found: {fileReview.Issues.Count} (Critical: {fileReview.CriticalCount}, High: {fileReview.HighCount})");
                    Console.WriteLine($"  Score: {fileReview.OverallScore}/100");
                    Console.WriteLine();

                    // Post comments to GitHub
                    if (postToGitHub && fileReview.Issues.Count > 0)
                    {
                        PostReviewCommentsToGitHub(prNumber, pr.head.sha, file.filename, fileReview);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Error reviewing {file.filename}: {ex.Message}");
                    result.AddError(file.filename, ex.Message);
                }
            }

            // Create overall review summary
            if (postToGitHub)
            {
                PostReviewSummaryToGitHub(prNumber, result);
            }

            // Send email notification
            if (sendEmail && !string.IsNullOrWhiteSpace(pr.user.email))
            {
                SendReviewEmail(result, pr.user.email, pr.user.name ?? pr.user.login);
            }

            Console.WriteLine("=== Review Complete ===");
            Console.WriteLine($"Total Issues: {result.TotalIssues}");
            Console.WriteLine($"Average Score: {result.AverageScore}/100");
            Console.WriteLine();

            return result;
        }

        private string BuildReviewContext(GitHubPullRequest pr, GitHubFile file)
        {
            var sb = new StringBuilder();

            sb.AppendLine("**Pull Request Context:**");
            sb.AppendLine($"- PR Title: {pr.title}");
            sb.AppendLine($"- PR Description: {pr.body}");
            sb.AppendLine($"- File: {file.filename}");
            sb.AppendLine($"- Status: {file.status}");
            sb.AppendLine($"- Changes: +{file.additions} -{file.deletions}");
            sb.AppendLine();
            sb.AppendLine("**Project Standards:**");
            sb.AppendLine("- Target Framework: .NET Framework 4.7.2");
            sb.AppendLine("- Language: C# 7.3");
            sb.AppendLine("- Architecture: DevForce + CAB (Composite Application Block)");
            sb.AppendLine("- Naming: Use EPD property descriptors, _camelCase for private fields");
            sb.AppendLine("- Documentation: XML comments required for public methods");
            sb.AppendLine("- Avoid: async/await (unless already present), newer C# features");

            return sb.ToString();
        }

        private void PostReviewCommentsToGitHub(int prNumber, string commitId, string filePath, AICodeReviewResult fileReview)
        {
            try
            {
                var comments = new List<GitHubReviewComment>();

                // Only post critical and high severity issues
                var criticalIssues = fileReview.Issues
                    .Where(i => i.Severity == IssueSeverity.Critical || i.Severity == IssueSeverity.High)
                    .Take(10); // Limit to avoid spam

                foreach (var issue in criticalIssues)
                {
                    string commentBody = FormatIssueComment(issue);

                    comments.Add(new GitHubReviewComment
                    {
                        path = filePath,
                        line = issue.Line,
                        body = commentBody
                    });
                }

                if (comments.Count > 0)
                {
                    Console.WriteLine($"  Posting {comments.Count} comments to GitHub...");

                    // Note: GitHub API may require adjustment based on your setup
                    foreach (var comment in comments)
                    {
                        try
                        {
                            _githubService.PostReviewComment(prNumber, comment.body, commitId, comment.path, comment.line.Value);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"  Warning: Could not post comment at line {comment.line}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error posting comments: {ex.Message}");
            }
        }

        private string FormatIssueComment(AICodeReviewIssue issue)
        {
            var sb = new StringBuilder();

            string emoji = GetSeverityEmoji(issue.Severity);
            sb.AppendLine($"{emoji} **{issue.Severity}: {issue.Category}**");
            sb.AppendLine();
            sb.AppendLine(issue.Message);
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(issue.Recommendation))
            {
                sb.AppendLine("**💡 Recommendation:**");
                sb.AppendLine(issue.Recommendation);
                sb.AppendLine();
            }

            if (!string.IsNullOrWhiteSpace(issue.FixedCode))
            {
                sb.AppendLine("**✅ Suggested Fix:**");
                sb.AppendLine("```csharp");
                sb.AppendLine(issue.FixedCode);
                sb.AppendLine("```");
            }

            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine("*🤖 Generated by Maxwell AI Code Review*");

            return sb.ToString();
        }

        private void PostReviewSummaryToGitHub(int prNumber, PRReviewResult result)
        {
            try
            {
                var sb = new StringBuilder();

                sb.AppendLine("## 🤖 AI Code Review Summary");
                sb.AppendLine();
                sb.AppendLine($"**Files Reviewed:** {result.FilesReviewed}");
                sb.AppendLine($"**Average Score:** {result.AverageScore}/100");
                sb.AppendLine($"**Total Issues:** {result.TotalIssues}");
                sb.AppendLine();

                sb.AppendLine("### 📊 Issue Breakdown");
                sb.AppendLine($"- 🔴 **Critical:** {result.TotalCritical}");
                sb.AppendLine($"- 🟠 **High:** {result.TotalHigh}");
                sb.AppendLine($"- 🟡 **Medium:** {result.TotalMedium}");
                sb.AppendLine($"- 🟢 **Low:** {result.TotalLow}");
                sb.AppendLine();

                if (result.FileReviews.Count > 0)
                {
                    sb.AppendLine("### 📁 File Scores");
                    foreach (var fileReview in result.FileReviews.OrderBy(f => f.OverallScore))
                    {
                        string emoji = GetScoreEmoji(fileReview.OverallScore);
                        sb.AppendLine($"- {emoji} **{fileReview.FileName}**: {fileReview.OverallScore}/100 ({fileReview.Issues.Count} issues)");
                    }
                    sb.AppendLine();
                }

                string reviewEvent = "COMMENT";
                if (result.TotalCritical > 0)
                {
                    sb.AppendLine("⚠️ **Action Required:** Critical issues found that must be addressed.");
                    reviewEvent = "REQUEST_CHANGES";
                }
                else if (result.AverageScore >= 85)
                {
                    sb.AppendLine("✅ **Great work!** Code quality is excellent.");
                    reviewEvent = "APPROVE";
                }

                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine($"*Review completed on {DateTime.Now:MMMM dd, yyyy 'at' h:mm tt}*");

                Console.WriteLine("Posting review summary to GitHub...");
                _githubService.CreateReview(prNumber, sb.ToString(), reviewEvent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error posting summary: {ex.Message}");
            }
        }

        private void SendReviewEmail(PRReviewResult result, string recipientEmail, string recipientName)
        {
            try
            {
                Console.WriteLine($"Sending review email to {recipientEmail}...");

                var emailBody = GeneratePRReviewEmail(result);

                // Use the existing email service but customize subject
                var emailService = new AICodeReviewEmailService(
                    _emailService.GetType().GetField("_smtpServer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_emailService)?.ToString() ?? "smtp.office365.com",
                    587,
                    "codereview@yourcompany.com",
                    "Maxwell AI Code Review");

                // Send email for the first file (or create aggregate)
                if (result.FileReviews.Count > 0)
                {
                    // Create an aggregate review result
                    var aggregateReview = CreateAggregateReview(result);
                    emailService.SendReview(aggregateReview, recipientEmail, recipientName);
                }

                Console.WriteLine("Email sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }

        private AICodeReviewResult CreateAggregateReview(PRReviewResult prResult)
        {
            var aggregate = new AICodeReviewResult
            {
                FileName = $"PR #{prResult.PullRequestNumber}: {prResult.PullRequestTitle}",
                ReviewDate = prResult.ReviewDate,
                Summary = BuildAggregateSummary(prResult),
                OverallScore = prResult.AverageScore,
                EstimatedFixTime = EstimateFixTime(prResult)
            };

            // Aggregate all issues
            foreach (var fileReview in prResult.FileReviews)
            {
                foreach (var issue in fileReview.Issues)
                {
                    aggregate.AddIssue(new AICodeReviewIssue
                    {
                        Severity = issue.Severity,
                        Category = $"{fileReview.FileName} - {issue.Category}",
                        Line = issue.Line,
                        Message = issue.Message,
                        CodeSnippet = issue.CodeSnippet,
                        Recommendation = issue.Recommendation,
                        FixedCode = issue.FixedCode
                    });
                }

                // Add positive aspects
                if (fileReview.PositiveAspects != null)
                {
                    aggregate.PositiveAspects.AddRange(fileReview.PositiveAspects);
                }
            }

            return aggregate;
        }

        private string BuildAggregateSummary(PRReviewResult result)
        {
            var sb = new StringBuilder();

            sb.Append($"Reviewed {result.FilesReviewed} file(s) in PR #{result.PullRequestNumber}. ");

            if (result.TotalCritical > 0)
            {
                sb.Append($"Found {result.TotalCritical} critical issue(s) that require immediate attention. ");
            }
            else if (result.AverageScore >= 85)
            {
                sb.Append("Overall code quality is excellent. ");
            }
            else if (result.AverageScore >= 70)
            {
                sb.Append("Code quality is good with some areas for improvement. ");
            }
            else
            {
                sb.Append("Code needs significant improvements before merge. ");
            }

            sb.Append($"Average quality score: {result.AverageScore}/100.");

            return sb.ToString();
        }

        private string EstimateFixTime(PRReviewResult result)
        {
            int totalMinutes = 0;

            totalMinutes += result.TotalCritical * 15;
            totalMinutes += result.TotalHigh * 10;
            totalMinutes += result.TotalMedium * 5;
            totalMinutes += result.TotalLow * 2;

            if (totalMinutes < 30)
            {
                return $"{totalMinutes} minutes";
            }
            else if (totalMinutes < 120)
            {
                return $"{totalMinutes / 60.0:F1} hours";
            }
            else
            {
                return $"{totalMinutes / 60} hours";
            }
        }

        private string GeneratePRReviewEmail(PRReviewResult result)
        {
            // Email generation is handled by AICodeReviewEmailService
            return string.Empty;
        }

        private string GetSeverityEmoji(IssueSeverity severity)
        {
            switch (severity)
            {
                case IssueSeverity.Critical:
                    return "🔴";
                case IssueSeverity.High:
                    return "🟠";
                case IssueSeverity.Medium:
                    return "🟡";
                case IssueSeverity.Low:
                    return "🟢";
                default:
                    return "⚪";
            }
        }

        private string GetScoreEmoji(int score)
        {
            if (score >= 90) return "🌟";
            if (score >= 75) return "✅";
            if (score >= 60) return "👍";
            if (score >= 40) return "⚠️";
            return "🔴";
        }
    }
}