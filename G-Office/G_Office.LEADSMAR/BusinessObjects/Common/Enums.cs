using DevExpress.Persistent.Base;

namespace LEADSMAR.BusinessObjects;

public enum TaskStatus
{
    [ImageName("State_Task_NotStarted")]
    NotStarted,

    [ImageName("State_Task_InProgress")]
    InProgress,

    [ImageName("State_Task_WaitingForSomeoneElse")]
    WaitingForSomeoneElse,

    [ImageName("State_Task_Deferred")]
    Deferred,

    [ImageName("State_Task_Completed")]
    Completed
}

public enum Priority
{
    [ImageName("State_Priority_Low")]
    Low = 0,

    [ImageName("State_Priority_Normal")]
    Normal = 1,

    [ImageName("State_Priority_High")]
    High = 2
}

public enum StatusScope
{
    Firm = 0,
    Ship = 1,
    Personnel = 2,
    Certificate = 3
}

public enum EndorsementStatus
{
    [ImageName("LayoutCustomization_MakeNotCollapsible")]
    Locked,

    [ImageName("State_Validation_Warning")]
    Deficiency,

    [ImageName("State_Task_Completed")]
    FTIssued,

    [ImageName("State_Task_Deferred")]
    ProvisionalIssued,

    [ImageName("State_Validation_Valid")]
    Applied,

    [ImageName("BO_Document")]
    DocumentsReady,

    [ImageName("BO_Note")]
    MissingDocuments
}
public enum LeadsmarCategory
{
    CrewRank,
    DutyLevel,
    EndorsementComp,
    EndorsementType,
    EndorsementExtra,
    ApprovedDocumentType,
    OfficialStatementType,
    ShipStatus,
    Flag,
    ShipType,
    CertificateType
}
public enum InvoiceStatus
{
    Draft = 0,
    Issued = 1,
    Cancelled = 2
}

public enum InvoiceRelatedType
{
    Manual = 0,
    Endorsement = 1,
    Work = 2
}