namespace SmartWaterBillingSystem.AI.Rag
{
    public static class VectorMath
    {
        public static double CosineSimilarity(ReadOnlySpan<float> first, ReadOnlySpan<float> second)
        {
            if (first.Length != second.Length)
                throw new ArgumentException("Vectors must be of the same number of dimensions.");

            double dot = 0;
            double frstNorm = 0;
            double scndNorm = 0;

            for (var i = 0; i < first.Length; i++)
            {
                dot += (double)first[i] * second[i];
                frstNorm += (double)first[i] * first[i];
                scndNorm += (double)second[i] * second[i];
            }

            if (frstNorm == 0 || scndNorm == 0)
                return 0;

            return dot / (Math.Sqrt(frstNorm) * Math.Sqrt(scndNorm));
        }
    }
}
