namespace Bison;

public class Comment : Post
{
    public Observation? Observation { get; set; }
    public long? ObservationPostId { get; set; }
}