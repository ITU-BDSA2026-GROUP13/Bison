namespace Bison.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using Bison.Core.IRepositories;
using Bison.Core.Entities;
using Bison.Infrastructure.EFCore;

public class CommentRepository : ICommentRepository
{
    
    private readonly BisonDBContext dbContext;

    public CommentRepository(BisonDBContext dbContext)
    {
        this.dbContext = dbContext;
    }
    
    
    public async Task CreateComment(Comment comment)
    {
        await dbContext.Posts.AddAsync(comment);
    }

    public async Task<List<Comment>> ReadComment(long commentId)
    {
        var query = from post in dbContext.Comments 
            where post.PostId == commentId
            select post;

        var response = await query.ToListAsync();
        return response;
    }

    public async Task<List<Comment>> GetCommentsByObsId(long obsId)
    {
        var query = (from post in dbContext.Comments
                where post.Observation.PostId == obsId
                select post)
            .Include(c => c.Author)
            .Include(c => c.Observation);

        var response = await query.ToListAsync();
        return response;
    }

    public async Task<List<Comment>> GetCommentsByAuthor(string authorId)
    {
        var query = (from post in dbContext.Comments
                where post.Author.Id == authorId
                select post)
            .Include(c => c.Author)
            .Include(c => c.Observation);
        
        var response = await query.ToListAsync();
        return response;
    }

    public async Task DeleteAuthoredAsync(string authorId)
    {
        var comments = await dbContext.Comments
            .Where(c => c.AuthorId == authorId)
            .ToListAsync();
        
        dbContext.Comments.RemoveRange(comments);
    }

    public async Task AnonymizeAuthoredAsync(string authorId)
    {
        var comments = await dbContext.Comments
            .Where(c => c.AuthorId == authorId)
            .ToListAsync();

        foreach (var comment in comments)
        {
            comment.Author = null;
            comment.AuthorId = null;
        }
    }
}