# cain.023.001.03-physical
```mermaid
classDiagram
    class ISO20022.Cain023001.CardManagementInitiationV03 {
        # SctyTrlr  : ISO20022.Cain023001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain023001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain023001.ProtectedData2~
        # StrngCstmrAuthntcn  : ISO20022.Cain023001.StrongCustomerAuthentication2
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain023001.AdditionalData2~
        # PrcgRslt  : ISO20022.Cain023001.ProcessingResult27
        # Rcncltn  : ISO20022.Cain023001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain023001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cain023001.SettlementService5
        # Jursdctn  : ISO20022.Cain023001.Jurisdiction2
        # AddtlSvc  : global::System.Collections.Generic.List~ISO20022.Cain023001.AdditionalService2~
        # Rsk  : global::System.Collections.Generic.List~ISO20022.Cain023001.RiskContext3~
        # Vrfctn  : global::System.Collections.Generic.List~ISO20022.Cain023001.Verification6~
        # Crdhldr  : ISO20022.Cain023001.Cardholder22
        # Wllt  : ISO20022.Cain023001.Wallet3
        # CstmrDvc  : ISO20022.Cain023001.CustomerDevice5
        # Tkn  : ISO20022.Cain023001.Token2
        # ICCRltdData  : String
        # Cntxt  : ISO20022.Cain023001.Context23
        # POICmpnt  : global::System.Collections.Generic.List~ISO20022.Cain023001.PointOfInteractionComponent16~
        # Termnl  : ISO20022.Cain023001.Terminal7
        # Accptr  : ISO20022.Cain023001.PartyIdentification288
        # OrgnlDataElmts  : ISO20022.Cain023001.OriginalDataElements4
        # AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain023001.AdditionalAmounts4~
        # TxAmts  : ISO20022.Cain023001.TransactionAmounts4
        # XchgRate  : global::System.Collections.Generic.List~ISO20022.Cain023001.ExchangeRateInformation5~
        # ConvsDtTm  : ISO20022.Cain023001.DateTime2
        # NewPINData  : ISO20022.Cain023001.PINData1
        # TxId  : ISO20022.Cain023001.TransactionIdentification57
        # Prgrmm  : ISO20022.Cain023001.ProgrammeMode4
        # Dstn  : ISO20022.Cain023001.PartyIdentification286
        # Issr  : ISO20022.Cain023001.PartyIdentification286
        # Rcvr  : ISO20022.Cain023001.PartyIdentification286
        # AcctTo  : ISO20022.Cain023001.AccountDetails4
        # AcctFr  : ISO20022.Cain023001.AccountDetails4
        # Card  : ISO20022.Cain023001.CardData11
        # Sndr  : ISO20022.Cain023001.PartyIdentification286
        # Acqrr  : ISO20022.Cain023001.PartyIdentification286
        # Orgtr  : ISO20022.Cain023001.PartyIdentification286
        # TxChrtcs  : ISO20022.Cain023001.TransactionCharacteristics2
        # Hdr  : ISO20022.Cain023001.Header71
    }
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.ContentInformationType41
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.SupplementaryData1
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.ProtectedData2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.StrongCustomerAuthentication2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.AdditionalData2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.ProcessingResult27
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Reconciliation4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.AdditionalFee3
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.SettlementService5
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Jurisdiction2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.AdditionalService2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.RiskContext3
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Verification6
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Cardholder22
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Wallet3
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.CustomerDevice5
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Token2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Context23
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PointOfInteractionComponent16
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Terminal7
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification288
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.OriginalDataElements4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.AdditionalAmounts4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.TransactionAmounts4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.ExchangeRateInformation5
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.DateTime2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PINData1
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.TransactionIdentification57
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.ProgrammeMode4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification286
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification286
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification286
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.AccountDetails4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.AccountDetails4
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.CardData11
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification286
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification286
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.PartyIdentification286
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.TransactionCharacteristics2
    ISO20022.Cain023001.CardManagementInitiationV03 *-- ISO20022.Cain023001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cain023001.CardManagementInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain023001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain023001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain023001.ProtectedData2>||XmlElement()||
|#|StrngCstmrAuthntcn|ISO20022.Cain023001.StrongCustomerAuthentication2||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain023001.AdditionalData2>||XmlElement()||
|#|PrcgRslt|ISO20022.Cain023001.ProcessingResult27||XmlElement()||
|#|Rcncltn|ISO20022.Cain023001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain023001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cain023001.SettlementService5||XmlElement()||
|#|Jursdctn|ISO20022.Cain023001.Jurisdiction2||XmlElement()||
|#|AddtlSvc|global::System.Collections.Generic.List<ISO20022.Cain023001.AdditionalService2>||XmlElement()||
|#|Rsk|global::System.Collections.Generic.List<ISO20022.Cain023001.RiskContext3>||XmlElement()||
|#|Vrfctn|global::System.Collections.Generic.List<ISO20022.Cain023001.Verification6>||XmlElement()||
|#|Crdhldr|ISO20022.Cain023001.Cardholder22||XmlElement()||
|#|Wllt|ISO20022.Cain023001.Wallet3||XmlElement()||
|#|CstmrDvc|ISO20022.Cain023001.CustomerDevice5||XmlElement()||
|#|Tkn|ISO20022.Cain023001.Token2||XmlElement()||
|#|ICCRltdData|String||XmlElement()||
|#|Cntxt|ISO20022.Cain023001.Context23||XmlElement()||
|#|POICmpnt|global::System.Collections.Generic.List<ISO20022.Cain023001.PointOfInteractionComponent16>||XmlElement()||
|#|Termnl|ISO20022.Cain023001.Terminal7||XmlElement()||
|#|Accptr|ISO20022.Cain023001.PartyIdentification288||XmlElement()||
|#|OrgnlDataElmts|ISO20022.Cain023001.OriginalDataElements4||XmlElement()||
|#|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain023001.AdditionalAmounts4>||XmlElement()||
|#|TxAmts|ISO20022.Cain023001.TransactionAmounts4||XmlElement()||
|#|XchgRate|global::System.Collections.Generic.List<ISO20022.Cain023001.ExchangeRateInformation5>||XmlElement()||
|#|ConvsDtTm|ISO20022.Cain023001.DateTime2||XmlElement()||
|#|NewPINData|ISO20022.Cain023001.PINData1||XmlElement()||
|#|TxId|ISO20022.Cain023001.TransactionIdentification57||XmlElement()||
|#|Prgrmm|ISO20022.Cain023001.ProgrammeMode4||XmlElement()||
|#|Dstn|ISO20022.Cain023001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cain023001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain023001.PartyIdentification286||XmlElement()||
|#|AcctTo|ISO20022.Cain023001.AccountDetails4||XmlElement()||
|#|AcctFr|ISO20022.Cain023001.AccountDetails4||XmlElement()||
|#|Card|ISO20022.Cain023001.CardData11||XmlElement()||
|#|Sndr|ISO20022.Cain023001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cain023001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain023001.PartyIdentification286||XmlElement()||
|#|TxChrtcs|ISO20022.Cain023001.TransactionCharacteristics2||XmlElement()||
|#|Hdr|ISO20022.Cain023001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validElement(StrngCstmrAuthntcn),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(PrcgRslt),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""AddtlSvc""",AddtlSvc),validElement(AddtlSvc),validList("""Rsk""",Rsk),validElement(Rsk),validList("""Vrfctn""",Vrfctn),validElement(Vrfctn),validElement(Crdhldr),validElement(Wllt),validElement(CstmrDvc),validElement(Tkn),validPattern("""ICCRltdData""",ICCRltdData,"""([0-9A-F][0-9A-F]){1,10000)  """),validElement(Cntxt),validList("""POICmpnt""",POICmpnt),validElement(POICmpnt),validElement(Termnl),validElement(Accptr),validElement(OrgnlDataElmts),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(TxAmts),validList("""XchgRate""",XchgRate),validElement(XchgRate),validElement(ConvsDtTm),validElement(NewPINData),validElement(TxId),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(AcctTo),validElement(AcctFr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(TxChrtcs),validElement(Hdr))|

