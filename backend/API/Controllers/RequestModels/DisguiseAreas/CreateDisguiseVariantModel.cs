namespace API.Controllers.RequestModels.DisguiseAreas;

public class CreateDisguiseVariantModel
{
    public int DisguiseId { get; set; }
    public string Name { get; set; } = null!;
    public int SourceVariantId { get; set; }
}
