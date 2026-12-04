//Vocabulary.cs

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VocabularyDesk {

    public class Vocabulary {

        // The Schema is using an extra top layer entry for the anyof, so we nesting the entry class for deserialisazion
        public class VocabularyResponse {
            public Entry Entry { get; set; } = new();
        }


        public class Entry {
            [JsonIgnore]
            public int Id { get; set; }

            public WordType Type { get; set; }
            public string Lemma { get; set; } = "";
            public string Meaning { get; set; } = "";

            // Nouns
            public GrammaticalGender? Gender { get; set; }
            public List<PluralForm>? Plurals { get; set; }

            // Verbs
            public PresentForms? Present { get; set; }
            public string? PreteriteErSieEs { get; set; }
            public string? PerfectErSieEs { get; set; }

            // Adjectives
            public string? Comparative { get; set; }
            public string? Superlative { get; set; }

            // Verbs, adjectives and expressions
            public List<GrammarFeature>? Features { get; set; }

            // All word types
            public string? Example { get; set; }
            public string? Notes { get; set; }
            public bool? KnownByUser { get; set; }
        }


        public class PluralForm {
            public string Value { get; set; } = "";
            public string? Notes { get; set; }
        }


        public class PresentForms {
            public string? Ich { get; set; }
            public string? Du { get; set; }
            public string? ErSieEs { get; set; }
            public string? Wir { get; set; }
            public string? Ihr { get; set; }
            public string? SiePlural { get; set; }
        }


        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum WordType {
            Noun,
            Verb,
            Adjective,
            Adverb,
            Expression,
            Other
        }


        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum GrammaticalGender {
            Masculine,
            Feminine,
            Neuter
        }


        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum GrammarFeature {
            Separable,
            Inseparable,
            Irregular,
            Reflexive,
            Impersonal
        }

    }
}