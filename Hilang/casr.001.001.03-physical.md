# casr.001.001.03-physical
```mermaid
classDiagram
    class ISO20022.Casr001001.SettlementReportingInitiationV03 {
        # SctyTrlr  : ISO20022.Casr001001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Casr001001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Casr001001.ProtectedData2~
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData2~
        # TxDesc  : String
        # Rcncltn  : ISO20022.Casr001001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Casr001001.SettlementService6
        # Jursdctn  : ISO20022.Casr001001.Jurisdiction2
        # FndsTrfAmt  : ISO20022.Casr001001.Amount17
        # TtlSttlmAmt  : ISO20022.Casr001001.SettlementCategoryTotal2
        # OthrSttlmTtls  : ISO20022.Casr001001.SettlementCategoryTotal3
        # IssrSttlmTtls  : ISO20022.Casr001001.SettlementCategoryTotal3
        # AcqrrSttlmTtls  : ISO20022.Casr001001.SettlementCategoryTotal3
        # AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        # MsgRsn  : global::System.Collections.Generic.List~String~
        # OthrSttlmRptTp  : String
        # SttlmRptTp  : String
        # LifeCyclId  : String
        # RtrvlRefNb  : String
        # TrnsmssnDtTm  : DateTime
        # SysTracAudtNb  : String
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Casr001001.ProgrammeMode5~
        # OthrInstn  : ISO20022.Casr001001.PartyIdentification285
        # FI  : ISO20022.Casr001001.FinancialInstitution9
        # Dstn  : ISO20022.Casr001001.PartyIdentification286
        # Rcvr  : ISO20022.Casr001001.PartyIdentification286
        # Sndr  : ISO20022.Casr001001.PartyIdentification286
        # Orgtr  : ISO20022.Casr001001.PartyIdentification286
        # SttlmInstn  : ISO20022.Casr001001.PartyIdentification286
        # Hdr  : ISO20022.Casr001001.Header71
    }
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.ContentInformationType41
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SupplementaryData1
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.ProtectedData2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.AdditionalData2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Reconciliation4
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.AdditionalFee3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementService6
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Jurisdiction2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Amount17
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- String
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- String
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.ProgrammeMode5
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification285
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.FinancialInstitution9
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Casr001001.SettlementReportingInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Casr001001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Casr001001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Casr001001.ProtectedData2>||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData2>||XmlElement()||
|#|TxDesc|String||XmlElement()||
|#|Rcncltn|ISO20022.Casr001001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Casr001001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Casr001001.Jurisdiction2||XmlElement()||
|#|FndsTrfAmt|ISO20022.Casr001001.Amount17||XmlElement()||
|#|TtlSttlmAmt|ISO20022.Casr001001.SettlementCategoryTotal2||XmlElement()||
|#|OthrSttlmTtls|ISO20022.Casr001001.SettlementCategoryTotal3||XmlElement()||
|#|IssrSttlmTtls|ISO20022.Casr001001.SettlementCategoryTotal3||XmlElement()||
|#|AcqrrSttlmTtls|ISO20022.Casr001001.SettlementCategoryTotal3||XmlElement()||
|#|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|OthrSttlmRptTp|String||XmlElement()||
|#|SttlmRptTp|String||XmlElement()||
|#|LifeCyclId|String||XmlElement()||
|#|RtrvlRefNb|String||XmlElement()||
|#|TrnsmssnDtTm|DateTime||XmlElement()||
|#|SysTracAudtNb|String||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Casr001001.ProgrammeMode5>||XmlElement()||
|#|OthrInstn|ISO20022.Casr001001.PartyIdentification285||XmlElement()||
|#|FI|ISO20022.Casr001001.FinancialInstitution9||XmlElement()||
|#|Dstn|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Sndr|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|SttlmInstn|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Hdr|ISO20022.Casr001001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(FndsTrfAmt),validElement(TtlSttlmAmt),validElement(OthrSttlmTtls),validElement(IssrSttlmTtls),validElement(AcqrrSttlmTtls),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(OthrInstn),validElement(FI),validElement(Dstn),validElement(Rcvr),validElement(Sndr),validElement(Orgtr),validElement(SttlmInstn),validElement(Hdr))|

