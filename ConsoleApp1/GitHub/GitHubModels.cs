using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ConsoleApp1.GitHub
{
    /// <summary>
    /// Represents a GitHub pull request.
    /// </summary>
    public class GitHubPullRequest
    {
        public int number { get; set; }
        public string title { get; set; }
        public string body { get; set; }
        public string state { get; set; }
        public GitHubUser user { get; set; }
        public GitHubBranch head { get; set; }
        public GitHubBranch @base { get; set; }
        public string html_url { get; set; }
        public DateTime created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public int additions { get; set; }
        public int deletions { get; set; }
        public int changed_files { get; set; }
    }

    /// <summary>
    /// Represents a GitHub user.
    /// </summary>
    public class GitHubUser
    {
        public string login { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string avatar_url { get; set; }
    }

    /// <summary>
    /// Represents a GitHub branch.
    /// </summary>
    public class GitHubBranch
    {
        public string @ref { get; set; }
        public string sha { get; set; }
        public GitHubRepo repo { get; set; }
    }

    /// <summary>
    /// Represents a GitHub repository.
    /// </summary>
    public class GitHubRepo
    {
        public string name { get; set; }
        public string full_name { get; set; }
    }

    /// <summary>
    /// Represents a file changed in a pull request.
    /// </summary>
    public class GitHubFile
    {
        public string filename { get; set; }
        public string status { get; set; }
        public int additions { get; set; }
        public int deletions { get; set; }
        public int changes { get; set; }
        public string patch { get; set; }
        public string blob_url { get; set; }
        public string raw_url { get; set; }
        public string contents_url { get; set; }
    }

    /// <summary>
    /// Represents a review comment for GitHub.
    /// </summary>
    public class GitHubReviewComment
    {
        public string path { get; set; }
        public int? position { get; set; }
        public int? line { get; set; }
        public string body { get; set; }
        public string side { get; set; } = "RIGHT";
    }
}