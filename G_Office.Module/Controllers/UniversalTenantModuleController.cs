using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.SystemModule;
using G_Office.Core;

namespace G_Office.Module.Controllers;

public class UniversalTenantModuleController : WindowController
{
    public UniversalTenantModuleController()
    {
        TargetWindowType = WindowType.Main;
    }

    protected override void OnActivated()
    {
        base.OnActivated();

        // Type bağımsız değişkeni hatasını önleyen uyumlu servis çağrısı
        var tenantProvider = Application.ServiceProvider?.GetService(typeof(ITenantProvider)) as ITenantProvider;

        if (tenantProvider != null && tenantProvider.TenantObject is ApplicationTenant tenant)
        {
            // Host Admin ise kısıtlama uygulanmaz, tüm menüler açıktır
            if (tenant.IsAdminTenant) return;

            var showNavController = Frame.GetController<ShowNavigationItemController>();
            if (showNavController != null)
            {
                // 1. [HostAdminOnly] etiketine sahip sınıfların menülerini otomatik gizle
                HideHostAdminOnlyNavigationItems(showNavController.ShowNavigationItemAction.Items);

                // 2. Tenant'ın aktif ve süresi geçerli TÜM abonelik modül kodlarını topla
                var activeModuleCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                if (tenant.Subscriptions != null)
                {
                    foreach (var sub in tenant.Subscriptions)
                    {
                        if (sub.Module != null && !string.IsNullOrEmpty(sub.Module.ModuleCode))
                        {
                            bool isActive = sub.IsActive && (sub.ExpirationDate == null || sub.ExpirationDate > DateTime.Now);
                            if (isActive)
                            {
                                activeModuleCodes.Add(sub.Module.ModuleCode);
                            }
                        }
                    }
                }

                // 3. Hiçbir aktif modül aboneliği yoksa kullanıcıya uyarı göster
                if (activeModuleCodes.Count == 0)
                {
                    string alertMessage = "Tarafınıza tanımlı aktif bir modül aboneliği bulunamamıştır. Lütfen sistem yöneticiniz (Administration) ile iletişime geçiniz.";

                    Window.TemplateChanged += (s, e) => {
                        Application.ShowViewStrategy.ShowMessage(alertMessage, InformationType.Warning, 10000);
                    };
                }

                // 4. Sol menüyü modül aboneliklerine göre dinamik olarak filtrele
                foreach (var module in Application.Modules)
                {
                    string moduleCode = GetModuleCode(module);

                    if (IsSystemModule(moduleCode)) continue;

                    // Aktif aboneliği olmayan modüllerin menü öğelerini pasifleştir
                    if (!activeModuleCodes.Contains(moduleCode))
                    {
                        DisableModuleNavigationItems(showNavController.ShowNavigationItemAction.Items, moduleCode);
                    }
                }
            }
        }
    }

    private void HideHostAdminOnlyNavigationItems(ChoiceActionItemCollection items)
    {
        foreach (var item in items)
        {
            if (item.Data is ViewShortcut shortcut && !string.IsNullOrEmpty(shortcut.ViewId))
            {
                if (Application.Model?.Views[shortcut.ViewId] is IModelObjectView modelView)
                {
                    if (modelView.ModelClass?.TypeInfo?.FindAttribute<HostAdminOnlyAttribute>() != null)
                    {
                        item.Active["HostAdminOnly"] = false;
                    }
                }
            }

            if (item.Items.Count > 0)
            {
                HideHostAdminOnlyNavigationItems(item.Items);

                // Altındaki tüm elemanlar pasifleştiyse ana menü başlığını da kapat
                if (item.Items.All(child => !child.Active))
                {
                    item.Active["HostAdminOnly"] = false;
                }
            }
        }
    }

    private string GetModuleCode(ModuleBase module)
    {
        var codeProperty = module.GetType().GetProperty("ModuleCode");
        if (codeProperty != null)
        {
            return codeProperty.GetValue(module)?.ToString() ?? module.Name;
        }

        string name = module.Name;
        if (name.EndsWith("Module", StringComparison.OrdinalIgnoreCase))
        {
            name = name.Substring(0, name.Length - 6);
        }
        return name;
    }

    private bool IsSystemModule(string moduleCode)
    {
        string[] systemModules = new[] {
            "G_Office", "G_OfficeBlazor", "System", "SystemBlazor",
            "Security", "Validation", "AuditTrail", "Reports",
            "Dashboards", "Notifications", "ConditionalAppearance"
        };
        return systemModules.Any(sm => moduleCode.StartsWith(sm, StringComparison.OrdinalIgnoreCase));
    }

    private void DisableModuleNavigationItems(ChoiceActionItemCollection items, string moduleCode)
    {
        foreach (var item in items)
        {
            bool isTargetModule = false;

            if (item.Id.IndexOf(moduleCode, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                isTargetModule = true;
            }

            if (item.Data is ViewShortcut shortcut)
            {
                if (shortcut.ViewId.IndexOf(moduleCode, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    isTargetModule = true;
                }
            }

            if (isTargetModule)
            {
                item.Active["TenantModuleSubscription"] = false;
            }

            if (item.Items.Count > 0)
            {
                DisableModuleNavigationItems(item.Items, moduleCode);

                if (item.Items.All(child => !child.Active))
                {
                    item.Active["TenantModuleSubscription"] = false;
                }
            }
        }
    }
}