using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Language : BaseModel
{
    #region Properties
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    #endregion

    #region Related Properties
    public List<User> Users { get; set; } = new List<User>();
    public List<LanguageResource> LanguageResources { get; set; } = new List<LanguageResource>();
    #endregion
}
