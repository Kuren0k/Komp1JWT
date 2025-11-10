namespace Komp1JWT.CQRS.DTO
{
    public class RelocateAssetDTO
    {
        public string Location { get; set; } = null!;
        public string? AssignedToSid { get; set; }
        public int Id { get; set; }
    }
}
