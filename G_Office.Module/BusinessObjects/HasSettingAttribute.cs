using System;

namespace G_Office.Core;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class HasSettingAttribute : Attribute
{
}

// Sadece sınıfların tepesine takılabilen işaretçi
[AttributeUsage(AttributeTargets.Class)]
public class HostAdminOnlyAttribute : Attribute
{
}