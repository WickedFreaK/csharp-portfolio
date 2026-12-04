using VocabularyDesk;

namespace VocabularyDesk {

    public class DeskState {
        public string? UserName { get; set; }
        public string? AddEntryInput { get; set; }
        public string? SearchInput { get; set; }
        public List<Vocabulary.Entry> VocabularyEntries { get; set; } = new();
        public List<Sentence> SentenceEntires { get; set; } = new();
    }

}