using API.Controllers.RequestModels.DisguiseAreas;
using DataAccess.Data;
using DataAccess.Data.Models.EF;
using Microsoft.EntityFrameworkCore;

namespace API.BusinessLogic;

public class DisguiseService : IDisguiseService
{
    private readonly HitmapsDbContext dbContext;

    public DisguiseService(HitmapsDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public List<Disguise> GetDisguises(string game, string location, string mission)
    {
        var missionData = dbContext.Missions.FirstOrDefault(x => x.Slug == mission &&
                                                                 x.Location.Slug == location &&
                                                                 x.Location.Game.Slug == game);
        if (missionData == null)
        {
            throw new MissionNotFoundException(mission);
        }

        return dbContext.Disguises
            .Include(x => x.Variants)
            .Where(x => x.Mission.Id == missionData.Id)
            .OrderBy(x => x.Order)
            .ThenBy(x => x.Name)
            .ToList();
    }

    public List<DisguiseArea> GetDisguiseAreas(int disguiseId, int? variantId)
    {
        var disguise = dbContext.Disguises
            .Include(x => x.Variants)
            .ThenInclude(x => x.DisguiseAreas)
            .ThenInclude(x => x.Vertices)
            .FirstOrDefault(x => x.Id == disguiseId);
        if (disguise == null)
        {
            return new List<DisguiseArea>();
        }

        var variant = SelectVariant(disguise, variantId);
        if (variant == null)
        {
            return new List<DisguiseArea>();
        }

        AttachDisguise(disguise, variant);
        return variant.DisguiseAreas;
    }

    public DisguiseArea CreateDisguiseArea(CreateDisguiseAreaModel createDisguiseAreaModel)
    {
        var disguise = dbContext.Disguises
            .Include(x => x.Variants)
            .First(x => x.Id == createDisguiseAreaModel.DisguiseId);
        if (disguise.Variants.Count == 0)
        {
            disguise.Variants.Add(new DisguiseVariant
            {
                Name = DisguiseVariant.DefaultName,
                Order = 0
            });
        }

        var variant = SelectVariant(disguise, createDisguiseAreaModel.VariantId);
        if (variant == null)
        {
            throw new DisguiseVariantException("That disguise has no variant to draw on.");
        }

        var disguiseArea = new DisguiseArea
        {
            Variant = variant,
            Level = createDisguiseAreaModel.Level,
            Type = createDisguiseAreaModel.Type,
            Vertices = createDisguiseAreaModel.Vertices.Select(x => new DisguiseAreaVertex
            {
                Latitude = x.Split(",")[0],
                Longitude = x.Split(",")[1]
            }).ToList()
        };

        dbContext.Add(disguiseArea);
        dbContext.SaveChanges();
        AttachDisguise(disguise, variant);

        return disguiseArea;
    }

    public void DeleteDisguiseArea(int areaId)
    {
        var disguiseArea = dbContext.DisguiseAreas.First(x => x.Id == areaId);
        dbContext.Remove(disguiseArea);
        dbContext.SaveChanges();
    }

    public List<DisguiseVariant> CopyDisguiseAreas(CopyDisguiseAreasModel copyDisguiseAreasModel)
    {
        var source = dbContext.Disguises
            .AsNoTracking()
            .Include(x => x.Variants)
            .ThenInclude(x => x.DisguiseAreas)
            .ThenInclude(x => x.Vertices)
            .First(x => x.Id == copyDisguiseAreasModel.OriginalDisguise);
        var destination = dbContext.Disguises
            .Include(x => x.Variants)
            .ThenInclude(x => x.DisguiseAreas)
            .ThenInclude(x => x.Vertices)
            .First(x => x.Id == copyDisguiseAreasModel.TargetDisguise);

        var sourceVariants = source.Variants
            .OrderBy(x => x.Order)
            .ThenBy(x => x.Id)
            .ToList();
        if (sourceVariants.Count == 0)
        {
            sourceVariants.Add(new DisguiseVariant
            {
                Name = DisguiseVariant.DefaultName,
                Order = 0
            });
        }

        var sourceNames = new HashSet<string>(sourceVariants.Select(x => x.Name), StringComparer.OrdinalIgnoreCase);
        foreach (var extra in destination.Variants.Where(x => !sourceNames.Contains(x.Name)).ToList())
        {
            destination.Variants.Remove(extra);
            dbContext.Remove(extra);
        }

        foreach (var sourceVariant in sourceVariants)
        {
            var targetVariant = destination.Variants.FirstOrDefault(x =>
                string.Equals(x.Name, sourceVariant.Name, StringComparison.OrdinalIgnoreCase));
            if (targetVariant == null)
            {
                targetVariant = new DisguiseVariant
                {
                    Name = sourceVariant.Name,
                    Order = sourceVariant.Order
                };
                destination.Variants.Add(targetVariant);
            }
            else
            {
                targetVariant.Order = sourceVariant.Order;
                ClearAreas(targetVariant);
            }

            foreach (var area in sourceVariant.DisguiseAreas)
            {
                targetVariant.DisguiseAreas.Add(CopyArea(area));
            }
        }

        dbContext.SaveChanges();
        foreach (var variant in destination.Variants)
        {
            AttachDisguise(destination, variant);
        }

        return destination.Variants
            .OrderBy(x => x.Order)
            .ThenBy(x => x.Id)
            .ToList();
    }

    public DisguiseArea ConvertDisguiseArea(int areaId)
    {
        var disguiseArea = dbContext.DisguiseAreas
            .Include(x => x.Variant)
            .ThenInclude(x => x.Disguise)
            .Include(x => x.Vertices)
            .First(x => x.Id == areaId);
        disguiseArea.Type = disguiseArea.Type == DisguiseArea.TypeTrespassing
            ? DisguiseArea.TypeHostile
            : DisguiseArea.TypeTrespassing;

        dbContext.Update(disguiseArea);
        dbContext.SaveChanges();

        return disguiseArea;
    }

    public DisguiseVariant CreateVariant(CreateDisguiseVariantModel createDisguiseVariantModel)
    {
        var name = NormalizeName(createDisguiseVariantModel.Name);
        var disguise = dbContext.Disguises
            .Include(x => x.Variants)
            .First(x => x.Id == createDisguiseVariantModel.DisguiseId);
        EnsureUniqueName(disguise, name, null);
        if (disguise.Variants.Count == 0)
        {
            var firstVariant = new DisguiseVariant
            {
                Name = name,
                Order = 0
            };
            disguise.Variants.Add(firstVariant);
            dbContext.SaveChanges();
            AttachDisguise(disguise, firstVariant);
            return firstVariant;
        }

        var source = dbContext.DisguiseVariants
            .Include(x => x.Disguise)
            .Include(x => x.DisguiseAreas)
            .ThenInclude(x => x.Vertices)
            .First(x => x.Id == createDisguiseVariantModel.SourceVariantId);
        if (source.Disguise.Id != disguise.Id)
        {
            throw new DisguiseVariantException("Copy a new variant from a variant of the same disguise.");
        }

        var variant = new DisguiseVariant
        {
            Name = name,
            Order = disguise.Variants.Count == 0 ? 0 : disguise.Variants.Max(x => x.Order) + 1,
            DisguiseAreas = source.DisguiseAreas.Select(CopyArea).ToList()
        };
        disguise.Variants.Add(variant);
        dbContext.SaveChanges();
        AttachDisguise(disguise, variant);

        return variant;
    }

    public List<DisguiseArea> ReplaceVariantAreas(ReplaceDisguiseVariantAreasModel replaceDisguiseVariantAreasModel)
    {
        if (replaceDisguiseVariantAreasModel.SourceVariantId == replaceDisguiseVariantAreasModel.TargetVariantId)
        {
            throw new DisguiseVariantException("Choose a different variant to copy areas from.");
        }

        var source = dbContext.DisguiseVariants
            .AsNoTracking()
            .Include(x => x.DisguiseAreas)
            .ThenInclude(x => x.Vertices)
            .First(x => x.Id == replaceDisguiseVariantAreasModel.SourceVariantId);
        var target = dbContext.DisguiseVariants
            .Include(x => x.Disguise)
            .Include(x => x.DisguiseAreas)
            .ThenInclude(x => x.Vertices)
            .First(x => x.Id == replaceDisguiseVariantAreasModel.TargetVariantId);

        ClearAreas(target);
        foreach (var area in source.DisguiseAreas)
        {
            target.DisguiseAreas.Add(CopyArea(area));
        }

        dbContext.SaveChanges();
        foreach (var area in target.DisguiseAreas)
        {
            area.Variant = target;
        }

        return target.DisguiseAreas;
    }

    public DisguiseVariant RenameVariant(int variantId, string name)
    {
        var variant = dbContext.DisguiseVariants
            .Include(x => x.Disguise)
            .ThenInclude(x => x.Variants)
            .First(x => x.Id == variantId);
        var normalized = NormalizeName(name);
        EnsureUniqueName(variant.Disguise, normalized, variant.Id);
        variant.Name = normalized;
        dbContext.SaveChanges();

        return variant;
    }

    public void DeleteVariant(int variantId)
    {
        var variant = dbContext.DisguiseVariants
            .Include(x => x.Disguise)
            .ThenInclude(x => x.Variants)
            .First(x => x.Id == variantId);
        var defaultVariant = variant.Disguise.Variants
            .OrderBy(x => x.Order)
            .ThenBy(x => x.Id)
            .First();
        if (variant.Id == defaultVariant.Id)
        {
            throw new DisguiseVariantException("The default variant cannot be deleted.");
        }

        if (variant.Disguise.Variants.Count <= 1)
        {
            throw new DisguiseVariantException("A disguise must keep at least one variant.");
        }

        dbContext.Remove(variant);
        dbContext.SaveChanges();
    }

    private void ClearAreas(DisguiseVariant variant)
    {
        foreach (var area in variant.DisguiseAreas.ToList())
        {
            variant.DisguiseAreas.Remove(area);
            dbContext.Remove(area);
        }
    }

    private static DisguiseArea CopyArea(DisguiseArea area)
    {
        return new DisguiseArea
        {
            Level = area.Level,
            Type = area.Type,
            Vertices = area.Vertices.Select(x => new DisguiseAreaVertex
            {
                Latitude = x.Latitude,
                Longitude = x.Longitude
            }).ToList()
        };
    }

    private static DisguiseVariant? SelectVariant(Disguise disguise, int? variantId)
    {
        var ordered = disguise.Variants.OrderBy(x => x.Order).ThenBy(x => x.Id);
        return variantId == null
            ? ordered.FirstOrDefault()
            : disguise.Variants.FirstOrDefault(x => x.Id == variantId);
    }

    private static void AttachDisguise(Disguise disguise, DisguiseVariant variant)
    {
        variant.Disguise = disguise;
        foreach (var area in variant.DisguiseAreas)
        {
            area.Variant = variant;
        }
    }

    private static string NormalizeName(string? name)
    {
        var trimmed = name?.Trim() ?? "";
        if (trimmed.Length == 0)
        {
            throw new DisguiseVariantException("Variant name is required.");
        }

        if (trimmed.Length > 255)
        {
            throw new DisguiseVariantException("Variant name must be 255 characters or fewer.");
        }

        return trimmed;
    }

    private static void EnsureUniqueName(Disguise disguise, string name, int? ignoreVariantId)
    {
        if (disguise.Variants.Any(x => x.Id != ignoreVariantId &&
                                       string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DisguiseVariantException("That disguise already has a variant with this name.");
        }
    }
}
