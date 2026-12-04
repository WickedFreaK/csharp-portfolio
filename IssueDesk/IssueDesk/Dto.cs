//dto.cs

using System.ComponentModel.DataAnnotations;
using static IssueDesk.Dto;

namespace IssueDesk {

    internal static class Dto {

        internal class CreateIssueRequest{
            public string? Title  { get; set; }
            public string? Description  { get; set; }
            public IssuePriority Priority { get; set; }
        }

        internal class CreateNoteRequest{
            public required string? Note  { get; set; }
        } 

        internal class ChangeStatusRequest{
            public required IssueStatus Status  { get; set; }
        }

        internal class ChangePriorityRequest{
            public required IssuePriority Priority  { get; set; }
        }

        internal class IssueResponse{
            public int Id { get; set; }
            public IssueStatus Status { get; set; } = IssueStatus.Open;
            public IssuePriority Priority { get; set; } = IssuePriority.Normal;
            public required string Title  { get; set; }
            public required string Description  { get; set; }
            public List<NoteResponse> Notes  { get; set; } = new();
            public Ai.IssueAnalysis? AiSuggestion { get; set; } = null;
        }

        internal class NoteResponse{
            public int Id { get; set; }
            public required string Text { get; set; }
        }

        internal class IssueListResponse{
            public int Id { get; set; }
            public IssueStatus Status { get; set; } = IssueStatus.Open;
            public IssuePriority Priority { get; set; }
            public string? Title  { get; set; }
        }

        internal class IssueListPageResponse{
            public int PageTotal  { get; set; }
            public int CurrentPage  { get; set; }
            public int IssueTotal  { get; set; }
            public int IssuesPerPage  { get; set; }
            public List<IssueListResponse>? Response { get; set; }
        }

    }
}
