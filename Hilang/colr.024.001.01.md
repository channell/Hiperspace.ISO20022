# colr.024.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr024001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr024001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr024001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Colr024001.AlternatePartyIdentification7 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Colr024001.IdentificationType42Choice
    }
    ISO20022.Colr024001.AlternatePartyIdentification7 *-- ISO20022.Colr024001.IdentificationType42Choice
    class ISO20022.Colr024001.AmountAndDirection49 {
        + FXDtls  : ISO20022.Colr024001.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Colr024001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Colr024001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr024001.AmountAndDirection49 *-- ISO20022.Colr024001.ForeignExchangeTerms23
    ISO20022.Colr024001.AmountAndDirection49 *-- ISO20022.Colr024001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Colr024001.AmountAndDirection49 *-- ISO20022.Colr024001.ActiveCurrencyAndAmount
    class ISO20022.Colr024001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Colr024001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Colr024001.BlockChainAddressWallet3 *-- ISO20022.Colr024001.GenericIdentification30
    class ISO20022.Colr024001.CollateralParties8 {
        + TrptyAgt  : ISO20022.Colr024001.PartyIdentification136
        + ClntPtyB  : ISO20022.Colr024001.PartyIdentificationAndAccount193
        + PtyB  : ISO20022.Colr024001.PartyIdentificationAndAccount203
        + ClntPtyA  : ISO20022.Colr024001.PartyIdentificationAndAccount193
        + PtyA  : ISO20022.Colr024001.PartyIdentificationAndAccount202
    }
    ISO20022.Colr024001.CollateralParties8 *-- ISO20022.Colr024001.PartyIdentification136
    ISO20022.Colr024001.CollateralParties8 *-- ISO20022.Colr024001.PartyIdentificationAndAccount193
    ISO20022.Colr024001.CollateralParties8 *-- ISO20022.Colr024001.PartyIdentificationAndAccount203
    ISO20022.Colr024001.CollateralParties8 *-- ISO20022.Colr024001.PartyIdentificationAndAccount193
    ISO20022.Colr024001.CollateralParties8 *-- ISO20022.Colr024001.PartyIdentificationAndAccount202
    class ISO20022.Colr024001.CollateralRole1Code {
        TAKE = 
        GIVE = 
    }
    class ISO20022.Colr024001.CollateralTransactionType1Choice {
        + Prtry  : ISO20022.Colr024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr024001.CollateralTransactionType1Choice *-- ISO20022.Colr024001.GenericIdentification30
    class ISO20022.Colr024001.CollateralTransactionType1Code {
        TERM = 
        RATA = 
        PADJ = 
        MADJ = 
        INIT = 
        DBVT = 
        DADJ = 
        CADJ = 
        CDTA = 
        AADJ = 
    }
    class ISO20022.Colr024001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Colr024001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr024001.ExposureType14Code {
        MGLD = 
        SHSL = 
        REPO = 
        TRBD = 
        EQUI = 
        CCPC = 
        UDMS = 
        TRCP = 
        TBAS = 
        SWPT = 
        SCIE = 
        SCIR = 
        SLEB = 
        SCRP = 
        SBSC = 
        SLOA = 
        RVPO = 
        OTCD = 
        LIQU = 
        OPTN = 
        FUTR = 
        FORW = 
        FORX = 
        FIXI = 
        EXPT = 
        EXTD = 
        EQUS = 
        EQPT = 
        CRPR = 
        CCIR = 
        CRSP = 
        CRTL = 
        CRDS = 
        COMM = 
        CBCO = 
        PAYM = 
        BFWD = 
    }
    class ISO20022.Colr024001.ExposureType23Choice {
        + Prtry  : ISO20022.Colr024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr024001.ExposureType23Choice *-- ISO20022.Colr024001.GenericIdentification30
    class ISO20022.Colr024001.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Colr024001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Colr024001.ForeignExchangeTerms23 *-- ISO20022.Colr024001.ActiveCurrencyAndAmount
    class ISO20022.Colr024001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Colr024001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr024001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr024001.IdentificationType42Choice {
        + Prtry  : ISO20022.Colr024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr024001.IdentificationType42Choice *-- ISO20022.Colr024001.GenericIdentification30
    class ISO20022.Colr024001.NameAndAddress5 {
        + Adr  : ISO20022.Colr024001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Colr024001.NameAndAddress5 *-- ISO20022.Colr024001.PostalAddress1
    class ISO20022.Colr024001.PartyIdentification120Choice {
        + NmAndAdr  : ISO20022.Colr024001.NameAndAddress5
        + PrtryId  : ISO20022.Colr024001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr024001.PartyIdentification120Choice *-- ISO20022.Colr024001.NameAndAddress5
    ISO20022.Colr024001.PartyIdentification120Choice *-- ISO20022.Colr024001.GenericIdentification36
    class ISO20022.Colr024001.PartyIdentification136 {
        + LEI  : String
        + Id  : ISO20022.Colr024001.PartyIdentification120Choice
    }
    ISO20022.Colr024001.PartyIdentification136 *-- ISO20022.Colr024001.PartyIdentification120Choice
    class ISO20022.Colr024001.PartyIdentificationAndAccount193 {
        + AltrnId  : ISO20022.Colr024001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr024001.PartyIdentification120Choice
    }
    ISO20022.Colr024001.PartyIdentificationAndAccount193 *-- ISO20022.Colr024001.AlternatePartyIdentification7
    ISO20022.Colr024001.PartyIdentificationAndAccount193 *-- ISO20022.Colr024001.PartyIdentification120Choice
    class ISO20022.Colr024001.PartyIdentificationAndAccount202 {
        + PtyCpcty  : ISO20022.Colr024001.TradingPartyCapacity5Choice
        + AcctOwnr  : ISO20022.Colr024001.PartyIdentification136
        + BlckChainAdrOrWllt  : ISO20022.Colr024001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr024001.SecuritiesAccount19
        + AltrnId  : ISO20022.Colr024001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr024001.PartyIdentification120Choice
    }
    ISO20022.Colr024001.PartyIdentificationAndAccount202 *-- ISO20022.Colr024001.TradingPartyCapacity5Choice
    ISO20022.Colr024001.PartyIdentificationAndAccount202 *-- ISO20022.Colr024001.PartyIdentification136
    ISO20022.Colr024001.PartyIdentificationAndAccount202 *-- ISO20022.Colr024001.BlockChainAddressWallet3
    ISO20022.Colr024001.PartyIdentificationAndAccount202 *-- ISO20022.Colr024001.SecuritiesAccount19
    ISO20022.Colr024001.PartyIdentificationAndAccount202 *-- ISO20022.Colr024001.AlternatePartyIdentification7
    ISO20022.Colr024001.PartyIdentificationAndAccount202 *-- ISO20022.Colr024001.PartyIdentification120Choice
    class ISO20022.Colr024001.PartyIdentificationAndAccount203 {
        + PtyCpcty  : ISO20022.Colr024001.TradingPartyCapacity5Choice
        + BlckChainAdrOrWllt  : ISO20022.Colr024001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr024001.SecuritiesAccount19
        + AltrnId  : ISO20022.Colr024001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr024001.PartyIdentification120Choice
    }
    ISO20022.Colr024001.PartyIdentificationAndAccount203 *-- ISO20022.Colr024001.TradingPartyCapacity5Choice
    ISO20022.Colr024001.PartyIdentificationAndAccount203 *-- ISO20022.Colr024001.BlockChainAddressWallet3
    ISO20022.Colr024001.PartyIdentificationAndAccount203 *-- ISO20022.Colr024001.SecuritiesAccount19
    ISO20022.Colr024001.PartyIdentificationAndAccount203 *-- ISO20022.Colr024001.AlternatePartyIdentification7
    ISO20022.Colr024001.PartyIdentificationAndAccount203 *-- ISO20022.Colr024001.PartyIdentification120Choice
    class ISO20022.Colr024001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Colr024001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Colr024001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Colr024001.SecuritiesAccount19 *-- ISO20022.Colr024001.GenericIdentification30
    class ISO20022.Colr024001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr024001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr024001.SupplementaryData1 *-- ISO20022.Colr024001.SupplementaryDataEnvelope1
    class ISO20022.Colr024001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Colr024001.TradingCapacity7Code {
        PRIN = 
        AGEN = 
    }
    class ISO20022.Colr024001.TradingPartyCapacity5Choice {
        + Prtry  : ISO20022.Colr024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr024001.TradingPartyCapacity5Choice *-- ISO20022.Colr024001.GenericIdentification30
    class ISO20022.Colr024001.TransactionIdentifications44 {
        + CmonTxId  : String
        + CtrPtyCollTxId  : String
        + CtrPtyCollInstrId  : String
        + ClntCollTxId  : String
        + ClntCollInstrId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + TrptyAgtSvcPrvdrCollInstrId  : String
    }
    class ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 {
        # SplmtryData  : ISO20022.Colr024001.SupplementaryData1
        # ReqdExctnDt  : ISO20022.Colr024001.DateAndDateTime2Choice
        # TxAmt  : ISO20022.Colr024001.AmountAndDirection49
        # CollPties  : ISO20022.Colr024001.CollateralParties8
        # ElgbltySetPrfl  : ISO20022.Colr024001.GenericIdentification1
        # CollSd  : String
        # XpsrTp  : ISO20022.Colr024001.ExposureType23Choice
        # CollTxTp  : ISO20022.Colr024001.CollateralTransactionType1Choice
        # TxInstrId  : ISO20022.Colr024001.TransactionIdentifications44
    }
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.SupplementaryData1
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.DateAndDateTime2Choice
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.AmountAndDirection49
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.CollateralParties8
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.GenericIdentification1
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.ExposureType23Choice
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.CollateralTransactionType1Choice
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.TransactionIdentifications44
    class ISO20022.Colr024001.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Hiperspace.Edge
        + Tos (To = this) : Hiperspace.Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Hiperspace.Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Value ISO20022.Colr024001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr024001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Colr024001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Colr024001.AlternatePartyIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Colr024001.IdentificationType42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Colr024001.AmountAndDirection49


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Colr024001.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Colr024001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Colr024001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Colr024001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr024001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr024001.CollateralParties8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|ISO20022.Colr024001.PartyIdentification136||XmlElement()||
|+|ClntPtyB|ISO20022.Colr024001.PartyIdentificationAndAccount193||XmlElement()||
|+|PtyB|ISO20022.Colr024001.PartyIdentificationAndAccount203||XmlElement()||
|+|ClntPtyA|ISO20022.Colr024001.PartyIdentificationAndAccount193||XmlElement()||
|+|PtyA|ISO20022.Colr024001.PartyIdentificationAndAccount202||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyAgt),validElement(ClntPtyB),validElement(PtyB),validElement(ClntPtyA),validElement(PtyA))|

---

## Enum ISO20022.Colr024001.CollateralRole1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||GIVE|Int32||XmlEnum("""GIVE""")||

---

## Value ISO20022.Colr024001.CollateralTransactionType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr024001.CollateralTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TERM|Int32||XmlEnum("""TERM""")||
||RATA|Int32||XmlEnum("""RATA""")||
||PADJ|Int32||XmlEnum("""PADJ""")||
||MADJ|Int32||XmlEnum("""MADJ""")||
||INIT|Int32||XmlEnum("""INIT""")||
||DBVT|Int32||XmlEnum("""DBVT""")||
||DADJ|Int32||XmlEnum("""DADJ""")||
||CADJ|Int32||XmlEnum("""CADJ""")||
||CDTA|Int32||XmlEnum("""CDTA""")||
||AADJ|Int32||XmlEnum("""AADJ""")||

---

## Enum ISO20022.Colr024001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Colr024001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Colr024001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyCollAllgmtNtfctnCxlAdvc|ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyCollAllgmtNtfctnCxlAdvc))|

---

## Enum ISO20022.Colr024001.ExposureType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGLD|Int32||XmlEnum("""MGLD""")||
||SHSL|Int32||XmlEnum("""SHSL""")||
||REPO|Int32||XmlEnum("""REPO""")||
||TRBD|Int32||XmlEnum("""TRBD""")||
||EQUI|Int32||XmlEnum("""EQUI""")||
||CCPC|Int32||XmlEnum("""CCPC""")||
||UDMS|Int32||XmlEnum("""UDMS""")||
||TRCP|Int32||XmlEnum("""TRCP""")||
||TBAS|Int32||XmlEnum("""TBAS""")||
||SWPT|Int32||XmlEnum("""SWPT""")||
||SCIE|Int32||XmlEnum("""SCIE""")||
||SCIR|Int32||XmlEnum("""SCIR""")||
||SLEB|Int32||XmlEnum("""SLEB""")||
||SCRP|Int32||XmlEnum("""SCRP""")||
||SBSC|Int32||XmlEnum("""SBSC""")||
||SLOA|Int32||XmlEnum("""SLOA""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||OTCD|Int32||XmlEnum("""OTCD""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||FORW|Int32||XmlEnum("""FORW""")||
||FORX|Int32||XmlEnum("""FORX""")||
||FIXI|Int32||XmlEnum("""FIXI""")||
||EXPT|Int32||XmlEnum("""EXPT""")||
||EXTD|Int32||XmlEnum("""EXTD""")||
||EQUS|Int32||XmlEnum("""EQUS""")||
||EQPT|Int32||XmlEnum("""EQPT""")||
||CRPR|Int32||XmlEnum("""CRPR""")||
||CCIR|Int32||XmlEnum("""CCIR""")||
||CRSP|Int32||XmlEnum("""CRSP""")||
||CRTL|Int32||XmlEnum("""CRTL""")||
||CRDS|Int32||XmlEnum("""CRDS""")||
||COMM|Int32||XmlEnum("""COMM""")||
||CBCO|Int32||XmlEnum("""CBCO""")||
||PAYM|Int32||XmlEnum("""PAYM""")||
||BFWD|Int32||XmlEnum("""BFWD""")||

---

## Value ISO20022.Colr024001.ExposureType23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr024001.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Colr024001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr024001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr024001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Colr024001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr024001.IdentificationType42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr024001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr024001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Colr024001.PartyIdentification120Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr024001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Colr024001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr024001.PartyIdentification136


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr024001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr024001.PartyIdentificationAndAccount193


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|ISO20022.Colr024001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr024001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr024001.PartyIdentificationAndAccount202


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Colr024001.TradingPartyCapacity5Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Colr024001.PartyIdentification136||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr024001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr024001.SecuritiesAccount19||XmlElement()||
|+|AltrnId|ISO20022.Colr024001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr024001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr024001.PartyIdentificationAndAccount203


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Colr024001.TradingPartyCapacity5Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr024001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr024001.SecuritiesAccount19||XmlElement()||
|+|AltrnId|ISO20022.Colr024001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr024001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr024001.PostalAddress1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Colr024001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr024001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr024001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr024001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr024001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Colr024001.TradingCapacity7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIN|Int32||XmlEnum("""PRIN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Value ISO20022.Colr024001.TradingPartyCapacity5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr024001.TransactionIdentifications44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmonTxId|String||XmlElement()||
|+|CtrPtyCollTxId|String||XmlElement()||
|+|CtrPtyCollInstrId|String||XmlElement()||
|+|ClntCollTxId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|ISO20022.Colr024001.SupplementaryData1||XmlElement()||
|#|ReqdExctnDt|ISO20022.Colr024001.DateAndDateTime2Choice||XmlElement()||
|#|TxAmt|ISO20022.Colr024001.AmountAndDirection49||XmlElement()||
|#|CollPties|ISO20022.Colr024001.CollateralParties8||XmlElement()||
|#|ElgbltySetPrfl|ISO20022.Colr024001.GenericIdentification1||XmlElement()||
|#|CollSd|String||XmlElement()||
|#|XpsrTp|ISO20022.Colr024001.ExposureType23Choice||XmlElement()||
|#|CollTxTp|ISO20022.Colr024001.CollateralTransactionType1Choice||XmlElement()||
|#|TxInstrId|ISO20022.Colr024001.TransactionIdentifications44||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SplmtryData),validElement(ReqdExctnDt),validElement(TxAmt),validElement(CollPties),validElement(ElgbltySetPrfl),validElement(XpsrTp),validElement(CollTxTp),validElement(TxInstrId))|

---

## Enum ISO20022.Colr024001.TypeOfIdentification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||DRLC|Int32||XmlEnum("""DRLC""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CHTY|Int32||XmlEnum("""CHTY""")||
||CCPT|Int32||XmlEnum("""CCPT""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = this|
||Tos|Hiperspace.Edge|||To = this|

