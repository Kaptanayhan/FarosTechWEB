using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;

public enum DrivePermissionRole
{
    [XafDisplayName("Yetki Yok (Kaldır)")]
    None,

    [XafDisplayName("Görüntüleyen (Reader)")]
    Reader,

    [XafDisplayName("Yorumcu (Commenter)")]
    Commenter,

    [XafDisplayName("Katkıda Bulunan (Writer)")]
    Writer
}
public enum SecurityHashLength
{
    [XafDisplayName("Yok")]
    None = 0,
    [XafDisplayName("Kısa (4 Hane)")]
    Kisa = 4,
    [XafDisplayName("Orta (6 Hane)")]
    Orta = 6,
    [XafDisplayName("Uzun (8 Hane)")]
    Uzun = 8
}

public enum AppTaskStatus
{
    [ImageName("State_Task_Deferred")]
    [XafDisplayName("Bekliyor")]
    Waiting = 0,

    [ImageName("State_Task_InProgress")]
    [XafDisplayName("Devam Ediyor")]
    InProgress = 1,

    [ImageName("State_Task_Completed")]
    [XafDisplayName("Tamamlandı")]
    Completed = 2,

    [ImageName("Actions_Flag")]
    [XafDisplayName("İptal Edildi")]
    Cancelled = 3,

    [ImageName("Actions_Flag")]
    [XafDisplayName("İncelemede")]
    Review = 4
}

public enum AppTaskPriority
{
    [ImageName("State_Priority_Low")]
    [XafDisplayName("Düşük")]
    Low = 0,

    [ImageName("State_Priority_Normal")]
    [XafDisplayName("Normal")]
    Normal = 1,

    [ImageName("State_Priority_High")]
    [XafDisplayName("Urgent")]
    Urgent = 2
}

public enum TaskRecurrenceType
{
    [XafDisplayName("Günlük")]
    Daily = 0,

    [XafDisplayName("Haftalık")]
    Weekly = 1,

    [XafDisplayName("Aylık")]
    Monthly = 2,

    [XafDisplayName("Yıllık")]
    Yearly = 3
}