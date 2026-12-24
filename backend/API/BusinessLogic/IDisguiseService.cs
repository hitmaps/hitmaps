using API.Controllers.RequestModels.DisguiseAreas;
using DataAccess.Data.Models.EF;

namespace API.BusinessLogic;

public interface IDisguiseService
{
    List<Disguise> GetDisguises(string game, string location, string mission);
    List<DisguiseArea> GetDisguiseAreas(int disguiseId, int? variantId);
    DisguiseArea CreateDisguiseArea(CreateDisguiseAreaModel createDisguiseAreaModel);
    void DeleteDisguiseArea(int areaId);
    List<DisguiseVariant> CopyDisguiseAreas(CopyDisguiseAreasModel copyDisguiseAreasModel);
    DisguiseArea ConvertDisguiseArea(int areaId);
    DisguiseVariant CreateVariant(CreateDisguiseVariantModel createDisguiseVariantModel);
    List<DisguiseArea> ReplaceVariantAreas(ReplaceDisguiseVariantAreasModel replaceDisguiseVariantAreasModel);
    DisguiseVariant RenameVariant(int variantId, string name);
    void DeleteVariant(int variantId);
}
