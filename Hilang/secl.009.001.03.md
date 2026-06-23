# secl.009.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Secl009001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Secl009001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Secl009001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Secl009001.AlternatePartyIdentification4 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Secl009001.IdentificationType6Choice
    }
    ISO20022.Secl009001.AlternatePartyIdentification4 *-- ISO20022.Secl009001.IdentificationType6Choice
    class ISO20022.Secl009001.AmountAndDirection20 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Secl009001.AmountAndDirection20 *-- ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Secl009001.AmountAndDirection27 {
        + FXDtls  : ISO20022.Secl009001.ForeignExchangeTerms17
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Secl009001.ActiveCurrencyAndAmount
    }
    ISO20022.Secl009001.AmountAndDirection27 *-- ISO20022.Secl009001.ForeignExchangeTerms17
    ISO20022.Secl009001.AmountAndDirection27 *-- ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Secl009001.AmountAndDirection27 *-- ISO20022.Secl009001.ActiveCurrencyAndAmount
    class ISO20022.Secl009001.BuyIn2 {
        + ReqrdCshCompstn  : ISO20022.Secl009001.CashCompensation1
        + SctiesBuyIn  : ISO20022.Secl009001.SecuritiesCompensation1
        + Pric  : ISO20022.Secl009001.Price4
        + Dt  : DateTime
        + BuyInId  : String
        + BuyInNtfctnId  : String
    }
    ISO20022.Secl009001.BuyIn2 *-- ISO20022.Secl009001.CashCompensation1
    ISO20022.Secl009001.BuyIn2 *-- ISO20022.Secl009001.SecuritiesCompensation1
    ISO20022.Secl009001.BuyIn2 *-- ISO20022.Secl009001.Price4
    class ISO20022.Secl009001.BuyInConfirmationV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl009001.SupplementaryData1~
        # OrgnlSttlmOblgtn  : ISO20022.Secl009001.SettlementObligation7
        # BuyInDtls  : ISO20022.Secl009001.BuyIn2
        # ClrMmb  : ISO20022.Secl009001.PartyIdentification35Choice
        # TxId  : String
    }
    ISO20022.Secl009001.BuyInConfirmationV03 *-- ISO20022.Secl009001.SupplementaryData1
    ISO20022.Secl009001.BuyInConfirmationV03 *-- ISO20022.Secl009001.SettlementObligation7
    ISO20022.Secl009001.BuyInConfirmationV03 *-- ISO20022.Secl009001.BuyIn2
    ISO20022.Secl009001.BuyInConfirmationV03 *-- ISO20022.Secl009001.PartyIdentification35Choice
    class ISO20022.Secl009001.CashCompensation1 {
        + ValDt  : DateTime
        + Fees  : ISO20022.Secl009001.AmountAndDirection20
        + SttlmAmt  : ISO20022.Secl009001.AmountAndDirection20
    }
    ISO20022.Secl009001.CashCompensation1 *-- ISO20022.Secl009001.AmountAndDirection20
    ISO20022.Secl009001.CashCompensation1 *-- ISO20022.Secl009001.AmountAndDirection20
    class ISO20022.Secl009001.ClearingAccountType1Code {
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Secl009001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Secl009001.FinancialInstrumentQuantity1Choice {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Secl009001.ForeignExchangeTerms17 {
        + RsltgAmt  : ISO20022.Secl009001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Secl009001.ForeignExchangeTerms17 *-- ISO20022.Secl009001.ActiveCurrencyAndAmount
    class ISO20022.Secl009001.GenericIdentification29 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Secl009001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Secl009001.GenericIdentification40 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Secl009001.GenericIdentification58 {
        + Tp  : ISO20022.Secl009001.GenericIdentification40
        + Id  : String
    }
    ISO20022.Secl009001.GenericIdentification58 *-- ISO20022.Secl009001.GenericIdentification40
    class ISO20022.Secl009001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Secl009001.IdentificationType6Choice {
        + Prtry  : ISO20022.Secl009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Secl009001.IdentificationType6Choice *-- ISO20022.Secl009001.GenericIdentification30
    class ISO20022.Secl009001.NameAndAddress5 {
        + Adr  : ISO20022.Secl009001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Secl009001.NameAndAddress5 *-- ISO20022.Secl009001.PostalAddress1
    class ISO20022.Secl009001.NameAndAddress6 {
        + Adr  : ISO20022.Secl009001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Secl009001.NameAndAddress6 *-- ISO20022.Secl009001.PostalAddress2
    class ISO20022.Secl009001.OtherIdentification1 {
        + Tp  : ISO20022.Secl009001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Secl009001.OtherIdentification1 *-- ISO20022.Secl009001.IdentificationSource3Choice
    class ISO20022.Secl009001.PartyIdentification33Choice {
        + NmAndAdr  : ISO20022.Secl009001.NameAndAddress6
        + PrtryId  : ISO20022.Secl009001.GenericIdentification29
        + AnyBIC  : String
    }
    ISO20022.Secl009001.PartyIdentification33Choice *-- ISO20022.Secl009001.NameAndAddress6
    ISO20022.Secl009001.PartyIdentification33Choice *-- ISO20022.Secl009001.GenericIdentification29
    class ISO20022.Secl009001.PartyIdentification34Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Secl009001.NameAndAddress5
        + BIC  : String
    }
    ISO20022.Secl009001.PartyIdentification34Choice *-- ISO20022.Secl009001.NameAndAddress5
    class ISO20022.Secl009001.PartyIdentification35Choice {
        + PrtryId  : ISO20022.Secl009001.GenericIdentification29
        + BIC  : String
    }
    ISO20022.Secl009001.PartyIdentification35Choice *-- ISO20022.Secl009001.GenericIdentification29
    class ISO20022.Secl009001.PartyIdentificationAndAccount31 {
        + ClrAcct  : ISO20022.Secl009001.SecuritiesAccount18
        + AddtlInf  : ISO20022.Secl009001.PartyTextInformation1
        + AltrnId  : ISO20022.Secl009001.AlternatePartyIdentification4
        + Id  : ISO20022.Secl009001.PartyIdentification33Choice
    }
    ISO20022.Secl009001.PartyIdentificationAndAccount31 *-- ISO20022.Secl009001.SecuritiesAccount18
    ISO20022.Secl009001.PartyIdentificationAndAccount31 *-- ISO20022.Secl009001.PartyTextInformation1
    ISO20022.Secl009001.PartyIdentificationAndAccount31 *-- ISO20022.Secl009001.AlternatePartyIdentification4
    ISO20022.Secl009001.PartyIdentificationAndAccount31 *-- ISO20022.Secl009001.PartyIdentification33Choice
    class ISO20022.Secl009001.PartyTextInformation1 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Secl009001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Secl009001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Secl009001.Price4 {
        + Tp  : String
        + Val  : ISO20022.Secl009001.PriceRateOrAmountChoice
    }
    ISO20022.Secl009001.Price4 *-- ISO20022.Secl009001.PriceRateOrAmountChoice
    class ISO20022.Secl009001.PriceRateOrAmountChoice {
        + Amt  : ISO20022.Secl009001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Secl009001.PriceRateOrAmountChoice *-- ISO20022.Secl009001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Secl009001.PriceValueType7Code {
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
    class ISO20022.Secl009001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Secl009001.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Secl009001.SafekeepingPlaceFormat7Choice {
        + Prtry  : ISO20022.Secl009001.GenericIdentification58
        + TpAndId  : ISO20022.Secl009001.SafekeepingPlaceTypeAndAnyBICIdentifier1
        + Ctry  : String
        + Id  : ISO20022.Secl009001.SafekeepingPlaceTypeAndText1
    }
    ISO20022.Secl009001.SafekeepingPlaceFormat7Choice *-- ISO20022.Secl009001.GenericIdentification58
    ISO20022.Secl009001.SafekeepingPlaceFormat7Choice *-- ISO20022.Secl009001.SafekeepingPlaceTypeAndAnyBICIdentifier1
    ISO20022.Secl009001.SafekeepingPlaceFormat7Choice *-- ISO20022.Secl009001.SafekeepingPlaceTypeAndText1
    class ISO20022.Secl009001.SafekeepingPlaceTypeAndAnyBICIdentifier1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Secl009001.SafekeepingPlaceTypeAndText1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Secl009001.SecuritiesAccount18 {
        + Nm  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Secl009001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Secl009001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Secl009001.SecuritiesAccount19 *-- ISO20022.Secl009001.GenericIdentification30
    class ISO20022.Secl009001.SecuritiesCompensation1 {
        + Fees  : ISO20022.Secl009001.AmountAndDirection20
        + SttlmAmt  : ISO20022.Secl009001.AmountAndDirection20
        + Dpstry  : ISO20022.Secl009001.PartyIdentification34Choice
    }
    ISO20022.Secl009001.SecuritiesCompensation1 *-- ISO20022.Secl009001.AmountAndDirection20
    ISO20022.Secl009001.SecuritiesCompensation1 *-- ISO20022.Secl009001.AmountAndDirection20
    ISO20022.Secl009001.SecuritiesCompensation1 *-- ISO20022.Secl009001.PartyIdentification34Choice
    class ISO20022.Secl009001.SecurityIdentification14 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Secl009001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Secl009001.SecurityIdentification14 *-- ISO20022.Secl009001.OtherIdentification1
    class ISO20022.Secl009001.SettlementObligation7 {
        + RmngAmtToBeSttld  : ISO20022.Secl009001.AmountAndDirection27
        + SttlmAmt  : ISO20022.Secl009001.AmountAndDirection27
        + RmngQtyToBeSttld  : ISO20022.Secl009001.FinancialInstrumentQuantity1Choice
        + Dpstry  : ISO20022.Secl009001.PartyIdentification34Choice
        + Qty  : ISO20022.Secl009001.FinancialInstrumentQuantity1Choice
        + DealPric  : ISO20022.Secl009001.Price4
        + TradDt  : DateTime
        + FinInstrmId  : ISO20022.Secl009001.SecurityIdentification14
        + IntnddSttlmDt  : DateTime
        + NonClrMmb  : ISO20022.Secl009001.PartyIdentificationAndAccount31
        + ClrSgmt  : ISO20022.Secl009001.PartyIdentification35Choice
        + SfkpgAcct  : ISO20022.Secl009001.SecuritiesAccount19
        + SfkpgPlc  : ISO20022.Secl009001.SafekeepingPlaceFormat7Choice
        + DlvryAcct  : ISO20022.Secl009001.SecuritiesAccount19
        + PrvsBuyInId  : String
        + CntrlCtrPtyTxId  : String
        + CSDTxId  : String
    }
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.AmountAndDirection27
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.AmountAndDirection27
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.FinancialInstrumentQuantity1Choice
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.PartyIdentification34Choice
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.FinancialInstrumentQuantity1Choice
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.Price4
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.SecurityIdentification14
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.PartyIdentificationAndAccount31
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.PartyIdentification35Choice
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.SecuritiesAccount19
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.SafekeepingPlaceFormat7Choice
    ISO20022.Secl009001.SettlementObligation7 *-- ISO20022.Secl009001.SecuritiesAccount19
    class ISO20022.Secl009001.SupplementaryData1 {
        + Envlp  : ISO20022.Secl009001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Secl009001.SupplementaryData1 *-- ISO20022.Secl009001.SupplementaryDataEnvelope1
    class ISO20022.Secl009001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Secl009001.TypeOfIdentification1Code {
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

## Value ISO20022.Secl009001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Secl009001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Secl009001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Secl009001.AlternatePartyIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Secl009001.IdentificationType6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Secl009001.AmountAndDirection20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Secl009001.AmountAndDirection27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Secl009001.ForeignExchangeTerms17||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Secl009001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Secl009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Secl009001.BuyIn2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqrdCshCompstn|ISO20022.Secl009001.CashCompensation1||XmlElement()||
|+|SctiesBuyIn|ISO20022.Secl009001.SecuritiesCompensation1||XmlElement()||
|+|Pric|ISO20022.Secl009001.Price4||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|BuyInId|String||XmlElement()||
|+|BuyInNtfctnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqrdCshCompstn),validElement(SctiesBuyIn),validElement(Pric))|

---

## Entity ISO20022.Secl009001.BuyInConfirmationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl009001.SupplementaryData1>||XmlElement()||
|#|OrgnlSttlmOblgtn|ISO20022.Secl009001.SettlementObligation7||XmlElement()||
|#|BuyInDtls|ISO20022.Secl009001.BuyIn2||XmlElement()||
|#|ClrMmb|ISO20022.Secl009001.PartyIdentification35Choice||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OrgnlSttlmOblgtn),validElement(BuyInDtls),validElement(ClrMmb))|

---

## Value ISO20022.Secl009001.CashCompensation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValDt|DateTime||XmlElement()||
|+|Fees|ISO20022.Secl009001.AmountAndDirection20||XmlElement()||
|+|SttlmAmt|ISO20022.Secl009001.AmountAndDirection20||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Fees),validElement(SttlmAmt))|

---

## Enum ISO20022.Secl009001.ClearingAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Enum ISO20022.Secl009001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Type ISO20022.Secl009001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BuyInConf|ISO20022.Secl009001.BuyInConfirmationV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BuyInConf))|

---

## Value ISO20022.Secl009001.FinancialInstrumentQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Secl009001.ForeignExchangeTerms17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Secl009001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3)"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Secl009001.GenericIdentification29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl009001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Secl009001.GenericIdentification40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Secl009001.GenericIdentification58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl009001.GenericIdentification40||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Secl009001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl009001.IdentificationType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Secl009001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Secl009001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Secl009001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Secl009001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Secl009001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Secl009001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Secl009001.PartyIdentification33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Secl009001.NameAndAddress6||XmlElement()||
|+|PrtryId|ISO20022.Secl009001.GenericIdentification29||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Secl009001.PartyIdentification34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Secl009001.NameAndAddress5||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(NmAndAdr),validPattern("""BIC""",BIC,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(Ctry,NmAndAdr,BIC))|

---

## Value ISO20022.Secl009001.PartyIdentification35Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Secl009001.GenericIdentification29||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""BIC""",BIC,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,BIC))|

---

## Value ISO20022.Secl009001.PartyIdentificationAndAccount31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClrAcct|ISO20022.Secl009001.SecuritiesAccount18||XmlElement()||
|+|AddtlInf|ISO20022.Secl009001.PartyTextInformation1||XmlElement()||
|+|AltrnId|ISO20022.Secl009001.AlternatePartyIdentification4||XmlElement()||
|+|Id|ISO20022.Secl009001.PartyIdentification33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrAcct),validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Secl009001.PartyTextInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl009001.PostalAddress1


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

## Value ISO20022.Secl009001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Secl009001.Price4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Val|ISO20022.Secl009001.PriceRateOrAmountChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val))|

---

## Value ISO20022.Secl009001.PriceRateOrAmountChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Secl009001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Enum ISO20022.Secl009001.PriceValueType7Code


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

## Enum ISO20022.Secl009001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Secl009001.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Secl009001.SafekeepingPlaceFormat7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Secl009001.GenericIdentification58||XmlElement()||
|+|TpAndId|ISO20022.Secl009001.SafekeepingPlaceTypeAndAnyBICIdentifier1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Secl009001.SafekeepingPlaceTypeAndText1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Secl009001.SafekeepingPlaceTypeAndAnyBICIdentifier1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Secl009001.SafekeepingPlaceTypeAndText1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl009001.SecuritiesAccount18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Secl009001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Secl009001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Secl009001.SecuritiesCompensation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fees|ISO20022.Secl009001.AmountAndDirection20||XmlElement()||
|+|SttlmAmt|ISO20022.Secl009001.AmountAndDirection20||XmlElement()||
|+|Dpstry|ISO20022.Secl009001.PartyIdentification34Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Fees),validElement(SttlmAmt),validElement(Dpstry))|

---

## Value ISO20022.Secl009001.SecurityIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Secl009001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12)"""))|

---

## Value ISO20022.Secl009001.SettlementObligation7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RmngAmtToBeSttld|ISO20022.Secl009001.AmountAndDirection27||XmlElement()||
|+|SttlmAmt|ISO20022.Secl009001.AmountAndDirection27||XmlElement()||
|+|RmngQtyToBeSttld|ISO20022.Secl009001.FinancialInstrumentQuantity1Choice||XmlElement()||
|+|Dpstry|ISO20022.Secl009001.PartyIdentification34Choice||XmlElement()||
|+|Qty|ISO20022.Secl009001.FinancialInstrumentQuantity1Choice||XmlElement()||
|+|DealPric|ISO20022.Secl009001.Price4||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
|+|FinInstrmId|ISO20022.Secl009001.SecurityIdentification14||XmlElement()||
|+|IntnddSttlmDt|DateTime||XmlElement()||
|+|NonClrMmb|ISO20022.Secl009001.PartyIdentificationAndAccount31||XmlElement()||
|+|ClrSgmt|ISO20022.Secl009001.PartyIdentification35Choice||XmlElement()||
|+|SfkpgAcct|ISO20022.Secl009001.SecuritiesAccount19||XmlElement()||
|+|SfkpgPlc|ISO20022.Secl009001.SafekeepingPlaceFormat7Choice||XmlElement()||
|+|DlvryAcct|ISO20022.Secl009001.SecuritiesAccount19||XmlElement()||
|+|PrvsBuyInId|String||XmlElement()||
|+|CntrlCtrPtyTxId|String||XmlElement()||
|+|CSDTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RmngAmtToBeSttld),validElement(SttlmAmt),validElement(RmngQtyToBeSttld),validElement(Dpstry),validElement(Qty),validElement(DealPric),validElement(FinInstrmId),validElement(NonClrMmb),validElement(ClrSgmt),validElement(SfkpgAcct),validElement(SfkpgPlc),validElement(DlvryAcct))|

---

## Value ISO20022.Secl009001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Secl009001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Secl009001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Secl009001.TypeOfIdentification1Code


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

