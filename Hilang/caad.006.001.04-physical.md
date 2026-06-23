# caad.006.001.04-physical
```mermaid
classDiagram
    class ISO20022.Caad006001.ReconciliationResponseV04 {
        # SctyTrlr  : ISO20022.Caad006001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Caad006001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Caad006001.ProtectedData2~
        # OrgnlRspnCd  : String
        # PrcgRslt  : ISO20022.Caad006001.ProcessingResult23
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Caad006001.AdditionalData2~
        # Rcncltn  : ISO20022.Caad006001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Caad006001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Caad006001.SettlementService6
        # Jursdctn  : ISO20022.Caad006001.Jurisdiction2
        # RcncltnTtls  : global::System.Collections.Generic.List~ISO20022.Caad006001.TransactionTotals14~
        # LifeCyclId  : String
        # RtrvlRefNb  : String
        # TrnsmssnDtTm  : DateTime
        # SysTracAudtNb  : String
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Caad006001.ProgrammeMode5~
        # Dstn  : ISO20022.Caad006001.PartyIdentification286
        # Rcvr  : ISO20022.Caad006001.PartyIdentification286
        # Sndr  : ISO20022.Caad006001.PartyIdentification286
        # Orgtr  : ISO20022.Caad006001.PartyIdentification286
        # ReqdCcy  : global::System.Collections.Generic.List~String~
        # OthrRcncltnTp  : String
        # RcncltnTp  : String
        # OthrRcncltnActvtyTp  : String
        # RcncltnActvtyTp  : String
        # RcncltnFctn  : String
        # Hdr  : ISO20022.Caad006001.Header71
    }
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.ContentInformationType41
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.SupplementaryData1
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.ProtectedData2
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.ProcessingResult23
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.AdditionalData2
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.Reconciliation4
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.AdditionalFee3
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.SettlementService6
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.Jurisdiction2
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.TransactionTotals14
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.ProgrammeMode5
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.PartyIdentification286
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.PartyIdentification286
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.PartyIdentification286
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.PartyIdentification286
    ISO20022.Caad006001.ReconciliationResponseV04 *-- String
    ISO20022.Caad006001.ReconciliationResponseV04 *-- ISO20022.Caad006001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caad006001.ReconciliationResponseV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caad006001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Caad006001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Caad006001.ProtectedData2>||XmlElement()||
|#|OrgnlRspnCd|String||XmlElement()||
|#|PrcgRslt|ISO20022.Caad006001.ProcessingResult23||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Caad006001.AdditionalData2>||XmlElement()||
|#|Rcncltn|ISO20022.Caad006001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Caad006001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Caad006001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Caad006001.Jurisdiction2||XmlElement()||
|#|RcncltnTtls|global::System.Collections.Generic.List<ISO20022.Caad006001.TransactionTotals14>||XmlElement()||
|#|LifeCyclId|String||XmlElement()||
|#|RtrvlRefNb|String||XmlElement()||
|#|TrnsmssnDtTm|DateTime||XmlElement()||
|#|SysTracAudtNb|String||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Caad006001.ProgrammeMode5>||XmlElement()||
|#|Dstn|ISO20022.Caad006001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Caad006001.PartyIdentification286||XmlElement()||
|#|Sndr|ISO20022.Caad006001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Caad006001.PartyIdentification286||XmlElement()||
|#|ReqdCcy|global::System.Collections.Generic.List<String>||XmlElement()||
|#|OthrRcncltnTp|String||XmlElement()||
|#|RcncltnTp|String||XmlElement()||
|#|OthrRcncltnActvtyTp|String||XmlElement()||
|#|RcncltnActvtyTp|String||XmlElement()||
|#|RcncltnFctn|String||XmlElement()||
|#|Hdr|ISO20022.Caad006001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validPattern("""OrgnlRspnCd""",OrgnlRspnCd,"""[0-9A-Z]{2,2)"""),validElement(PrcgRslt),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""RcncltnTtls""",RcncltnTtls),validElement(RcncltnTtls),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(Dstn),validElement(Rcvr),validElement(Sndr),validElement(Orgtr),validPattern("""ReqdCcy""",ReqdCcy,"""[0-9]{3)"""),validElement(Hdr))|

