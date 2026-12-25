using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class LanguageResource : BaseModel
{
    #region Properties
    public string Text { get; set; } = null!;
    public string Description { get; set; } = null!;
    #endregion

    #region Related Properties
    public int LanguageID { get; set; }
    public Language? Language { get; set; }
    #endregion
}
