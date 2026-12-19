namespace Bison.Core.IRepositories;

using Bison.Core.Entities;

public interface IProposalRepository
{
    Task CreateProposal(Proposal proposal);
    Task<List<Proposal>> ReadProposal(long proposalId);
    Task<List<Proposal>> GetProposalsByAuthor(string authorId);
    Task<List<Proposal>> GetProposalsByObsId(long obsId); 
    public Task DeleteAuthoredAsync(string authorId);
    public Task AnonymizeAuthoredAsync(string authorId);
}