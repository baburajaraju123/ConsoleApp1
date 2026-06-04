using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Review your current PR
            //GitHubPRReviewDemo.ReviewPullRequest(
            //    prNumber: 1234, // Your PR number
            //    githubToken: "ghp_your_github_token",
            //    openAIApiKey: "sk-your-openai-key",
            //    owner: "Trimble-Construction",
            //    repo: "MidMarketPC",
            //    postToGitHub: true,
            //    sendEmail: true
            //); 
            GitHubPRReviewDemo.ReviewPullRequest(
                prNumber: 1234,
                githubToken: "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",
                openAIApiKey: "sk-your-key",
                postToGitHub: false,  // Don't post to GitHub
                sendEmail: true       // Only send email
            );
        }
    }
}
