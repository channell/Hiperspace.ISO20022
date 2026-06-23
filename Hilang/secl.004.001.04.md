# secl.004.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Secl004001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Secl004001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Secl004001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Secl004001.AlternatePartyIdentification4 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Secl004001.IdentificationType6Choice
    }
    ISO20022.Secl004001.AlternatePartyIdentification4 *-- ISO20022.Secl004001.IdentificationType6Choice
    class ISO20022.Secl004001.AlternatePartyIdentification8 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Secl004001.IdentificationType43Choice
    }
    ISO20022.Secl004001.AlternatePartyIdentification8 *-- ISO20022.Secl004001.IdentificationType43Choice
    class ISO20022.Secl004001.AmountAndDirection21 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Secl004001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Secl004001.AmountAndDirection21 *-- ISO20022.Secl004001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Secl004001.ClearingAccountType1Code {
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Secl004001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Secl004001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Secl004001.DateCode20Choice {
        + Prtry  : ISO20022.Secl004001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Secl004001.DateCode20Choice *-- ISO20022.Secl004001.GenericIdentification30
    class ISO20022.Secl004001.DateFormat66Choice {
        + DtCd  : ISO20022.Secl004001.DateCode20Choice
        + Dt  : DateTime
    }
    ISO20022.Secl004001.DateFormat66Choice *-- ISO20022.Secl004001.DateCode20Choice
    class ISO20022.Secl004001.DateType1Code {
        UKWN = 
    }
    class ISO20022.Secl004001.EventFrequency6Code {
        ONDE = 
        INDA = 
        DAIL = 
    }
    class ISO20022.Secl004001.FinancialInstrumentQuantity1Choice {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Secl004001.GenericIdentification189 {
        + Tp  : ISO20022.Secl004001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Secl004001.GenericIdentification189 *-- ISO20022.Secl004001.GenericIdentification30
    class ISO20022.Secl004001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Secl004001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Secl004001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Secl004001.IdentificationType43Choice {
        + Prtry  : ISO20022.Secl004001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Secl004001.IdentificationType43Choice *-- ISO20022.Secl004001.GenericIdentification36
    class ISO20022.Secl004001.IdentificationType6Choice {
        + Prtry  : ISO20022.Secl004001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Secl004001.IdentificationType6Choice *-- ISO20022.Secl004001.GenericIdentification30
    class ISO20022.Secl004001.MarketIdentification1Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Secl004001.MarketIdentification20 {
        + Tp  : ISO20022.Secl004001.MarketType8Choice
        + Id  : ISO20022.Secl004001.MarketIdentification1Choice
    }
    ISO20022.Secl004001.MarketIdentification20 *-- ISO20022.Secl004001.MarketType8Choice
    ISO20022.Secl004001.MarketIdentification20 *-- ISO20022.Secl004001.MarketIdentification1Choice
    class ISO20022.Secl004001.MarketIdentification84 {
        + Tp  : ISO20022.Secl004001.MarketType8Choice
        + Id  : ISO20022.Secl004001.MarketIdentification1Choice
    }
    ISO20022.Secl004001.MarketIdentification84 *-- ISO20022.Secl004001.MarketType8Choice
    ISO20022.Secl004001.MarketIdentification84 *-- ISO20022.Secl004001.MarketIdentification1Choice
    class ISO20022.Secl004001.MarketIdentification85 {
        + Tp  : ISO20022.Secl004001.MarketType9Choice
        + Id  : ISO20022.Secl004001.MarketIdentification1Choice
    }
    ISO20022.Secl004001.MarketIdentification85 *-- ISO20022.Secl004001.MarketType9Choice
    ISO20022.Secl004001.MarketIdentification85 *-- ISO20022.Secl004001.MarketIdentification1Choice
    class ISO20022.Secl004001.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Secl004001.MarketType5Code {
        EXCH = 
        OTCO = 
    }
    class ISO20022.Secl004001.MarketType8Choice {
        + Prtry  : ISO20022.Secl004001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Secl004001.MarketType8Choice *-- ISO20022.Secl004001.GenericIdentification30
    class ISO20022.Secl004001.MarketType9Choice {
        + Prtry  : ISO20022.Secl004001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Secl004001.MarketType9Choice *-- ISO20022.Secl004001.GenericIdentification30
    class ISO20022.Secl004001.NameAndAddress13 {
        + Adr  : ISO20022.Secl004001.PostalAddress8
        + Nm  : String
    }
    ISO20022.Secl004001.NameAndAddress13 *-- ISO20022.Secl004001.PostalAddress8
    class ISO20022.Secl004001.NameAndAddress5 {
        + Adr  : ISO20022.Secl004001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Secl004001.NameAndAddress5 *-- ISO20022.Secl004001.PostalAddress1
    class ISO20022.Secl004001.NameAndAddress6 {
        + Adr  : ISO20022.Secl004001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Secl004001.NameAndAddress6 *-- ISO20022.Secl004001.PostalAddress2
    class ISO20022.Secl004001.NetPosition4 {
        + TradLegDtls  : global::System.Collections.Generic.List~ISO20022.Secl004001.TradeLeg13~
        + SttlmDt  : ISO20022.Secl004001.DateFormat66Choice
        + TradDt  : DateTime
        + PlcOfTrad  : ISO20022.Secl004001.MarketIdentification20
        + TradgCpcty  : String
        + Dpstry  : ISO20022.Secl004001.PartyIdentification255Choice
        + SctiesMvmntTp  : String
        + NetQty  : ISO20022.Secl004001.FinancialInstrumentQuantity1Choice
        + AvrgDealPric  : ISO20022.Secl004001.Price14
        + AcrdIntrstAmt  : ISO20022.Secl004001.AmountAndDirection21
        + NetPosAmt  : ISO20022.Secl004001.AmountAndDirection21
        + InitlPosAmt  : ISO20022.Secl004001.AmountAndDirection21
        + FinInstrmId  : ISO20022.Secl004001.SecurityIdentification48
        + DlvryAcct  : ISO20022.Secl004001.SecuritiesAccount19
        + NonClrMmb  : ISO20022.Secl004001.PartyIdentificationAndAccount227
        + ClrAcct  : ISO20022.Secl004001.SecuritiesAccount18
    }
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.TradeLeg13
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.DateFormat66Choice
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.MarketIdentification20
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.PartyIdentification255Choice
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.FinancialInstrumentQuantity1Choice
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.Price14
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.AmountAndDirection21
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.AmountAndDirection21
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.AmountAndDirection21
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.SecurityIdentification48
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.SecuritiesAccount19
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.PartyIdentificationAndAccount227
    ISO20022.Secl004001.NetPosition4 *-- ISO20022.Secl004001.SecuritiesAccount18
    class ISO20022.Secl004001.NetPositionV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl004001.SupplementaryData1~
        # NetPosRpt  : global::System.Collections.Generic.List~ISO20022.Secl004001.NetPosition4~
        # ClrSgmt  : ISO20022.Secl004001.PartyIdentification253Choice
        # ClrMmb  : ISO20022.Secl004001.PartyIdentification253Choice
        # Pgntn  : ISO20022.Secl004001.Pagination1
        # RptParams  : ISO20022.Secl004001.ReportParameters7
    }
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.SupplementaryData1
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.NetPosition4
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.PartyIdentification253Choice
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.PartyIdentification253Choice
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.Pagination1
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.ReportParameters7
    class ISO20022.Secl004001.OtherIdentification1 {
        + Tp  : ISO20022.Secl004001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Secl004001.OtherIdentification1 *-- ISO20022.Secl004001.IdentificationSource3Choice
    class ISO20022.Secl004001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Secl004001.PartyIdentification253Choice {
        + PrtryId  : ISO20022.Secl004001.GenericIdentification36
        + BIC  : String
    }
    ISO20022.Secl004001.PartyIdentification253Choice *-- ISO20022.Secl004001.GenericIdentification36
    class ISO20022.Secl004001.PartyIdentification254Choice {
        + NmAndAdr  : ISO20022.Secl004001.NameAndAddress6
        + PrtryId  : ISO20022.Secl004001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Secl004001.PartyIdentification254Choice *-- ISO20022.Secl004001.NameAndAddress6
    ISO20022.Secl004001.PartyIdentification254Choice *-- ISO20022.Secl004001.GenericIdentification36
    class ISO20022.Secl004001.PartyIdentification255Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Secl004001.NameAndAddress5
        + BIC  : String
    }
    ISO20022.Secl004001.PartyIdentification255Choice *-- ISO20022.Secl004001.NameAndAddress5
    class ISO20022.Secl004001.PartyIdentification256Choice {
        + NmAndAdr  : ISO20022.Secl004001.NameAndAddress13
        + PrtryId  : ISO20022.Secl004001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Secl004001.PartyIdentification256Choice *-- ISO20022.Secl004001.NameAndAddress13
    ISO20022.Secl004001.PartyIdentification256Choice *-- ISO20022.Secl004001.GenericIdentification36
    class ISO20022.Secl004001.PartyIdentificationAndAccount227 {
        + ClrAcct  : ISO20022.Secl004001.SecuritiesAccount18
        + AddtlInf  : ISO20022.Secl004001.PartyTextInformation1
        + AltrnId  : ISO20022.Secl004001.AlternatePartyIdentification4
        + Id  : ISO20022.Secl004001.PartyIdentification254Choice
    }
    ISO20022.Secl004001.PartyIdentificationAndAccount227 *-- ISO20022.Secl004001.SecuritiesAccount18
    ISO20022.Secl004001.PartyIdentificationAndAccount227 *-- ISO20022.Secl004001.PartyTextInformation1
    ISO20022.Secl004001.PartyIdentificationAndAccount227 *-- ISO20022.Secl004001.AlternatePartyIdentification4
    ISO20022.Secl004001.PartyIdentificationAndAccount227 *-- ISO20022.Secl004001.PartyIdentification254Choice
    class ISO20022.Secl004001.PartyIdentificationAndAccount230 {
        + AddtlInf  : ISO20022.Secl004001.PartyTextInformation1
        + PrcgId  : String
        + SfkpgAcct  : String
        + AltrnId  : ISO20022.Secl004001.AlternatePartyIdentification8
        + Id  : ISO20022.Secl004001.PartyIdentification256Choice
    }
    ISO20022.Secl004001.PartyIdentificationAndAccount230 *-- ISO20022.Secl004001.PartyTextInformation1
    ISO20022.Secl004001.PartyIdentificationAndAccount230 *-- ISO20022.Secl004001.AlternatePartyIdentification8
    ISO20022.Secl004001.PartyIdentificationAndAccount230 *-- ISO20022.Secl004001.PartyIdentification256Choice
    class ISO20022.Secl004001.PartyTextInformation1 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Secl004001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Secl004001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Secl004001.PostalAddress8 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Secl004001.Price14 {
        + Tp  : String
        + Val  : ISO20022.Secl004001.PriceRateOrAmount3Choice
    }
    ISO20022.Secl004001.Price14 *-- ISO20022.Secl004001.PriceRateOrAmount3Choice
    class ISO20022.Secl004001.PriceRateOrAmount3Choice {
        + Amt  : ISO20022.Secl004001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Secl004001.PriceRateOrAmount3Choice *-- ISO20022.Secl004001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Secl004001.PriceValueType7Code {
        ACTU = 
        PRCT = 
        VACT = 
        FICT = 
        TEDY = 
        TEDP = 
        ABSO = 
        PEUN = 
        SPRE = 
        YIEL = 
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Secl004001.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Secl004001.ReportParameters7 {
        + ActvtyInd  : String
        + RptNb  : String
        + Frqcy  : String
        + UpdTp  : String
        + RptDtAndTm  : ISO20022.Secl004001.DateAndDateTime2Choice
        + NetPosId  : String
    }
    ISO20022.Secl004001.ReportParameters7 *-- ISO20022.Secl004001.DateAndDateTime2Choice
    class ISO20022.Secl004001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Secl004001.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Secl004001.SafekeepingPlaceFormat43Choice {
        + Prtry  : ISO20022.Secl004001.GenericIdentification189
        + TpAndId  : ISO20022.Secl004001.SafekeepingPlaceTypeAndAnyBICIdentifier4
        + Ctry  : String
        + Id  : ISO20022.Secl004001.SafekeepingPlaceTypeAndText1
    }
    ISO20022.Secl004001.SafekeepingPlaceFormat43Choice *-- ISO20022.Secl004001.GenericIdentification189
    ISO20022.Secl004001.SafekeepingPlaceFormat43Choice *-- ISO20022.Secl004001.SafekeepingPlaceTypeAndAnyBICIdentifier4
    ISO20022.Secl004001.SafekeepingPlaceFormat43Choice *-- ISO20022.Secl004001.SafekeepingPlaceTypeAndText1
    class ISO20022.Secl004001.SafekeepingPlaceTypeAndAnyBICIdentifier4 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Secl004001.SafekeepingPlaceTypeAndText1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Secl004001.SecuritiesAccount18 {
        + Nm  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Secl004001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Secl004001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Secl004001.SecuritiesAccount19 *-- ISO20022.Secl004001.GenericIdentification30
    class ISO20022.Secl004001.SecurityIdentification48 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Secl004001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Secl004001.SecurityIdentification48 *-- ISO20022.Secl004001.OtherIdentification1
    class ISO20022.Secl004001.Side1Code {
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
    class ISO20022.Secl004001.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Secl004001.SupplementaryData1 {
        + Envlp  : ISO20022.Secl004001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Secl004001.SupplementaryData1 *-- ISO20022.Secl004001.SupplementaryDataEnvelope1
    class ISO20022.Secl004001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Secl004001.TradeLeg13 {
        + SfkpgAcct  : ISO20022.Secl004001.SecuritiesAccount19
        + SfkpgPlc  : ISO20022.Secl004001.SafekeepingPlaceFormat43Choice
        + TradPstngCd  : String
        + TradgCpcty  : String
        + TradgPtyAcct  : ISO20022.Secl004001.SecuritiesAccount19
        + TradRegnOrgn  : String
        + TradgPty  : ISO20022.Secl004001.PartyIdentification253Choice
        + Brkr  : ISO20022.Secl004001.PartyIdentificationAndAccount230
        + DerivRltdTrad  : String
        + TradTp  : String
        + PlcOfListg  : ISO20022.Secl004001.MarketIdentification85
        + PlcOfTrad  : ISO20022.Secl004001.MarketIdentification84
        + GrssAmt  : ISO20022.Secl004001.AmountAndDirection21
        + DealPric  : ISO20022.Secl004001.Price14
        + TradQty  : ISO20022.Secl004001.FinancialInstrumentQuantity1Choice
        + BuySellInd  : String
        + TradgCcy  : String
        + SttlmDt  : ISO20022.Secl004001.DateFormat66Choice
        + TxDtAndTm  : DateTime
        + TradDt  : DateTime
        + AllcnId  : String
        + OrdrId  : String
        + UnqTxIdr  : String
        + TradExctnId  : String
        + TradId  : String
        + TradLegId  : String
    }
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.SecuritiesAccount19
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.SafekeepingPlaceFormat43Choice
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.SecuritiesAccount19
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.PartyIdentification253Choice
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.PartyIdentificationAndAccount230
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.MarketIdentification85
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.MarketIdentification84
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.AmountAndDirection21
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.Price14
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.FinancialInstrumentQuantity1Choice
    ISO20022.Secl004001.TradeLeg13 *-- ISO20022.Secl004001.DateFormat66Choice
    class ISO20022.Secl004001.TradePosting1Code {
        NETT = 
        GROS = 
    }
    class ISO20022.Secl004001.TradeType1Code {
        LKTR = 
        GUTR = 
        COTR = 
        BKTR = 
        OFBK = 
        OOBK = 
    }
    class ISO20022.Secl004001.TradingCapacity5Code {
        AGEN = 
        RISP = 
        PRIN = 
    }
    class ISO20022.Secl004001.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Secl004001.TypeOfIdentification2Code {
        TXID = 
        FIIN = 
        CORP = 
        CHTY = 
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

## Value ISO20022.Secl004001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Secl004001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Secl004001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Secl004001.AlternatePartyIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Secl004001.IdentificationType6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Secl004001.AlternatePartyIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Secl004001.IdentificationType43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Secl004001.AmountAndDirection21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Secl004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Enum ISO20022.Secl004001.ClearingAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Enum ISO20022.Secl004001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Secl004001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Secl004001.DateCode20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl004001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl004001.DateFormat66Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Secl004001.DateCode20Choice||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validChoice(DtCd,Dt))|

---

## Enum ISO20022.Secl004001.DateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Type ISO20022.Secl004001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NetPos|ISO20022.Secl004001.NetPositionV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NetPos))|

---

## Enum ISO20022.Secl004001.EventFrequency6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONDE|Int32||XmlEnum("""ONDE""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||

---

## Value ISO20022.Secl004001.FinancialInstrumentQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Secl004001.GenericIdentification189


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl004001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Secl004001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Secl004001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl004001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl004001.IdentificationType43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl004001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl004001.IdentificationType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl004001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl004001.MarketIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Secl004001.MarketIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl004001.MarketType8Choice||XmlElement()||
|+|Id|ISO20022.Secl004001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Secl004001.MarketIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl004001.MarketType8Choice||XmlElement()||
|+|Id|ISO20022.Secl004001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Secl004001.MarketIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl004001.MarketType9Choice||XmlElement()||
|+|Id|ISO20022.Secl004001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Enum ISO20022.Secl004001.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Enum ISO20022.Secl004001.MarketType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||OTCO|Int32||XmlEnum("""OTCO""")||

---

## Value ISO20022.Secl004001.MarketType8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl004001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl004001.MarketType9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl004001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl004001.NameAndAddress13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Secl004001.PostalAddress8||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Secl004001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Secl004001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Secl004001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Secl004001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Secl004001.NetPosition4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradLegDtls|global::System.Collections.Generic.List<ISO20022.Secl004001.TradeLeg13>||XmlElement()||
|+|SttlmDt|ISO20022.Secl004001.DateFormat66Choice||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
|+|PlcOfTrad|ISO20022.Secl004001.MarketIdentification20||XmlElement()||
|+|TradgCpcty|String||XmlElement()||
|+|Dpstry|ISO20022.Secl004001.PartyIdentification255Choice||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
|+|NetQty|ISO20022.Secl004001.FinancialInstrumentQuantity1Choice||XmlElement()||
|+|AvrgDealPric|ISO20022.Secl004001.Price14||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Secl004001.AmountAndDirection21||XmlElement()||
|+|NetPosAmt|ISO20022.Secl004001.AmountAndDirection21||XmlElement()||
|+|InitlPosAmt|ISO20022.Secl004001.AmountAndDirection21||XmlElement()||
|+|FinInstrmId|ISO20022.Secl004001.SecurityIdentification48||XmlElement()||
|+|DlvryAcct|ISO20022.Secl004001.SecuritiesAccount19||XmlElement()||
|+|NonClrMmb|ISO20022.Secl004001.PartyIdentificationAndAccount227||XmlElement()||
|+|ClrAcct|ISO20022.Secl004001.SecuritiesAccount18||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TradLegDtls""",TradLegDtls),validElement(TradLegDtls),validElement(SttlmDt),validElement(PlcOfTrad),validElement(Dpstry),validElement(NetQty),validElement(AvrgDealPric),validElement(AcrdIntrstAmt),validElement(NetPosAmt),validElement(InitlPosAmt),validElement(FinInstrmId),validElement(DlvryAcct),validElement(NonClrMmb),validElement(ClrAcct))|

---

## Entity ISO20022.Secl004001.NetPositionV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl004001.SupplementaryData1>||XmlElement()||
|#|NetPosRpt|global::System.Collections.Generic.List<ISO20022.Secl004001.NetPosition4>||XmlElement()||
|#|ClrSgmt|ISO20022.Secl004001.PartyIdentification253Choice||XmlElement()||
|#|ClrMmb|ISO20022.Secl004001.PartyIdentification253Choice||XmlElement()||
|#|Pgntn|ISO20022.Secl004001.Pagination1||XmlElement()||
|#|RptParams|ISO20022.Secl004001.ReportParameters7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NetPosRpt""",NetPosRpt),validList("""NetPosRpt""",NetPosRpt),validElement(NetPosRpt),validElement(ClrSgmt),validElement(ClrMmb),validElement(Pgntn),validElement(RptParams))|

---

## Value ISO20022.Secl004001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl004001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Secl004001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Secl004001.PartyIdentification253Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Secl004001.GenericIdentification36||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,BIC))|

---

## Value ISO20022.Secl004001.PartyIdentification254Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Secl004001.NameAndAddress6||XmlElement()||
|+|PrtryId|ISO20022.Secl004001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Secl004001.PartyIdentification255Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Secl004001.NameAndAddress5||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(NmAndAdr),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(Ctry,NmAndAdr,BIC))|

---

## Value ISO20022.Secl004001.PartyIdentification256Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Secl004001.NameAndAddress13||XmlElement()||
|+|PrtryId|ISO20022.Secl004001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Secl004001.PartyIdentificationAndAccount227


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClrAcct|ISO20022.Secl004001.SecuritiesAccount18||XmlElement()||
|+|AddtlInf|ISO20022.Secl004001.PartyTextInformation1||XmlElement()||
|+|AltrnId|ISO20022.Secl004001.AlternatePartyIdentification4||XmlElement()||
|+|Id|ISO20022.Secl004001.PartyIdentification254Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrAcct),validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Secl004001.PartyIdentificationAndAccount230


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Secl004001.PartyTextInformation1||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AltrnId|ISO20022.Secl004001.AlternatePartyIdentification8||XmlElement()||
|+|Id|ISO20022.Secl004001.PartyIdentification256Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Secl004001.PartyTextInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl004001.PostalAddress1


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

## Value ISO20022.Secl004001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Secl004001.PostalAddress8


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

## Value ISO20022.Secl004001.Price14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Val|ISO20022.Secl004001.PriceRateOrAmount3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val))|

---

## Value ISO20022.Secl004001.PriceRateOrAmount3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Secl004001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Enum ISO20022.Secl004001.PriceValueType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACTU|Int32||XmlEnum("""ACTU""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||VACT|Int32||XmlEnum("""VACT""")||
||FICT|Int32||XmlEnum("""FICT""")||
||TEDY|Int32||XmlEnum("""TEDY""")||
||TEDP|Int32||XmlEnum("""TEDP""")||
||ABSO|Int32||XmlEnum("""ABSO""")||
||PEUN|Int32||XmlEnum("""PEUN""")||
||SPRE|Int32||XmlEnum("""SPRE""")||
||YIEL|Int32||XmlEnum("""YIEL""")||
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Secl004001.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Secl004001.ReportParameters7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtyInd|String||XmlElement()||
|+|RptNb|String||XmlElement()||
|+|Frqcy|String||XmlElement()||
|+|UpdTp|String||XmlElement()||
|+|RptDtAndTm|ISO20022.Secl004001.DateAndDateTime2Choice||XmlElement()||
|+|NetPosId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RptNb""",RptNb,"""[0-9]{5)"""),validElement(RptDtAndTm))|

---

## Enum ISO20022.Secl004001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Secl004001.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Secl004001.SafekeepingPlaceFormat43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl004001.GenericIdentification189||XmlElement()||
|+|TpAndId|ISO20022.Secl004001.SafekeepingPlaceTypeAndAnyBICIdentifier4||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Secl004001.SafekeepingPlaceTypeAndText1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Secl004001.SafekeepingPlaceTypeAndAnyBICIdentifier4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Secl004001.SafekeepingPlaceTypeAndText1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl004001.SecuritiesAccount18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl004001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Secl004001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Secl004001.SecurityIdentification48


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Secl004001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Secl004001.Side1Code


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

## Enum ISO20022.Secl004001.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Secl004001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Secl004001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Secl004001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl004001.TradeLeg13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgAcct|ISO20022.Secl004001.SecuritiesAccount19||XmlElement()||
|+|SfkpgPlc|ISO20022.Secl004001.SafekeepingPlaceFormat43Choice||XmlElement()||
|+|TradPstngCd|String||XmlElement()||
|+|TradgCpcty|String||XmlElement()||
|+|TradgPtyAcct|ISO20022.Secl004001.SecuritiesAccount19||XmlElement()||
|+|TradRegnOrgn|String||XmlElement()||
|+|TradgPty|ISO20022.Secl004001.PartyIdentification253Choice||XmlElement()||
|+|Brkr|ISO20022.Secl004001.PartyIdentificationAndAccount230||XmlElement()||
|+|DerivRltdTrad|String||XmlElement()||
|+|TradTp|String||XmlElement()||
|+|PlcOfListg|ISO20022.Secl004001.MarketIdentification85||XmlElement()||
|+|PlcOfTrad|ISO20022.Secl004001.MarketIdentification84||XmlElement()||
|+|GrssAmt|ISO20022.Secl004001.AmountAndDirection21||XmlElement()||
|+|DealPric|ISO20022.Secl004001.Price14||XmlElement()||
|+|TradQty|ISO20022.Secl004001.FinancialInstrumentQuantity1Choice||XmlElement()||
|+|BuySellInd|String||XmlElement()||
|+|TradgCcy|String||XmlElement()||
|+|SttlmDt|ISO20022.Secl004001.DateFormat66Choice||XmlElement()||
|+|TxDtAndTm|DateTime||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
|+|AllcnId|String||XmlElement()||
|+|OrdrId|String||XmlElement()||
|+|UnqTxIdr|String||XmlElement()||
|+|TradExctnId|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|TradLegId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgAcct),validElement(SfkpgPlc),validElement(TradgPtyAcct),validElement(TradgPty),validElement(Brkr),validElement(PlcOfListg),validElement(PlcOfTrad),validElement(GrssAmt),validElement(DealPric),validElement(TradQty),validPattern("""TradgCcy""",TradgCcy,"""[A-Z]{3,3)"""),validElement(SttlmDt),validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""))|

---

## Enum ISO20022.Secl004001.TradePosting1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETT|Int32||XmlEnum("""NETT""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Enum ISO20022.Secl004001.TradeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LKTR|Int32||XmlEnum("""LKTR""")||
||GUTR|Int32||XmlEnum("""GUTR""")||
||COTR|Int32||XmlEnum("""COTR""")||
||BKTR|Int32||XmlEnum("""BKTR""")||
||OFBK|Int32||XmlEnum("""OFBK""")||
||OOBK|Int32||XmlEnum("""OOBK""")||

---

## Enum ISO20022.Secl004001.TradingCapacity5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGEN|Int32||XmlEnum("""AGEN""")||
||RISP|Int32||XmlEnum("""RISP""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Enum ISO20022.Secl004001.TypeOfIdentification1Code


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

## Enum ISO20022.Secl004001.TypeOfIdentification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CHTY|Int32||XmlEnum("""CHTY""")||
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

