using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;
using G_Office.Core; // 🎯 FIX: Metadata sınıfları için eklendi

namespace G_Office.Core.DocsMerge;

public enum MappingType
{
    Text = 0,
    Image = 1
}

[XafDisplayName("Alan Eşleşmesi")]
public class DocumentFieldMap : CoreEntity
{
    public DocumentFieldMap(Session session) : base(session) { }

    private DocumentTemplate _template;
    [Association("Template-Fields"), Browsable(false)]
    public DocumentTemplate Template
    {
        get => _template;
        set => SetPropertyValue(nameof(Template), ref _template, value);
    }

    private string _placeholderName;
    [Size(255)]
    [XafDisplayName("Şablon Etiketi (Sağ)")]
    public string PlaceholderName
    {
        get => _placeholderName;
        set => SetPropertyValue(nameof(PlaceholderName), ref _placeholderName, value);
    }

    private string _xpoMemberPath;
    [Browsable(false)]
    public string XpoMemberPath
    {
        get => _xpoMemberPath;
        set => SetPropertyValue(nameof(XpoMemberPath), ref _xpoMemberPath, value);
    }

    [NonPersistent, DataSourceProperty(nameof(AvailableFields)), ImmediatePostData]
    [XafDisplayName("Sistem Alanı (Sol)")]
    public PropertyItem SelectedProperty
    {
        get => !string.IsNullOrEmpty(XpoMemberPath) ? AvailableFields.FirstOrDefault(x => x.FieldName == XpoMemberPath) : null;
        set
        {
            XpoMemberPath = value?.FieldName;
            OnChanged(nameof(SelectedProperty));
        }
    }

    [Browsable(false)]
    public IList<PropertyItem> AvailableFields
    {
        get
        {
            if (Template?.TargetType != null)
            {
                return XafMetadataHelper.GetFilteredFields<DocumentTemplateEntityAttribute>(Template.TargetType);
            }
            return new List<PropertyItem>();
        }
    }

    private MappingType _mapType = MappingType.Text;
    [XafDisplayName("Etiket Tipi")]
    public MappingType MapType
    {
        get => _mapType;
        set => SetPropertyValue(nameof(MapType), ref _mapType, value);
    }
}