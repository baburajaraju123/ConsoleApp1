using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Represents the result of a pull request review.
    /// </summary>
    public class PRReviewResult
    {
        private readonly List<AICodeReviewResult> _fileReviews;
        private readonly List<string> _errors;  ///changes done again sffhhh

        /// <summary>
        /// Initializes a new instance of the <see cref="PRReviewResult"/> class.
        /// </summary>
        public PRReviewResult()
        {
            _fileReviews = new List<AICodeReviewResult>();
            _errors = new List<string>();
        }

        /// <summary>
        /// Gets or sets the pull request number.
        /// </summary>
        public int PullRequestNumber { get; set; }

        /// <summary>
        /// Gets or sets the pull request title.
        /// </summary>
        public string PullRequestTitle { get; set; }

        /// <summary>
        /// Gets or sets the author username.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the author email.
        /// </summary>
        public string AuthorEmail { get; set; }

        /// <summary>
        /// Gets or sets the review date.
        /// </summary>
        public DateTime ReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the number of files reviewed.
        /// </summary>
        public int FilesReviewed { get; set; }

        /// <summary>
        /// Gets the list of file reviews.
        /// </summary>
        public IReadOnlyList<AICodeReviewResult> FileReviews => _fileReviews.AsReadOnly();

        /// <summary>
        /// Gets the list of errors encountered.
        /// </summary>
        public IReadOnlyList<string> Errors => _errors.AsReadOnly();

        /// <summary>
        /// Gets the total number of issues across all files.
        /// </summary>
        public int TotalIssues => _fileReviews.Sum(f => f.Issues.Count);

        /// <summary>
        /// Gets the total number of critical issues.
        /// </summary>
        public int TotalCritical => _fileReviews.Sum(f => f.CriticalCount);

        /// <summary>
        /// Gets the total number of high severity issues.
        /// </summary>
        public int TotalHigh => _fileReviews.Sum(f => f.HighCount);

        /// <summary>
        /// Gets the total number of medium severity issues.
        /// </summary>
        public int TotalMedium => _fileReviews.Sum(f => f.MediumCount);

        /// <summary>
        /// Gets the total number of low severity issues.
        /// </summary>
        public int TotalLow => _fileReviews.Sum(f => f.LowCount);

        /// <summary>
        /// Gets the average score across all reviewed files.
        /// </summary>
        public int AverageScore
        {
            get
            {
                if (_fileReviews.Count == 0) return 0;
                return (int)_fileReviews.Average(f => f.OverallScore);
            }
        }

        /// <summary>
        /// Adds a file review to the result.
        /// </summary>
        /// <param name="fileReview">The file review to add.</param>
        public void AddFileReview(AICodeReviewResult fileReview)
        {
            if (fileReview == null)
            {
                throw new ArgumentNullException(nameof(fileReview));
            }

            _fileReviews.Add(fileReview);
        }

        /// <summary>
        /// Adds an error to the result.
        /// </summary>
        /// <param name="fileName">The file name.</param>
        /// <param name="errorMessage">The error message.</param>
        public void AddError(string fileName, string errorMessage)
        {
            _errors.Add($"{fileName}: {errorMessage}");
        }
    }
}