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
    [PropertyEditor(typeof(IEnumerable), nameof(CheckedListPropertyEditor), false)]
    public class CheckedListPropertyEditor : BlazorPropertyEditorBase, IComplexViewItem
    {
        private IObjectSpace _objectSpace;

        public CheckedListPropertyEditor(Type objectType, IModelMemberViewItem model) : base(objectType, model) { }

        public override DxListBoxModel<DataItem<string>, string> ComponentModel
            => (DxListBoxModel<DataItem<string>, string>)base.ComponentModel;

        protected override bool IsMemberSetterRequired() => false;

        protected override IComponentModel CreateComponentModel()
        {
            var model = new DxListBoxModel<DataItem<string>, string>
            {
                SelectionMode = DevExpress.Blazor.ListBoxSelectionMode.Multiple,
                ShowCheckboxes = true,
                Data = GetData(),
                ValueFieldName = nameof(DataItem<string>.Value),
                TextFieldName = nameof(DataItem<string>.Text)
            };

            model.ValuesChanged = EventCallback.Factory.Create<IEnumerable<string>>(this, values =>
            {
                model.Values = values;
                OnControlValueChanged();
                WriteValue();
            });

            return model;
        }

        protected override void OnCurrentObjectChanged()
        {
            if (ComponentModel is not null)
                ComponentModel.Data = GetData();

            base.OnCurrentObjectChanged();
        }

        private List<DataItem<string>> GetData()
        {
            if (_objectSpace == null || MemberInfo?.ListElementTypeInfo == null)
                return new List<DataItem<string>>();

            var itemTypeInfo = MemberInfo.ListElementTypeInfo;
            var items = _objectSpace.GetObjects(itemTypeInfo.Type);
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
            if (PropertyValue is not IList propertyList || _objectSpace == null)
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
            if (PropertyValue is not IList propertyList || _objectSpace == null)
                return;

            var actualObjects = ComponentModel.Values?
                .Select(_objectSpace.GetObjectByHandle)
                .Where(x => x != null)
                .ToList() ?? new List<object>();

            var objectsToLink = new HashSet<object>(actualObjects);
            var objectsToUnlink = new HashSet<object>();

            foreach (var obj in propertyList)
            {
                objectsToLink.Remove(obj);
                if (!actualObjects.Contains(obj))
                    objectsToUnlink.Add(obj);
            }

            foreach (var obj in objectsToUnlink)
                propertyList.Remove(obj);

            foreach (var obj in objectsToLink)
                propertyList.Add(obj);

            _objectSpace.SetModified(CurrentObject);
        }

        public void Setup(IObjectSpace objectSpace, XafApplication application)
        {
            _objectSpace = objectSpace;
        }
    }
}