# cain.004.001.04-physical
```mermaid
classDiagram
    class ISO20022.Cain004001.FinancialResponseV04 {
        # SctyTrlr  : ISO20022.Cain004001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain004001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain004001.ProtectedData2~
        # StrngCstmrAuthntcn  : ISO20022.Cain004001.StrongCustomerAuthentication2
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData2~
        # AdddmData  : ISO20022.Cain004001.AddendumData7
        # PrcgRslt  : ISO20022.Cain004001.ProcessingResult22
        # Dcmnttn  : global::System.Collections.Generic.List~ISO20022.Cain004001.DisputeDocumentation1~
        # DsptData  : global::System.Collections.Generic.List~ISO20022.Cain004001.DisputeData4~
        # Rcncltn  : ISO20022.Cain004001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cain004001.SettlementService6
        # Jursdctn  : ISO20022.Cain004001.Jurisdiction2
        # AcctBal  : global::System.Collections.Generic.List~ISO20022.Cain004001.AccountBalance3~
        # AddtlSvc  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalService2~
        # Instlmt  : ISO20022.Cain004001.Instalment6
        # SpclPrgrmmQlfctn  : global::System.Collections.Generic.List~ISO20022.Cain004001.SpecialProgrammeQualification2~
        # Rsk  : global::System.Collections.Generic.List~ISO20022.Cain004001.RiskContext3~
        # Vrfctn  : global::System.Collections.Generic.List~ISO20022.Cain004001.Verification7~
        # Crdhldr  : ISO20022.Cain004001.Cardholder22
        # Wllt  : ISO20022.Cain004001.Wallet3
        # Tkn  : ISO20022.Cain004001.Token2
        # ICCRltdData  : String
        # Cntxt  : ISO20022.Cain004001.Context20
        # Termnl  : ISO20022.Cain004001.Terminal8
        # Accptr  : ISO20022.Cain004001.PartyIdentification285
        # OrgnlDataElmts  : ISO20022.Cain004001.OriginalDataElements3
        # AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalAmounts4~
        # TxAmts  : ISO20022.Cain004001.TransactionAmounts3
        # ConvsDtTm  : ISO20022.Cain004001.DateTime2
        # TxId  : ISO20022.Cain004001.TransactionIdentification57
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Cain004001.ProgrammeMode5~
        # Dstn  : ISO20022.Cain004001.PartyIdentification286
        # Issr  : ISO20022.Cain004001.PartyIdentification286
        # Rcvr  : ISO20022.Cain004001.PartyIdentification286
        # AcctTo  : ISO20022.Cain004001.AccountDetails4
        # AcctFr  : ISO20022.Cain004001.AccountDetails4
        # Card  : ISO20022.Cain004001.CardData12
        # Sndr  : ISO20022.Cain004001.PartyIdentification286
        # Acqrr  : ISO20022.Cain004001.PartyIdentification286
        # Orgtr  : ISO20022.Cain004001.PartyIdentification286
        # TxChrtcs  : ISO20022.Cain004001.TransactionCharacteristics1
        # Hdr  : ISO20022.Cain004001.Header71
    }
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ContentInformationType41
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.SupplementaryData1
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ProtectedData2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.StrongCustomerAuthentication2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalData2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AddendumData7
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ProcessingResult22
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.DisputeDocumentation1
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.DisputeData4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Reconciliation4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalFee3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.SettlementService6
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Jurisdiction2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AccountBalance3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalService2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Instalment6
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.SpecialProgrammeQualification2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.RiskContext3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Verification7
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Cardholder22
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Wallet3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Token2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Context20
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Terminal8
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification285
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.OriginalDataElements3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalAmounts4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.TransactionAmounts3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.DateTime2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.TransactionIdentification57
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ProgrammeMode5
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AccountDetails4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AccountDetails4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.CardData12
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.TransactionCharacteristics1
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cain004001.FinancialResponseV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain004001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain004001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain004001.ProtectedData2>||XmlElement()||
|#|StrngCstmrAuthntcn|ISO20022.Cain004001.StrongCustomerAuthentication2||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData2>||XmlElement()||
|#|AdddmData|ISO20022.Cain004001.AddendumData7||XmlElement()||
|#|PrcgRslt|ISO20022.Cain004001.ProcessingResult22||XmlElement()||
|#|Dcmnttn|global::System.Collections.Generic.List<ISO20022.Cain004001.DisputeDocumentation1>||XmlElement()||
|#|DsptData|global::System.Collections.Generic.List<ISO20022.Cain004001.DisputeData4>||XmlElement()||
|#|Rcncltn|ISO20022.Cain004001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cain004001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cain004001.Jurisdiction2||XmlElement()||
|#|AcctBal|global::System.Collections.Generic.List<ISO20022.Cain004001.AccountBalance3>||XmlElement()||
|#|AddtlSvc|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalService2>||XmlElement()||
|#|Instlmt|ISO20022.Cain004001.Instalment6||XmlElement()||
|#|SpclPrgrmmQlfctn|global::System.Collections.Generic.List<ISO20022.Cain004001.SpecialProgrammeQualification2>||XmlElement()||
|#|Rsk|global::System.Collections.Generic.List<ISO20022.Cain004001.RiskContext3>||XmlElement()||
|#|Vrfctn|global::System.Collections.Generic.List<ISO20022.Cain004001.Verification7>||XmlElement()||
|#|Crdhldr|ISO20022.Cain004001.Cardholder22||XmlElement()||
|#|Wllt|ISO20022.Cain004001.Wallet3||XmlElement()||
|#|Tkn|ISO20022.Cain004001.Token2||XmlElement()||
|#|ICCRltdData|String||XmlElement()||
|#|Cntxt|ISO20022.Cain004001.Context20||XmlElement()||
|#|Termnl|ISO20022.Cain004001.Terminal8||XmlElement()||
|#|Accptr|ISO20022.Cain004001.PartyIdentification285||XmlElement()||
|#|OrgnlDataElmts|ISO20022.Cain004001.OriginalDataElements3||XmlElement()||
|#|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalAmounts4>||XmlElement()||
|#|TxAmts|ISO20022.Cain004001.TransactionAmounts3||XmlElement()||
|#|ConvsDtTm|ISO20022.Cain004001.DateTime2||XmlElement()||
|#|TxId|ISO20022.Cain004001.TransactionIdentification57||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Cain004001.ProgrammeMode5>||XmlElement()||
|#|Dstn|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|AcctTo|ISO20022.Cain004001.AccountDetails4||XmlElement()||
|#|AcctFr|ISO20022.Cain004001.AccountDetails4||XmlElement()||
|#|Card|ISO20022.Cain004001.CardData12||XmlElement()||
|#|Sndr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|TxChrtcs|ISO20022.Cain004001.TransactionCharacteristics1||XmlElement()||
|#|Hdr|ISO20022.Cain004001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validElement(StrngCstmrAuthntcn),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(AdddmData),validElement(PrcgRslt),validList("""Dcmnttn""",Dcmnttn),validElement(Dcmnttn),validList("""DsptData""",DsptData),validElement(DsptData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""AcctBal""",AcctBal),validElement(AcctBal),validList("""AddtlSvc""",AddtlSvc),validElement(AddtlSvc),validElement(Instlmt),validList("""SpclPrgrmmQlfctn""",SpclPrgrmmQlfctn),validElement(SpclPrgrmmQlfctn),validList("""Rsk""",Rsk),validElement(Rsk),validList("""Vrfctn""",Vrfctn),validElement(Vrfctn),validElement(Crdhldr),validElement(Wllt),validElement(Tkn),validPattern("""ICCRltdData""",ICCRltdData,"""([0-9A-F][0-9A-F]){1,10000)  """),validElement(Cntxt),validElement(Termnl),validElement(Accptr),validElement(OrgnlDataElmts),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(TxAmts),validElement(ConvsDtTm),validElement(TxId),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(AcctTo),validElement(AcctFr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(TxChrtcs),validElement(Hdr))|

