using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data.Models.EF;

public class DisguiseVariant
{
    public const string DefaultName = "Ambient";

    public int Id { get; set; }
    public Disguise Disguise { get; set; } = null!;
    [MaxLength(255)]
    public string Name { get; set; } = null!;
    public int Order { get; set; }
    public List<DisguiseArea> DisguiseAreas { get; set; } = new();
}
