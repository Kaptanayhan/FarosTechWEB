using System;

namespace G_Office.Core.DocsMerge;

[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public class DocumentTemplateEntityAttribute : Attribute
{
    public string DisplayName { get; }

    public DocumentTemplateEntityAttribute(string displayName = null)
    {
        DisplayName = displayName;
    }
}