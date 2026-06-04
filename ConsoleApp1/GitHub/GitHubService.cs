using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ConsoleApp1.GitHub
{
    /// <summary>
    /// Service for interacting with GitHub API.
    /// </summary>
    public class GitHubService
    {
        private readonly string _accessToken;
        private readonly string _owner;
        private readonly string _repo;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="GitHubService"/> class.
        /// </summary>
        /// <param name="accessToken">GitHub personal access token.</param>
        /// <param name="owner">Repository owner (organization or user).</param>
        /// <param name="repo">Repository name.</param>
        public GitHubService(string accessToken, string owner, string repo)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new ArgumentException("Access token cannot be null or empty.", nameof(accessToken));
            }

            if (string.IsNullOrWhiteSpace(owner))
            {
                throw new ArgumentException("Owner cannot be null or empty.", nameof(owner));
            }

            if (string.IsNullOrWhiteSpace(repo))
            {
                throw new ArgumentException("Repository name cannot be null or empty.", nameof(repo));
            }

            _accessToken = accessToken;
            _owner = owner;
            _repo = repo;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Maxwell-Code-Review-Bot/1.0");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            _httpClient.BaseAddress = new Uri("https://api.github.com/");
        }

        /// <summary>
        /// Gets pull request information.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <returns>Pull request information.</returns>
        public GitHubPullRequest GetPullRequest(int prNumber)
        {
            return Task.Run(() => GetPullRequestAsync(prNumber)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Gets pull request information asynchronously.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <returns>Pull request information.</returns>
        public async Task<GitHubPullRequest> GetPullRequestAsync(int prNumber)
        {
            string url = $"repos/{_owner}/{_repo}/pulls/{prNumber}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<GitHubPullRequest>(json);
        }

        /// <summary>
        /// Gets files changed in a pull request.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <returns>List of changed files.</returns>
        public List<GitHubFile> GetPullRequestFiles(int prNumber)
        {
            return Task.Run(() => GetPullRequestFilesAsync(prNumber)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Gets files changed in a pull request asynchronously.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <returns>List of changed files.</returns>
        public async Task<List<GitHubFile>> GetPullRequestFilesAsync(int prNumber)
        {
            string url = $"repos/{_owner}/{_repo}/pulls/{prNumber}/files";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<GitHubFile>>(json);
        }

        /// <summary>
        /// Gets file content from a specific commit.
        /// </summary>
        /// <param name="filePath">File path in repository.</param>
        /// <param name="ref">Branch, tag, or commit SHA.</param>
        /// <returns>File content.</returns>
        public string GetFileContent(string filePath, string @ref = "main")
        {
            return Task.Run(() => GetFileContentAsync(filePath, @ref)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Gets file content from a specific commit asynchronously.
        /// </summary>
        /// <param name="filePath">File path in repository.</param>
        /// <param name="ref">Branch, tag, or commit SHA.</param>
        /// <returns>File content.</returns>
        public async Task<string> GetFileContentAsync(string filePath, string @ref = "main")
        {
            string url = $"repos/{_owner}/{_repo}/contents/{filePath}?ref={@ref}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            var content = JsonConvert.DeserializeObject<GitHubContent>(json);

            if (content.encoding == "base64")
            {
                byte[] data = Convert.FromBase64String(content.content.Replace("\n", ""));
                return Encoding.UTF8.GetString(data);
            }

            return content.content;
        }

        /// <summary>
        /// Posts a review comment on a pull request.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <param name="body">Comment body.</param>
        /// <param name="commitId">Commit SHA.</param>
        /// <param name="path">File path.</param>
        /// <param name="line">Line number.</param>
        public void PostReviewComment(int prNumber, string body, string commitId, string path, int line)
        {
            Task.Run(() => PostReviewCommentAsync(prNumber, body, commitId, path, line)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Posts a review comment on a pull request asynchronously.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <param name="body">Comment body.</param>
        /// <param name="commitId">Commit SHA.</param>
        /// <param name="path">File path.</param>
        /// <param name="line">Line number.</param>
        public async Task PostReviewCommentAsync(int prNumber, string body, string commitId, string path, int line)
        {
            string url = $"repos/{_owner}/{_repo}/pulls/{prNumber}/comments";

            var comment = new
            {
                body = body,
                commit_id = commitId,
                path = path,
                line = line
            };

            string json = JsonConvert.SerializeObject(comment);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Creates a pull request review.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <param name="body">Review body.</param>
        /// <param name="event">Review event (APPROVE, REQUEST_CHANGES, COMMENT).</param>
        /// <param name="comments">Review comments.</param>
        public void CreateReview(int prNumber, string body, string @event = "COMMENT", List<GitHubReviewComment> comments = null)
        {
            Task.Run(() => CreateReviewAsync(prNumber, body, @event, comments)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Creates a pull request review asynchronously.
        /// </summary>
        /// <param name="prNumber">Pull request number.</param>
        /// <param name="body">Review body.</param>
        /// <param name="event">Review event (APPROVE, REQUEST_CHANGES, COMMENT).</param>
        /// <param name="comments">Review comments.</param>
        public async Task CreateReviewAsync(int prNumber, string body, string @event = "COMMENT", List<GitHubReviewComment> comments = null)
        {
            string url = $"repos/{_owner}/{_repo}/pulls/{prNumber}/reviews";

            var review = new
            {
                body = body,
                @event = @event,
                comments = comments
            };

            string json = JsonConvert.SerializeObject(review);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
        }

        private class GitHubContent
        {
            public string content { get; set; }
            public string encoding { get; set; }
        }
    }
}