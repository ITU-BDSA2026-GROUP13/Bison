namespace Bison.Core.Entities;

using System;

public abstract class Post
{
    public long PostId { get; set; }
    public Author? Author { get; set; }
    public string? AuthorId { get; set; } // is already in the table, this is just to reference is more easily.
    public string Text { get; set; }
    public DateTime TimeStamp { get; set; }
}