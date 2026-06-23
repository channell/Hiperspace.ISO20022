# seev.053.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev053001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev053001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev053001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Seev053001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Seev053001.BlockChainAddressWallet3 *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.CancelledReason9Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.CancelledReason9Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.CancelledStatus11Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev053001.CancelledStatusReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev053001.CancelledStatus11Choice *-- ISO20022.Seev053001.CancelledStatusReason12
    class ISO20022.Seev053001.CancelledStatusReason12 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev053001.CancelledReason9Choice
    }
    ISO20022.Seev053001.CancelledStatusReason12 *-- ISO20022.Seev053001.CancelledReason9Choice
    class ISO20022.Seev053001.CancelledStatusReason5Code {
        OTHR = 
        CANI = 
    }
    class ISO20022.Seev053001.CashAccountIdentification9Choice {
        + Prtry  : String
        + BlckChainCshWllt  : ISO20022.Seev053001.BlockChainAddressWallet3
        + IBAN  : String
    }
    ISO20022.Seev053001.CashAccountIdentification9Choice *-- ISO20022.Seev053001.BlockChainAddressWallet3
    class ISO20022.Seev053001.CashOption106 {
        + PmtDt  : ISO20022.Seev053001.DateFormat43Choice
        + EarlstPmtDt  : ISO20022.Seev053001.DateAndDateTime2Choice
        + WhldgTaxAmt  : ISO20022.Seev053001.ActiveCurrencyAndAmount
        + WhldgTaxRate  : global::System.Collections.Generic.List~ISO20022.Seev053001.RateAndAmountFormat55Choice~
        + EntitldAmt  : ISO20022.Seev053001.ActiveCurrencyAndAmount
        + NetCshAmt  : ISO20022.Seev053001.ActiveCurrencyAndAmount
        + GrssCshAmt  : ISO20022.Seev053001.ActiveCurrencyAndAmount
        + CshAcctId  : ISO20022.Seev053001.CashAccountIdentification9Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.DateFormat43Choice
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.DateAndDateTime2Choice
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.ActiveCurrencyAndAmount
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.RateAndAmountFormat55Choice
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.ActiveCurrencyAndAmount
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.ActiveCurrencyAndAmount
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.ActiveCurrencyAndAmount
    ISO20022.Seev053001.CashOption106 *-- ISO20022.Seev053001.CashAccountIdentification9Choice
    class ISO20022.Seev053001.CorporateActionEventType111Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.CorporateActionEventType111Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.CorporateActionEventType39Code {
        WRTH = 
        WTRC = 
        EXWA = 
        SUSP = 
        DLST = 
        TEND = 
        TREC = 
        SPLF = 
        DVSE = 
        SOFF = 
        SMAL = 
        SHPR = 
        DVSC = 
        RHTS = 
        SPLR = 
        BIDS = 
        REMK = 
        REDO = 
        BPUT = 
        PRIO = 
        PDEF = 
        PLAC = 
        PINK = 
        PRED = 
        PCAL = 
        PARI = 
        OTHR = 
        ODLT = 
        CERT = 
        NOOF = 
        MRGR = 
        EXTM = 
        LIQU = 
        RHDI = 
        INTR = 
        PPMT = 
        INCR = 
        MCAL = 
        REDM = 
        EXOF = 
        DTCH = 
        DRAW = 
        DRIP = 
        DVOP = 
        DSCL = 
        DETI = 
        DECR = 
        CREV = 
        CONV = 
        CONS = 
        CLSA = 
        COOP = 
        CHAN = 
        DVCA = 
        DRCA = 
        CAPI = 
        CAPG = 
        CAPD = 
        EXRI = 
        BONU = 
        DFLT = 
        BRUP = 
        ATTI = 
        ACTV = 
    }
    class ISO20022.Seev053001.CorporateActionGeneralInformation181 {
        + FinInstrmId  : ISO20022.Seev053001.SecurityIdentification19
        + EvtTp  : ISO20022.Seev053001.CorporateActionEventType111Choice
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev053001.CorporateActionGeneralInformation181 *-- ISO20022.Seev053001.SecurityIdentification19
    ISO20022.Seev053001.CorporateActionGeneralInformation181 *-- ISO20022.Seev053001.CorporateActionEventType111Choice
    class ISO20022.Seev053001.CorporateActionOption11Code {
        PRUN = 
        SLLE = 
        SECU = 
        QINV = 
        OVER = 
        OTHR = 
        OFFR = 
        NOQU = 
        NOAC = 
        MPUT = 
        LAPS = 
        EXER = 
        CTEN = 
        CONY = 
        CONN = 
        CEXC = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
        ABST = 
    }
    class ISO20022.Seev053001.CorporateActionOption234 {
        + CshMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev053001.CashOption106~
        + SctiesMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev053001.SecuritiesOption76~
        + OptnTp  : ISO20022.Seev053001.CorporateActionOption30Choice
        + OptnNb  : String
    }
    ISO20022.Seev053001.CorporateActionOption234 *-- ISO20022.Seev053001.CashOption106
    ISO20022.Seev053001.CorporateActionOption234 *-- ISO20022.Seev053001.SecuritiesOption76
    ISO20022.Seev053001.CorporateActionOption234 *-- ISO20022.Seev053001.CorporateActionOption30Choice
    class ISO20022.Seev053001.CorporateActionOption30Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.CorporateActionOption30Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Seev053001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Seev053001.DateCode19Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.DateCode19Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.DateFormat43Choice {
        + DtCd  : ISO20022.Seev053001.DateCode19Choice
        + Dt  : ISO20022.Seev053001.DateAndDateTime2Choice
    }
    ISO20022.Seev053001.DateFormat43Choice *-- ISO20022.Seev053001.DateCode19Choice
    ISO20022.Seev053001.DateFormat43Choice *-- ISO20022.Seev053001.DateAndDateTime2Choice
    class ISO20022.Seev053001.DateFormat58Choice {
        + DtCd  : String
        + DtOrDtTm  : ISO20022.Seev053001.DateAndDateTime2Choice
    }
    ISO20022.Seev053001.DateFormat58Choice *-- ISO20022.Seev053001.DateAndDateTime2Choice
    class ISO20022.Seev053001.DateType1Code {
        UKWN = 
    }
    class ISO20022.Seev053001.DateType8Code {
        ONGO = 
        UKWN = 
    }
    class ISO20022.Seev053001.DocumentIdentification9 {
        + Id  : String
    }
    class ISO20022.Seev053001.FinancialInstrumentQuantity1Choice {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev053001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev053001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice {
        + PrtrySts  : ISO20022.Seev053001.ProprietaryStatusAndReason6
        + PdgCxl  : ISO20022.Seev053001.PendingCancellationStatus14Choice
        + Rjctd  : ISO20022.Seev053001.RejectedStatus38Choice
        + Accptd  : ISO20022.Seev053001.NoSpecifiedReason1
        + CxlCmpltd  : ISO20022.Seev053001.CancelledStatus11Choice
    }
    ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice *-- ISO20022.Seev053001.ProprietaryStatusAndReason6
    ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice *-- ISO20022.Seev053001.PendingCancellationStatus14Choice
    ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice *-- ISO20022.Seev053001.RejectedStatus38Choice
    ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice *-- ISO20022.Seev053001.NoSpecifiedReason1
    ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice *-- ISO20022.Seev053001.CancelledStatus11Choice
    class ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev053001.SupplementaryData1~
        # MktClmDtls  : ISO20022.Seev053001.CorporateActionOption234
        # MktClmCxlReqSts  : ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice
        # CorpActnGnlInf  : ISO20022.Seev053001.CorporateActionGeneralInformation181
        # TxRef  : ISO20022.Seev053001.References26
        # MktClmCxlReqId  : ISO20022.Seev053001.DocumentIdentification9
    }
    ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 *-- ISO20022.Seev053001.SupplementaryData1
    ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 *-- ISO20022.Seev053001.CorporateActionOption234
    ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 *-- ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice
    ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 *-- ISO20022.Seev053001.CorporateActionGeneralInformation181
    ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 *-- ISO20022.Seev053001.References26
    ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03 *-- ISO20022.Seev053001.DocumentIdentification9
    class ISO20022.Seev053001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev053001.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev053001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev053001.OtherIdentification1 {
        + Tp  : ISO20022.Seev053001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev053001.OtherIdentification1 *-- ISO20022.Seev053001.IdentificationSource3Choice
    class ISO20022.Seev053001.PendingCancellationReason7Code {
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Seev053001.PendingCancellationReason8Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.PendingCancellationReason8Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.PendingCancellationStatus14Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev053001.PendingCancellationStatusReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev053001.PendingCancellationStatus14Choice *-- ISO20022.Seev053001.PendingCancellationStatusReason11
    class ISO20022.Seev053001.PendingCancellationStatusReason11 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev053001.PendingCancellationReason8Choice
    }
    ISO20022.Seev053001.PendingCancellationStatusReason11 *-- ISO20022.Seev053001.PendingCancellationReason8Choice
    class ISO20022.Seev053001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Seev053001.GenericIdentification30
    }
    ISO20022.Seev053001.ProprietaryReason4 *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Seev053001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Seev053001.GenericIdentification30
    }
    ISO20022.Seev053001.ProprietaryStatusAndReason6 *-- ISO20022.Seev053001.ProprietaryReason4
    ISO20022.Seev053001.ProprietaryStatusAndReason6 *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.Quantity6Choice {
        + OrgnlAndCurFace  : ISO20022.Seev053001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Seev053001.FinancialInstrumentQuantity1Choice
    }
    ISO20022.Seev053001.Quantity6Choice *-- ISO20022.Seev053001.OriginalAndCurrentQuantities1
    ISO20022.Seev053001.Quantity6Choice *-- ISO20022.Seev053001.FinancialInstrumentQuantity1Choice
    class ISO20022.Seev053001.RateAndAmountFormat55Choice {
        + RateTpAndRate  : ISO20022.Seev053001.RateTypeAndPercentageRate12
        + Amt  : ISO20022.Seev053001.ActiveCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Seev053001.RateAndAmountFormat55Choice *-- ISO20022.Seev053001.RateTypeAndPercentageRate12
    ISO20022.Seev053001.RateAndAmountFormat55Choice *-- ISO20022.Seev053001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev053001.RateType42Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.RateType42Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.RateTypeAndPercentageRate12 {
        + Rate  : Decimal
        + RateTp  : ISO20022.Seev053001.RateType42Choice
    }
    ISO20022.Seev053001.RateTypeAndPercentageRate12 *-- ISO20022.Seev053001.RateType42Choice
    class ISO20022.Seev053001.References26 {
        + PrcrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
    }
    class ISO20022.Seev053001.RejectedReason38Choice {
        + Prtry  : ISO20022.Seev053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev053001.RejectedReason38Choice *-- ISO20022.Seev053001.GenericIdentification30
    class ISO20022.Seev053001.RejectedStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev053001.RejectedStatusReason36~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev053001.RejectedStatus38Choice *-- ISO20022.Seev053001.RejectedStatusReason36
    class ISO20022.Seev053001.RejectedStatusReason36 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev053001.RejectedReason38Choice
    }
    ISO20022.Seev053001.RejectedStatusReason36 *-- ISO20022.Seev053001.RejectedReason38Choice
    class ISO20022.Seev053001.RejectionReason61Code {
        DPRG = 
        DSET = 
        DCAN = 
        OTHR = 
        LATE = 
        ULNK = 
        ADEA = 
    }
    class ISO20022.Seev053001.SecuritiesOption76 {
        + PmtDt  : ISO20022.Seev053001.DateFormat58Choice
        + EntitldQty  : ISO20022.Seev053001.Quantity6Choice
        + CdtDbtInd  : String
        + FinInstrmId  : ISO20022.Seev053001.SecurityIdentification19
    }
    ISO20022.Seev053001.SecuritiesOption76 *-- ISO20022.Seev053001.DateFormat58Choice
    ISO20022.Seev053001.SecuritiesOption76 *-- ISO20022.Seev053001.Quantity6Choice
    ISO20022.Seev053001.SecuritiesOption76 *-- ISO20022.Seev053001.SecurityIdentification19
    class ISO20022.Seev053001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev053001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev053001.SecurityIdentification19 *-- ISO20022.Seev053001.OtherIdentification1
    class ISO20022.Seev053001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev053001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev053001.SupplementaryData1 *-- ISO20022.Seev053001.SupplementaryDataEnvelope1
    class ISO20022.Seev053001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Seev053001.WithholdingTaxRateType1Code {
        NRAT = 
        FTCA = 
        BWIT = 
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

## Value ISO20022.Seev053001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev053001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev053001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev053001.CancelledReason9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev053001.CancelledStatus11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev053001.CancelledStatusReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev053001.CancelledStatusReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev053001.CancelledReason9Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev053001.CancelledStatusReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev053001.CashAccountIdentification9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|BlckChainCshWllt|ISO20022.Seev053001.BlockChainAddressWallet3||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlckChainCshWllt),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,BlckChainCshWllt,IBAN))|

---

## Value ISO20022.Seev053001.CashOption106


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PmtDt|ISO20022.Seev053001.DateFormat43Choice||XmlElement()||
|+|EarlstPmtDt|ISO20022.Seev053001.DateAndDateTime2Choice||XmlElement()||
|+|WhldgTaxAmt|ISO20022.Seev053001.ActiveCurrencyAndAmount||XmlElement()||
|+|WhldgTaxRate|global::System.Collections.Generic.List<ISO20022.Seev053001.RateAndAmountFormat55Choice>||XmlElement()||
|+|EntitldAmt|ISO20022.Seev053001.ActiveCurrencyAndAmount||XmlElement()||
|+|NetCshAmt|ISO20022.Seev053001.ActiveCurrencyAndAmount||XmlElement()||
|+|GrssCshAmt|ISO20022.Seev053001.ActiveCurrencyAndAmount||XmlElement()||
|+|CshAcctId|ISO20022.Seev053001.CashAccountIdentification9Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PmtDt),validElement(EarlstPmtDt),validElement(WhldgTaxAmt),validList("""WhldgTaxRate""",WhldgTaxRate),validElement(WhldgTaxRate),validElement(EntitldAmt),validElement(NetCshAmt),validElement(GrssCshAmt),validElement(CshAcctId))|

---

## Value ISO20022.Seev053001.CorporateActionEventType111Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev053001.CorporateActionEventType39Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WRTH|Int32||XmlEnum("""WRTH""")||
||WTRC|Int32||XmlEnum("""WTRC""")||
||EXWA|Int32||XmlEnum("""EXWA""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||DLST|Int32||XmlEnum("""DLST""")||
||TEND|Int32||XmlEnum("""TEND""")||
||TREC|Int32||XmlEnum("""TREC""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||SMAL|Int32||XmlEnum("""SMAL""")||
||SHPR|Int32||XmlEnum("""SHPR""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||RHTS|Int32||XmlEnum("""RHTS""")||
||SPLR|Int32||XmlEnum("""SPLR""")||
||BIDS|Int32||XmlEnum("""BIDS""")||
||REMK|Int32||XmlEnum("""REMK""")||
||REDO|Int32||XmlEnum("""REDO""")||
||BPUT|Int32||XmlEnum("""BPUT""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||PDEF|Int32||XmlEnum("""PDEF""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PINK|Int32||XmlEnum("""PINK""")||
||PRED|Int32||XmlEnum("""PRED""")||
||PCAL|Int32||XmlEnum("""PCAL""")||
||PARI|Int32||XmlEnum("""PARI""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||CERT|Int32||XmlEnum("""CERT""")||
||NOOF|Int32||XmlEnum("""NOOF""")||
||MRGR|Int32||XmlEnum("""MRGR""")||
||EXTM|Int32||XmlEnum("""EXTM""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||RHDI|Int32||XmlEnum("""RHDI""")||
||INTR|Int32||XmlEnum("""INTR""")||
||PPMT|Int32||XmlEnum("""PPMT""")||
||INCR|Int32||XmlEnum("""INCR""")||
||MCAL|Int32||XmlEnum("""MCAL""")||
||REDM|Int32||XmlEnum("""REDM""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DSCL|Int32||XmlEnum("""DSCL""")||
||DETI|Int32||XmlEnum("""DETI""")||
||DECR|Int32||XmlEnum("""DECR""")||
||CREV|Int32||XmlEnum("""CREV""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CONS|Int32||XmlEnum("""CONS""")||
||CLSA|Int32||XmlEnum("""CLSA""")||
||COOP|Int32||XmlEnum("""COOP""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DRCA|Int32||XmlEnum("""DRCA""")||
||CAPI|Int32||XmlEnum("""CAPI""")||
||CAPG|Int32||XmlEnum("""CAPG""")||
||CAPD|Int32||XmlEnum("""CAPD""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||BONU|Int32||XmlEnum("""BONU""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||BRUP|Int32||XmlEnum("""BRUP""")||
||ATTI|Int32||XmlEnum("""ATTI""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Value ISO20022.Seev053001.CorporateActionGeneralInformation181


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmId|ISO20022.Seev053001.SecurityIdentification19||XmlElement()||
|+|EvtTp|ISO20022.Seev053001.CorporateActionEventType111Choice||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmId),validElement(EvtTp))|

---

## Enum ISO20022.Seev053001.CorporateActionOption11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRUN|Int32||XmlEnum("""PRUN""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||QINV|Int32||XmlEnum("""QINV""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||
||ABST|Int32||XmlEnum("""ABST""")||

---

## Value ISO20022.Seev053001.CorporateActionOption234


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CshMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev053001.CashOption106>||XmlElement()||
|+|SctiesMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev053001.SecuritiesOption76>||XmlElement()||
|+|OptnTp|ISO20022.Seev053001.CorporateActionOption30Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CshMvmntDtls""",CshMvmntDtls),validElement(CshMvmntDtls),validList("""SctiesMvmntDtls""",SctiesMvmntDtls),validElement(SctiesMvmntDtls),validElement(OptnTp),validPattern("""OptnNb""",OptnNb,"""[0-9]{3}"""))|

---

## Value ISO20022.Seev053001.CorporateActionOption30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev053001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Seev053001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Seev053001.DateCode19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev053001.DateFormat43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev053001.DateCode19Choice||XmlElement()||
|+|Dt|ISO20022.Seev053001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Seev053001.DateFormat58Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|String||XmlElement()||
|+|DtOrDtTm|ISO20022.Seev053001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtOrDtTm),validChoice(DtCd,DtOrDtTm))|

---

## Enum ISO20022.Seev053001.DateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Enum ISO20022.Seev053001.DateType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Type ISO20022.Seev053001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MktClmCxlReqStsAdvc|ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MktClmCxlReqStsAdvc))|

---

## Value ISO20022.Seev053001.DocumentIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev053001.FinancialInstrumentQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev053001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Seev053001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Seev053001.ProprietaryStatusAndReason6||XmlElement()||
|+|PdgCxl|ISO20022.Seev053001.PendingCancellationStatus14Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev053001.RejectedStatus38Choice||XmlElement()||
|+|Accptd|ISO20022.Seev053001.NoSpecifiedReason1||XmlElement()||
|+|CxlCmpltd|ISO20022.Seev053001.CancelledStatus11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(PdgCxl),validElement(Rjctd),validElement(Accptd),validElement(CxlCmpltd),validChoice(PrtrySts,PdgCxl,Rjctd,Accptd,CxlCmpltd))|

---

## Entity ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev053001.SupplementaryData1>||XmlElement()||
|#|MktClmDtls|ISO20022.Seev053001.CorporateActionOption234||XmlElement()||
|#|MktClmCxlReqSts|ISO20022.Seev053001.MarketClaimCancellationRequestStatus2Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev053001.CorporateActionGeneralInformation181||XmlElement()||
|#|TxRef|ISO20022.Seev053001.References26||XmlElement()||
|#|MktClmCxlReqId|ISO20022.Seev053001.DocumentIdentification9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(MktClmDtls),validElement(MktClmCxlReqSts),validElement(CorpActnGnlInf),validElement(TxRef),validElement(MktClmCxlReqId))|

---

## Enum ISO20022.Seev053001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev053001.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev053001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev053001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev053001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Seev053001.PendingCancellationReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev053001.PendingCancellationReason8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev053001.PendingCancellationStatus14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev053001.PendingCancellationStatusReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev053001.PendingCancellationStatusReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev053001.PendingCancellationReason8Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Value ISO20022.Seev053001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Seev053001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Seev053001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Seev053001.Quantity6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Seev053001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Seev053001.FinancialInstrumentQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Seev053001.RateAndAmountFormat55Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateTpAndRate|ISO20022.Seev053001.RateTypeAndPercentageRate12||XmlElement()||
|+|Amt|ISO20022.Seev053001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndRate),validElement(Amt),validChoice(RateTpAndRate,Amt,Rate))|

---

## Value ISO20022.Seev053001.RateType42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev053001.RateTypeAndPercentageRate12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|RateTp|ISO20022.Seev053001.RateType42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTp))|

---

## Value ISO20022.Seev053001.References26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev053001.RejectedReason38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev053001.RejectedStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev053001.RejectedStatusReason36>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev053001.RejectedStatusReason36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev053001.RejectedReason38Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev053001.RejectionReason61Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DPRG|Int32||XmlEnum("""DPRG""")||
||DSET|Int32||XmlEnum("""DSET""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev053001.SecuritiesOption76


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PmtDt|ISO20022.Seev053001.DateFormat58Choice||XmlElement()||
|+|EntitldQty|ISO20022.Seev053001.Quantity6Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|FinInstrmId|ISO20022.Seev053001.SecurityIdentification19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PmtDt),validElement(EntitldQty),validElement(FinInstrmId))|

---

## Value ISO20022.Seev053001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev053001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev053001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev053001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev053001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev053001.WithholdingTaxRateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRAT|Int32||XmlEnum("""NRAT""")||
||FTCA|Int32||XmlEnum("""FTCA""")||
||BWIT|Int32||XmlEnum("""BWIT""")||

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

