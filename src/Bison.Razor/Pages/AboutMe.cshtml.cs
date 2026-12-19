using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bison.Razor.Pages;

using Bison.Core.IServices;
using Bison.Core.DTOs;
using Bison.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class AboutMe : PageModel
{
    private readonly IUserDataService _userDataService;
    private readonly IObservationService _observationService;
    private readonly ICommentService _commentService;
    private readonly IProposalService _proposalService;
    readonly SignInManager<Author> _signInManager;


    public string? AuthorId { get; set; }
    public UserDataDTO? UserData { get; set; }
    public List<ObservationDTO> ObservationData { get; set; }
    public List<CommentDTO> CommentData { get; set; }
    public List<ProposalDTO> ProposalData { get; set; }

    public bool MyPage { get; set; }

    



    public AboutMe(IObservationService observationService, IUserDataService userDataService, ICommentService commentService, IProposalService proposalService, SignInManager<Author> signInManager)
    {
        _userDataService = userDataService;
        _observationService = observationService;
        _commentService = commentService;
        _proposalService = proposalService;
        _signInManager = signInManager;
    }
    public async Task<IActionResult> OnGetAsync(string authorId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentUserId))
        {
            var returnUrl = Url.Page("/AboutMe", new { authorId });
            return RedirectToPage(
                "/Account/Login",
                new { area = "Identity", returnUrl });
        }

        if (currentUserId != authorId)
        {
            return RedirectToPage("/AboutMe", new { authorId = currentUserId });
        }

        await LoadPersonalDataAsync(authorId);
        if (UserData == null)
        {
            return NotFound();
        }

        await LoadPersonalObservations();
        await LoadPersonalComments();
        await LoadPersonalProposals();

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteEverything(string authorId)
    {
        return await DeleteAccountAsync(authorId, true);
    }

    public async Task<IActionResult> OnPostAnonymizePosts(string authorId)
    {
        return await DeleteAccountAsync(authorId, false);
    }

    protected async Task LoadPersonalDataAsync(string authorId)
    {
        AuthorId = authorId;
        UserData = await _userDataService.GetUserByIdAsync(authorId);
        MyPage = true;
    }

    protected async Task LoadPersonalObservations()
    {
        this.AuthorId = this.RouteData.Values["authorId"]?.ToString();
        this.ObservationData = await _observationService.GetObservationByAuthor(AuthorId);
    }

    protected async Task LoadPersonalComments()
    {
        this.AuthorId = this.RouteData.Values["authorId"]?.ToString();
        this.CommentData = await _commentService.GetCommentsByAuthor(AuthorId);
    }

    protected async Task LoadPersonalProposals()
    {
        this.AuthorId = this.RouteData.Values["authorId"]?.ToString();
        this.ProposalData = await _proposalService.GetProposalsByAuthor(AuthorId);
    }

    

    private async Task<IActionResult> DeleteAccountAsync(string authorId, bool deleteAll)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(currentUserId))
        {
            return Challenge();
        }

        if (currentUserId != authorId)
        {
            return Forbid();
        }

        await _userDataService.DeleteUserData(currentUserId, deleteAll);
        await _signInManager.SignOutAsync();

        return Redirect("/obs");
    }

    
    
}