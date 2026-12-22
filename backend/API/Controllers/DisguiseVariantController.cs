using API.BusinessLogic;
using API.BusinessLogic.Authentication;
using API.Controllers.Models;
using API.Controllers.RequestModels.DisguiseAreas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class DisguiseVariantController : ApiControllerBase
{
    private readonly IDisguiseService disguiseService;
    private readonly IAuthenticationService authenticationService;

    public DisguiseVariantController(IDisguiseService disguiseService, IAuthenticationService authenticationService)
    {
        this.disguiseService = disguiseService;
        this.authenticationService = authenticationService;
    }

    [Authorize]
    [HttpPost]
    [Route("disguise-variants")]
    public IActionResult CreateVariant([FromBody] CreateDisguiseVariantModel createDisguiseVariantModel)
    {
        try
        {
            var variant = disguiseService.CreateVariant(createDisguiseVariantModel);
            return Ok(new AuthenticatedViewModel<DisguiseVariantViewModel>
            {
                Data = DisguiseVariantViewModel.FromDbModel(variant),
                Token = authenticationService.RefreshToken(GetCurrentUserId())
            });
        }
        catch (DisguiseVariantException exception)
        {
            return BadRequest(new MessageResponse { Message = exception.Message });
        }
    }

    [Authorize]
    [HttpPost]
    [Route("disguise-variants/replace-areas")]
    public IActionResult ReplaceVariantAreas([FromBody] ReplaceDisguiseVariantAreasModel replaceDisguiseVariantAreasModel)
    {
        try
        {
            var areas = disguiseService.ReplaceVariantAreas(replaceDisguiseVariantAreasModel);
            return Ok(new AuthenticatedViewModel<List<DisguiseAreaViewModel>>
            {
                Data = areas.Select(DisguiseAreaViewModel.FromDbModel).ToList(),
                Token = authenticationService.RefreshToken(GetCurrentUserId())
            });
        }
        catch (DisguiseVariantException exception)
        {
            return BadRequest(new MessageResponse { Message = exception.Message });
        }
    }

    [Authorize]
    [HttpPatch]
    [Route("disguise-variants/{variantId:int}")]
    public IActionResult RenameVariant(int variantId, [FromBody] RenameDisguiseVariantModel renameDisguiseVariantModel)
    {
        try
        {
            var variant = disguiseService.RenameVariant(variantId, renameDisguiseVariantModel.Name);
            return Ok(new AuthenticatedViewModel<DisguiseVariantViewModel>
            {
                Data = DisguiseVariantViewModel.FromDbModel(variant),
                Token = authenticationService.RefreshToken(GetCurrentUserId())
            });
        }
        catch (DisguiseVariantException exception)
        {
            return BadRequest(new MessageResponse { Message = exception.Message });
        }
    }

    [Authorize]
    [HttpDelete]
    [Route("disguise-variants/{variantId:int}")]
    public IActionResult DeleteVariant(int variantId)
    {
        try
        {
            disguiseService.DeleteVariant(variantId);
            return Ok(new AuthenticatedViewModel<MessageResponse>
            {
                Data = new MessageResponse { Message = "Scenario deleted." },
                Token = authenticationService.RefreshToken(GetCurrentUserId())
            });
        }
        catch (DisguiseVariantException exception)
        {
            return BadRequest(new MessageResponse { Message = exception.Message });
        }
    }
}
