# cain.017.001.03-physical
```mermaid
classDiagram
    class ISO20022.Cain017001.InquiryResponseV03 {
        # SctyTrlr  : ISO20022.Cain017001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain017001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain017001.ProtectedData2~
        # StrngCstmrAuthntcn  : ISO20022.Cain017001.StrongCustomerAuthentication2
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain017001.AdditionalData2~
        # PrcgRslt  : ISO20022.Cain017001.ProcessingResult22
        # OrgnlRspnCd  : String
        # Rcncltn  : ISO20022.Cain017001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain017001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cain017001.SettlementService6
        # Jursdctn  : ISO20022.Cain017001.Jurisdiction2
        # AcctStmtData  : global::System.Collections.Generic.List~ISO20022.Cain017001.AccountStatementData3~
        # AcctBal  : global::System.Collections.Generic.List~ISO20022.Cain017001.AccountBalance3~
        # AddtlSvc  : global::System.Collections.Generic.List~ISO20022.Cain017001.AdditionalService2~
        # Instlmt  : ISO20022.Cain017001.Instalment6
        # SpclPrgrmmQlfctn  : global::System.Collections.Generic.List~ISO20022.Cain017001.SpecialProgrammeQualification2~
        # Rsk  : global::System.Collections.Generic.List~ISO20022.Cain017001.RiskContext3~
        # Vrfctn  : global::System.Collections.Generic.List~ISO20022.Cain017001.Verification7~
        # Crdhldr  : ISO20022.Cain017001.Cardholder22
        # Tkn  : ISO20022.Cain017001.Token2
        # Wllt  : ISO20022.Cain017001.Wallet3
        # ICCRltdData  : String
        # Cntxt  : ISO20022.Cain017001.Context20
        # Termnl  : ISO20022.Cain017001.Terminal8
        # Accptr  : ISO20022.Cain017001.PartyIdentification285
        # AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain017001.AdditionalAmounts4~
        # ConvsDtTm  : ISO20022.Cain017001.DateTime2
        # TxAmts  : ISO20022.Cain017001.TransactionAmounts4
        # TxId  : ISO20022.Cain017001.TransactionIdentification54
        # CardPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain017001.ProgrammeMode5~
        # Dstn  : ISO20022.Cain017001.PartyIdentification286
        # Issr  : ISO20022.Cain017001.PartyIdentification286
        # Rcvr  : ISO20022.Cain017001.PartyIdentification286
        # AcctFr  : ISO20022.Cain017001.AccountDetails4
        # Card  : ISO20022.Cain017001.CardData12
        # Sndr  : ISO20022.Cain017001.PartyIdentification286
        # Acqrr  : ISO20022.Cain017001.PartyIdentification286
        # Orgtr  : ISO20022.Cain017001.PartyIdentification286
        # TxChrtcs  : ISO20022.Cain017001.TransactionCharacteristics2
        # Hdr  : ISO20022.Cain017001.Header71
    }
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.ContentInformationType41
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.SupplementaryData1
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.ProtectedData2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.StrongCustomerAuthentication2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AdditionalData2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.ProcessingResult22
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Reconciliation4
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AdditionalFee3
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.SettlementService6
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Jurisdiction2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AccountStatementData3
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AccountBalance3
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AdditionalService2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Instalment6
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.SpecialProgrammeQualification2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.RiskContext3
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Verification7
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Cardholder22
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Token2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Wallet3
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Context20
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Terminal8
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification285
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AdditionalAmounts4
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.DateTime2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.TransactionAmounts4
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.TransactionIdentification54
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.ProgrammeMode5
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification286
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification286
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification286
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.AccountDetails4
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.CardData12
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification286
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification286
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.PartyIdentification286
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.TransactionCharacteristics2
    ISO20022.Cain017001.InquiryResponseV03 *-- ISO20022.Cain017001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cain017001.InquiryResponseV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain017001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain017001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain017001.ProtectedData2>||XmlElement()||
|#|StrngCstmrAuthntcn|ISO20022.Cain017001.StrongCustomerAuthentication2||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain017001.AdditionalData2>||XmlElement()||
|#|PrcgRslt|ISO20022.Cain017001.ProcessingResult22||XmlElement()||
|#|OrgnlRspnCd|String||XmlElement()||
|#|Rcncltn|ISO20022.Cain017001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain017001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cain017001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cain017001.Jurisdiction2||XmlElement()||
|#|AcctStmtData|global::System.Collections.Generic.List<ISO20022.Cain017001.AccountStatementData3>||XmlElement()||
|#|AcctBal|global::System.Collections.Generic.List<ISO20022.Cain017001.AccountBalance3>||XmlElement()||
|#|AddtlSvc|global::System.Collections.Generic.List<ISO20022.Cain017001.AdditionalService2>||XmlElement()||
|#|Instlmt|ISO20022.Cain017001.Instalment6||XmlElement()||
|#|SpclPrgrmmQlfctn|global::System.Collections.Generic.List<ISO20022.Cain017001.SpecialProgrammeQualification2>||XmlElement()||
|#|Rsk|global::System.Collections.Generic.List<ISO20022.Cain017001.RiskContext3>||XmlElement()||
|#|Vrfctn|global::System.Collections.Generic.List<ISO20022.Cain017001.Verification7>||XmlElement()||
|#|Crdhldr|ISO20022.Cain017001.Cardholder22||XmlElement()||
|#|Tkn|ISO20022.Cain017001.Token2||XmlElement()||
|#|Wllt|ISO20022.Cain017001.Wallet3||XmlElement()||
|#|ICCRltdData|String||XmlElement()||
|#|Cntxt|ISO20022.Cain017001.Context20||XmlElement()||
|#|Termnl|ISO20022.Cain017001.Terminal8||XmlElement()||
|#|Accptr|ISO20022.Cain017001.PartyIdentification285||XmlElement()||
|#|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain017001.AdditionalAmounts4>||XmlElement()||
|#|ConvsDtTm|ISO20022.Cain017001.DateTime2||XmlElement()||
|#|TxAmts|ISO20022.Cain017001.TransactionAmounts4||XmlElement()||
|#|TxId|ISO20022.Cain017001.TransactionIdentification54||XmlElement()||
|#|CardPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain017001.ProgrammeMode5>||XmlElement()||
|#|Dstn|ISO20022.Cain017001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cain017001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain017001.PartyIdentification286||XmlElement()||
|#|AcctFr|ISO20022.Cain017001.AccountDetails4||XmlElement()||
|#|Card|ISO20022.Cain017001.CardData12||XmlElement()||
|#|Sndr|ISO20022.Cain017001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cain017001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain017001.PartyIdentification286||XmlElement()||
|#|TxChrtcs|ISO20022.Cain017001.TransactionCharacteristics2||XmlElement()||
|#|Hdr|ISO20022.Cain017001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validElement(StrngCstmrAuthntcn),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(PrcgRslt),validPattern("""OrgnlRspnCd""",OrgnlRspnCd,"""[0-9A-Z]{2,2)"""),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""AcctStmtData""",AcctStmtData),validElement(AcctStmtData),validList("""AcctBal""",AcctBal),validElement(AcctBal),validList("""AddtlSvc""",AddtlSvc),validElement(AddtlSvc),validElement(Instlmt),validList("""SpclPrgrmmQlfctn""",SpclPrgrmmQlfctn),validElement(SpclPrgrmmQlfctn),validList("""Rsk""",Rsk),validElement(Rsk),validList("""Vrfctn""",Vrfctn),validElement(Vrfctn),validElement(Crdhldr),validElement(Tkn),validElement(Wllt),validPattern("""ICCRltdData""",ICCRltdData,"""([0-9A-F][0-9A-F]){1,10000)  """),validElement(Cntxt),validElement(Termnl),validElement(Accptr),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(ConvsDtTm),validElement(TxAmts),validElement(TxId),validList("""CardPrgrmm""",CardPrgrmm),validElement(CardPrgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(AcctFr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(TxChrtcs),validElement(Hdr))|

