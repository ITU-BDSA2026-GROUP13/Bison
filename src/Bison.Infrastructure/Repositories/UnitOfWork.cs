namespace Bison.Infrastructure.Repositories;

using Bison.Core.IRepositories;
using Bison.Infrastructure.EFCore;

public class UnitOfWork : IUnitOfWork
{
    
    private readonly BisonDBContext dbContext;
    public IObservationRepository observationRepo { get; }
    public ICommentRepository commentRepo { get; }
    public IProposalRepository proposalRepo { get; }
    public ITaxonRepository taxonRepo { get; }
    public IAuthorRepository authorRepo { get; }
    
    public UnitOfWork(BisonDBContext dbContext)
    {
        this.dbContext = dbContext;
        
        this.observationRepo = new ObservationRepository(dbContext);
        this.commentRepo = new CommentRepository(dbContext);
        this.proposalRepo = new ProposalRepository(dbContext);
        this.taxonRepo = new TaxonRepository(dbContext);
        this.authorRepo = new AuthorRepository(dbContext);
    }
    
    public void Save()
    {
        dbContext.SaveChanges();
    }
    
}