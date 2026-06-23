# cafm.001.001.03-physical
```mermaid
classDiagram
    class ISO20022.Cafm001001.FileActionInitiationV03 {
        # SctyTrlr  : ISO20022.Cafm001001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.ProtectedData2~
        # RspnCd  : String
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData2~
        # Rcncltn  : ISO20022.Cafm001001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cafm001001.SettlementService6
        # Jursdctn  : ISO20022.Cafm001001.Jurisdiction2
        # Crdhldr  : ISO20022.Cafm001001.Cardholder22
        # Wllt  : ISO20022.Cafm001001.Wallet3
        # CstmrDvc  : ISO20022.Cafm001001.CustomerDevice5
        # Tkn  : ISO20022.Cafm001001.Token2
        # Pyee  : ISO20022.Cafm001001.PartyIdentification287
        # Pyer  : ISO20022.Cafm001001.PartyIdentification287
        # POICmpnt  : global::System.Collections.Generic.List~ISO20022.Cafm001001.PointOfInteractionComponent16~
        # Termnl  : ISO20022.Cafm001001.Terminal7
        # Accptr  : ISO20022.Cafm001001.PartyIdentification284
        # Crrctn  : ISO20022.Cafm001001.CorrectionIdentification1
        # FileSctyCd  : String
        # ActnDt  : DateTime
        # DataRcrd  : ISO20022.Cafm001001.DataRecord1Choice
        # Frmt  : String
        # FileNm  : String
        # LifeCyclId  : String
        # RtrvlRefNb  : String
        # TrnsmssnDtTm  : DateTime
        # SysTracAudtNb  : String
        # Prgrmm  : ISO20022.Cafm001001.ProgrammeMode5
        # Dstn  : ISO20022.Cafm001001.PartyIdentification286
        # Issr  : ISO20022.Cafm001001.PartyIdentification286
        # Rcvr  : ISO20022.Cafm001001.PartyIdentification286
        # Card  : ISO20022.Cafm001001.CardData15
        # Sndr  : ISO20022.Cafm001001.PartyIdentification286
        # Acqrr  : ISO20022.Cafm001001.PartyIdentification286
        # Orgtr  : ISO20022.Cafm001001.PartyIdentification286
        # Conttn  : String
        # TxDesc  : String
        # OthrFileActnTp  : String
        # FileActnTp  : String
        # FileActnScp  : String
        # AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        # MsgRsn  : global::System.Collections.Generic.List~String~
        # Hdr  : ISO20022.Cafm001001.Header71
    }
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.ContentInformationType41
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.SupplementaryData1
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.ProtectedData2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.AdditionalData2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Reconciliation4
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.AdditionalFee3
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.SettlementService6
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Jurisdiction2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Cardholder22
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Wallet3
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.CustomerDevice5
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Token2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification287
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification287
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PointOfInteractionComponent16
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Terminal7
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification284
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.CorrectionIdentification1
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.DataRecord1Choice
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.ProgrammeMode5
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.CardData15
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- String
    ISO20022.Cafm001001.FileActionInitiationV03 *-- String
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Header71
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cafm001001.FileActionInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cafm001001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cafm001001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cafm001001.ProtectedData2>||XmlElement()||
|#|RspnCd|String||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData2>||XmlElement()||
|#|Rcncltn|ISO20022.Cafm001001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cafm001001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cafm001001.Jurisdiction2||XmlElement()||
|#|Crdhldr|ISO20022.Cafm001001.Cardholder22||XmlElement()||
|#|Wllt|ISO20022.Cafm001001.Wallet3||XmlElement()||
|#|CstmrDvc|ISO20022.Cafm001001.CustomerDevice5||XmlElement()||
|#|Tkn|ISO20022.Cafm001001.Token2||XmlElement()||
|#|Pyee|ISO20022.Cafm001001.PartyIdentification287||XmlElement()||
|#|Pyer|ISO20022.Cafm001001.PartyIdentification287||XmlElement()||
|#|POICmpnt|global::System.Collections.Generic.List<ISO20022.Cafm001001.PointOfInteractionComponent16>||XmlElement()||
|#|Termnl|ISO20022.Cafm001001.Terminal7||XmlElement()||
|#|Accptr|ISO20022.Cafm001001.PartyIdentification284||XmlElement()||
|#|Crrctn|ISO20022.Cafm001001.CorrectionIdentification1||XmlElement()||
|#|FileSctyCd|String||XmlElement()||
|#|ActnDt|DateTime||XmlElement()||
|#|DataRcrd|ISO20022.Cafm001001.DataRecord1Choice||XmlElement()||
|#|Frmt|String||XmlElement()||
|#|FileNm|String||XmlElement()||
|#|LifeCyclId|String||XmlElement()||
|#|RtrvlRefNb|String||XmlElement()||
|#|TrnsmssnDtTm|DateTime||XmlElement()||
|#|SysTracAudtNb|String||XmlElement()||
|#|Prgrmm|ISO20022.Cafm001001.ProgrammeMode5||XmlElement()||
|#|Dstn|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Card|ISO20022.Cafm001001.CardData15||XmlElement()||
|#|Sndr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Conttn|String||XmlElement()||
|#|TxDesc|String||XmlElement()||
|#|OthrFileActnTp|String||XmlElement()||
|#|FileActnTp|String||XmlElement()||
|#|FileActnScp|String||XmlElement()||
|#|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|Hdr|ISO20022.Cafm001001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(Crdhldr),validElement(Wllt),validElement(CstmrDvc),validElement(Tkn),validElement(Pyee),validElement(Pyer),validList("""POICmpnt""",POICmpnt),validElement(POICmpnt),validElement(Termnl),validElement(Accptr),validElement(Crrctn),validElement(DataRcrd),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validElement(Hdr))|

