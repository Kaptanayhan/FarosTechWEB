using System;

namespace G_Office.Core.Attributes;

public enum NewItemMode
{
    Inline,   // Tablo üzerinde boş yeni satır (Grid üstünde hızlı ekleme)
    Popup,    // Modal / Popup penceresi açar (Tam sayfaya gitmez)
    Standard  // XAF'ın varsayılan tam sayfa davranışı
}

[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public class NewItemBehaviorAttribute : Attribute
{
    public NewItemMode Mode { get; }

    public NewItemBehaviorAttribute(NewItemMode mode)
    {
        Mode = mode;
    }
}