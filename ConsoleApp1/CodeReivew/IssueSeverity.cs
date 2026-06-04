namespace ConsoleApp1.CodeReview
{
    /// <summary>
    /// Defines the severity levels for code review issues.
    /// </summary>
    public enum IssueSeverity
    {
        /// <summary>
        /// Low priority issue.
        /// </summary>
        Low,

        /// <summary>
        /// Medium priority issue.
        /// </summary>
        Medium,

        /// <summary>
        /// High priority issue.
        /// </summary>
        High,

        /// <summary>
        /// Critical priority issue that must be fixed.
        /// </summary>
        Critical
    }
}