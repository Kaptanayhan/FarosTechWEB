using DevExpress.Data.Filtering;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using G_Office.Core; // 🎯 FIX: TypeItem ve XafMetadataHelper için eklendi
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using AggregatedAttribute = DevExpress.Xpo.AggregatedAttribute;

namespace G_Office.Core.DocsMerge;

[DefaultClassOptions]
[NavigationItem("Doküman Yönetimi")]
[XafDisplayName("Doküman Şablon Tanımı")]
public class DocumentTemplate : CoreEntity
{
    public DocumentTemplate(Session session) : base(session) { }

    private string _templateName;
    [RuleRequiredField]
    [XafDisplayName("Şablon Adı")]
    public string TemplateName
    {
        get => _templateName;
        set => SetPropertyValue(nameof(TemplateName), ref _templateName, value);
    }

    private Type _targetType;
    [Browsable(false), ValueConverter(typeof(TypeToStringConverter))]
    public Type TargetType
    {
        get => _targetType;
        set
        {
            if (SetPropertyValue(nameof(TargetType), ref _targetType, value))
            {
                OnChanged(nameof(SelectedType));
            }
        }
    }

    [NonPersistent, DataSourceProperty(nameof(AvailableTypes)), ImmediatePostData]
    [XafDisplayName("Hedef Modül / BO")]
    public TypeItem SelectedType
    {
        get => TargetType != null ? AvailableTypes.FirstOrDefault(x => x.TypeValue == TargetType) : null;
        set
        {
            TargetType = value?.TypeValue;
            OnChanged(nameof(SelectedType));
        }
    }

    [Browsable(false)]
    public IList<TypeItem> AvailableTypes => XafMetadataHelper.GetAvailableEntities();

    private string _googleDocId;
    [Browsable(false)]
    public string GoogleDocId
    {
        get => _googleDocId;
        set => SetPropertyValue(nameof(GoogleDocId), ref _googleDocId, value);
    }

    private DriveTemplatesFiles _selectedFile;
    [NonPersistent, DataSourceProperty(nameof(DriveFiles)), ImmediatePostData]
    [XafDisplayName("Google Drive Şablon Dosyası")]
    public DriveTemplatesFiles SelectedFile
    {
        get
        {
            if (_selectedFile == null && !string.IsNullOrEmpty(GoogleDocId))
                _selectedFile = Session.FindObject<DriveTemplatesFiles>(CriteriaOperator.Parse("GoogleFileId = ?", GoogleDocId));
            return _selectedFile;
        }
        set
        {
            if (SetPropertyValue(nameof(SelectedFile), ref _selectedFile, value) && !IsLoading)
            {
                GoogleDocId = value?.GoogleFileId;
                if (string.IsNullOrEmpty(TemplateName) && value != null)
                {
                    TemplateName = value.FileName;
                }
            }
        }
    }

    [Browsable(false)]
    public XPCollection<DriveTemplatesFiles> DriveFiles => new XPCollection<DriveTemplatesFiles>(Session, CriteriaOperator.Parse("IsActive = true"));

    [Association("Template-Fields"), Aggregated]
    [XafDisplayName("Alan Eşleşmeleri")]
    public XPCollection<DocumentFieldMap> Mappings => GetCollection<DocumentFieldMap>(nameof(Mappings));
}