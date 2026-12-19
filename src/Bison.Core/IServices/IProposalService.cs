namespace Bison.Core.IServices;

using Bison.Core.DTOs;
using Bison.Core.DTOs.Form;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IProposalService
{
    public Task AddProposal(long observationId, string authorId, ProposalCreateDTO proposalDTO);
    public Task<List<ProposalDTO>> GetProposalsByAuthor(string authorId);
    public Task<List<ProposalDTO>> GetProposalsByObsId(long obsId);
}