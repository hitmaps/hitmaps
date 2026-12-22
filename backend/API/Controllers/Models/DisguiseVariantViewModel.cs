using DataAccess.Data.Models.EF;

namespace API.Controllers.Models;

/// <summary>One situation for a disguise, such as before or after a story change. Each scenario has its own map areas.</summary>
public class DisguiseVariantViewModel
{
    public int Id { get; set; }
    public int DisguiseId { get; set; }
    public string Name { get; set; } = null!;
    public int Order { get; set; }

    public static DisguiseVariantViewModel FromDbModel(DisguiseVariant variant)
    {
        return new DisguiseVariantViewModel
        {
            Id = variant.Id,
            DisguiseId = variant.Disguise.Id,
            Name = variant.Name,
            Order = variant.Order
        };
    }
}

/// <summary>Scenarios left on a disguise after its areas were copied from another disguise.</summary>
public class CopiedDisguiseVariantsViewModel
{
    public int TargetDisguiseId { get; set; }
    public List<DisguiseVariantViewModel> Variants { get; set; } = new();
}
