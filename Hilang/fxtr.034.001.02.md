# fxtr.034.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr034001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr034001.AgreedRate3 {
        + QtdCcy  : String
        + UnitCcy  : String
        + XchgRate  : Decimal
    }
    class ISO20022.Fxtr034001.AlternateIdentification1 {
        + IdSrc  : ISO20022.Fxtr034001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Fxtr034001.AlternateIdentification1 *-- ISO20022.Fxtr034001.IdentificationSource1Choice
    class ISO20022.Fxtr034001.ClearingMethod1Code {
        NENE = 
        NEMA = 
        GRNE = 
    }
    class ISO20022.Fxtr034001.ConfirmationRequest1Code {
        STAT = 
        CNRR = 
        CONF = 
    }
    class ISO20022.Fxtr034001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Fxtr034001.DateFormat45Choice {
        + NotSpcfdDt  : String
        + Dt  : ISO20022.Fxtr034001.DateAndDateTime2Choice
    }
    ISO20022.Fxtr034001.DateFormat45Choice *-- ISO20022.Fxtr034001.DateAndDateTime2Choice
    class ISO20022.Fxtr034001.DateType8Code {
        ONGO = 
        UKWN = 
    }
    class ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr034001.SupplementaryData1~
        # QryTradSts  : String
        # QryStartNb  : String
        # QryPrd  : ISO20022.Fxtr034001.Period12
        # ConfTp  : String
        # TradDtl  : ISO20022.Fxtr034001.Trade9
        # ReqId  : ISO20022.Fxtr034001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr034001.Header23
    }
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.SupplementaryData1
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.Period12
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.Trade9
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.MessageIdentification1
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.Header23
    class ISO20022.Fxtr034001.GenericIdentification32 {
        + ShrtNm  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Fxtr034001.Header23 {
        + CreDtTm  : DateTime
        + MsgSeqNb  : Decimal
        + RcptPty  : ISO20022.Fxtr034001.GenericIdentification32
        + InitgPty  : ISO20022.Fxtr034001.GenericIdentification32
        + XchgId  : String
        + FrmtVrsn  : String
    }
    ISO20022.Fxtr034001.Header23 *-- ISO20022.Fxtr034001.GenericIdentification32
    ISO20022.Fxtr034001.Header23 *-- ISO20022.Fxtr034001.GenericIdentification32
    class ISO20022.Fxtr034001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Fxtr034001.IdentificationType2Code {
        USDE = 
        RICC = 
        CFET = 
        CDCO = 
    }
    class ISO20022.Fxtr034001.InstrumentLeg7 {
        + LegSctyId  : ISO20022.Fxtr034001.SecurityIdentification18
        + LegSymb  : String
        + LegCcy  : String
        + LegValDt  : DateTime
        + LegValtnRate  : ISO20022.Fxtr034001.AgreedRate3
        + LegRskAmt  : ISO20022.Fxtr034001.ActiveCurrencyAndAmount
        + LegClctdCtrPtyCcyLastQty  : ISO20022.Fxtr034001.ActiveCurrencyAndAmount
        + LegFwdPts  : Decimal
        + LegOrdrQty  : ISO20022.Fxtr034001.ActiveCurrencyAndAmount
        + LegSttlmCcy  : String
        + LegLastPric  : ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount
        + LegSttlmDt  : DateTime
        + LegSttlmTp  : String
        + LegSd  : String
    }
    ISO20022.Fxtr034001.InstrumentLeg7 *-- ISO20022.Fxtr034001.SecurityIdentification18
    ISO20022.Fxtr034001.InstrumentLeg7 *-- ISO20022.Fxtr034001.AgreedRate3
    ISO20022.Fxtr034001.InstrumentLeg7 *-- ISO20022.Fxtr034001.ActiveCurrencyAndAmount
    ISO20022.Fxtr034001.InstrumentLeg7 *-- ISO20022.Fxtr034001.ActiveCurrencyAndAmount
    ISO20022.Fxtr034001.InstrumentLeg7 *-- ISO20022.Fxtr034001.ActiveCurrencyAndAmount
    ISO20022.Fxtr034001.InstrumentLeg7 *-- ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Fxtr034001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Fxtr034001.PartyType3Code {
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Fxtr034001.PartyType4Code {
        TAXH = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
    }
    class ISO20022.Fxtr034001.Period12 {
        + EndDt  : ISO20022.Fxtr034001.DateFormat45Choice
        + StartDt  : ISO20022.Fxtr034001.DateFormat45Choice
    }
    ISO20022.Fxtr034001.Period12 *-- ISO20022.Fxtr034001.DateFormat45Choice
    ISO20022.Fxtr034001.Period12 *-- ISO20022.Fxtr034001.DateFormat45Choice
    class ISO20022.Fxtr034001.QueryTradeStatus1Code {
        QRTR = 
        QNTR = 
        QETR = 
        QCIR = 
        QCTR = 
        QAST = 
    }
    class ISO20022.Fxtr034001.SecurityIdentification18 {
        + SctyId  : String
        + SctyIdSrc  : String
    }
    class ISO20022.Fxtr034001.SecurityIdentification38Choice {
        + Cmon  : String
        + CTA  : String
        + Blmbrg  : String
        + TckrSymb  : String
        + RIC  : String
        + AltrnId  : ISO20022.Fxtr034001.AlternateIdentification1
        + ISIN  : String
    }
    ISO20022.Fxtr034001.SecurityIdentification38Choice *-- ISO20022.Fxtr034001.AlternateIdentification1
    class ISO20022.Fxtr034001.SettlementDate8Code {
        WHID = 
        WISS = 
        WDIS = 
        WHIF = 
        TTWO = 
        TTRE = 
        TONE = 
        TFOR = 
        TFIV = 
        TBAT = 
        SELL = 
        SAVE = 
        REGU = 
        PRVD = 
        FUTU = 
        MONT = 
        CLEA = 
        CASH = 
        ENDC = 
        ASAP = 
    }
    class ISO20022.Fxtr034001.Side1Code {
        UNDI = 
        OPPO = 
        DEFI = 
        CSHE = 
        CRSH = 
        CROS = 
        SSEX = 
        SESH = 
        SEPL = 
        BUMI = 
        TWOS = 
        SELL = 
        BUYI = 
    }
    class ISO20022.Fxtr034001.SupplementaryData1 {
        + Envlp  : ISO20022.Fxtr034001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Fxtr034001.SupplementaryData1 *-- ISO20022.Fxtr034001.SupplementaryDataEnvelope1
    class ISO20022.Fxtr034001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Fxtr034001.Trade10 {
        + AssoctdTradRef  : global::System.Collections.Generic.List~String~
        + DltaInd  : String
        + OptnInd  : String
        + FxgDt  : DateTime
        + FxgCcy  : String
        + SctyId  : ISO20022.Fxtr034001.SecurityIdentification18
        + RskAmt  : ISO20022.Fxtr034001.ActiveCurrencyAndAmount
        + ValDt  : DateTime
        + ClctdCtrPtyCcyLastQty  : ISO20022.Fxtr034001.ActiveCurrencyAndAmount
        + FwdPts  : Decimal
        + ValtnRate  : ISO20022.Fxtr034001.AgreedRate3
        + SttlmDt  : DateTime
        + SttlmTp  : String
        + LastQty  : ISO20022.Fxtr034001.ActiveCurrencyAndAmount
        + ExctnPric  : ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Fxtr034001.Trade10 *-- ISO20022.Fxtr034001.SecurityIdentification18
    ISO20022.Fxtr034001.Trade10 *-- ISO20022.Fxtr034001.ActiveCurrencyAndAmount
    ISO20022.Fxtr034001.Trade10 *-- ISO20022.Fxtr034001.ActiveCurrencyAndAmount
    ISO20022.Fxtr034001.Trade10 *-- ISO20022.Fxtr034001.AgreedRate3
    ISO20022.Fxtr034001.Trade10 *-- ISO20022.Fxtr034001.ActiveCurrencyAndAmount
    ISO20022.Fxtr034001.Trade10 *-- ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Fxtr034001.Trade9 {
        + AssoctdTradRef  : global::System.Collections.Generic.List~String~
        + PdctId  : ISO20022.Fxtr034001.SecurityIdentification38Choice
        + SwpLeg  : global::System.Collections.Generic.List~ISO20022.Fxtr034001.InstrumentLeg7~
        + FXDtls  : ISO20022.Fxtr034001.Trade10
        + PlcOfConf  : String
        + Symb  : String
        + ClrMtd  : String
        + TradgMd  : String
        + TradgMtd  : String
        + SttlmCcy  : String
        + TradgCcy  : String
        + FXTradPdct  : String
        + TradDt  : DateTime
        + TradId  : String
    }
    ISO20022.Fxtr034001.Trade9 *-- ISO20022.Fxtr034001.SecurityIdentification38Choice
    ISO20022.Fxtr034001.Trade9 *-- ISO20022.Fxtr034001.InstrumentLeg7
    ISO20022.Fxtr034001.Trade9 *-- ISO20022.Fxtr034001.Trade10
    class ISO20022.Fxtr034001.TradingMethodType1Code {
        ANCL = 
        TEAU = 
        QUAU = 
        ONCT = 
        NETR = 
        LIOR = 
        CUMA = 
        CERB = 
        BITR = 
    }
    class ISO20022.Fxtr034001.TradingModeType1Code {
        ANON = 
        BILA = 
        MARC = 
        AUCT = 
        NETR = 
        ORDR = 
        QUDR = 
    }
    class ISO20022.Fxtr034001.UnderlyingProductIdentifier1Code {
        SWAP = 
        SPOT = 
        NDFO = 
        FORW = 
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

## Value ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr034001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr034001.AgreedRate3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr034001.AlternateIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Fxtr034001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Enum ISO20022.Fxtr034001.ClearingMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NENE|Int32||XmlEnum("""NENE""")||
||NEMA|Int32||XmlEnum("""NEMA""")||
||GRNE|Int32||XmlEnum("""GRNE""")||

---

## Enum ISO20022.Fxtr034001.ConfirmationRequest1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STAT|Int32||XmlEnum("""STAT""")||
||CNRR|Int32||XmlEnum("""CNRR""")||
||CONF|Int32||XmlEnum("""CONF""")||

---

## Value ISO20022.Fxtr034001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Fxtr034001.DateFormat45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdDt|String||XmlElement()||
|+|Dt|ISO20022.Fxtr034001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Dt),validChoice(NotSpcfdDt,Dt))|

---

## Enum ISO20022.Fxtr034001.DateType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Type ISO20022.Fxtr034001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXTradConfReq|ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXTradConfReq))|

---

## Entity ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr034001.SupplementaryData1>||XmlElement()||
|#|QryTradSts|String||XmlElement()||
|#|QryStartNb|String||XmlElement()||
|#|QryPrd|ISO20022.Fxtr034001.Period12||XmlElement()||
|#|ConfTp|String||XmlElement()||
|#|TradDtl|ISO20022.Fxtr034001.Trade9||XmlElement()||
|#|ReqId|ISO20022.Fxtr034001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr034001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validPattern("""QryStartNb""",QryStartNb,"""[0-9]{1,35)"""),validElement(QryPrd),validElement(TradDtl),validElement(ReqId),validElement(Hdr))|

---

## Value ISO20022.Fxtr034001.GenericIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr034001.Header23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|MsgSeqNb|Decimal||XmlElement()||
|+|RcptPty|ISO20022.Fxtr034001.GenericIdentification32||XmlElement()||
|+|InitgPty|ISO20022.Fxtr034001.GenericIdentification32||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|FrmtVrsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcptPty),validElement(InitgPty),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Fxtr034001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2)"""),validChoice(Prtry,Dmst))|

---

## Enum ISO20022.Fxtr034001.IdentificationType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USDE|Int32||XmlEnum("""USDE""")||
||RICC|Int32||XmlEnum("""RICC""")||
||CFET|Int32||XmlEnum("""CFET""")||
||CDCO|Int32||XmlEnum("""CDCO""")||

---

## Value ISO20022.Fxtr034001.InstrumentLeg7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LegSctyId|ISO20022.Fxtr034001.SecurityIdentification18||XmlElement()||
|+|LegSymb|String||XmlElement()||
|+|LegCcy|String||XmlElement()||
|+|LegValDt|DateTime||XmlElement()||
|+|LegValtnRate|ISO20022.Fxtr034001.AgreedRate3||XmlElement()||
|+|LegRskAmt|ISO20022.Fxtr034001.ActiveCurrencyAndAmount||XmlElement()||
|+|LegClctdCtrPtyCcyLastQty|ISO20022.Fxtr034001.ActiveCurrencyAndAmount||XmlElement()||
|+|LegFwdPts|Decimal||XmlElement()||
|+|LegOrdrQty|ISO20022.Fxtr034001.ActiveCurrencyAndAmount||XmlElement()||
|+|LegSttlmCcy|String||XmlElement()||
|+|LegLastPric|ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|LegSttlmDt|DateTime||XmlElement()||
|+|LegSttlmTp|String||XmlElement()||
|+|LegSd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LegSctyId),validPattern("""LegCcy""",LegCcy,"""[A-Z]{3,3)"""),validElement(LegValtnRate),validElement(LegRskAmt),validElement(LegClctdCtrPtyCcyLastQty),validElement(LegOrdrQty),validPattern("""LegSttlmCcy""",LegSttlmCcy,"""[A-Z]{3,3)"""),validElement(LegLastPric))|

---

## Value ISO20022.Fxtr034001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Fxtr034001.PartyType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OPOI|Int32||XmlEnum("""OPOI""")||

---

## Enum ISO20022.Fxtr034001.PartyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAXH|Int32||XmlEnum("""TAXH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Fxtr034001.Period12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EndDt|ISO20022.Fxtr034001.DateFormat45Choice||XmlElement()||
|+|StartDt|ISO20022.Fxtr034001.DateFormat45Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EndDt),validElement(StartDt))|

---

## Enum ISO20022.Fxtr034001.QueryTradeStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||QRTR|Int32||XmlEnum("""QRTR""")||
||QNTR|Int32||XmlEnum("""QNTR""")||
||QETR|Int32||XmlEnum("""QETR""")||
||QCIR|Int32||XmlEnum("""QCIR""")||
||QCTR|Int32||XmlEnum("""QCTR""")||
||QAST|Int32||XmlEnum("""QAST""")||

---

## Value ISO20022.Fxtr034001.SecurityIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyId|String||XmlElement()||
|+|SctyIdSrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr034001.SecurityIdentification38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmon|String||XmlElement()||
|+|CTA|String||XmlElement()||
|+|Blmbrg|String||XmlElement()||
|+|TckrSymb|String||XmlElement()||
|+|RIC|String||XmlElement()||
|+|AltrnId|ISO20022.Fxtr034001.AlternateIdentification1||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Blmbrg""",Blmbrg,"""(BBG)[BCDFGHJKLMNPQRSTVWXYZ\d]{8)\d"""),validElement(AltrnId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""),validChoice(Cmon,CTA,Blmbrg,TckrSymb,RIC,AltrnId,ISIN))|

---

## Enum ISO20022.Fxtr034001.SettlementDate8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WHID|Int32||XmlEnum("""WHID""")||
||WISS|Int32||XmlEnum("""WISS""")||
||WDIS|Int32||XmlEnum("""WDIS""")||
||WHIF|Int32||XmlEnum("""WHIF""")||
||TTWO|Int32||XmlEnum("""TTWO""")||
||TTRE|Int32||XmlEnum("""TTRE""")||
||TONE|Int32||XmlEnum("""TONE""")||
||TFOR|Int32||XmlEnum("""TFOR""")||
||TFIV|Int32||XmlEnum("""TFIV""")||
||TBAT|Int32||XmlEnum("""TBAT""")||
||SELL|Int32||XmlEnum("""SELL""")||
||SAVE|Int32||XmlEnum("""SAVE""")||
||REGU|Int32||XmlEnum("""REGU""")||
||PRVD|Int32||XmlEnum("""PRVD""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||MONT|Int32||XmlEnum("""MONT""")||
||CLEA|Int32||XmlEnum("""CLEA""")||
||CASH|Int32||XmlEnum("""CASH""")||
||ENDC|Int32||XmlEnum("""ENDC""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Enum ISO20022.Fxtr034001.Side1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNDI|Int32||XmlEnum("""UNDI""")||
||OPPO|Int32||XmlEnum("""OPPO""")||
||DEFI|Int32||XmlEnum("""DEFI""")||
||CSHE|Int32||XmlEnum("""CSHE""")||
||CRSH|Int32||XmlEnum("""CRSH""")||
||CROS|Int32||XmlEnum("""CROS""")||
||SSEX|Int32||XmlEnum("""SSEX""")||
||SESH|Int32||XmlEnum("""SESH""")||
||SEPL|Int32||XmlEnum("""SEPL""")||
||BUMI|Int32||XmlEnum("""BUMI""")||
||TWOS|Int32||XmlEnum("""TWOS""")||
||SELL|Int32||XmlEnum("""SELL""")||
||BUYI|Int32||XmlEnum("""BUYI""")||

---

## Value ISO20022.Fxtr034001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Fxtr034001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Fxtr034001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr034001.Trade10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AssoctdTradRef|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DltaInd|String||XmlElement()||
|+|OptnInd|String||XmlElement()||
|+|FxgDt|DateTime||XmlElement()||
|+|FxgCcy|String||XmlElement()||
|+|SctyId|ISO20022.Fxtr034001.SecurityIdentification18||XmlElement()||
|+|RskAmt|ISO20022.Fxtr034001.ActiveCurrencyAndAmount||XmlElement()||
|+|ValDt|DateTime||XmlElement()||
|+|ClctdCtrPtyCcyLastQty|ISO20022.Fxtr034001.ActiveCurrencyAndAmount||XmlElement()||
|+|FwdPts|Decimal||XmlElement()||
|+|ValtnRate|ISO20022.Fxtr034001.AgreedRate3||XmlElement()||
|+|SttlmDt|DateTime||XmlElement()||
|+|SttlmTp|String||XmlElement()||
|+|LastQty|ISO20022.Fxtr034001.ActiveCurrencyAndAmount||XmlElement()||
|+|ExctnPric|ISO20022.Fxtr034001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FxgCcy""",FxgCcy,"""[A-Z]{3,3)"""),validElement(SctyId),validElement(RskAmt),validElement(ClctdCtrPtyCcyLastQty),validElement(ValtnRate),validElement(LastQty),validElement(ExctnPric))|

---

## Value ISO20022.Fxtr034001.Trade9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AssoctdTradRef|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PdctId|ISO20022.Fxtr034001.SecurityIdentification38Choice||XmlElement()||
|+|SwpLeg|global::System.Collections.Generic.List<ISO20022.Fxtr034001.InstrumentLeg7>||XmlElement()||
|+|FXDtls|ISO20022.Fxtr034001.Trade10||XmlElement()||
|+|PlcOfConf|String||XmlElement()||
|+|Symb|String||XmlElement()||
|+|ClrMtd|String||XmlElement()||
|+|TradgMd|String||XmlElement()||
|+|TradgMtd|String||XmlElement()||
|+|SttlmCcy|String||XmlElement()||
|+|TradgCcy|String||XmlElement()||
|+|FXTradPdct|String||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
|+|TradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PdctId),validList("""SwpLeg""",SwpLeg),validElement(SwpLeg),validElement(FXDtls),validPattern("""PlcOfConf""",PlcOfConf,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validPattern("""SttlmCcy""",SttlmCcy,"""[A-Z]{3,3)"""),validPattern("""TradgCcy""",TradgCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Fxtr034001.TradingMethodType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANCL|Int32||XmlEnum("""ANCL""")||
||TEAU|Int32||XmlEnum("""TEAU""")||
||QUAU|Int32||XmlEnum("""QUAU""")||
||ONCT|Int32||XmlEnum("""ONCT""")||
||NETR|Int32||XmlEnum("""NETR""")||
||LIOR|Int32||XmlEnum("""LIOR""")||
||CUMA|Int32||XmlEnum("""CUMA""")||
||CERB|Int32||XmlEnum("""CERB""")||
||BITR|Int32||XmlEnum("""BITR""")||

---

## Enum ISO20022.Fxtr034001.TradingModeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANON|Int32||XmlEnum("""ANON""")||
||BILA|Int32||XmlEnum("""BILA""")||
||MARC|Int32||XmlEnum("""MARC""")||
||AUCT|Int32||XmlEnum("""AUCT""")||
||NETR|Int32||XmlEnum("""NETR""")||
||ORDR|Int32||XmlEnum("""ORDR""")||
||QUDR|Int32||XmlEnum("""QUDR""")||

---

## Enum ISO20022.Fxtr034001.UnderlyingProductIdentifier1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SWAP|Int32||XmlEnum("""SWAP""")||
||SPOT|Int32||XmlEnum("""SPOT""")||
||NDFO|Int32||XmlEnum("""NDFO""")||
||FORW|Int32||XmlEnum("""FORW""")||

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

