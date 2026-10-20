using System;
using System.Collections.Generic;

namespace Models;

public partial class StoreSetting
{
    public string SettingKey { get; set; } = null!;

    public string SettingValue { get; set; } = null!;

    public string? Description { get; set; }
}
