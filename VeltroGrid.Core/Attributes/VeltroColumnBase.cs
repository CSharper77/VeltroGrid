using System;
using System.Collections.Generic;
using System.Text;

namespace VeltroGrid.Core.Attributes;

public abstract class VeltroColumnBase : Attribute
{
    public string? HeaderTitle { get; set; }

    public int Order { get; set; }
}
