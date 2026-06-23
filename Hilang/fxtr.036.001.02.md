# fxtr.036.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Fxtr036001.AccountIdentification26 {
        + Prtry  : ISO20022.Fxtr036001.SimpleIdentificationInformation4
    }
    ISO20022.Fxtr036001.AccountIdentification26 *-- ISO20022.Fxtr036001.SimpleIdentificationInformation4
    class ISO20022.Fxtr036001.AccountIdentification30 {
        + Id  : ISO20022.Fxtr036001.AccountIdentification26
        + AcctTp  : String
    }
    ISO20022.Fxtr036001.AccountIdentification30 *-- ISO20022.Fxtr036001.AccountIdentification26
    class ISO20022.Fxtr036001.AccountInformationType1Code {
        SSCA = 
        SOCA = 
        SCIN = 
        SCIC = 
        SCAN = 
        MSAN = 
        MSBS = 
        NOCC = 
        OMSA = 
        SCAA = 
        SCAC = 
        NODC = 
        MCAD = 
        MSBN = 
        MSAA = 
        MCIN = 
        MCIC = 
        MCAN = 
        MCAA = 
        IBNC = 
        IBBD = 
        IBBC = 
        FCBN = 
        FCAN = 
        FCAA = 
        DEAC = 
        CUAC = 
        CBDC = 
        CBCC = 
        CBND = 
        CBNC = 
        CBBD = 
        CBBC = 
        CMSA = 
        BIDC = 
        BICC = 
        BIND = 
        BINC = 
        BIBD = 
        BIBC = 
        IBDC = 
        IBCC = 
        IBND = 
    }
    class ISO20022.Fxtr036001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr036001.SupplementaryData1~
        # UndrlygPdctTp  : String
        # TradId  : String
        # CtrPtyRoleId  : ISO20022.Fxtr036001.TradePartyIdentification9
        # TradgSdId  : ISO20022.Fxtr036001.TradePartyIdentification9
        # CxlReqId  : ISO20022.Fxtr036001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr036001.Header23
    }
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.SupplementaryData1
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.TradePartyIdentification9
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.TradePartyIdentification9
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.MessageIdentification1
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.Header23
    class ISO20022.Fxtr036001.FundIdentification6 {
        + CtdnId  : ISO20022.Fxtr036001.PartyIdentification251Choice
        + AcctIdWthCtdn  : String
        + FndId  : String
    }
    ISO20022.Fxtr036001.FundIdentification6 *-- ISO20022.Fxtr036001.PartyIdentification251Choice
    class ISO20022.Fxtr036001.GenericIdentification32 {
        + ShrtNm  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Fxtr036001.Header23 {
        + CreDtTm  : DateTime
        + MsgSeqNb  : Decimal
        + RcptPty  : ISO20022.Fxtr036001.GenericIdentification32
        + InitgPty  : ISO20022.Fxtr036001.GenericIdentification32
        + XchgId  : String
        + FrmtVrsn  : String
    }
    ISO20022.Fxtr036001.Header23 *-- ISO20022.Fxtr036001.GenericIdentification32
    ISO20022.Fxtr036001.Header23 *-- ISO20022.Fxtr036001.GenericIdentification32
    class ISO20022.Fxtr036001.IdentificationType1Code {
        CFET = 
        BICO = 
        BASC = 
    }
    class ISO20022.Fxtr036001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Fxtr036001.NameAndAddress8 {
        + AltrntvIdr  : global::System.Collections.Generic.List~String~
        + Adr  : ISO20022.Fxtr036001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Fxtr036001.NameAndAddress8 *-- ISO20022.Fxtr036001.PostalAddress1
    class ISO20022.Fxtr036001.OptionParty1Code {
        BYER = 
        SLLR = 
    }
    class ISO20022.Fxtr036001.OptionParty3Code {
        TAKE = 
        MAKE = 
    }
    class ISO20022.Fxtr036001.PartyIdentification251Choice {
        + AnyBIC  : ISO20022.Fxtr036001.PartyIdentification265
        + NmAndAdr  : ISO20022.Fxtr036001.NameAndAddress8
    }
    ISO20022.Fxtr036001.PartyIdentification251Choice *-- ISO20022.Fxtr036001.PartyIdentification265
    ISO20022.Fxtr036001.PartyIdentification251Choice *-- ISO20022.Fxtr036001.NameAndAddress8
    class ISO20022.Fxtr036001.PartyIdentification265 {
        + AltrntvIdr  : global::System.Collections.Generic.List~String~
        + AnyBIC  : String
    }
    class ISO20022.Fxtr036001.PartyIdentification78 {
        + TradPtyId  : String
        + PtySrc  : String
    }
    class ISO20022.Fxtr036001.PartyIdentification90 {
        + Id  : String
        + IdTp  : String
    }
    class ISO20022.Fxtr036001.PartyIdentificationAndAccount119 {
        + AcctId  : global::System.Collections.Generic.List~ISO20022.Fxtr036001.AccountIdentification30~
        + PtyId  : global::System.Collections.Generic.List~ISO20022.Fxtr036001.PartyIdentification90~
    }
    ISO20022.Fxtr036001.PartyIdentificationAndAccount119 *-- ISO20022.Fxtr036001.AccountIdentification30
    ISO20022.Fxtr036001.PartyIdentificationAndAccount119 *-- ISO20022.Fxtr036001.PartyIdentification90
    class ISO20022.Fxtr036001.PartyIdentificationType1Code {
        FLNF = 
        FLCN = 
        FIID = 
        FICO = 
        EXVE = 
        ELCO = 
        DEPA = 
        DECN = 
        CMIN = 
        CONU = 
        CMOT = 
        COIN = 
        CMID = 
        CLIN = 
        BRID = 
        AUIT = 
        USNA = 
        USIT = 
        TANA = 
        TRCO = 
        TACN = 
        SLNF = 
        SLCN = 
        RMID = 
        POAD = 
        PONU = 
        PASS = 
        OSCO = 
        NOMM = 
        METY = 
        MEOC = 
        MAMA = 
        IGBT = 
        IICS = 
        INGN = 
        FXSN = 
        FXID = 
    }
    class ISO20022.Fxtr036001.PartyType3Code {
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Fxtr036001.PartyType4Code {
        TAXH = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
    }
    class ISO20022.Fxtr036001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Fxtr036001.SimpleIdentificationInformation4 {
        + Id  : String
    }
    class ISO20022.Fxtr036001.SupplementaryData1 {
        + Envlp  : ISO20022.Fxtr036001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Fxtr036001.SupplementaryData1 *-- ISO20022.Fxtr036001.SupplementaryDataEnvelope1
    class ISO20022.Fxtr036001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Fxtr036001.TradePartyIdentification9 {
        + SubmitgPty  : ISO20022.Fxtr036001.PartyIdentificationAndAccount119
        + TradPtyId  : ISO20022.Fxtr036001.PartyIdentification78
        + InitrInd  : String
        + BuyrOrSellrInd  : String
        + FndInf  : ISO20022.Fxtr036001.FundIdentification6
    }
    ISO20022.Fxtr036001.TradePartyIdentification9 *-- ISO20022.Fxtr036001.PartyIdentificationAndAccount119
    ISO20022.Fxtr036001.TradePartyIdentification9 *-- ISO20022.Fxtr036001.PartyIdentification78
    ISO20022.Fxtr036001.TradePartyIdentification9 *-- ISO20022.Fxtr036001.FundIdentification6
    class ISO20022.Fxtr036001.UnderlyingProductIdentifier1Code {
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

## Value ISO20022.Fxtr036001.AccountIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Fxtr036001.SimpleIdentificationInformation4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry))|

---

## Value ISO20022.Fxtr036001.AccountIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Fxtr036001.AccountIdentification26||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Enum ISO20022.Fxtr036001.AccountInformationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSCA|Int32||XmlEnum("""SSCA""")||
||SOCA|Int32||XmlEnum("""SOCA""")||
||SCIN|Int32||XmlEnum("""SCIN""")||
||SCIC|Int32||XmlEnum("""SCIC""")||
||SCAN|Int32||XmlEnum("""SCAN""")||
||MSAN|Int32||XmlEnum("""MSAN""")||
||MSBS|Int32||XmlEnum("""MSBS""")||
||NOCC|Int32||XmlEnum("""NOCC""")||
||OMSA|Int32||XmlEnum("""OMSA""")||
||SCAA|Int32||XmlEnum("""SCAA""")||
||SCAC|Int32||XmlEnum("""SCAC""")||
||NODC|Int32||XmlEnum("""NODC""")||
||MCAD|Int32||XmlEnum("""MCAD""")||
||MSBN|Int32||XmlEnum("""MSBN""")||
||MSAA|Int32||XmlEnum("""MSAA""")||
||MCIN|Int32||XmlEnum("""MCIN""")||
||MCIC|Int32||XmlEnum("""MCIC""")||
||MCAN|Int32||XmlEnum("""MCAN""")||
||MCAA|Int32||XmlEnum("""MCAA""")||
||IBNC|Int32||XmlEnum("""IBNC""")||
||IBBD|Int32||XmlEnum("""IBBD""")||
||IBBC|Int32||XmlEnum("""IBBC""")||
||FCBN|Int32||XmlEnum("""FCBN""")||
||FCAN|Int32||XmlEnum("""FCAN""")||
||FCAA|Int32||XmlEnum("""FCAA""")||
||DEAC|Int32||XmlEnum("""DEAC""")||
||CUAC|Int32||XmlEnum("""CUAC""")||
||CBDC|Int32||XmlEnum("""CBDC""")||
||CBCC|Int32||XmlEnum("""CBCC""")||
||CBND|Int32||XmlEnum("""CBND""")||
||CBNC|Int32||XmlEnum("""CBNC""")||
||CBBD|Int32||XmlEnum("""CBBD""")||
||CBBC|Int32||XmlEnum("""CBBC""")||
||CMSA|Int32||XmlEnum("""CMSA""")||
||BIDC|Int32||XmlEnum("""BIDC""")||
||BICC|Int32||XmlEnum("""BICC""")||
||BIND|Int32||XmlEnum("""BIND""")||
||BINC|Int32||XmlEnum("""BINC""")||
||BIBD|Int32||XmlEnum("""BIBD""")||
||BIBC|Int32||XmlEnum("""BIBC""")||
||IBDC|Int32||XmlEnum("""IBDC""")||
||IBCC|Int32||XmlEnum("""IBCC""")||
||IBND|Int32||XmlEnum("""IBND""")||

---

## Enum ISO20022.Fxtr036001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Type ISO20022.Fxtr036001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXTradConfReqCxlReq|ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXTradConfReqCxlReq))|

---

## Entity ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr036001.SupplementaryData1>||XmlElement()||
|#|UndrlygPdctTp|String||XmlElement()||
|#|TradId|String||XmlElement()||
|#|CtrPtyRoleId|ISO20022.Fxtr036001.TradePartyIdentification9||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr036001.TradePartyIdentification9||XmlElement()||
|#|CxlReqId|ISO20022.Fxtr036001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr036001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CtrPtyRoleId),validElement(TradgSdId),validElement(CxlReqId),validElement(Hdr))|

---

## Value ISO20022.Fxtr036001.FundIdentification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtdnId|ISO20022.Fxtr036001.PartyIdentification251Choice||XmlElement()||
|+|AcctIdWthCtdn|String||XmlElement()||
|+|FndId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtdnId))|

---

## Value ISO20022.Fxtr036001.GenericIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr036001.Header23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|MsgSeqNb|Decimal||XmlElement()||
|+|RcptPty|ISO20022.Fxtr036001.GenericIdentification32||XmlElement()||
|+|InitgPty|ISO20022.Fxtr036001.GenericIdentification32||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|FrmtVrsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcptPty),validElement(InitgPty),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""))|

---

## Enum ISO20022.Fxtr036001.IdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CFET|Int32||XmlEnum("""CFET""")||
||BICO|Int32||XmlEnum("""BICO""")||
||BASC|Int32||XmlEnum("""BASC""")||

---

## Value ISO20022.Fxtr036001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr036001.NameAndAddress8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrntvIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Adr|ISO20022.Fxtr036001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AltrntvIdr""",AltrntvIdr,10),validElement(Adr))|

---

## Enum ISO20022.Fxtr036001.OptionParty1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BYER|Int32||XmlEnum("""BYER""")||
||SLLR|Int32||XmlEnum("""SLLR""")||

---

## Enum ISO20022.Fxtr036001.OptionParty3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||MAKE|Int32||XmlEnum("""MAKE""")||

---

## Value ISO20022.Fxtr036001.PartyIdentification251Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AnyBIC|ISO20022.Fxtr036001.PartyIdentification265||XmlElement()||
|+|NmAndAdr|ISO20022.Fxtr036001.NameAndAddress8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AnyBIC),validElement(NmAndAdr),validChoice(AnyBIC,NmAndAdr))|

---

## Value ISO20022.Fxtr036001.PartyIdentification265


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrntvIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AltrntvIdr""",AltrntvIdr,10),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Fxtr036001.PartyIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradPtyId|String||XmlElement()||
|+|PtySrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr036001.PartyIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|IdTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr036001.PartyIdentificationAndAccount119


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|global::System.Collections.Generic.List<ISO20022.Fxtr036001.AccountIdentification30>||XmlElement()||
|+|PtyId|global::System.Collections.Generic.List<ISO20022.Fxtr036001.PartyIdentification90>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctId""",AcctId),validList("""AcctId""",AcctId),validElement(AcctId),validRequired("""PtyId""",PtyId),validList("""PtyId""",PtyId),validElement(PtyId))|

---

## Enum ISO20022.Fxtr036001.PartyIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLNF|Int32||XmlEnum("""FLNF""")||
||FLCN|Int32||XmlEnum("""FLCN""")||
||FIID|Int32||XmlEnum("""FIID""")||
||FICO|Int32||XmlEnum("""FICO""")||
||EXVE|Int32||XmlEnum("""EXVE""")||
||ELCO|Int32||XmlEnum("""ELCO""")||
||DEPA|Int32||XmlEnum("""DEPA""")||
||DECN|Int32||XmlEnum("""DECN""")||
||CMIN|Int32||XmlEnum("""CMIN""")||
||CONU|Int32||XmlEnum("""CONU""")||
||CMOT|Int32||XmlEnum("""CMOT""")||
||COIN|Int32||XmlEnum("""COIN""")||
||CMID|Int32||XmlEnum("""CMID""")||
||CLIN|Int32||XmlEnum("""CLIN""")||
||BRID|Int32||XmlEnum("""BRID""")||
||AUIT|Int32||XmlEnum("""AUIT""")||
||USNA|Int32||XmlEnum("""USNA""")||
||USIT|Int32||XmlEnum("""USIT""")||
||TANA|Int32||XmlEnum("""TANA""")||
||TRCO|Int32||XmlEnum("""TRCO""")||
||TACN|Int32||XmlEnum("""TACN""")||
||SLNF|Int32||XmlEnum("""SLNF""")||
||SLCN|Int32||XmlEnum("""SLCN""")||
||RMID|Int32||XmlEnum("""RMID""")||
||POAD|Int32||XmlEnum("""POAD""")||
||PONU|Int32||XmlEnum("""PONU""")||
||PASS|Int32||XmlEnum("""PASS""")||
||OSCO|Int32||XmlEnum("""OSCO""")||
||NOMM|Int32||XmlEnum("""NOMM""")||
||METY|Int32||XmlEnum("""METY""")||
||MEOC|Int32||XmlEnum("""MEOC""")||
||MAMA|Int32||XmlEnum("""MAMA""")||
||IGBT|Int32||XmlEnum("""IGBT""")||
||IICS|Int32||XmlEnum("""IICS""")||
||INGN|Int32||XmlEnum("""INGN""")||
||FXSN|Int32||XmlEnum("""FXSN""")||
||FXID|Int32||XmlEnum("""FXID""")||

---

## Enum ISO20022.Fxtr036001.PartyType3Code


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

## Enum ISO20022.Fxtr036001.PartyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAXH|Int32||XmlEnum("""TAXH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Fxtr036001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Fxtr036001.SimpleIdentificationInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr036001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Fxtr036001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Fxtr036001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr036001.TradePartyIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmitgPty|ISO20022.Fxtr036001.PartyIdentificationAndAccount119||XmlElement()||
|+|TradPtyId|ISO20022.Fxtr036001.PartyIdentification78||XmlElement()||
|+|InitrInd|String||XmlElement()||
|+|BuyrOrSellrInd|String||XmlElement()||
|+|FndInf|ISO20022.Fxtr036001.FundIdentification6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubmitgPty),validElement(TradPtyId),validElement(FndInf))|

---

## Enum ISO20022.Fxtr036001.UnderlyingProductIdentifier1Code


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

