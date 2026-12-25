using System;
using System.Collections.Generic;
using System.Text;

namespace Cuentia.Domain.Models.Common;

public abstract class BaseModel
{
    #region Properties
    public int ID { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    #endregion
}
