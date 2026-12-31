namespace SmartWaterBillingSystem.AI.Rag
{
    public record IngestionReport(int Total, int Added, int Updated, int Unchanged, int Deleted, long ElapsedMs);

}
