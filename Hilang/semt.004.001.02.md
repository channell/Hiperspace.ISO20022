# semt.004.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt004001.Account7 {
        + AcctSvcr  : ISO20022.Semt004001.PartyIdentification2Choice
        + Id  : ISO20022.Semt004001.AccountIdentification1
    }
    ISO20022.Semt004001.Account7 *-- ISO20022.Semt004001.PartyIdentification2Choice
    ISO20022.Semt004001.Account7 *-- ISO20022.Semt004001.AccountIdentification1
    class ISO20022.Semt004001.AccountIdentification1 {
        + Prtry  : ISO20022.Semt004001.SimpleIdentificationInformation
    }
    ISO20022.Semt004001.AccountIdentification1 *-- ISO20022.Semt004001.SimpleIdentificationInformation
    class ISO20022.Semt004001.AccountIdentification3 {
        + Inf  : String
        + Issr  : String
        + Id  : ISO20022.Semt004001.AccountIdentification1
    }
    ISO20022.Semt004001.AccountIdentification3 *-- ISO20022.Semt004001.AccountIdentification1
    class ISO20022.Semt004001.AccountIdentificationAndPurpose {
        + Purp  : String
        + Id  : ISO20022.Semt004001.AccountIdentification1
    }
    ISO20022.Semt004001.AccountIdentificationAndPurpose *-- ISO20022.Semt004001.AccountIdentification1
    class ISO20022.Semt004001.AccountIdentificationFormatChoice {
        + IdAsDSS  : ISO20022.Semt004001.AccountIdentification3
        + IdAndPurp  : ISO20022.Semt004001.AccountIdentificationAndPurpose
        + SmplId  : ISO20022.Semt004001.AccountIdentification1
    }
    ISO20022.Semt004001.AccountIdentificationFormatChoice *-- ISO20022.Semt004001.AccountIdentification3
    ISO20022.Semt004001.AccountIdentificationFormatChoice *-- ISO20022.Semt004001.AccountIdentificationAndPurpose
    ISO20022.Semt004001.AccountIdentificationFormatChoice *-- ISO20022.Semt004001.AccountIdentification1
    class ISO20022.Semt004001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt004001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt004001.AdditionalBalanceInformation2 {
        + XtndedSubBalTp  : String
        + SubBalTp  : String
        + Qty  : ISO20022.Semt004001.SubBalanceQuantity1Choice
    }
    ISO20022.Semt004001.AdditionalBalanceInformation2 *-- ISO20022.Semt004001.SubBalanceQuantity1Choice
    class ISO20022.Semt004001.AdditionalReference2 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Semt004001.PartyIdentification1Choice
        + Ref  : String
    }
    ISO20022.Semt004001.AdditionalReference2 *-- ISO20022.Semt004001.PartyIdentification1Choice
    class ISO20022.Semt004001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Semt004001.AggregateBalanceInformation4 {
        + BalAtSfkpgPlc  : global::System.Collections.Generic.List~ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3~
        + AddtlBalBrkdwnDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.AdditionalBalanceInformation2~
        + BalBrkdwnDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.SubBalanceInformation2~
        + FXDtls  : ISO20022.Semt004001.ForeignExchangeTerms6
        + PricDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.PriceInformation2~
        + FinInstrmDtls  : ISO20022.Semt004001.FinancialInstrument13
        + SfkpgPlc  : ISO20022.Semt004001.SafekeepingPlaceFormatChoice
        + BookVal  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
        + AcrdIntrstAmtSgn  : String
        + AcrdIntrstAmt  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
        + PrvsHldgVal  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
        + HldgVal  : global::System.Collections.Generic.List~ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount~
        + DaysAcrd  : Decimal
        + NotAvlblQty  : ISO20022.Semt004001.BalanceQuantity1Choice
        + AvlblQty  : ISO20022.Semt004001.BalanceQuantity1Choice
        + AggtQty  : ISO20022.Semt004001.BalanceQuantity1Choice
    }
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.AdditionalBalanceInformation2
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.SubBalanceInformation2
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.ForeignExchangeTerms6
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.PriceInformation2
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.FinancialInstrument13
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.SafekeepingPlaceFormatChoice
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.BalanceQuantity1Choice
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.BalanceQuantity1Choice
    ISO20022.Semt004001.AggregateBalanceInformation4 *-- ISO20022.Semt004001.BalanceQuantity1Choice
    class ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 {
        + AddtlBalBrkdwnDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.AdditionalBalanceInformation2~
        + BalBrkdwnDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.SubBalanceInformation2~
        + FXDtls  : ISO20022.Semt004001.ForeignExchangeTerms6
        + PricDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.PriceInformation2~
        + SfkpgPlc  : ISO20022.Semt004001.SafekeepingPlaceFormatChoice
        + BookVal  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
        + AcrdIntrstAmtSgn  : String
        + AcrdIntrstAmt  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
        + PrvsHldgVal  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
        + HldgVal  : global::System.Collections.Generic.List~ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount~
        + DaysAcrd  : Decimal
        + NotAvlblQty  : ISO20022.Semt004001.BalanceQuantity1Choice
        + AvlblQty  : ISO20022.Semt004001.BalanceQuantity1Choice
        + AggtQty  : ISO20022.Semt004001.BalanceQuantity1Choice
    }
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.AdditionalBalanceInformation2
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.SubBalanceInformation2
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.ForeignExchangeTerms6
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.PriceInformation2
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.SafekeepingPlaceFormatChoice
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.BalanceQuantity1Choice
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.BalanceQuantity1Choice
    ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3 *-- ISO20022.Semt004001.BalanceQuantity1Choice
    class ISO20022.Semt004001.AlternateSecurityIdentification1 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Semt004001.BalanceQuantity1Choice {
        + QtyAsDSS  : ISO20022.Semt004001.GenericIdentification6
        + Qty  : ISO20022.Semt004001.FinancialInstrumentQuantityChoice
    }
    ISO20022.Semt004001.BalanceQuantity1Choice *-- ISO20022.Semt004001.GenericIdentification6
    ISO20022.Semt004001.BalanceQuantity1Choice *-- ISO20022.Semt004001.FinancialInstrumentQuantityChoice
    class ISO20022.Semt004001.CustodyStatementOfHoldings2 {
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Semt004001.Extension1~
        + TtlVals  : ISO20022.Semt004001.TotalValueInPageAndStatement
        + SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.SubAccountIdentification5~
        + BalForAcct  : global::System.Collections.Generic.List~ISO20022.Semt004001.AggregateBalanceInformation4~
        + AcctDtls  : ISO20022.Semt004001.SafekeepingAccount2
        + StmtGnlDtls  : ISO20022.Semt004001.Statement7
    }
    ISO20022.Semt004001.CustodyStatementOfHoldings2 *-- ISO20022.Semt004001.Extension1
    ISO20022.Semt004001.CustodyStatementOfHoldings2 *-- ISO20022.Semt004001.TotalValueInPageAndStatement
    ISO20022.Semt004001.CustodyStatementOfHoldings2 *-- ISO20022.Semt004001.SubAccountIdentification5
    ISO20022.Semt004001.CustodyStatementOfHoldings2 *-- ISO20022.Semt004001.AggregateBalanceInformation4
    ISO20022.Semt004001.CustodyStatementOfHoldings2 *-- ISO20022.Semt004001.SafekeepingAccount2
    ISO20022.Semt004001.CustodyStatementOfHoldings2 *-- ISO20022.Semt004001.Statement7
    class ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02 {
        # MsgId  : ISO20022.Semt004001.MessageIdentification1
        + StmtToBeCanc  : ISO20022.Semt004001.CustodyStatementOfHoldings2
        + MsgPgntn  : ISO20022.Semt004001.Pagination
        + RltdRef  : ISO20022.Semt004001.AdditionalReference2
        + PrvsRef  : ISO20022.Semt004001.AdditionalReference2
    }
    ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02 *-- ISO20022.Semt004001.MessageIdentification1
    ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02 *-- ISO20022.Semt004001.CustodyStatementOfHoldings2
    ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02 *-- ISO20022.Semt004001.Pagination
    ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02 *-- ISO20022.Semt004001.AdditionalReference2
    ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02 *-- ISO20022.Semt004001.AdditionalReference2
    class ISO20022.Semt004001.DateAndDateTimeChoice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt004001.DistributionPolicy1Code {
        ACCU = 
        DIST = 
    }
    class ISO20022.Semt004001.EventFrequency1Code {
        ONDE = 
        OVNG = 
        INDA = 
        ADHO = 
        DAIL = 
        WEEK = 
        TOWK = 
        TWMN = 
        MNTH = 
        TOMN = 
        QUTR = 
        SEMI = 
        YEAR = 
    }
    class ISO20022.Semt004001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Semt004001.FinancialInstrument13 {
        + DstrbtnPlcy  : String
        + SctiesForm  : String
        + ClssTp  : String
        + SplmtryId  : String
        + Nm  : String
        + Id  : ISO20022.Semt004001.SecurityIdentification3Choice
    }
    ISO20022.Semt004001.FinancialInstrument13 *-- ISO20022.Semt004001.SecurityIdentification3Choice
    class ISO20022.Semt004001.FinancialInstrumentQuantityChoice {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Semt004001.ForeignExchangeTerms6 {
        + QtgInstn  : ISO20022.Semt004001.PartyIdentification2Choice
        + QtnDt  : DateTime
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Semt004001.ForeignExchangeTerms6 *-- ISO20022.Semt004001.PartyIdentification2Choice
    class ISO20022.Semt004001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Semt004001.FrequencyCodeAndDSSCode1Choice {
        + FrqcyAsDSS  : ISO20022.Semt004001.GenericIdentification7
        + FrqcyAsCd  : String
    }
    ISO20022.Semt004001.FrequencyCodeAndDSSCode1Choice *-- ISO20022.Semt004001.GenericIdentification7
    class ISO20022.Semt004001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Semt004001.GenericIdentification5 {
        + Nrrtv  : String
        + Inf  : String
        + Issr  : String
    }
    class ISO20022.Semt004001.GenericIdentification6 {
        + Bal  : Decimal
        + Inf  : String
        + Issr  : String
    }
    class ISO20022.Semt004001.GenericIdentification7 {
        + Inf  : String
        + Issr  : String
    }
    class ISO20022.Semt004001.Intermediary11 {
        + XtndedRole  : String
        + Role  : String
        + Acct  : ISO20022.Semt004001.Account7
        + Id  : ISO20022.Semt004001.PartyIdentification2Choice
    }
    ISO20022.Semt004001.Intermediary11 *-- ISO20022.Semt004001.Account7
    ISO20022.Semt004001.Intermediary11 *-- ISO20022.Semt004001.PartyIdentification2Choice
    class ISO20022.Semt004001.InvestmentFundRole2Code {
        TRAN = 
        UCL2 = 
        UCL1 = 
        CONC = 
        DIST = 
        INTR = 
        TRAG = 
        REGI = 
        FMCO = 
    }
    class ISO20022.Semt004001.LongPostalAddress1Choice {
        + Strd  : ISO20022.Semt004001.StructuredLongPostalAddress1
        + Ustrd  : String
    }
    ISO20022.Semt004001.LongPostalAddress1Choice *-- ISO20022.Semt004001.StructuredLongPostalAddress1
    class ISO20022.Semt004001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Semt004001.NameAndAddress2 {
        + Adr  : ISO20022.Semt004001.LongPostalAddress1Choice
        + Nm  : String
    }
    ISO20022.Semt004001.NameAndAddress2 *-- ISO20022.Semt004001.LongPostalAddress1Choice
    class ISO20022.Semt004001.NameAndAddress5 {
        + Adr  : ISO20022.Semt004001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Semt004001.NameAndAddress5 *-- ISO20022.Semt004001.PostalAddress1
    class ISO20022.Semt004001.Pagination {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt004001.PartyIdentification1Choice {
        + NmAndAdr  : ISO20022.Semt004001.NameAndAddress2
        + PrtryId  : ISO20022.Semt004001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Semt004001.PartyIdentification1Choice *-- ISO20022.Semt004001.NameAndAddress2
    ISO20022.Semt004001.PartyIdentification1Choice *-- ISO20022.Semt004001.GenericIdentification1
    class ISO20022.Semt004001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Semt004001.NameAndAddress5
        + PrtryId  : ISO20022.Semt004001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Semt004001.PartyIdentification2Choice *-- ISO20022.Semt004001.NameAndAddress5
    ISO20022.Semt004001.PartyIdentification2Choice *-- ISO20022.Semt004001.GenericIdentification1
    class ISO20022.Semt004001.PartyIdentification3 {
        + BICOrBEI  : String
    }
    class ISO20022.Semt004001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Semt004001.PriceInformation2 {
        + Yldd  : String
        + QtnDt  : ISO20022.Semt004001.DateAndDateTimeChoice
        + SrcOfPric  : ISO20022.Semt004001.PriceSourceFormatChoice
        + XtndedTp  : String
        + Tp  : String
        + ValTp  : String
        + Val  : ISO20022.Semt004001.PriceRateOrAmountOrUnknownChoice
    }
    ISO20022.Semt004001.PriceInformation2 *-- ISO20022.Semt004001.DateAndDateTimeChoice
    ISO20022.Semt004001.PriceInformation2 *-- ISO20022.Semt004001.PriceSourceFormatChoice
    ISO20022.Semt004001.PriceInformation2 *-- ISO20022.Semt004001.PriceRateOrAmountOrUnknownChoice
    class ISO20022.Semt004001.PriceRateOrAmountOrUnknownChoice {
        + UknwnInd  : String
        + Amt  : ISO20022.Semt004001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Semt004001.PriceRateOrAmountOrUnknownChoice *-- ISO20022.Semt004001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Semt004001.PriceSource {
        + Nrrtv  : String
        + PricSrc  : String
    }
    class ISO20022.Semt004001.PriceSource1Code {
        VEND = 
        THEO = 
        FUND = 
    }
    class ISO20022.Semt004001.PriceSourceFormatChoice {
        + PlcAsDSS  : ISO20022.Semt004001.GenericIdentification5
        + NonLclMktPlc  : ISO20022.Semt004001.PriceSource
        + LclMktPlc  : String
    }
    ISO20022.Semt004001.PriceSourceFormatChoice *-- ISO20022.Semt004001.GenericIdentification5
    ISO20022.Semt004001.PriceSourceFormatChoice *-- ISO20022.Semt004001.PriceSource
    class ISO20022.Semt004001.PriceValueType2Code {
        PREM = 
        DISC = 
    }
    class ISO20022.Semt004001.QuantityAndAvailability {
        + AvlbtyInd  : String
        + Qty  : ISO20022.Semt004001.FinancialInstrumentQuantityChoice
    }
    ISO20022.Semt004001.QuantityAndAvailability *-- ISO20022.Semt004001.FinancialInstrumentQuantityChoice
    class ISO20022.Semt004001.SafekeepingAccount2 {
        + AcctSvcr  : ISO20022.Semt004001.PartyIdentification2Choice
        + AcctOwnr  : ISO20022.Semt004001.PartyIdentification2Choice
        + IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Semt004001.Intermediary11~
        + Dsgnt  : String
        + Nm  : String
        + FngbInd  : String
        + Id  : ISO20022.Semt004001.AccountIdentificationFormatChoice
    }
    ISO20022.Semt004001.SafekeepingAccount2 *-- ISO20022.Semt004001.PartyIdentification2Choice
    ISO20022.Semt004001.SafekeepingAccount2 *-- ISO20022.Semt004001.PartyIdentification2Choice
    ISO20022.Semt004001.SafekeepingAccount2 *-- ISO20022.Semt004001.Intermediary11
    ISO20022.Semt004001.SafekeepingAccount2 *-- ISO20022.Semt004001.AccountIdentificationFormatChoice
    class ISO20022.Semt004001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Semt004001.SafekeepingPlaceAsCodeAndPartyIdentification {
        + Pty  : ISO20022.Semt004001.PartyIdentification3
        + Nrrtv  : String
        + PlcSfkpg  : String
    }
    ISO20022.Semt004001.SafekeepingPlaceAsCodeAndPartyIdentification *-- ISO20022.Semt004001.PartyIdentification3
    class ISO20022.Semt004001.SafekeepingPlaceFormatChoice {
        + IdAsCtry  : String
        + IdAsDSS  : ISO20022.Semt004001.GenericIdentification5
        + Id  : ISO20022.Semt004001.SafekeepingPlaceAsCodeAndPartyIdentification
    }
    ISO20022.Semt004001.SafekeepingPlaceFormatChoice *-- ISO20022.Semt004001.GenericIdentification5
    ISO20022.Semt004001.SafekeepingPlaceFormatChoice *-- ISO20022.Semt004001.SafekeepingPlaceAsCodeAndPartyIdentification
    class ISO20022.Semt004001.SecuritiesAccountPurposeType1Code {
        PHYS = 
        DVPA = 
        CEND = 
        ABRD = 
        SHOR = 
        MARG = 
    }
    class ISO20022.Semt004001.SecuritiesBalanceType1Code {
        BTRA = 
        WDOC = 
        DRAW = 
        TRAN = 
        OTHR = 
        RSTR = 
        REGO = 
        PDUM = 
        PLED = 
        PENR = 
        PEND = 
        PECA = 
        PRUM = 
        PRMT = 
        PDMT = 
        MARG = 
        LOAN = 
        COLO = 
        COLI = 
        BORR = 
        BLOK = 
    }
    class ISO20022.Semt004001.SecuritiesBalanceType2Code {
        UNRG = 
        SPOS = 
        OTHR = 
        NOMI = 
        DIRT = 
        CLEN = 
    }
    class ISO20022.Semt004001.SecurityIdentification3Choice {
        + OthrPrtryId  : ISO20022.Semt004001.AlternateSecurityIdentification1
        + Cmon  : String
        + Belgn  : String
        + SCVM  : String
        + Vlrn  : String
        + Dtch  : String
        + Wrtppr  : String
        + QUICK  : String
        + CTA  : String
        + Blmbrg  : String
        + TckrSymb  : String
        + RIC  : String
        + CUSIP  : String
        + SEDOL  : String
        + ISIN  : String
    }
    ISO20022.Semt004001.SecurityIdentification3Choice *-- ISO20022.Semt004001.AlternateSecurityIdentification1
    class ISO20022.Semt004001.SimpleIdentificationInformation {
        + Id  : String
    }
    class ISO20022.Semt004001.Statement7 {
        + RptNb  : String
        + StmtBsis  : ISO20022.Semt004001.StatementBasisCodeAndDSSCodeChoice
        + ActvtyInd  : String
        + UpdTp  : ISO20022.Semt004001.StatementUpdateTypeCodeAndDSSCodeChoice
        + Frqcy  : ISO20022.Semt004001.FrequencyCodeAndDSSCode1Choice
        + CreDtTm  : ISO20022.Semt004001.DateAndDateTimeChoice
        + StmtDtTm  : ISO20022.Semt004001.DateAndDateTimeChoice
        + Ref  : String
    }
    ISO20022.Semt004001.Statement7 *-- ISO20022.Semt004001.StatementBasisCodeAndDSSCodeChoice
    ISO20022.Semt004001.Statement7 *-- ISO20022.Semt004001.StatementUpdateTypeCodeAndDSSCodeChoice
    ISO20022.Semt004001.Statement7 *-- ISO20022.Semt004001.FrequencyCodeAndDSSCode1Choice
    ISO20022.Semt004001.Statement7 *-- ISO20022.Semt004001.DateAndDateTimeChoice
    ISO20022.Semt004001.Statement7 *-- ISO20022.Semt004001.DateAndDateTimeChoice
    class ISO20022.Semt004001.StatementBasis1Code {
        TRAD = 
        SETT = 
        CONT = 
    }
    class ISO20022.Semt004001.StatementBasisCodeAndDSSCodeChoice {
        + StmtBsisAsDSS  : ISO20022.Semt004001.GenericIdentification7
        + StmtBsisAsCd  : String
    }
    ISO20022.Semt004001.StatementBasisCodeAndDSSCodeChoice *-- ISO20022.Semt004001.GenericIdentification7
    class ISO20022.Semt004001.StatementUpdateTypeCode {
        DELT = 
        COMP = 
    }
    class ISO20022.Semt004001.StatementUpdateTypeCodeAndDSSCodeChoice {
        + StmtUpdTpAsDSS  : ISO20022.Semt004001.GenericIdentification7
        + StmtUpdTpAsCd  : String
    }
    ISO20022.Semt004001.StatementUpdateTypeCodeAndDSSCodeChoice *-- ISO20022.Semt004001.GenericIdentification7
    class ISO20022.Semt004001.StructuredLongPostalAddress1 {
        + POB  : String
        + PstCdId  : String
        + Ctry  : String
        + CtyId  : String
        + Stat  : String
        + RgnId  : String
        + DstrctNm  : String
        + TwnNm  : String
        + Flr  : String
        + StrtBldgId  : String
        + StrtNm  : String
        + BldgNm  : String
    }
    class ISO20022.Semt004001.SubAccountIdentification5 {
        + BalForSubAcct  : global::System.Collections.Generic.List~ISO20022.Semt004001.AggregateBalanceInformation4~
        + ActvtyInd  : String
        + FngbInd  : String
        + Id  : ISO20022.Semt004001.AccountIdentificationFormatChoice
    }
    ISO20022.Semt004001.SubAccountIdentification5 *-- ISO20022.Semt004001.AggregateBalanceInformation4
    ISO20022.Semt004001.SubAccountIdentification5 *-- ISO20022.Semt004001.AccountIdentificationFormatChoice
    class ISO20022.Semt004001.SubBalanceInformation2 {
        + AddtlBalBrkdwnDtls  : global::System.Collections.Generic.List~ISO20022.Semt004001.AdditionalBalanceInformation2~
        + XtndedSubBalTp  : String
        + SubBalTp  : String
        + Qty  : ISO20022.Semt004001.SubBalanceQuantity1Choice
    }
    ISO20022.Semt004001.SubBalanceInformation2 *-- ISO20022.Semt004001.AdditionalBalanceInformation2
    ISO20022.Semt004001.SubBalanceInformation2 *-- ISO20022.Semt004001.SubBalanceQuantity1Choice
    class ISO20022.Semt004001.SubBalanceQuantity1Choice {
        + QtyAndAvlbty  : ISO20022.Semt004001.QuantityAndAvailability
        + QtyAsDSS  : ISO20022.Semt004001.GenericIdentification6
        + Qty  : ISO20022.Semt004001.FinancialInstrumentQuantityChoice
    }
    ISO20022.Semt004001.SubBalanceQuantity1Choice *-- ISO20022.Semt004001.QuantityAndAvailability
    ISO20022.Semt004001.SubBalanceQuantity1Choice *-- ISO20022.Semt004001.GenericIdentification6
    ISO20022.Semt004001.SubBalanceQuantity1Choice *-- ISO20022.Semt004001.FinancialInstrumentQuantityChoice
    class ISO20022.Semt004001.TotalValueInPageAndStatement {
        + TtlHldgsValOfStmt  : ISO20022.Semt004001.ActiveCurrencyAndAmount
        + TtlHldgsValOfPg  : ISO20022.Semt004001.ActiveCurrencyAndAmount
    }
    ISO20022.Semt004001.TotalValueInPageAndStatement *-- ISO20022.Semt004001.ActiveCurrencyAndAmount
    ISO20022.Semt004001.TotalValueInPageAndStatement *-- ISO20022.Semt004001.ActiveCurrencyAndAmount
    class ISO20022.Semt004001.TypeOfPrice11Code {
        INDC = 
        MRKT = 
        SWIC = 
        RINV = 
        MIDD = 
        SWNG = 
        INTE = 
        CANC = 
        CREA = 
        NAVL = 
        OFFR = 
        BIDE = 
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

## Value ISO20022.Semt004001.Account7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSvcr|ISO20022.Semt004001.PartyIdentification2Choice||XmlElement()||
|+|Id|ISO20022.Semt004001.AccountIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSvcr),validElement(Id))|

---

## Value ISO20022.Semt004001.AccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt004001.SimpleIdentificationInformation||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry))|

---

## Value ISO20022.Semt004001.AccountIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Inf|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|ISO20022.Semt004001.AccountIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Inf""",Inf,"""[a-zA-Z0-9]{4}"""),validElement(Id))|

---

## Value ISO20022.Semt004001.AccountIdentificationAndPurpose


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Purp|String||XmlElement()||
|+|Id|ISO20022.Semt004001.AccountIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Semt004001.AccountIdentificationFormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdAsDSS|ISO20022.Semt004001.AccountIdentification3||XmlElement()||
|+|IdAndPurp|ISO20022.Semt004001.AccountIdentificationAndPurpose||XmlElement()||
|+|SmplId|ISO20022.Semt004001.AccountIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdAsDSS),validElement(IdAndPurp),validElement(SmplId),validChoice(IdAsDSS,IdAndPurp,SmplId))|

---

## Value ISO20022.Semt004001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt004001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt004001.AdditionalBalanceInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XtndedSubBalTp|String||XmlElement()||
|+|SubBalTp|String||XmlElement()||
|+|Qty|ISO20022.Semt004001.SubBalanceQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty),validChoice(XtndedSubBalTp,SubBalTp,Qty))|

---

## Value ISO20022.Semt004001.AdditionalReference2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Semt004001.PartyIdentification1Choice||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Semt004001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Semt004001.AggregateBalanceInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BalAtSfkpgPlc|global::System.Collections.Generic.List<ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3>||XmlElement()||
|+|AddtlBalBrkdwnDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.AdditionalBalanceInformation2>||XmlElement()||
|+|BalBrkdwnDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.SubBalanceInformation2>||XmlElement()||
|+|FXDtls|ISO20022.Semt004001.ForeignExchangeTerms6||XmlElement()||
|+|PricDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.PriceInformation2>||XmlElement()||
|+|FinInstrmDtls|ISO20022.Semt004001.FinancialInstrument13||XmlElement()||
|+|SfkpgPlc|ISO20022.Semt004001.SafekeepingPlaceFormatChoice||XmlElement()||
|+|BookVal|ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|AcrdIntrstAmtSgn|String||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|PrvsHldgVal|ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|HldgVal|global::System.Collections.Generic.List<ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount>||XmlElement()||
|+|DaysAcrd|Decimal||XmlElement()||
|+|NotAvlblQty|ISO20022.Semt004001.BalanceQuantity1Choice||XmlElement()||
|+|AvlblQty|ISO20022.Semt004001.BalanceQuantity1Choice||XmlElement()||
|+|AggtQty|ISO20022.Semt004001.BalanceQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""BalAtSfkpgPlc""",BalAtSfkpgPlc),validElement(BalAtSfkpgPlc),validList("""AddtlBalBrkdwnDtls""",AddtlBalBrkdwnDtls),validElement(AddtlBalBrkdwnDtls),validList("""BalBrkdwnDtls""",BalBrkdwnDtls),validElement(BalBrkdwnDtls),validElement(FXDtls),validList("""PricDtls""",PricDtls),validElement(PricDtls),validElement(FinInstrmDtls),validElement(SfkpgPlc),validElement(BookVal),validElement(AcrdIntrstAmt),validElement(PrvsHldgVal),validList("""HldgVal""",HldgVal),validElement(HldgVal),validElement(NotAvlblQty),validElement(AvlblQty),validElement(AggtQty))|

---

## Value ISO20022.Semt004001.AggregateBalancePerSafekeepingPlace3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlBalBrkdwnDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.AdditionalBalanceInformation2>||XmlElement()||
|+|BalBrkdwnDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.SubBalanceInformation2>||XmlElement()||
|+|FXDtls|ISO20022.Semt004001.ForeignExchangeTerms6||XmlElement()||
|+|PricDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.PriceInformation2>||XmlElement()||
|+|SfkpgPlc|ISO20022.Semt004001.SafekeepingPlaceFormatChoice||XmlElement()||
|+|BookVal|ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|AcrdIntrstAmtSgn|String||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|PrvsHldgVal|ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|HldgVal|global::System.Collections.Generic.List<ISO20022.Semt004001.ActiveOrHistoricCurrencyAndAmount>||XmlElement()||
|+|DaysAcrd|Decimal||XmlElement()||
|+|NotAvlblQty|ISO20022.Semt004001.BalanceQuantity1Choice||XmlElement()||
|+|AvlblQty|ISO20022.Semt004001.BalanceQuantity1Choice||XmlElement()||
|+|AggtQty|ISO20022.Semt004001.BalanceQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlBalBrkdwnDtls""",AddtlBalBrkdwnDtls),validElement(AddtlBalBrkdwnDtls),validList("""BalBrkdwnDtls""",BalBrkdwnDtls),validElement(BalBrkdwnDtls),validElement(FXDtls),validList("""PricDtls""",PricDtls),validElement(PricDtls),validElement(SfkpgPlc),validElement(BookVal),validElement(AcrdIntrstAmt),validElement(PrvsHldgVal),validList("""HldgVal""",HldgVal),validElement(HldgVal),validElement(NotAvlblQty),validElement(AvlblQty),validElement(AggtQty))|

---

## Value ISO20022.Semt004001.AlternateSecurityIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2}"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Value ISO20022.Semt004001.BalanceQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyAsDSS|ISO20022.Semt004001.GenericIdentification6||XmlElement()||
|+|Qty|ISO20022.Semt004001.FinancialInstrumentQuantityChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyAsDSS),validElement(Qty),validChoice(QtyAsDSS,Qty))|

---

## Value ISO20022.Semt004001.CustodyStatementOfHoldings2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Semt004001.Extension1>||XmlElement()||
|+|TtlVals|ISO20022.Semt004001.TotalValueInPageAndStatement||XmlElement()||
|+|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.SubAccountIdentification5>||XmlElement()||
|+|BalForAcct|global::System.Collections.Generic.List<ISO20022.Semt004001.AggregateBalanceInformation4>||XmlElement()||
|+|AcctDtls|ISO20022.Semt004001.SafekeepingAccount2||XmlElement()||
|+|StmtGnlDtls|ISO20022.Semt004001.Statement7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(TtlVals),validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""BalForAcct""",BalForAcct),validElement(BalForAcct),validElement(AcctDtls),validElement(StmtGnlDtls))|

---

## Entity ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Semt004001.MessageIdentification1||XmlElement()||
|+|StmtToBeCanc|ISO20022.Semt004001.CustodyStatementOfHoldings2||XmlElement()||
|+|MsgPgntn|ISO20022.Semt004001.Pagination||XmlElement()||
|+|RltdRef|ISO20022.Semt004001.AdditionalReference2||XmlElement()||
|+|PrvsRef|ISO20022.Semt004001.AdditionalReference2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmtToBeCanc),validElement(MsgPgntn),validElement(RltdRef),validElement(PrvsRef),validElement(MsgId))|

---

## Value ISO20022.Semt004001.DateAndDateTimeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Enum ISO20022.Semt004001.DistributionPolicy1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACCU|Int32||XmlEnum("""ACCU""")||
||DIST|Int32||XmlEnum("""DIST""")||

---

## Type ISO20022.Semt004001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtdyStmtOfHldgsCxlV02|ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtdyStmtOfHldgsCxlV02))|

---

## Enum ISO20022.Semt004001.EventFrequency1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONDE|Int32||XmlEnum("""ONDE""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||INDA|Int32||XmlEnum("""INDA""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||TOWK|Int32||XmlEnum("""TOWK""")||
||TWMN|Int32||XmlEnum("""TWMN""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||TOMN|Int32||XmlEnum("""TOMN""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Semt004001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt004001.FinancialInstrument13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DstrbtnPlcy|String||XmlElement()||
|+|SctiesForm|String||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|SplmtryId|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Semt004001.SecurityIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Semt004001.FinancialInstrumentQuantityChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Semt004001.ForeignExchangeTerms6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtgInstn|ISO20022.Semt004001.PartyIdentification2Choice||XmlElement()||
|+|QtnDt|DateTime||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtgInstn),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Semt004001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Semt004001.FrequencyCodeAndDSSCode1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrqcyAsDSS|ISO20022.Semt004001.GenericIdentification7||XmlElement()||
|+|FrqcyAsCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrqcyAsDSS),validChoice(FrqcyAsDSS,FrqcyAsCd))|

---

## Value ISO20022.Semt004001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt004001.GenericIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nrrtv|String||XmlElement()||
|+|Inf|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Inf""",Inf,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt004001.GenericIdentification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bal|Decimal||XmlElement()||
|+|Inf|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Inf""",Inf,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt004001.GenericIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Inf|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt004001.Intermediary11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XtndedRole|String||XmlElement()||
|+|Role|String||XmlElement()||
|+|Acct|ISO20022.Semt004001.Account7||XmlElement()||
|+|Id|ISO20022.Semt004001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Acct),validElement(Id),validChoice(XtndedRole,Role,Acct,Id))|

---

## Enum ISO20022.Semt004001.InvestmentFundRole2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAN|Int32||XmlEnum("""TRAN""")||
||UCL2|Int32||XmlEnum("""UCL2""")||
||UCL1|Int32||XmlEnum("""UCL1""")||
||CONC|Int32||XmlEnum("""CONC""")||
||DIST|Int32||XmlEnum("""DIST""")||
||INTR|Int32||XmlEnum("""INTR""")||
||TRAG|Int32||XmlEnum("""TRAG""")||
||REGI|Int32||XmlEnum("""REGI""")||
||FMCO|Int32||XmlEnum("""FMCO""")||

---

## Value ISO20022.Semt004001.LongPostalAddress1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Strd|ISO20022.Semt004001.StructuredLongPostalAddress1||XmlElement()||
|+|Ustrd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Strd),validChoice(Strd,Ustrd))|

---

## Value ISO20022.Semt004001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt004001.NameAndAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Semt004001.LongPostalAddress1Choice||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Semt004001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Semt004001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Semt004001.Pagination


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt004001.PartyIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Semt004001.NameAndAddress2||XmlElement()||
|+|PrtryId|ISO20022.Semt004001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Semt004001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Semt004001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Semt004001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Semt004001.PartyIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Semt004001.PostalAddress1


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

## Value ISO20022.Semt004001.PriceInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Yldd|String||XmlElement()||
|+|QtnDt|ISO20022.Semt004001.DateAndDateTimeChoice||XmlElement()||
|+|SrcOfPric|ISO20022.Semt004001.PriceSourceFormatChoice||XmlElement()||
|+|XtndedTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|ValTp|String||XmlElement()||
|+|Val|ISO20022.Semt004001.PriceRateOrAmountOrUnknownChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtnDt),validElement(SrcOfPric),validElement(Val),validChoice(Yldd,QtnDt,SrcOfPric,XtndedTp,Tp,ValTp,Val))|

---

## Value ISO20022.Semt004001.PriceRateOrAmountOrUnknownChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UknwnInd|String||XmlElement()||
|+|Amt|ISO20022.Semt004001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(UknwnInd,Amt,Rate))|

---

## Value ISO20022.Semt004001.PriceSource


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nrrtv|String||XmlElement()||
|+|PricSrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Semt004001.PriceSource1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VEND|Int32||XmlEnum("""VEND""")||
||THEO|Int32||XmlEnum("""THEO""")||
||FUND|Int32||XmlEnum("""FUND""")||

---

## Value ISO20022.Semt004001.PriceSourceFormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PlcAsDSS|ISO20022.Semt004001.GenericIdentification5||XmlElement()||
|+|NonLclMktPlc|ISO20022.Semt004001.PriceSource||XmlElement()||
|+|LclMktPlc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PlcAsDSS),validElement(NonLclMktPlc),validPattern("""LclMktPlc""",LclMktPlc,"""[A-Z0-9]{4,4}"""),validChoice(PlcAsDSS,NonLclMktPlc,LclMktPlc))|

---

## Enum ISO20022.Semt004001.PriceValueType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Semt004001.QuantityAndAvailability


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlbtyInd|String||XmlElement()||
|+|Qty|ISO20022.Semt004001.FinancialInstrumentQuantityChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty))|

---

## Value ISO20022.Semt004001.SafekeepingAccount2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSvcr|ISO20022.Semt004001.PartyIdentification2Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Semt004001.PartyIdentification2Choice||XmlElement()||
|+|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Semt004001.Intermediary11>||XmlElement()||
|+|Dsgnt|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|FngbInd|String||XmlElement()||
|+|Id|ISO20022.Semt004001.AccountIdentificationFormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSvcr),validElement(AcctOwnr),validList("""IntrmyInf""",IntrmyInf),validListMax("""IntrmyInf""",IntrmyInf,10),validElement(IntrmyInf),validElement(Id))|

---

## Enum ISO20022.Semt004001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Value ISO20022.Semt004001.SafekeepingPlaceAsCodeAndPartyIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty|ISO20022.Semt004001.PartyIdentification3||XmlElement()||
|+|Nrrtv|String||XmlElement()||
|+|PlcSfkpg|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty))|

---

## Value ISO20022.Semt004001.SafekeepingPlaceFormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdAsCtry|String||XmlElement()||
|+|IdAsDSS|ISO20022.Semt004001.GenericIdentification5||XmlElement()||
|+|Id|ISO20022.Semt004001.SafekeepingPlaceAsCodeAndPartyIdentification||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IdAsCtry""",IdAsCtry,"""[A-Z]{2,2}"""),validElement(IdAsDSS),validElement(Id),validChoice(IdAsCtry,IdAsDSS,Id))|

---

## Enum ISO20022.Semt004001.SecuritiesAccountPurposeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHYS|Int32||XmlEnum("""PHYS""")||
||DVPA|Int32||XmlEnum("""DVPA""")||
||CEND|Int32||XmlEnum("""CEND""")||
||ABRD|Int32||XmlEnum("""ABRD""")||
||SHOR|Int32||XmlEnum("""SHOR""")||
||MARG|Int32||XmlEnum("""MARG""")||

---

## Enum ISO20022.Semt004001.SecuritiesBalanceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BTRA|Int32||XmlEnum("""BTRA""")||
||WDOC|Int32||XmlEnum("""WDOC""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||RSTR|Int32||XmlEnum("""RSTR""")||
||REGO|Int32||XmlEnum("""REGO""")||
||PDUM|Int32||XmlEnum("""PDUM""")||
||PLED|Int32||XmlEnum("""PLED""")||
||PENR|Int32||XmlEnum("""PENR""")||
||PEND|Int32||XmlEnum("""PEND""")||
||PECA|Int32||XmlEnum("""PECA""")||
||PRUM|Int32||XmlEnum("""PRUM""")||
||PRMT|Int32||XmlEnum("""PRMT""")||
||PDMT|Int32||XmlEnum("""PDMT""")||
||MARG|Int32||XmlEnum("""MARG""")||
||LOAN|Int32||XmlEnum("""LOAN""")||
||COLO|Int32||XmlEnum("""COLO""")||
||COLI|Int32||XmlEnum("""COLI""")||
||BORR|Int32||XmlEnum("""BORR""")||
||BLOK|Int32||XmlEnum("""BLOK""")||

---

## Enum ISO20022.Semt004001.SecuritiesBalanceType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNRG|Int32||XmlEnum("""UNRG""")||
||SPOS|Int32||XmlEnum("""SPOS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NOMI|Int32||XmlEnum("""NOMI""")||
||DIRT|Int32||XmlEnum("""DIRT""")||
||CLEN|Int32||XmlEnum("""CLEN""")||

---

## Value ISO20022.Semt004001.SecurityIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPrtryId|ISO20022.Semt004001.AlternateSecurityIdentification1||XmlElement()||
|+|Cmon|String||XmlElement()||
|+|Belgn|String||XmlElement()||
|+|SCVM|String||XmlElement()||
|+|Vlrn|String||XmlElement()||
|+|Dtch|String||XmlElement()||
|+|Wrtppr|String||XmlElement()||
|+|QUICK|String||XmlElement()||
|+|CTA|String||XmlElement()||
|+|Blmbrg|String||XmlElement()||
|+|TckrSymb|String||XmlElement()||
|+|RIC|String||XmlElement()||
|+|CUSIP|String||XmlElement()||
|+|SEDOL|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPrtryId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12}"""),validChoice(OthrPrtryId,Cmon,Belgn,SCVM,Vlrn,Dtch,Wrtppr,QUICK,CTA,Blmbrg,TckrSymb,RIC,CUSIP,SEDOL,ISIN))|

---

## Value ISO20022.Semt004001.SimpleIdentificationInformation


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt004001.Statement7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RptNb|String||XmlElement()||
|+|StmtBsis|ISO20022.Semt004001.StatementBasisCodeAndDSSCodeChoice||XmlElement()||
|+|ActvtyInd|String||XmlElement()||
|+|UpdTp|ISO20022.Semt004001.StatementUpdateTypeCodeAndDSSCodeChoice||XmlElement()||
|+|Frqcy|ISO20022.Semt004001.FrequencyCodeAndDSSCode1Choice||XmlElement()||
|+|CreDtTm|ISO20022.Semt004001.DateAndDateTimeChoice||XmlElement()||
|+|StmtDtTm|ISO20022.Semt004001.DateAndDateTimeChoice||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RptNb""",RptNb,"""[0-9]{1,5}"""),validElement(StmtBsis),validElement(UpdTp),validElement(Frqcy),validElement(CreDtTm),validElement(StmtDtTm))|

---

## Enum ISO20022.Semt004001.StatementBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAD|Int32||XmlEnum("""TRAD""")||
||SETT|Int32||XmlEnum("""SETT""")||
||CONT|Int32||XmlEnum("""CONT""")||

---

## Value ISO20022.Semt004001.StatementBasisCodeAndDSSCodeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StmtBsisAsDSS|ISO20022.Semt004001.GenericIdentification7||XmlElement()||
|+|StmtBsisAsCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmtBsisAsDSS),validChoice(StmtBsisAsDSS,StmtBsisAsCd))|

---

## Enum ISO20022.Semt004001.StatementUpdateTypeCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt004001.StatementUpdateTypeCodeAndDSSCodeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StmtUpdTpAsDSS|ISO20022.Semt004001.GenericIdentification7||XmlElement()||
|+|StmtUpdTpAsCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmtUpdTpAsDSS),validChoice(StmtUpdTpAsDSS,StmtUpdTpAsCd))|

---

## Value ISO20022.Semt004001.StructuredLongPostalAddress1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|POB|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtyId|String||XmlElement()||
|+|Stat|String||XmlElement()||
|+|RgnId|String||XmlElement()||
|+|DstrctNm|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|Flr|String||XmlElement()||
|+|StrtBldgId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|BldgNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Semt004001.SubAccountIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BalForSubAcct|global::System.Collections.Generic.List<ISO20022.Semt004001.AggregateBalanceInformation4>||XmlElement()||
|+|ActvtyInd|String||XmlElement()||
|+|FngbInd|String||XmlElement()||
|+|Id|ISO20022.Semt004001.AccountIdentificationFormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""BalForSubAcct""",BalForSubAcct),validElement(BalForSubAcct),validElement(Id))|

---

## Value ISO20022.Semt004001.SubBalanceInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlBalBrkdwnDtls|global::System.Collections.Generic.List<ISO20022.Semt004001.AdditionalBalanceInformation2>||XmlElement()||
|+|XtndedSubBalTp|String||XmlElement()||
|+|SubBalTp|String||XmlElement()||
|+|Qty|ISO20022.Semt004001.SubBalanceQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlBalBrkdwnDtls""",AddtlBalBrkdwnDtls),validElement(AddtlBalBrkdwnDtls),validElement(Qty),validChoice(AddtlBalBrkdwnDtls,XtndedSubBalTp,SubBalTp,Qty))|

---

## Value ISO20022.Semt004001.SubBalanceQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyAndAvlbty|ISO20022.Semt004001.QuantityAndAvailability||XmlElement()||
|+|QtyAsDSS|ISO20022.Semt004001.GenericIdentification6||XmlElement()||
|+|Qty|ISO20022.Semt004001.FinancialInstrumentQuantityChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyAndAvlbty),validElement(QtyAsDSS),validElement(Qty),validChoice(QtyAndAvlbty,QtyAsDSS,Qty))|

---

## Value ISO20022.Semt004001.TotalValueInPageAndStatement


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlHldgsValOfStmt|ISO20022.Semt004001.ActiveCurrencyAndAmount||XmlElement()||
|+|TtlHldgsValOfPg|ISO20022.Semt004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlHldgsValOfStmt),validElement(TtlHldgsValOfPg))|

---

## Enum ISO20022.Semt004001.TypeOfPrice11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INDC|Int32||XmlEnum("""INDC""")||
||MRKT|Int32||XmlEnum("""MRKT""")||
||SWIC|Int32||XmlEnum("""SWIC""")||
||RINV|Int32||XmlEnum("""RINV""")||
||MIDD|Int32||XmlEnum("""MIDD""")||
||SWNG|Int32||XmlEnum("""SWNG""")||
||INTE|Int32||XmlEnum("""INTE""")||
||CANC|Int32||XmlEnum("""CANC""")||
||CREA|Int32||XmlEnum("""CREA""")||
||NAVL|Int32||XmlEnum("""NAVL""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||BIDE|Int32||XmlEnum("""BIDE""")||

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

