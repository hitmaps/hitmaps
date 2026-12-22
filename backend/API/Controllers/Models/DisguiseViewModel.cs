using DataAccess.Data.Models.EF;

namespace API.Controllers.Models;

/// <summary>A disguise that can be worn on a mission.</summary>
public class DisguiseViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Image { get; set; } = null!;
    public int Order { get; set; }
    public bool Suit { get; set; }
    /// <summary>Scenarios for this disguise, in display order. The first one is the default. A disguise always has at least one.</summary>
    public List<DisguiseVariantViewModel> Variants { get; set; } = new();

    public static DisguiseViewModel FromDbModel(Disguise disguise)
    {
        return new DisguiseViewModel
        {
            Id = disguise.Id,
            Name = disguise.Name,
            Image = disguise.Image,
            Order = disguise.Order,
            Suit = disguise.Suit,
            Variants = disguise.Variants
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Id)
                .Select(variant =>
                {
                    variant.Disguise = disguise;
                    return DisguiseVariantViewModel.FromDbModel(variant);
                })
                .ToList()
        };
    }
}