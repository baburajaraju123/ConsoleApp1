using ConsoleApp1.CodeReview;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Represents the result of an AI-powered code review.
    /// </summary>
    public class AICodeReviewResult
    {
        private readonly List<AICodeReviewIssue> _issues;

        /// <summary>
        /// Initializes a new instance of the <see cref="AICodeReviewResult"/> class.
        /// </summary>
        public AICodeReviewResult()
        {
            _issues = new List<AICodeReviewIssue>();
            PositiveAspects = new List<string>();
        }

        /// <summary>
        /// Gets or sets the name of the file that was reviewed.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the date the review was performed.
        /// </summary>
        public DateTime ReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the AI-generated summary of the review.
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the overall code quality score (0-100).
        /// </summary>
        public int OverallScore { get; set; }

        /// <summary>
        /// Gets or sets the estimated time to fix all issues.
        /// </summary>
        public string EstimatedFixTime { get; set; }

        /// <summary>
        /// Gets or sets the list of positive aspects found in the code.
        /// </summary>
        public List<string> PositiveAspects { get; set; }

        /// <summary>
        /// Gets or sets the raw AI response (for debugging).
        /// </summary>
        public string RawResponse { get; set; }

        /// <summary>
        /// Gets all issues found during the review.
        /// </summary>
        public IReadOnlyList<AICodeReviewIssue> Issues => _issues.AsReadOnly();

        /// <summary>
        /// Gets the count of critical issues.
        /// </summary>
        public int CriticalCount => _issues.Count(i => i.Severity == IssueSeverity.Critical);

        /// <summary>
        /// Gets the count of high severity issues.
        /// </summary>
        public int HighCount => _issues.Count(i => i.Severity == IssueSeverity.High);

        /// <summary>
        /// Gets the count of medium severity issues.
        /// </summary>
        public int MediumCount => _issues.Count(i => i.Severity == IssueSeverity.Medium);

        /// <summary>
        /// Gets the count of low severity issues.
        /// </summary>
        public int LowCount => _issues.Count(i => i.Severity == IssueSeverity.Low);

        /// <summary>
        /// Adds an issue to the review result.
        /// </summary>
        /// <param name="issue">The issue to add.</param>
        public void AddIssue(AICodeReviewIssue issue)
        {
            if (issue == null)
            {
                throw new ArgumentNullException(nameof(issue));
            }

            _issues.Add(issue);
        }

        /// <summary>
        /// Gets issues grouped by category.
        /// </summary>
        /// <returns>Dictionary of issues grouped by category.</returns>
        public Dictionary<string, List<AICodeReviewIssue>> GetIssuesByCategory()
        {
            return _issues.GroupBy(i => i.Category)
                         .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Gets issues grouped by severity.
        /// </summary>
        /// <returns>Dictionary of issues grouped by severity.</returns>
        public Dictionary<IssueSeverity, List<AICodeReviewIssue>> GetIssuesBySeverity()
        {
            return _issues.GroupBy(i => i.Severity)
                         .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}