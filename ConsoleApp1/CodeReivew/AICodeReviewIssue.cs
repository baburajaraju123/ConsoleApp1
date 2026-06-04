using ConsoleApp1.CodeReview;

namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Represents a single issue found during AI-powered code review.
    /// </summary>
    public class AICodeReviewIssue
    {
        /// <summary>
        /// Gets or sets the severity of the issue.
        /// </summary>
        public IssueSeverity Severity { get; set; }

        /// <summary>
        /// Gets or sets the category of the issue.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the line number where the issue was found.
        /// </summary>
        public int Line { get; set; }

        /// <summary>
        /// Gets or sets the issue message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the code snippet where the issue was found.
        /// </summary>
        public string CodeSnippet { get; set; }

        /// <summary>
        /// Gets or sets the recommendation for fixing the issue.
        /// </summary>
        public string Recommendation { get; set; }

        /// <summary>
        /// Gets or sets the corrected code example.
        /// </summary>
        public string FixedCode { get; set; }
    }
}