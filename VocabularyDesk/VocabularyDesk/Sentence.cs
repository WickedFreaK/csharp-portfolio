//Sentence.cs

namespace VocabularyDesk {



    public class Sentence {

        public int Id { get; set; }
        public string Text { get; set; } = "";
        public string? Translation { get; set; }
        public string? Notes { get; set; }
        public List<Vocabulary.Entry> VocabularyEntries { get; set; } = new();
        public bool KnownByUser { get; set; } = false;
    }
}
