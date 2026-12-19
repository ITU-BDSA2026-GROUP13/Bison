namespace Bison.Core.IServices;

using Bison.Core.DTOs;
using Bison.Core.DTOs.Form;

public interface ICommentService
{
    public Task AddComment(long observationId, string authorId, CommentCreateDTO newComment);
    public Task<List<CommentDTO>> GetCommentsByObsId(long postId);
    public Task<List<CommentDTO>> GetCommentsByAuthor(string authorId);

}