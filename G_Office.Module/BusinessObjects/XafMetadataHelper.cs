using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Utils;
using DevExpress.Xpo;
using G_Office.Core.DocsMerge;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace G_Office.Core;

public static class XafMetadataHelper
{
    // 1. A) GENEL METOT (Hem DocumentTemplate hem HasSetting İşaretlileri Getirir)
    public static IList<TypeItem> GetAvailableEntities() =>
        XafTypesInfo.Instance.PersistentTypes
            .Where(t => t.Type != null &&
                       (t.FindAttribute<DocumentTemplateEntityAttribute>() != null ||
                        t.FindAttribute<HasSettingAttribute>() != null))
            .Select(t => new TypeItem
            {
                TypeFullName = t.Type.FullName,
                DisplayName = t.FindAttribute<DocumentTemplateEntityAttribute>()?.DisplayName
                             ?? t.FindAttribute<XafDisplayNameAttribute>()?.DisplayName
                             ?? CaptionHelper.GetClassCaption(t.Name),
                TypeValue = t.Type
            })
            .GroupBy(x => x.TypeFullName)
            .Select(g => g.First())
            .OrderBy(x => x.DisplayName)
            .ToList();

    // 1. B) SADECE DOKÜMAN ŞABLONLARI İÇİN SPESİFİK METOT (İsterseniz DocumentTemplate.cs içinde bunu çağırabilirsiniz)
    public static IList<TypeItem> GetTemplateEntities() =>
        XafTypesInfo.Instance.PersistentTypes
            .Where(t => t.Type != null && t.FindAttribute<DocumentTemplateEntityAttribute>() != null)
            .Select(t => new TypeItem
            {
                TypeFullName = t.Type.FullName,
                DisplayName = t.FindAttribute<DocumentTemplateEntityAttribute>()?.DisplayName
                             ?? t.FindAttribute<XafDisplayNameAttribute>()?.DisplayName
                             ?? CaptionHelper.GetClassCaption(t.Name),
                TypeValue = t.Type
            })
            .GroupBy(x => x.TypeFullName)
            .Select(g => g.First())
            .OrderBy(x => x.DisplayName)
            .ToList();

    // 2. JENERİK OLMAYAN STANDART METOT (Projedeki Mevcut Çağrılar İçin)
    public static IList<PropertyItem> GetFilteredFields(Type targetType)
    {
        if (targetType == null) return new List<PropertyItem>();

        var typeInfo = XafTypesInfo.Instance.FindTypeInfo(targetType);
        if (typeInfo == null) return new List<PropertyItem>();

        return typeInfo.Members
            .Where(m => m.IsPublic && m.IsProperty && !m.IsList)
            .Select(m => new PropertyItem
            {
                FieldName = m.Name,
                DisplayName = m.FindAttribute<XafDisplayNameAttribute>()?.DisplayName
                             ?? CaptionHelper.GetMemberCaption(targetType, m.Name)
                             ?? m.Name
            })
            .OrderBy(p => p.DisplayName)
            .ToList();
    }

    // 3. JENERİK METOT (DocsMerge / Attribute Filtreli Çağrılar İçin)
    public static IList<PropertyItem> GetFilteredFields<TAttribute>(Type targetType) where TAttribute : Attribute
    {
        if (targetType == null) return new List<PropertyItem>();

        var typeInfo = XafTypesInfo.Instance.FindTypeInfo(targetType);
        if (typeInfo == null) return new List<PropertyItem>();

        var list = new List<PropertyItem>();
        foreach (var member in typeInfo.Members.Where(m => m.IsPublic && m.IsProperty && !m.IsList))
        {
            string displayName = member.FindAttribute<XafDisplayNameAttribute>()?.DisplayName
                                 ?? CaptionHelper.GetMemberCaption(targetType, member.Name)
                                 ?? member.Name;

            var attr = member.FindAttribute<TAttribute>();
            if (attr != null)
            {
                list.Add(new PropertyItem { FieldName = member.Name, DisplayName = displayName });
            }
            else if (member.MemberType.IsPrimitive || member.MemberType == typeof(string) || member.MemberType == typeof(DateTime))
            {
                list.Add(new PropertyItem { FieldName = member.Name, DisplayName = displayName });
            }
        }

        return list.OrderBy(p => p.DisplayName).ToList();
    }
}

// XPO BAĞIMSIZ DTO SINIFLARI
[DomainComponent]
[DefaultProperty(nameof(DisplayName))]
public class TypeItem
{
    [DevExpress.ExpressApp.Data.Key]
    public string TypeFullName { get; set; }
    public string DisplayName { get; set; }
    public string Caption => DisplayName;
    [Browsable(false)]
    public Type TypeValue { get; set; }
}

[DomainComponent]
[DefaultProperty(nameof(DisplayName))]
public class PropertyItem
{
    [DevExpress.ExpressApp.Data.Key]
    public string FieldName { get; set; }
    public string DisplayName { get; set; }
    public string Caption => DisplayName;
    public override string ToString() => DisplayName ?? FieldName;
}