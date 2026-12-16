using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace G_Office.Blazor.Server.Editors
{
    /// <summary>
    /// XAF Blazor için Geliştirilmiş, Üretim Seviyesi TagBox Çoklu Seçim PropertyEditor.
    /// Düzeltmeler: İki yönlü ValueChanged bağlama, XAF Security AllowEdit desteği, 
    /// DataSourceCriteria filtrelemesi ve güvenli ObjectHandle yönetimi.
    /// </summary>
    [PropertyEditor(typeof(IEnumerable), nameof(EnhancedTagBoxPropertyEditor), false)]
    public class EnhancedTagBoxPropertyEditor : BlazorPropertyEditorBase, IComplexViewItem
    {
        private IObjectSpace _objectSpace;
        private XafApplication _application;

        public EnhancedTagBoxPropertyEditor(Type objectType, IModelMemberViewItem model)
            : base(objectType, model) { }

        public override DxTagBoxModel<DataItem<string>, string> ComponentModel
            => (DxTagBoxModel<DataItem<string>, string>)base.ComponentModel;

        protected override bool IsMemberSetterRequired() => false;

        protected override IComponentModel CreateComponentModel()
        {
            var model = new DxTagBoxModel<DataItem<string>, string>
            {
                Data = GetData(),
                ValueFieldName = nameof(DataItem<string>.Value),
                TextFieldName = nameof(DataItem<string>.Text),
                NullText = "Seçim Yapınız...",
                ClearButtonDisplayMode = DevExpress.Blazor.DataEditorClearButtonDisplayMode.Auto,
                ReadOnly = !AllowEdit,
                Enabled = AllowEdit,
                // KRİTİK DÜZELTME: Kullanıcı seçim yaptığında XAF'a haber verilir ve Save butonu aktifleşir
                ValuesChanged = EventCallback.Factory.Create<IEnumerable<string>>(this, values =>
                {
                    ComponentModel.Values = values;
                    WriteValue();
                    OnControlValueChanged();
                })
            };

            return model;
        }

        // DOĞRU XAF BLAZOR METODU: BlazorPropertyEditorBase'de ApplyModel() yoktur, OnAllowEditChanged() ezilmelidir
        protected override void OnAllowEditChanged()
        {
            base.OnAllowEditChanged();
            if (ComponentModel != null)
            {
                ComponentModel.ReadOnly = !AllowEdit;
                ComponentModel.Enabled = AllowEdit;
            }
        }

        protected override void OnCurrentObjectChanged()
        {
            if (ComponentModel != null)
            {
                ComponentModel.Data = GetData();
            }
            base.OnCurrentObjectChanged();
        }

        private List<DataItem<string>> GetData()
        {
            if (_objectSpace == null || MemberInfo?.ListElementTypeInfo == null)
                return new List<DataItem<string>>();

            var itemTypeInfo = MemberInfo.ListElementTypeInfo;

            // Model Editör'den [DataSourceCriteria] filtresini al
            var criteria = (Model as IModelCommonMemberViewItem)?.DataSourceCriteria;
            var parsedCriteria = !string.IsNullOrEmpty(criteria)
                ? _objectSpace.ParseCriteria(criteria)
                : null;

            var items = _objectSpace.GetObjects(itemTypeInfo.Type, parsedCriteria);
            var data = new List<DataItem<string>>();

            foreach (var item in items)
            {
                string objectHandle = _objectSpace.GetObjectHandle(item);
                string displayText = itemTypeInfo.DefaultMember?.GetValue(item)?.ToString() ?? item.ToString();
                data.Add(new DataItem<string>(objectHandle, displayText));
            }
            return data;
        }

        protected override void ReadValueCore()
        {
            if (PropertyValue is not IList propertyList || _objectSpace == null || ComponentModel == null)
                return;

            List<string> values = new();
            foreach (var obj in propertyList)
            {
                string objectHandle = _objectSpace.GetObjectHandle(obj);
                values.Add(objectHandle);
            }
            ComponentModel.Values = values;
        }

        protected override void WriteValueCore()
        {
            if (PropertyValue is not IList propertyList || _objectSpace == null || ComponentModel?.Values == null)
                return;

            var actualObjects = ComponentModel.Values
                .Select(_objectSpace.GetObjectByHandle)
                .Where(x => x != null)
                .ToList();

            var objectsToLink = new HashSet<object>(actualObjects);
            var objectsToUnlink = new HashSet<object>();

            foreach (var obj in propertyList)
            {
                objectsToLink.Remove(obj);
                if (!actualObjects.Contains(obj))
                {
                    objectsToUnlink.Add(obj);
                }
            }

            foreach (var obj in objectsToUnlink)
            {
                propertyList.Remove(obj);
            }

            foreach (var obj in objectsToLink)
            {
                propertyList.Add(obj);
            }

            _objectSpace.SetModified(CurrentObject);
        }

        public void Setup(IObjectSpace objectSpace, XafApplication application)
        {
            _objectSpace = objectSpace;
            _application = application;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _objectSpace = null;
                _application = null;
            }
            base.Dispose(disposing);
        }
    }
}