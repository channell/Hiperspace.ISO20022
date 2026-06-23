# seev.020.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev020001.AccountIdentification2Choice {
        + SctiesAcctId  : String
        + CshAcctId  : String
    }
    class ISO20022.Seev020001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev020001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev020001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 {
        # MvmntDtls  : ISO20022.Seev020001.MovementInstruction1
        # CorpActnGnlInf  : ISO20022.Seev020001.CorporateActionInformation1
        # AgtCAMvmntInstrId  : ISO20022.Seev020001.DocumentIdentification8
        # Id  : ISO20022.Seev020001.DocumentIdentification8
    }
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.MovementInstruction1
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.CorporateActionInformation1
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.DocumentIdentification8
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.DocumentIdentification8
    class ISO20022.Seev020001.AlternateSecurityIdentification3 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Seev020001.CashAccount19 {
        + AcctId  : ISO20022.Seev020001.AccountIdentification2Choice
        + AcctOwnrId  : ISO20022.Seev020001.PartyIdentification2Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev020001.CashAccount19 *-- ISO20022.Seev020001.AccountIdentification2Choice
    ISO20022.Seev020001.CashAccount19 *-- ISO20022.Seev020001.PartyIdentification2Choice
    class ISO20022.Seev020001.CashMovement2 {
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.CashAccount19~
        + Amt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
    }
    ISO20022.Seev020001.CashMovement2 *-- ISO20022.Seev020001.CashAccount19
    ISO20022.Seev020001.CashMovement2 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    class ISO20022.Seev020001.CashProceeds1 {
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.CashAccount19~
        + RcncltnDtls  : String
        + PstngAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
    }
    ISO20022.Seev020001.CashProceeds1 *-- ISO20022.Seev020001.CashAccount19
    ISO20022.Seev020001.CashProceeds1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    class ISO20022.Seev020001.CorporateActionEventProcessingType1Code {
        REOR = 
        DISN = 
        GENL = 
    }
    class ISO20022.Seev020001.CorporateActionEventProcessingType1FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.CorporateActionEventProcessingType1FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.CorporateActionEventType2Code {
        OTHR = 
        WTRC = 
        WRTH = 
        TREC = 
        TEND = 
        SUSP = 
        SPLR = 
        SPLF = 
        SOFF = 
        SMAL = 
        SHPR = 
        RHTS = 
        RHDI = 
        REMK = 
        REDO = 
        REDM = 
        PRIO = 
        PRII = 
        PRED = 
        PPMT = 
        PLAC = 
        PINK = 
        PDEF = 
        PCAL = 
        PARI = 
        ODLT = 
        MRGR = 
        MCAL = 
        LIQU = 
        INTR = 
        INCR = 
        EXWA = 
        EXTM = 
        EXRI = 
        EXOF = 
        DVSE = 
        DVSC = 
        DVOP = 
        DVCA = 
        DTCH = 
        DSCL = 
        DRIP = 
        DRAW = 
        DLST = 
        DFLT = 
        DETI = 
        DECR = 
        COOP = 
        CONV = 
        CONS = 
        CLSA = 
        CHAN = 
        CERT = 
        CAPI = 
        CAPG = 
        BRUP = 
        BPUT = 
        BONU = 
        BIDS = 
        ATTI = 
        ACTV = 
    }
    class ISO20022.Seev020001.CorporateActionEventType2FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.CorporateActionEventType2FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.CorporateActionInformation1 {
        + UndrlygScty  : ISO20022.Seev020001.FinancialInstrumentDescription3
        + EvtPrcgTp  : ISO20022.Seev020001.CorporateActionEventProcessingType1FormatChoice
        + MndtryVlntryEvtTp  : ISO20022.Seev020001.CorporateActionMandatoryVoluntary1FormatChoice
        + EvtTp  : ISO20022.Seev020001.CorporateActionEventType2FormatChoice
        + CorpActnPrcgId  : String
        + IssrCorpActnId  : String
        + AgtId  : ISO20022.Seev020001.PartyIdentification2Choice
    }
    ISO20022.Seev020001.CorporateActionInformation1 *-- ISO20022.Seev020001.FinancialInstrumentDescription3
    ISO20022.Seev020001.CorporateActionInformation1 *-- ISO20022.Seev020001.CorporateActionEventProcessingType1FormatChoice
    ISO20022.Seev020001.CorporateActionInformation1 *-- ISO20022.Seev020001.CorporateActionMandatoryVoluntary1FormatChoice
    ISO20022.Seev020001.CorporateActionInformation1 *-- ISO20022.Seev020001.CorporateActionEventType2FormatChoice
    ISO20022.Seev020001.CorporateActionInformation1 *-- ISO20022.Seev020001.PartyIdentification2Choice
    class ISO20022.Seev020001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev020001.CorporateActionMandatoryVoluntary1FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.CorporateActionMandatoryVoluntary1FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.CorporateActionMovement1 {
        + ConfdBalSctiesQty  : ISO20022.Seev020001.UnitOrFaceAmount1Choice
        + AcctId  : String
        + AcctOwnrId  : ISO20022.Seev020001.PartyIdentification2Choice
        + ReqdExctnDt  : DateTime
        + OptnTp  : ISO20022.Seev020001.CorporateActionOption1FormatChoice
        + OptnNb  : String
        + HghPrtyInd  : String
        + OrdrTp  : String
    }
    ISO20022.Seev020001.CorporateActionMovement1 *-- ISO20022.Seev020001.UnitOrFaceAmount1Choice
    ISO20022.Seev020001.CorporateActionMovement1 *-- ISO20022.Seev020001.PartyIdentification2Choice
    ISO20022.Seev020001.CorporateActionMovement1 *-- ISO20022.Seev020001.CorporateActionOption1FormatChoice
    class ISO20022.Seev020001.CorporateActionOption1FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.CorporateActionOption1FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.CorporateActionOptionType1Code {
        QINV = 
        OTHR = 
        NOQU = 
        SPLI = 
        SLLE = 
        SECU = 
        OVER = 
        OFFR = 
        NOAC = 
        MPUT = 
        LAPS = 
        EXER = 
        CONY = 
        CONN = 
        CTEN = 
        CEXC = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
    }
    class ISO20022.Seev020001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Seev020001.DistributionInstructionType1Code {
        IRET = 
        CHAN = 
        GRET = 
        IDEB = 
        GDEB = 
    }
    class ISO20022.Seev020001.DocumentIdentification8 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Seev020001.FinancialInstrumentDescription3 {
        + SfkpgPlc  : ISO20022.Seev020001.PartyIdentification2Choice
        + PlcOfListg  : String
        + SctyId  : ISO20022.Seev020001.SecurityIdentification7
    }
    ISO20022.Seev020001.FinancialInstrumentDescription3 *-- ISO20022.Seev020001.PartyIdentification2Choice
    ISO20022.Seev020001.FinancialInstrumentDescription3 *-- ISO20022.Seev020001.SecurityIdentification7
    class ISO20022.Seev020001.ForeignExchangeTerms9 {
        + OrgnlAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + RsltgAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Seev020001.ForeignExchangeTerms9 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.ForeignExchangeTerms9 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    class ISO20022.Seev020001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Seev020001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev020001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev020001.MovementInstruction1 {
        + PrcdsMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.ProceedsMovement1~
        + UndrlygCshMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.CashMovement2~
        + UndrlygSctiesMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.UnderlyingSecurityMovement1~
        + MvmntGnlInf  : ISO20022.Seev020001.CorporateActionMovement1
    }
    ISO20022.Seev020001.MovementInstruction1 *-- ISO20022.Seev020001.ProceedsMovement1
    ISO20022.Seev020001.MovementInstruction1 *-- ISO20022.Seev020001.CashMovement2
    ISO20022.Seev020001.MovementInstruction1 *-- ISO20022.Seev020001.UnderlyingSecurityMovement1
    ISO20022.Seev020001.MovementInstruction1 *-- ISO20022.Seev020001.CorporateActionMovement1
    class ISO20022.Seev020001.NameAndAddress5 {
        + Adr  : ISO20022.Seev020001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev020001.NameAndAddress5 *-- ISO20022.Seev020001.PostalAddress1
    class ISO20022.Seev020001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Seev020001.NameAndAddress5
        + PrtryId  : ISO20022.Seev020001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Seev020001.PartyIdentification2Choice *-- ISO20022.Seev020001.NameAndAddress5
    ISO20022.Seev020001.PartyIdentification2Choice *-- ISO20022.Seev020001.GenericIdentification1
    class ISO20022.Seev020001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev020001.PriceValue1 {
        + Amt  : ISO20022.Seev020001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev020001.PriceValue1 *-- ISO20022.Seev020001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev020001.ProceedsMovement1 {
        + TaxDtls  : ISO20022.Seev020001.TaxVoucher1
        + SctiesPrcdsMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.SecuritiesProceeds1~
        + CshPrcdsMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.CashProceeds1~
    }
    ISO20022.Seev020001.ProceedsMovement1 *-- ISO20022.Seev020001.TaxVoucher1
    ISO20022.Seev020001.ProceedsMovement1 *-- ISO20022.Seev020001.SecuritiesProceeds1
    ISO20022.Seev020001.ProceedsMovement1 *-- ISO20022.Seev020001.CashProceeds1
    class ISO20022.Seev020001.SecuritiesAccount10 {
        + SctyHldgForm  : String
        + BalTp  : ISO20022.Seev020001.SecuritiesBalanceType9FormatChoice
        + AcctId  : String
        + AcctOwnrNtlty  : String
        + AcctOwnrId  : ISO20022.Seev020001.PartyIdentification2Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev020001.SecuritiesAccount10 *-- ISO20022.Seev020001.SecuritiesBalanceType9FormatChoice
    ISO20022.Seev020001.SecuritiesAccount10 *-- ISO20022.Seev020001.PartyIdentification2Choice
    class ISO20022.Seev020001.SecuritiesAccount8 {
        + StmpDty  : ISO20022.Seev020001.StampDutyType1FormatChoice
        + SctyHldgForm  : String
        + OptnNb  : String
        + OptnTp  : ISO20022.Seev020001.CorporateActionOption1FormatChoice
        + BalTp  : ISO20022.Seev020001.SecuritiesBalanceType10FormatChoice
        + AcctId  : String
        + AcctOwnrId  : ISO20022.Seev020001.PartyIdentification2Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev020001.SecuritiesAccount8 *-- ISO20022.Seev020001.StampDutyType1FormatChoice
    ISO20022.Seev020001.SecuritiesAccount8 *-- ISO20022.Seev020001.CorporateActionOption1FormatChoice
    ISO20022.Seev020001.SecuritiesAccount8 *-- ISO20022.Seev020001.SecuritiesBalanceType10FormatChoice
    ISO20022.Seev020001.SecuritiesAccount8 *-- ISO20022.Seev020001.PartyIdentification2Choice
    class ISO20022.Seev020001.SecuritiesBalanceType10Code {
        RREM = 
        RDIS = 
        REST = 
        AVLB = 
    }
    class ISO20022.Seev020001.SecuritiesBalanceType10FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.SecuritiesBalanceType10FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.SecuritiesBalanceType9Code {
        RREM = 
        RDIS = 
        UNEL = 
        ELEC = 
        AVLB = 
    }
    class ISO20022.Seev020001.SecuritiesBalanceType9FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.SecuritiesBalanceType9FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.SecuritiesProceeds1 {
        + RcncltnDtls  : String
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.SecuritiesAccount10~
        + PstngQty  : ISO20022.Seev020001.UnitOrFaceAmount1Choice
        + SctyId  : ISO20022.Seev020001.SecurityIdentification7
    }
    ISO20022.Seev020001.SecuritiesProceeds1 *-- ISO20022.Seev020001.SecuritiesAccount10
    ISO20022.Seev020001.SecuritiesProceeds1 *-- ISO20022.Seev020001.UnitOrFaceAmount1Choice
    ISO20022.Seev020001.SecuritiesProceeds1 *-- ISO20022.Seev020001.SecurityIdentification7
    class ISO20022.Seev020001.SecurityIdentification7 {
        + Desc  : String
        + OthrId  : ISO20022.Seev020001.AlternateSecurityIdentification3
        + ISIN  : String
    }
    ISO20022.Seev020001.SecurityIdentification7 *-- ISO20022.Seev020001.AlternateSecurityIdentification3
    class ISO20022.Seev020001.StampDutyType1Code {
        SDRQ = 
        SDRN = 
        SDRT = 
        SDRU = 
    }
    class ISO20022.Seev020001.StampDutyType1FormatChoice {
        + Prtry  : ISO20022.Seev020001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev020001.StampDutyType1FormatChoice *-- ISO20022.Seev020001.GenericIdentification13
    class ISO20022.Seev020001.TaxVoucher1 {
        + FXDtls  : ISO20022.Seev020001.ForeignExchangeTerms9
        + ComssnAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + ChrgAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + StmpDtyAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + BrgnSttlmDt  : DateTime
        + BrgnDt  : DateTime
        + NtnlDvddPybl  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + NtnlTax  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + CshAmtCrrdFwd  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + AlltdShrsCost  : ISO20022.Seev020001.PriceValue1
        + CshAmtBrghtFwd  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + ScripDvddRinvstmtPricPerShr  : ISO20022.Seev020001.PriceValue1
        + WhldgTaxRate  : Decimal
        + WhldgTaxAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + TaxCdtRate  : Decimal
        + RcrdDtHldg  : ISO20022.Seev020001.UnitOrFaceAmount1Choice
        + NetAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + GrssAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + TaxDdctn  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + TaxCdt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + TaxVchrRate  : Decimal
    }
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ForeignExchangeTerms9
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.PriceValue1
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.PriceValue1
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.UnitOrFaceAmount1Choice
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    ISO20022.Seev020001.TaxVoucher1 *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
    class ISO20022.Seev020001.UnderlyingSecurityMovement1 {
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev020001.SecuritiesAccount8~
        + SctiesQty  : ISO20022.Seev020001.UnitOrFaceAmount1Choice
        + SctyId  : ISO20022.Seev020001.SecurityIdentification7
    }
    ISO20022.Seev020001.UnderlyingSecurityMovement1 *-- ISO20022.Seev020001.SecuritiesAccount8
    ISO20022.Seev020001.UnderlyingSecurityMovement1 *-- ISO20022.Seev020001.UnitOrFaceAmount1Choice
    ISO20022.Seev020001.UnderlyingSecurityMovement1 *-- ISO20022.Seev020001.SecurityIdentification7
    class ISO20022.Seev020001.UnitOrFaceAmount1Choice {
        + FaceAmt  : ISO20022.Seev020001.ActiveCurrencyAndAmount
        + Unit  : Decimal
    }
    ISO20022.Seev020001.UnitOrFaceAmount1Choice *-- ISO20022.Seev020001.ActiveCurrencyAndAmount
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

## Value ISO20022.Seev020001.AccountIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesAcctId|String||XmlElement()||
|+|CshAcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(SctiesAcctId,CshAcctId))|

---

## Value ISO20022.Seev020001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev020001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Seev020001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev020001.AgentCAMovementCancellationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MvmntDtls|ISO20022.Seev020001.MovementInstruction1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev020001.CorporateActionInformation1||XmlElement()||
|#|AgtCAMvmntInstrId|ISO20022.Seev020001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev020001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MvmntDtls),validElement(CorpActnGnlInf),validElement(AgtCAMvmntInstrId),validElement(Id))|

---

## Value ISO20022.Seev020001.AlternateSecurityIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2)"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Value ISO20022.Seev020001.CashAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|ISO20022.Seev020001.AccountIdentification2Choice||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev020001.PartyIdentification2Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctId),validElement(AcctOwnrId))|

---

## Value ISO20022.Seev020001.CashMovement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.CashAccount19>||XmlElement()||
|+|Amt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctDtls""",AcctDtls),validList("""AcctDtls""",AcctDtls),validListMax("""AcctDtls""",AcctDtls,2),validElement(AcctDtls),validElement(Amt))|

---

## Value ISO20022.Seev020001.CashProceeds1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.CashAccount19>||XmlElement()||
|+|RcncltnDtls|String||XmlElement()||
|+|PstngAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctDtls""",AcctDtls),validList("""AcctDtls""",AcctDtls),validListMax("""AcctDtls""",AcctDtls,2),validElement(AcctDtls),validElement(PstngAmt))|

---

## Enum ISO20022.Seev020001.CorporateActionEventProcessingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||DISN|Int32||XmlEnum("""DISN""")||
||GENL|Int32||XmlEnum("""GENL""")||

---

## Value ISO20022.Seev020001.CorporateActionEventProcessingType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev020001.CorporateActionEventType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||WTRC|Int32||XmlEnum("""WTRC""")||
||WRTH|Int32||XmlEnum("""WRTH""")||
||TREC|Int32||XmlEnum("""TREC""")||
||TEND|Int32||XmlEnum("""TEND""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||SPLR|Int32||XmlEnum("""SPLR""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||SMAL|Int32||XmlEnum("""SMAL""")||
||SHPR|Int32||XmlEnum("""SHPR""")||
||RHTS|Int32||XmlEnum("""RHTS""")||
||RHDI|Int32||XmlEnum("""RHDI""")||
||REMK|Int32||XmlEnum("""REMK""")||
||REDO|Int32||XmlEnum("""REDO""")||
||REDM|Int32||XmlEnum("""REDM""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||PRII|Int32||XmlEnum("""PRII""")||
||PRED|Int32||XmlEnum("""PRED""")||
||PPMT|Int32||XmlEnum("""PPMT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PINK|Int32||XmlEnum("""PINK""")||
||PDEF|Int32||XmlEnum("""PDEF""")||
||PCAL|Int32||XmlEnum("""PCAL""")||
||PARI|Int32||XmlEnum("""PARI""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||MRGR|Int32||XmlEnum("""MRGR""")||
||MCAL|Int32||XmlEnum("""MCAL""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCR|Int32||XmlEnum("""INCR""")||
||EXWA|Int32||XmlEnum("""EXWA""")||
||EXTM|Int32||XmlEnum("""EXTM""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||DSCL|Int32||XmlEnum("""DSCL""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DLST|Int32||XmlEnum("""DLST""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||DETI|Int32||XmlEnum("""DETI""")||
||DECR|Int32||XmlEnum("""DECR""")||
||COOP|Int32||XmlEnum("""COOP""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CONS|Int32||XmlEnum("""CONS""")||
||CLSA|Int32||XmlEnum("""CLSA""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||CERT|Int32||XmlEnum("""CERT""")||
||CAPI|Int32||XmlEnum("""CAPI""")||
||CAPG|Int32||XmlEnum("""CAPG""")||
||BRUP|Int32||XmlEnum("""BRUP""")||
||BPUT|Int32||XmlEnum("""BPUT""")||
||BONU|Int32||XmlEnum("""BONU""")||
||BIDS|Int32||XmlEnum("""BIDS""")||
||ATTI|Int32||XmlEnum("""ATTI""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Value ISO20022.Seev020001.CorporateActionEventType2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev020001.CorporateActionInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev020001.FinancialInstrumentDescription3||XmlElement()||
|+|EvtPrcgTp|ISO20022.Seev020001.CorporateActionEventProcessingType1FormatChoice||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev020001.CorporateActionMandatoryVoluntary1FormatChoice||XmlElement()||
|+|EvtTp|ISO20022.Seev020001.CorporateActionEventType2FormatChoice||XmlElement()||
|+|CorpActnPrcgId|String||XmlElement()||
|+|IssrCorpActnId|String||XmlElement()||
|+|AgtId|ISO20022.Seev020001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validElement(EvtPrcgTp),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validElement(AgtId))|

---

## Enum ISO20022.Seev020001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev020001.CorporateActionMandatoryVoluntary1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev020001.CorporateActionMovement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ConfdBalSctiesQty|ISO20022.Seev020001.UnitOrFaceAmount1Choice||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev020001.PartyIdentification2Choice||XmlElement()||
|+|ReqdExctnDt|DateTime||XmlElement()||
|+|OptnTp|ISO20022.Seev020001.CorporateActionOption1FormatChoice||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|HghPrtyInd|String||XmlElement()||
|+|OrdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ConfdBalSctiesQty),validElement(AcctOwnrId),validElement(OptnTp),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""))|

---

## Value ISO20022.Seev020001.CorporateActionOption1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev020001.CorporateActionOptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||QINV|Int32||XmlEnum("""QINV""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||SPLI|Int32||XmlEnum("""SPLI""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||

---

## Enum ISO20022.Seev020001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Enum ISO20022.Seev020001.DistributionInstructionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IRET|Int32||XmlEnum("""IRET""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||GRET|Int32||XmlEnum("""GRET""")||
||IDEB|Int32||XmlEnum("""IDEB""")||
||GDEB|Int32||XmlEnum("""GDEB""")||

---

## Type ISO20022.Seev020001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCAMvmntCxlReq|ISO20022.Seev020001.AgentCAMovementCancellationRequestV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCAMvmntCxlReq))|

---

## Value ISO20022.Seev020001.DocumentIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev020001.FinancialInstrumentDescription3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev020001.PartyIdentification2Choice||XmlElement()||
|+|PlcOfListg|String||XmlElement()||
|+|SctyId|ISO20022.Seev020001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4)"""),validElement(SctyId))|

---

## Value ISO20022.Seev020001.ForeignExchangeTerms9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|RsltgAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAmt),validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3)"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Seev020001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Seev020001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev020001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Seev020001.MovementInstruction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcdsMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.ProceedsMovement1>||XmlElement()||
|+|UndrlygCshMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.CashMovement2>||XmlElement()||
|+|UndrlygSctiesMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.UnderlyingSecurityMovement1>||XmlElement()||
|+|MvmntGnlInf|ISO20022.Seev020001.CorporateActionMovement1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrcdsMvmntDtls""",PrcdsMvmntDtls),validElement(PrcdsMvmntDtls),validList("""UndrlygCshMvmntDtls""",UndrlygCshMvmntDtls),validElement(UndrlygCshMvmntDtls),validList("""UndrlygSctiesMvmntDtls""",UndrlygSctiesMvmntDtls),validElement(UndrlygSctiesMvmntDtls),validElement(MvmntGnlInf))|

---

## Value ISO20022.Seev020001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev020001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev020001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev020001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev020001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Seev020001.PostalAddress1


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

## Value ISO20022.Seev020001.PriceValue1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Seev020001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Seev020001.ProceedsMovement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxDtls|ISO20022.Seev020001.TaxVoucher1||XmlElement()||
|+|SctiesPrcdsMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.SecuritiesProceeds1>||XmlElement()||
|+|CshPrcdsMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.CashProceeds1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxDtls),validList("""SctiesPrcdsMvmntDtls""",SctiesPrcdsMvmntDtls),validElement(SctiesPrcdsMvmntDtls),validList("""CshPrcdsMvmntDtls""",CshPrcdsMvmntDtls),validElement(CshPrcdsMvmntDtls))|

---

## Value ISO20022.Seev020001.SecuritiesAccount10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyHldgForm|String||XmlElement()||
|+|BalTp|ISO20022.Seev020001.SecuritiesBalanceType9FormatChoice||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|AcctOwnrNtlty|String||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev020001.PartyIdentification2Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BalTp),validElement(AcctOwnrId))|

---

## Value ISO20022.Seev020001.SecuritiesAccount8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StmpDty|ISO20022.Seev020001.StampDutyType1FormatChoice||XmlElement()||
|+|SctyHldgForm|String||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|OptnTp|ISO20022.Seev020001.CorporateActionOption1FormatChoice||XmlElement()||
|+|BalTp|ISO20022.Seev020001.SecuritiesBalanceType10FormatChoice||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev020001.PartyIdentification2Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmpDty),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""),validElement(OptnTp),validElement(BalTp),validElement(AcctOwnrId))|

---

## Enum ISO20022.Seev020001.SecuritiesBalanceType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RREM|Int32||XmlEnum("""RREM""")||
||RDIS|Int32||XmlEnum("""RDIS""")||
||REST|Int32||XmlEnum("""REST""")||
||AVLB|Int32||XmlEnum("""AVLB""")||

---

## Value ISO20022.Seev020001.SecuritiesBalanceType10FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev020001.SecuritiesBalanceType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RREM|Int32||XmlEnum("""RREM""")||
||RDIS|Int32||XmlEnum("""RDIS""")||
||UNEL|Int32||XmlEnum("""UNEL""")||
||ELEC|Int32||XmlEnum("""ELEC""")||
||AVLB|Int32||XmlEnum("""AVLB""")||

---

## Value ISO20022.Seev020001.SecuritiesBalanceType9FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev020001.SecuritiesProceeds1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcncltnDtls|String||XmlElement()||
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.SecuritiesAccount10>||XmlElement()||
|+|PstngQty|ISO20022.Seev020001.UnitOrFaceAmount1Choice||XmlElement()||
|+|SctyId|ISO20022.Seev020001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctDtls""",AcctDtls),validList("""AcctDtls""",AcctDtls),validListMax("""AcctDtls""",AcctDtls,2),validElement(AcctDtls),validElement(PstngQty),validElement(SctyId))|

---

## Value ISO20022.Seev020001.SecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|ISO20022.Seev020001.AlternateSecurityIdentification3||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12)"""),validChoice(Desc,OthrId,ISIN))|

---

## Enum ISO20022.Seev020001.StampDutyType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SDRQ|Int32||XmlEnum("""SDRQ""")||
||SDRN|Int32||XmlEnum("""SDRN""")||
||SDRT|Int32||XmlEnum("""SDRT""")||
||SDRU|Int32||XmlEnum("""SDRU""")||

---

## Value ISO20022.Seev020001.StampDutyType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev020001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev020001.TaxVoucher1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Seev020001.ForeignExchangeTerms9||XmlElement()||
|+|ComssnAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|ChrgAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|StmpDtyAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|BrgnSttlmDt|DateTime||XmlElement()||
|+|BrgnDt|DateTime||XmlElement()||
|+|NtnlDvddPybl|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|NtnlTax|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|CshAmtCrrdFwd|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|AlltdShrsCost|ISO20022.Seev020001.PriceValue1||XmlElement()||
|+|CshAmtBrghtFwd|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|ScripDvddRinvstmtPricPerShr|ISO20022.Seev020001.PriceValue1||XmlElement()||
|+|WhldgTaxRate|Decimal||XmlElement()||
|+|WhldgTaxAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxCdtRate|Decimal||XmlElement()||
|+|RcrdDtHldg|ISO20022.Seev020001.UnitOrFaceAmount1Choice||XmlElement()||
|+|NetAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|GrssAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxDdctn|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxCdt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxVchrRate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(ComssnAmt),validElement(ChrgAmt),validElement(StmpDtyAmt),validElement(NtnlDvddPybl),validElement(NtnlTax),validElement(CshAmtCrrdFwd),validElement(AlltdShrsCost),validElement(CshAmtBrghtFwd),validElement(ScripDvddRinvstmtPricPerShr),validElement(WhldgTaxAmt),validElement(RcrdDtHldg),validElement(NetAmt),validElement(GrssAmt),validElement(TaxDdctn),validElement(TaxCdt),validChoice(FXDtls,ComssnAmt,ChrgAmt,StmpDtyAmt,BrgnSttlmDt,BrgnDt,NtnlDvddPybl,NtnlTax,CshAmtCrrdFwd,AlltdShrsCost,CshAmtBrghtFwd,ScripDvddRinvstmtPricPerShr,WhldgTaxRate,WhldgTaxAmt,TaxCdtRate,RcrdDtHldg,NetAmt,GrssAmt,TaxDdctn,TaxCdt,TaxVchrRate))|

---

## Value ISO20022.Seev020001.UnderlyingSecurityMovement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev020001.SecuritiesAccount8>||XmlElement()||
|+|SctiesQty|ISO20022.Seev020001.UnitOrFaceAmount1Choice||XmlElement()||
|+|SctyId|ISO20022.Seev020001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctDtls""",AcctDtls),validList("""AcctDtls""",AcctDtls),validListMax("""AcctDtls""",AcctDtls,2),validElement(AcctDtls),validElement(SctiesQty),validElement(SctyId))|

---

## Value ISO20022.Seev020001.UnitOrFaceAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|ISO20022.Seev020001.ActiveCurrencyAndAmount||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FaceAmt),validChoice(FaceAmt,Unit))|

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

