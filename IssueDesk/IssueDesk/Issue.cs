//issue.cs

namespace IssueDesk{

    enum IssueStatus{
        Open = 0,
        InProgress = 1,
        Closed = 2
    }

    enum IssuePriority{
        Normal = 0,
        Low = 1,
        High = 2
    }

    internal class Issue{
        public int Id { get; set; }
        public IssueStatus Status { get; set; } = IssueStatus.Open;
        public IssuePriority Priority { get; set; } = IssuePriority.Normal;
        public required string Title  { get; set; }
        public required string Description  { get; set; }
        public List<Note> Notes  { get; set; } = new();
        public string? AiIssueAnalysisJson { get; set; } = null;
    }


}
