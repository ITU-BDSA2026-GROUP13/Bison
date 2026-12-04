namespace Bison;

public interface ICommentRepository
{
    Task CreateComment(Comment comment);
    
    Task<List<Comment>> ReadComment(long commentId);

    Task<List<Comment>> GetCommentsByObsId(long obsId);

    Task<List<Comment>> GetCommentsByAuthor(string authorId);

    
    Task UpdateComment(Comment comment);

    public Task DeleteAuthoredAsync(string authorId);
    
    public Task AnonymizeAuthoredAsync(string authorId);
}