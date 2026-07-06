# catm-physical
```mermaid
classDiagram
    class ISO20022.Catm.Document {
        # StsRpt  : ISO20022.Catm001001.StatusReportV14
        # MgmtPlanRplcmnt  : ISO20022.Catm002001.ManagementPlanReplacementV13
        # AccptrCfgtnUpd  : ISO20022.Catm003001.AcceptorConfigurationUpdateV14
        # TermnlMgmtRjctn  : ISO20022.Catm004001.TerminalManagementRejectionV05
        # MntncDlgtnReq  : ISO20022.Catm005001.MaintenanceDelegationRequestV11
        # MntncDlgtnRspn  : ISO20022.Catm006001.MaintenanceDelegationResponseV08
        # CertMgmtReq  : ISO20022.Catm007001.CertificateManagementRequestV07
        # CertMgmtRspn  : ISO20022.Catm008001.CertificateManagementResponseV07
    }
    ISO20022.Catm.Document --> ISO20022.Catm001001.StatusReportV14
    ISO20022.Catm.Document --> ISO20022.Catm002001.ManagementPlanReplacementV13
    ISO20022.Catm.Document --> ISO20022.Catm003001.AcceptorConfigurationUpdateV14
    ISO20022.Catm.Document --> ISO20022.Catm004001.TerminalManagementRejectionV05
    ISO20022.Catm.Document --> ISO20022.Catm005001.MaintenanceDelegationRequestV11
    ISO20022.Catm.Document --> ISO20022.Catm006001.MaintenanceDelegationResponseV08
    ISO20022.Catm.Document --> ISO20022.Catm007001.CertificateManagementRequestV07
    ISO20022.Catm.Document --> ISO20022.Catm008001.CertificateManagementResponseV07
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catm.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StsRpt|ISO20022.Catm001001.StatusReportV14||XmlElement()||
|#|MgmtPlanRplcmnt|ISO20022.Catm002001.ManagementPlanReplacementV13||XmlElement()||
|#|AccptrCfgtnUpd|ISO20022.Catm003001.AcceptorConfigurationUpdateV14||XmlElement()||
|#|TermnlMgmtRjctn|ISO20022.Catm004001.TerminalManagementRejectionV05||XmlElement()||
|#|MntncDlgtnReq|ISO20022.Catm005001.MaintenanceDelegationRequestV11||XmlElement()||
|#|MntncDlgtnRspn|ISO20022.Catm006001.MaintenanceDelegationResponseV08||XmlElement()||
|#|CertMgmtReq|ISO20022.Catm007001.CertificateManagementRequestV07||XmlElement()||
|#|CertMgmtRspn|ISO20022.Catm008001.CertificateManagementResponseV07||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsRpt),validElement(MgmtPlanRplcmnt),validElement(AccptrCfgtnUpd),validElement(TermnlMgmtRjctn),validElement(MntncDlgtnReq),validElement(MntncDlgtnRspn),validElement(CertMgmtReq),validElement(CertMgmtRspn))|

