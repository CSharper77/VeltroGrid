using System;
using System.Collections.Generic;
using System.Text;

namespace VeltroGrid.Core.Attributes;

public class VeltroTextColumnAttribute : VeltroColumnBase
{
    public string? Format { get; set; }
}
