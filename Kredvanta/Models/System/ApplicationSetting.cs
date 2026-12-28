using Kredvanta.Models.Common;

namespace Kredvanta.Models.System;

public sealed class ApplicationSetting : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
