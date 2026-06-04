using ConsoleApp1.CodeReview;
using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Demonstrates GitHub PR AI code review functionality.
    /// </summary>
    public class GitHubPRReviewDemo
    {
        /// <summary>
        /// Reviews a GitHub pull request with AI and sends email.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <param name="githubToken">GitHub personal access token.</param>
        /// <param name="openAIApiKey">OpenAI API key.</param>
        /// <param name="owner">Repository owner (default: Trimble-Construction).</param>
        /// <param name="repo">Repository name (default: MidMarketPC).</param>
        /// <param name="postToGitHub">Whether to post comments to GitHub.</param>
        /// <param name="sendEmail">Whether to send email notification.</param>
        public static void ReviewPullRequest(
            int prNumber,
            string githubToken,
            string openAIApiKey,
            string owner = "Trimble-Construction",
            string repo = "MidMarketPC",
            bool postToGitHub = true,
            bool sendEmail = true)
        {
            try
            {
                Console.WriteLine("=== GitHub PR AI Review Demo ===");
                Console.WriteLine();

                var service = new GitHubPRReviewService(
                    githubAccessToken: githubToken,
                    owner: owner,
                    repo: repo,
                    openAIApiKey: openAIApiKey,
                    model: "gpt-4",
                    isAzure: false,
                    smtpServer: "smtp.office365.com",
                    smtpPort: 587,
                    fromEmail: "codereview@viewpoint.com",
                    smtpUsername: null,
                    smtpPassword: null);

                var result = service.ReviewPullRequest(prNumber, sendEmail, postToGitHub);

                Console.WriteLine("=== Review Summary ===");
                Console.WriteLine($"PR #{result.PullRequestNumber}: {result.PullRequestTitle}");
                Console.WriteLine($"Author: {result.Author}");
                Console.WriteLine($"Files Reviewed: {result.FilesReviewed}");
                Console.WriteLine($"Average Score: {result.AverageScore}/100");
                Console.WriteLine($"Total Issues: {result.TotalIssues}");
                Console.WriteLine($"  Critical: {result.TotalCritical}");
                Console.WriteLine($"  High: {result.TotalHigh}");
                Console.WriteLine($"  Medium: {result.TotalMedium}");
                Console.WriteLine($"  Low: {result.TotalLow}");
                Console.WriteLine();

                if (result.Errors.Count > 0)
                {
                    Console.WriteLine("=== Errors ===");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"  {error}");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("=== Demo Complete ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
    }
}