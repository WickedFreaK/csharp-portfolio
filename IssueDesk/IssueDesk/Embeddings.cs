

using OpenAI.Embeddings;

namespace IssueDesk {


    internal class Embeddings {

        ILogger<Embeddings> logger;
        EmbeddingClient embeddingClient;

        public Embeddings (EmbeddingClient embeddingClient, ILogger<Embeddings>logger){
            this.logger = logger;
            this.embeddingClient = embeddingClient;
        }




        internal async Task<(Dictionary<string,float[]>? Result, string? Error)> CreateEmbeddingsDictionaryAsync (Dictionary<string,string> knowledgebase){
            Dictionary<string,float[]> result = new Dictionary<string,float[]> ();
            try{
                foreach (var k in knowledgebase){
                    OpenAIEmbedding embedding = await embeddingClient.GenerateEmbeddingAsync(k.Value);
                    result.Add(k.Key,embedding.ToFloats().ToArray());
                }
                return (result,null);
            }catch (Exception ex){
                return (null, ex.Message);
            }
        }


        internal async Task<List<KeyValuePair<string,double>>> CheckAgainstKnowledgeBaseAsync(string userInput, int bestResults = 3){
            var knowledgeBase = Program._knowledgebaseEmbeddings;
            OpenAIEmbedding embedding = await embeddingClient.GenerateEmbeddingAsync(userInput);
            float[] userInputFloat = embedding.ToFloats().ToArray();
            Dictionary<string,double> cosineSimilarityResult = new Dictionary<string,double> ();
            foreach (var k in knowledgeBase){
                if (k.Value.Length != userInputFloat.Length) throw new ArgumentException("Vector lengths must match.");
                double dotProduct = 0;
                double lengthA = 0;
                double lengthB = 0;
                for (int i = 0; i < k.Value.Length; i++){
                    dotProduct += k.Value[i] * userInputFloat[i];
                    lengthA += k.Value[i] * k.Value[i];
                    lengthB += userInputFloat[i] * userInputFloat[i];
                }
                double denominator = Math.Sqrt(lengthA) * Math.Sqrt(lengthB);
                if (denominator == 0) throw new ArgumentException("denominator == 0");
                cosineSimilarityResult.Add(k.Key,(dotProduct/denominator));
            }
            var cosineSimilarityResultSorted = cosineSimilarityResult.OrderByDescending(x => x.Value).Take(bestResults).ToList();
            return cosineSimilarityResultSorted;
        }




        private static double CosineSimilarity(float[] a, float[] b){
            if (a.Length != b.Length) throw new ArgumentException("Vector lengths must match.");
            double dotProduct = 0;
            double lengthA = 0;
            double lengthB = 0;
            for (int i = 0; i < a.Length; i++){
                dotProduct += a[i] * b[i];
                lengthA += a[i] * a[i];
                lengthB += b[i] * b[i];
            }
            double denominator = Math.Sqrt(lengthA) * Math.Sqrt(lengthB);
            if (denominator == 0) return 0;
            return dotProduct / denominator;
        }





    }
}
