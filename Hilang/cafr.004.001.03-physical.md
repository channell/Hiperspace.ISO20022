# cafr.004.001.03-physical
```mermaid
classDiagram
    class ISO20022.Cafr004001.FraudDispositionResponseV03 {
        # SctyTrlr  : ISO20022.Cafr004001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cafr004001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cafr004001.ProtectedData2~
        # OrgnlRspnCd  : String
        # PrcgRslt  : ISO20022.Cafr004001.ProcessingResult23
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr004001.AdditionalData2~
        # Rcncltn  : ISO20022.Cafr004001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cafr004001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cafr004001.SettlementService6
        # Jursdctn  : ISO20022.Cafr004001.Jurisdiction2
        # Crdhldr  : ISO20022.Cafr004001.Cardholder22
        # Tkn  : ISO20022.Cafr004001.Token2
        # Prgrmm  : ISO20022.Cafr004001.ProgrammeMode5
        # Dstn  : ISO20022.Cafr004001.PartyIdentification286
        # Issr  : ISO20022.Cafr004001.PartyIdentification286
        # Rcvr  : ISO20022.Cafr004001.PartyIdentification286
        # FrdTxId  : String
        # Card  : ISO20022.Cafr004001.CardData15
        # Sndr  : ISO20022.Cafr004001.PartyIdentification286
        # Acqrr  : ISO20022.Cafr004001.PartyIdentification286
        # Orgtr  : ISO20022.Cafr004001.PartyIdentification286
        # Hdr  : ISO20022.Cafr004001.Header71
    }
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.ContentInformationType41
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.SupplementaryData1
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.ProtectedData2
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.ProcessingResult23
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.AdditionalData2
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.Reconciliation4
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.AdditionalFee3
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.SettlementService6
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.Jurisdiction2
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.Cardholder22
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.Token2
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.ProgrammeMode5
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.PartyIdentification286
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.PartyIdentification286
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.PartyIdentification286
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.CardData15
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.PartyIdentification286
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.PartyIdentification286
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.PartyIdentification286
    ISO20022.Cafr004001.FraudDispositionResponseV03 *-- ISO20022.Cafr004001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cafr004001.FraudDispositionResponseV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cafr004001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cafr004001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cafr004001.ProtectedData2>||XmlElement()||
|#|OrgnlRspnCd|String||XmlElement()||
|#|PrcgRslt|ISO20022.Cafr004001.ProcessingResult23||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr004001.AdditionalData2>||XmlElement()||
|#|Rcncltn|ISO20022.Cafr004001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cafr004001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cafr004001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cafr004001.Jurisdiction2||XmlElement()||
|#|Crdhldr|ISO20022.Cafr004001.Cardholder22||XmlElement()||
|#|Tkn|ISO20022.Cafr004001.Token2||XmlElement()||
|#|Prgrmm|ISO20022.Cafr004001.ProgrammeMode5||XmlElement()||
|#|Dstn|ISO20022.Cafr004001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cafr004001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cafr004001.PartyIdentification286||XmlElement()||
|#|FrdTxId|String||XmlElement()||
|#|Card|ISO20022.Cafr004001.CardData15||XmlElement()||
|#|Sndr|ISO20022.Cafr004001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cafr004001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cafr004001.PartyIdentification286||XmlElement()||
|#|Hdr|ISO20022.Cafr004001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validPattern("""OrgnlRspnCd""",OrgnlRspnCd,"""[0-9A-Z]{2,2)"""),validElement(PrcgRslt),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(Crdhldr),validElement(Tkn),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(Hdr))|

