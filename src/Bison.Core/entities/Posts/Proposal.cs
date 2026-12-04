namespace Bison;

public class Proposal : Post
{
    public Taxon Taxon { get; set; }
    public Observation? Observation { get; set; }
    public long? ObservationPostId { get; set; }
}