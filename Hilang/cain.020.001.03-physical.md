# cain.020.001.03-physical
```mermaid
classDiagram
    class ISO20022.Cain020001.AmendmentV03 {
        # SctyTrlr  : ISO20022.Cain020001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain020001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain020001.ProtectedData2~
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain020001.AdditionalData2~
        # MsgAmdd  : String
        # OrgnlMsg  : String
        # TxId  : ISO20022.Cain020001.TransactionIdentification55
        # AmddData  : global::System.Collections.Generic.List~ISO20022.Cain020001.DetailedError1~
        # Rcncltn  : ISO20022.Cain020001.Reconciliation4
        # SttlmSvc  : ISO20022.Cain020001.SettlementService6
        # Jursdctn  : ISO20022.Cain020001.Jurisdiction2
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Cain020001.ProgrammeMode5~
        # Dstn  : ISO20022.Cain020001.PartyIdentification286
        # Rcvr  : ISO20022.Cain020001.PartyIdentification286
        # Sndr  : ISO20022.Cain020001.PartyIdentification286
        # Orgtr  : ISO20022.Cain020001.PartyIdentification286
        # Hdr  : ISO20022.Cain020001.Header71
    }
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.ContentInformationType41
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.SupplementaryData1
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.ProtectedData2
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.AdditionalData2
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.TransactionIdentification55
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.DetailedError1
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.Reconciliation4
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.SettlementService6
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.Jurisdiction2
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.ProgrammeMode5
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.PartyIdentification286
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.PartyIdentification286
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.PartyIdentification286
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.PartyIdentification286
    ISO20022.Cain020001.AmendmentV03 *-- ISO20022.Cain020001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cain020001.AmendmentV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain020001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain020001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain020001.ProtectedData2>||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain020001.AdditionalData2>||XmlElement()||
|#|MsgAmdd|String||XmlElement()||
|#|OrgnlMsg|String||XmlElement()||
|#|TxId|ISO20022.Cain020001.TransactionIdentification55||XmlElement()||
|#|AmddData|global::System.Collections.Generic.List<ISO20022.Cain020001.DetailedError1>||XmlElement()||
|#|Rcncltn|ISO20022.Cain020001.Reconciliation4||XmlElement()||
|#|SttlmSvc|ISO20022.Cain020001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cain020001.Jurisdiction2||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Cain020001.ProgrammeMode5>||XmlElement()||
|#|Dstn|ISO20022.Cain020001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain020001.PartyIdentification286||XmlElement()||
|#|Sndr|ISO20022.Cain020001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain020001.PartyIdentification286||XmlElement()||
|#|Hdr|ISO20022.Cain020001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(TxId),validRequired("""AmddData""",AmddData),validList("""AmddData""",AmddData),validElement(AmddData),validElement(Rcncltn),validElement(SttlmSvc),validElement(Jursdctn),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(Dstn),validElement(Rcvr),validElement(Sndr),validElement(Orgtr),validElement(Hdr))|

