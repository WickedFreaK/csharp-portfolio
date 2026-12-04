//notes.cs

namespace IssueDesk {

    internal class Note {
        public int Id { get; set; }
        public required string Text { get; set; }
        public required int IssueId { get; set; }
    }

}
