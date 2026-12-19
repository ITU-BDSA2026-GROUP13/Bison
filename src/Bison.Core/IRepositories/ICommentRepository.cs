namespace Bison.Core.IRepositories;

using Bison.Core.Entities;

public interface ICommentRepository
{
    Task CreateComment(Comment comment);
    
    Task<List<Comment>> ReadComment(long commentId);

    Task<List<Comment>> GetCommentsByObsId(long obsId);

    Task<List<Comment>> GetCommentsByAuthor(string authorId);

    public Task DeleteAuthoredAsync(string authorId);
    
    public Task AnonymizeAuthoredAsync(string authorId);
}