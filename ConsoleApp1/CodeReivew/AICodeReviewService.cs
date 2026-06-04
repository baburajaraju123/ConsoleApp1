using ConsoleApp1.CodeReview;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Service for performing AI-powered code reviews using OpenAI or Azure OpenAI.
    /// </summary>
    public class AICodeReviewService
    {
        private readonly string _apiKey;
        private readonly string _endpoint;
        private readonly string _model;
        private readonly bool _isAzure;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="AICodeReviewService"/> class.
        /// </summary>
        /// <param name="apiKey">The API key for authentication.</param>
        /// <param name="endpoint">The API endpoint (Azure OpenAI only).</param>
        /// <param name="model">The model to use (e.g., gpt-4, gpt-3.5-turbo).</param>
        /// <param name="isAzure">Whether to use Azure OpenAI (true) or OpenAI (false).</param>
        public AICodeReviewService(string apiKey, string endpoint = null, string model = "gpt-4", bool isAzure = false)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API key cannot be null or empty.", nameof(apiKey));
            }

            _apiKey = apiKey;
            _endpoint = endpoint;
            _model = model ?? "gpt-4";
            _isAzure = isAzure;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(2);
        }

        /// <summary>
        /// Performs an AI-powered code review.
        /// </summary>
        /// <param name="code">The source code to review.</param>
        /// <param name="fileName">The name of the file being reviewed.</param>
        /// <param name="projectContext">Optional project context information.</param>
        /// <returns>A structured code review result.</returns>
        public AICodeReviewResult ReviewCode(string code, string fileName, string projectContext = null)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Code cannot be null or empty.", nameof(code));
            }

            // Synchronous wrapper for async operation
            return Task.Run(() => ReviewCodeAsync(code, fileName, projectContext)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Performs an AI-powered code review asynchronously.
        /// </summary>
        /// <param name="code">The source code to review.</param>
        /// <param name="fileName">The name of the file being reviewed.</param>
        /// <param name="projectContext">Optional project context information.</param>
        /// <returns>A structured code review result.</returns>
        public async Task<AICodeReviewResult> ReviewCodeAsync(string code, string fileName, string projectContext = null)
        {
            string prompt = BuildReviewPrompt(code, fileName, projectContext);
            string response = await CallAIServiceAsync(prompt);
            return ParseAIResponse(response, fileName);
        }

        private string BuildReviewPrompt(string code, string fileName, string projectContext)
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are an expert code reviewer specializing in C# .NET Framework 4.7.2 applications.");
            sb.AppendLine("Perform a comprehensive code review of the following code and provide structured feedback.");
            sb.AppendLine();
            sb.AppendLine("Focus on:");
            sb.AppendLine("1. **Critical Issues**: Bugs, security vulnerabilities, null reference risks");
            sb.AppendLine("2. **Code Quality**: Naming conventions, typos, grammar in identifiers");
            sb.AppendLine("3. **Documentation**: Missing XML comments, unclear parameter descriptions");
            sb.AppendLine("4. **Best Practices**: Unnecessary complexity, verbose code, performance issues");
            sb.AppendLine("5. **Maintainability**: Long methods, unclear logic, magic numbers");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(projectContext))
            {
                sb.AppendLine("**Project Context:**");
                sb.AppendLine(projectContext);
                sb.AppendLine();
            }

            sb.AppendLine($"**File Name:** {fileName}");
            sb.AppendLine();
            sb.AppendLine("**Code to Review:**");
            sb.AppendLine("```csharp");
            sb.AppendLine(code);
            sb.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine("Please provide your review in the following JSON format:");
            sb.AppendLine("{");
            sb.AppendLine("  \"summary\": \"Overall assessment\",");
            sb.AppendLine("  \"issues\": [");
            sb.AppendLine("    {");
            sb.AppendLine("      \"severity\": \"Critical|High|Medium|Low\",");
            sb.AppendLine("      \"category\": \"Bug|Security|Naming|Documentation|Performance|Complexity|BestPractice\",");
            sb.AppendLine("      \"line\": <line_number>,");
            sb.AppendLine("      \"message\": \"Issue description\",");
            sb.AppendLine("      \"codeSnippet\": \"Problematic code\",");
            sb.AppendLine("      \"recommendation\": \"How to fix\",");
            sb.AppendLine("      \"fixedCode\": \"Corrected code example\"");
            sb.AppendLine("    }");
            sb.AppendLine("  ],");
            sb.AppendLine("  \"positiveAspects\": [\"Good practices found\"],");
            sb.AppendLine("  \"overallScore\": 85,");
            sb.AppendLine("  \"estimatedFixTime\": \"30 minutes\"");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private async Task<string> CallAIServiceAsync(string prompt)
        {
            try
            {
                if (_isAzure)
                {
                    return await CallAzureOpenAIAsync(prompt);
                }
                else
                {
                    return await CallOpenAIAsync(prompt);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"AI service call failed: {ex.Message}", ex);
            }
        }

        private async Task<string> CallOpenAIAsync(string prompt)
        {
            var request = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = "You are an expert C# code reviewer." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = 2000
            };

            string jsonRequest = JsonConvert.SerializeObject(request);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(jsonResponse);

            return result.choices[0].message.content.ToString();
        }

        private async Task<string> CallAzureOpenAIAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(_endpoint))
            {
                throw new InvalidOperationException("Azure OpenAI endpoint is required.");
            }

            var request = new
            {
                messages = new[]
                {
                    new { role = "system", content = "You are an expert C# code reviewer." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = 2000
            };

            string jsonRequest = JsonConvert.SerializeObject(request);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("api-key", _apiKey);

            string url = $"{_endpoint}/openai/deployments/{_model}/chat/completions?api-version=2024-02-15-preview";
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(jsonResponse);

            return result.choices[0].message.content.ToString();
        }

        private AICodeReviewResult ParseAIResponse(string response, string fileName)
        {
            try
            {
                // Try to extract JSON from markdown code blocks if present
                string jsonContent = response;
                if (response.Contains("```json"))
                {
                    int startIndex = response.IndexOf("```json") + 7;
                    int endIndex = response.IndexOf("```", startIndex);
                    if (endIndex > startIndex)
                    {
                        jsonContent = response.Substring(startIndex, endIndex - startIndex).Trim();
                    }
                }
                else if (response.Contains("```"))
                {
                    int startIndex = response.IndexOf("```") + 3;
                    int endIndex = response.IndexOf("```", startIndex);
                    if (endIndex > startIndex)
                    {
                        jsonContent = response.Substring(startIndex, endIndex - startIndex).Trim();
                    }
                }

                var aiResult = JsonConvert.DeserializeObject<AIReviewResponse>(jsonContent);

                var result = new AICodeReviewResult
                {
                    FileName = fileName,
                    ReviewDate = DateTime.Now,
                    Summary = aiResult.summary ?? "No summary provided",
                    OverallScore = aiResult.overallScore,
                    EstimatedFixTime = aiResult.estimatedFixTime ?? "Unknown",
                    PositiveAspects = aiResult.positiveAspects ?? new System.Collections.Generic.List<string>()
                };

                if (aiResult.issues != null)
                {
                    foreach (var issue in aiResult.issues)
                    {
                        result.AddIssue(new AICodeReviewIssue
                        {
                            Severity = ParseSeverity(issue.severity),
                            Category = issue.category ?? "General",
                            Line = issue.line,
                            Message = issue.message ?? "No description",
                            CodeSnippet = issue.codeSnippet,
                            Recommendation = issue.recommendation ?? "Review and fix",
                            FixedCode = issue.fixedCode
                        });
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                // Fallback: create a basic result with the raw response
                var result = new AICodeReviewResult
                {
                    FileName = fileName,
                    ReviewDate = DateTime.Now,
                    Summary = "AI review completed. Parse error occurred.",
                    RawResponse = response
                };

                result.AddIssue(new AICodeReviewIssue
                {
                    Severity = IssueSeverity.Low,
                    Category = "ParseError",
                    Message = $"Could not parse AI response: {ex.Message}",
                    Recommendation = "Review the raw AI response manually."
                });

                return result;
            }
        }

        private IssueSeverity ParseSeverity(string severity)
        {
            if (string.IsNullOrWhiteSpace(severity))
            {
                return IssueSeverity.Medium;
            }

            switch (severity.ToLower())
            {
                case "critical":
                    return IssueSeverity.Critical;
                case "high":
                    return IssueSeverity.High;
                case "medium":
                    return IssueSeverity.Medium;
                case "low":
                    return IssueSeverity.Low;
                default:
                    return IssueSeverity.Medium;
            }
        }

        private class AIReviewResponse
        {
            public string summary { get; set; }
            public System.Collections.Generic.List<IssueResponse> issues { get; set; }
            public System.Collections.Generic.List<string> positiveAspects { get; set; }
            public int overallScore { get; set; }
            public string estimatedFixTime { get; set; }
        }

        private class IssueResponse
        {
            public string severity { get; set; }
            public string category { get; set; }
            public int line { get; set; }
            public string message { get; set; }
            public string codeSnippet { get; set; }
            public string recommendation { get; set; }
            public string fixedCode { get; set; }
        }
    }
}