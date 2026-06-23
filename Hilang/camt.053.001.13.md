# camt.053.001.13
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Camt053001.AccountIdentification4Choice {
        + Othr  : ISO20022.Camt053001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Camt053001.AccountIdentification4Choice *-- ISO20022.Camt053001.GenericAccountIdentification1
    class ISO20022.Camt053001.AccountInterest4 {
        + Tax  : ISO20022.Camt053001.TaxCharges2
        + Rsn  : String
        + FrToDt  : ISO20022.Camt053001.DateTimePeriod1
        + Rate  : global::System.Collections.Generic.List~ISO20022.Camt053001.Rate4~
        + Tp  : ISO20022.Camt053001.InterestType1Choice
    }
    ISO20022.Camt053001.AccountInterest4 *-- ISO20022.Camt053001.TaxCharges2
    ISO20022.Camt053001.AccountInterest4 *-- ISO20022.Camt053001.DateTimePeriod1
    ISO20022.Camt053001.AccountInterest4 *-- ISO20022.Camt053001.Rate4
    ISO20022.Camt053001.AccountInterest4 *-- ISO20022.Camt053001.InterestType1Choice
    class ISO20022.Camt053001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.AccountStatement14 {
        + AddtlStmtInf  : String
        + Ntry  : global::System.Collections.Generic.List~ISO20022.Camt053001.ReportEntry15~
        + TxsSummry  : ISO20022.Camt053001.TotalTransactions6
        + Bal  : global::System.Collections.Generic.List~ISO20022.Camt053001.CashBalance8~
        + Intrst  : global::System.Collections.Generic.List~ISO20022.Camt053001.AccountInterest4~
        + RltdAcct  : ISO20022.Camt053001.CashAccount40
        + Acct  : ISO20022.Camt053001.CashAccount43
        + RptgSrc  : ISO20022.Camt053001.ReportingSource1Choice
        + CpyDplctInd  : String
        + FrToDt  : ISO20022.Camt053001.DateTimePeriod1
        + CreDtTm  : DateTime
        + LglSeqNb  : Decimal
        + RptgSeq  : ISO20022.Camt053001.SequenceRange1Choice
        + ElctrncSeqNb  : Decimal
        + StmtPgntn  : ISO20022.Camt053001.Pagination1
        + Id  : String
    }
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.ReportEntry15
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.TotalTransactions6
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.CashBalance8
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.AccountInterest4
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.CashAccount40
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.CashAccount43
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.ReportingSource1Choice
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.DateTimePeriod1
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.SequenceRange1Choice
    ISO20022.Camt053001.AccountStatement14 *-- ISO20022.Camt053001.Pagination1
    class ISO20022.Camt053001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Camt053001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmountRange2 {
        + Ccy  : String
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice
    }
    ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmountRange2 *-- ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice
    class ISO20022.Camt053001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Camt053001.AddressType3Choice {
        + Prtry  : ISO20022.Camt053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt053001.AddressType3Choice *-- ISO20022.Camt053001.GenericIdentification30
    class ISO20022.Camt053001.AmountAndCurrencyExchange4 {
        + PrtryAmt  : global::System.Collections.Generic.List~ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6~
        + AnncdPstngAmt  : ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
        + CntrValAmt  : ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
        + TxAmt  : ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
        + InstdAmt  : ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
    }
    ISO20022.Camt053001.AmountAndCurrencyExchange4 *-- ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6
    ISO20022.Camt053001.AmountAndCurrencyExchange4 *-- ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
    ISO20022.Camt053001.AmountAndCurrencyExchange4 *-- ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
    ISO20022.Camt053001.AmountAndCurrencyExchange4 *-- ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
    ISO20022.Camt053001.AmountAndCurrencyExchange4 *-- ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5
    class ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5 {
        + CcyXchg  : ISO20022.Camt053001.CurrencyExchange24
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5 *-- ISO20022.Camt053001.CurrencyExchange24
    ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6 {
        + CcyXchg  : ISO20022.Camt053001.CurrencyExchange24
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Tp  : String
    }
    ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6 *-- ISO20022.Camt053001.CurrencyExchange24
    ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.AmountAndDirection35 {
        + CdtDbtInd  : String
        + Amt  : Decimal
    }
    class ISO20022.Camt053001.AmountRangeBoundary1 {
        + Incl  : String
        + BdryAmt  : Decimal
    }
    class ISO20022.Camt053001.AttendanceContext1Code {
        UATT = 
        SATT = 
        ATTD = 
    }
    class ISO20022.Camt053001.AuthenticationEntity1Code {
        MERC = 
        AGNT = 
        ICCD = 
    }
    class ISO20022.Camt053001.AuthenticationMethod1Code {
        SCNL = 
        SNCT = 
        SCRT = 
        MERC = 
        MANU = 
        PPSG = 
        CPSG = 
        FPIN = 
        NPIN = 
        BYPS = 
        UKNW = 
    }
    class ISO20022.Camt053001.BalanceSubType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.BalanceType10Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.BalanceType13 {
        + SubTp  : ISO20022.Camt053001.BalanceSubType1Choice
        + CdOrPrtry  : ISO20022.Camt053001.BalanceType10Choice
    }
    ISO20022.Camt053001.BalanceType13 *-- ISO20022.Camt053001.BalanceSubType1Choice
    ISO20022.Camt053001.BalanceType13 *-- ISO20022.Camt053001.BalanceType10Choice
    class ISO20022.Camt053001.BankToCustomerStatementV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt053001.SupplementaryData1~
        # Stmt  : global::System.Collections.Generic.List~ISO20022.Camt053001.AccountStatement14~
        # GrpHdr  : ISO20022.Camt053001.GroupHeader116
    }
    ISO20022.Camt053001.BankToCustomerStatementV13 *-- ISO20022.Camt053001.SupplementaryData1
    ISO20022.Camt053001.BankToCustomerStatementV13 *-- ISO20022.Camt053001.AccountStatement14
    ISO20022.Camt053001.BankToCustomerStatementV13 --> ISO20022.Camt053001.GroupHeader116
    class ISO20022.Camt053001.BankTransactionCodeStructure4 {
        + Prtry  : ISO20022.Camt053001.ProprietaryBankTransactionCodeStructure1
        + Domn  : ISO20022.Camt053001.BankTransactionCodeStructure5
    }
    ISO20022.Camt053001.BankTransactionCodeStructure4 *-- ISO20022.Camt053001.ProprietaryBankTransactionCodeStructure1
    ISO20022.Camt053001.BankTransactionCodeStructure4 *-- ISO20022.Camt053001.BankTransactionCodeStructure5
    class ISO20022.Camt053001.BankTransactionCodeStructure5 {
        + Fmly  : ISO20022.Camt053001.BankTransactionCodeStructure6
        + Cd  : String
    }
    ISO20022.Camt053001.BankTransactionCodeStructure5 *-- ISO20022.Camt053001.BankTransactionCodeStructure6
    class ISO20022.Camt053001.BankTransactionCodeStructure6 {
        + SubFmlyCd  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.BatchInformation2 {
        + CdtDbtInd  : String
        + TtlAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + NbOfTxs  : String
        + PmtInfId  : String
        + MsgId  : String
    }
    ISO20022.Camt053001.BatchInformation2 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8 {
        + BrnchId  : ISO20022.Camt053001.BranchData5
        + FinInstnId  : ISO20022.Camt053001.FinancialInstitutionIdentification23
    }
    ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8 *-- ISO20022.Camt053001.BranchData5
    ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8 *-- ISO20022.Camt053001.FinancialInstitutionIdentification23
    class ISO20022.Camt053001.BranchData5 {
        + PstlAdr  : ISO20022.Camt053001.PostalAddress27
        + Nm  : String
        + LEI  : String
        + Id  : String
    }
    ISO20022.Camt053001.BranchData5 *-- ISO20022.Camt053001.PostalAddress27
    class ISO20022.Camt053001.CSCManagement1Code {
        NCSC = 
        UNRD = 
        BYPS = 
        PRST = 
    }
    class ISO20022.Camt053001.CardAggregated2 {
        + TxDtRg  : ISO20022.Camt053001.DateOrDateTimePeriod1Choice
        + SeqNbRg  : ISO20022.Camt053001.CardSequenceNumberRange1
        + SaleRcncltnId  : String
        + TxCtgy  : String
        + AddtlSvc  : String
    }
    ISO20022.Camt053001.CardAggregated2 *-- ISO20022.Camt053001.DateOrDateTimePeriod1Choice
    ISO20022.Camt053001.CardAggregated2 *-- ISO20022.Camt053001.CardSequenceNumberRange1
    class ISO20022.Camt053001.CardDataReading1Code {
        ECTL = 
        CTLS = 
        DFLE = 
        CICC = 
        MGST = 
        BRCD = 
        PHYS = 
        TAGC = 
    }
    class ISO20022.Camt053001.CardEntry5 {
        + PrePdAcct  : ISO20022.Camt053001.CashAccount40
        + AggtdNtry  : ISO20022.Camt053001.CardAggregated2
        + POI  : ISO20022.Camt053001.PointOfInteraction1
        + Card  : ISO20022.Camt053001.PaymentCard4
    }
    ISO20022.Camt053001.CardEntry5 *-- ISO20022.Camt053001.CashAccount40
    ISO20022.Camt053001.CardEntry5 *-- ISO20022.Camt053001.CardAggregated2
    ISO20022.Camt053001.CardEntry5 *-- ISO20022.Camt053001.PointOfInteraction1
    ISO20022.Camt053001.CardEntry5 *-- ISO20022.Camt053001.PaymentCard4
    class ISO20022.Camt053001.CardIndividualTransaction2 {
        + VldtnSeqNb  : String
        + VldtnDt  : DateTime
        + Pdct  : ISO20022.Camt053001.Product2
        + TxId  : ISO20022.Camt053001.TransactionIdentifier1
        + SeqNb  : String
        + RePresntmntRsn  : String
        + SaleRefNb  : String
        + SaleRcncltnId  : String
        + TxCtgy  : String
        + AddtlSvc  : String
        + PmtCntxt  : ISO20022.Camt053001.PaymentContext3
        + ICCRltdData  : String
    }
    ISO20022.Camt053001.CardIndividualTransaction2 *-- ISO20022.Camt053001.Product2
    ISO20022.Camt053001.CardIndividualTransaction2 *-- ISO20022.Camt053001.TransactionIdentifier1
    ISO20022.Camt053001.CardIndividualTransaction2 *-- ISO20022.Camt053001.PaymentContext3
    class ISO20022.Camt053001.CardPaymentServiceType2Code {
        VCAU = 
        UNAF = 
        SOAF = 
        RECP = 
        PUCO = 
        NRES = 
        LOYT = 
        INSP = 
        GRTT = 
        DCCV = 
        AGGR = 
    }
    class ISO20022.Camt053001.CardSecurityInformation1 {
        + CSCVal  : String
        + CSCMgmt  : String
    }
    class ISO20022.Camt053001.CardSequenceNumberRange1 {
        + LastTx  : String
        + FrstTx  : String
    }
    class ISO20022.Camt053001.CardTransaction18 {
        + PrePdAcct  : ISO20022.Camt053001.CashAccount40
        + Tx  : ISO20022.Camt053001.CardTransaction3Choice
        + POI  : ISO20022.Camt053001.PointOfInteraction1
        + Card  : ISO20022.Camt053001.PaymentCard4
    }
    ISO20022.Camt053001.CardTransaction18 *-- ISO20022.Camt053001.CashAccount40
    ISO20022.Camt053001.CardTransaction18 *-- ISO20022.Camt053001.CardTransaction3Choice
    ISO20022.Camt053001.CardTransaction18 *-- ISO20022.Camt053001.PointOfInteraction1
    ISO20022.Camt053001.CardTransaction18 *-- ISO20022.Camt053001.PaymentCard4
    class ISO20022.Camt053001.CardTransaction3Choice {
        + Indv  : ISO20022.Camt053001.CardIndividualTransaction2
        + Aggtd  : ISO20022.Camt053001.CardAggregated2
    }
    ISO20022.Camt053001.CardTransaction3Choice *-- ISO20022.Camt053001.CardIndividualTransaction2
    ISO20022.Camt053001.CardTransaction3Choice *-- ISO20022.Camt053001.CardAggregated2
    class ISO20022.Camt053001.CardholderAuthentication2 {
        + AuthntcnNtty  : String
        + AuthntcnMtd  : String
    }
    class ISO20022.Camt053001.CardholderVerificationCapability1Code {
        SCEC = 
        CHDT = 
        PKIS = 
        APKI = 
        FBIG = 
        MNVR = 
        FBIO = 
        FDSG = 
        FEPN = 
        FCPN = 
        NPIN = 
        MNSG = 
    }
    class ISO20022.Camt053001.CashAccount40 {
        + Prxy  : ISO20022.Camt053001.ProxyAccountIdentification1
        + Nm  : String
        + Ccy  : String
        + Tp  : ISO20022.Camt053001.CashAccountType2Choice
        + Id  : ISO20022.Camt053001.AccountIdentification4Choice
    }
    ISO20022.Camt053001.CashAccount40 *-- ISO20022.Camt053001.ProxyAccountIdentification1
    ISO20022.Camt053001.CashAccount40 *-- ISO20022.Camt053001.CashAccountType2Choice
    ISO20022.Camt053001.CashAccount40 *-- ISO20022.Camt053001.AccountIdentification4Choice
    class ISO20022.Camt053001.CashAccount43 {
        + Svcr  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + Ownr  : ISO20022.Camt053001.PartyIdentification272
        + Prxy  : ISO20022.Camt053001.ProxyAccountIdentification1
        + Nm  : String
        + Ccy  : String
        + Tp  : ISO20022.Camt053001.CashAccountType2Choice
        + Id  : ISO20022.Camt053001.AccountIdentification4Choice
    }
    ISO20022.Camt053001.CashAccount43 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.CashAccount43 *-- ISO20022.Camt053001.PartyIdentification272
    ISO20022.Camt053001.CashAccount43 *-- ISO20022.Camt053001.ProxyAccountIdentification1
    ISO20022.Camt053001.CashAccount43 *-- ISO20022.Camt053001.CashAccountType2Choice
    ISO20022.Camt053001.CashAccount43 *-- ISO20022.Camt053001.AccountIdentification4Choice
    class ISO20022.Camt053001.CashAccountType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.CashAvailability1 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Dt  : ISO20022.Camt053001.CashAvailabilityDate1Choice
    }
    ISO20022.Camt053001.CashAvailability1 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.CashAvailability1 *-- ISO20022.Camt053001.CashAvailabilityDate1Choice
    class ISO20022.Camt053001.CashAvailabilityDate1Choice {
        + ActlDt  : DateTime
        + NbOfDays  : String
    }
    class ISO20022.Camt053001.CashBalance8 {
        + Avlbty  : global::System.Collections.Generic.List~ISO20022.Camt053001.CashAvailability1~
        + Dt  : ISO20022.Camt053001.DateAndDateTime2Choice
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + CdtLine  : global::System.Collections.Generic.List~ISO20022.Camt053001.CreditLine3~
        + Tp  : ISO20022.Camt053001.BalanceType13
    }
    ISO20022.Camt053001.CashBalance8 *-- ISO20022.Camt053001.CashAvailability1
    ISO20022.Camt053001.CashBalance8 *-- ISO20022.Camt053001.DateAndDateTime2Choice
    ISO20022.Camt053001.CashBalance8 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.CashBalance8 *-- ISO20022.Camt053001.CreditLine3
    ISO20022.Camt053001.CashBalance8 *-- ISO20022.Camt053001.BalanceType13
    class ISO20022.Camt053001.CashDeposit1 {
        + Amt  : ISO20022.Camt053001.ActiveCurrencyAndAmount
        + NbOfNotes  : String
        + NoteDnmtn  : ISO20022.Camt053001.ActiveCurrencyAndAmount
    }
    ISO20022.Camt053001.CashDeposit1 *-- ISO20022.Camt053001.ActiveCurrencyAndAmount
    ISO20022.Camt053001.CashDeposit1 *-- ISO20022.Camt053001.ActiveCurrencyAndAmount
    class ISO20022.Camt053001.CategoryPurpose1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.ChargeBearerType1Code {
        SLEV = 
        SHAR = 
        CRED = 
        DEBT = 
    }
    class ISO20022.Camt053001.ChargeType3Choice {
        + Prtry  : ISO20022.Camt053001.GenericIdentification3
        + Cd  : String
    }
    ISO20022.Camt053001.ChargeType3Choice *-- ISO20022.Camt053001.GenericIdentification3
    class ISO20022.Camt053001.Charges15 {
        + Rcrd  : global::System.Collections.Generic.List~ISO20022.Camt053001.ChargesRecord8~
        + TtlChrgsAndTaxAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.Charges15 *-- ISO20022.Camt053001.ChargesRecord8
    ISO20022.Camt053001.Charges15 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.ChargesRecord8 {
        + Tax  : ISO20022.Camt053001.TaxCharges2
        + Agt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + Br  : String
        + Rate  : Decimal
        + Tp  : ISO20022.Camt053001.ChargeType3Choice
        + ChrgInclInd  : String
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.ChargesRecord8 *-- ISO20022.Camt053001.TaxCharges2
    ISO20022.Camt053001.ChargesRecord8 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.ChargesRecord8 *-- ISO20022.Camt053001.ChargeType3Choice
    ISO20022.Camt053001.ChargesRecord8 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.ClearingChannel2Code {
        BOOK = 
        MPNS = 
        RTNS = 
        RTGS = 
    }
    class ISO20022.Camt053001.ClearingSystemIdentification2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.ClearingSystemMemberIdentification2 {
        + MmbId  : String
        + ClrSysId  : ISO20022.Camt053001.ClearingSystemIdentification2Choice
    }
    ISO20022.Camt053001.ClearingSystemMemberIdentification2 *-- ISO20022.Camt053001.ClearingSystemIdentification2Choice
    class ISO20022.Camt053001.Contact13 {
        + PrefrdMtd  : String
        + Othr  : global::System.Collections.Generic.List~ISO20022.Camt053001.OtherContact1~
        + Dept  : String
        + Rspnsblty  : String
        + JobTitl  : String
        + EmailPurp  : String
        + EmailAdr  : String
        + URLAdr  : String
        + FaxNb  : String
        + MobNb  : String
        + PhneNb  : String
        + Nm  : String
        + NmPrfx  : String
    }
    ISO20022.Camt053001.Contact13 *-- ISO20022.Camt053001.OtherContact1
    class ISO20022.Camt053001.CopyDuplicate1Code {
        DUPL = 
        COPY = 
        CODU = 
    }
    class ISO20022.Camt053001.CorporateAction82 {
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
        + EvtTp  : ISO20022.Camt053001.CorporateActionEventType104Choice
    }
    ISO20022.Camt053001.CorporateAction82 *-- ISO20022.Camt053001.CorporateActionEventType104Choice
    class ISO20022.Camt053001.CorporateActionEventType104Choice {
        + Prtry  : ISO20022.Camt053001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt053001.CorporateActionEventType104Choice *-- ISO20022.Camt053001.GenericIdentification30
    class ISO20022.Camt053001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Camt053001.CreditLine3 {
        + Dt  : ISO20022.Camt053001.DateAndDateTime2Choice
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Tp  : ISO20022.Camt053001.CreditLineType1Choice
        + Incl  : String
    }
    ISO20022.Camt053001.CreditLine3 *-- ISO20022.Camt053001.DateAndDateTime2Choice
    ISO20022.Camt053001.CreditLine3 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.CreditLine3 *-- ISO20022.Camt053001.CreditLineType1Choice
    class ISO20022.Camt053001.CreditLineType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.CreditorReferenceInformation3 {
        + Ref  : String
        + Tp  : ISO20022.Camt053001.CreditorReferenceType3
    }
    ISO20022.Camt053001.CreditorReferenceInformation3 *-- ISO20022.Camt053001.CreditorReferenceType3
    class ISO20022.Camt053001.CreditorReferenceType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.CreditorReferenceType3 {
        + Issr  : String
        + CdOrPrtry  : ISO20022.Camt053001.CreditorReferenceType2Choice
    }
    ISO20022.Camt053001.CreditorReferenceType3 *-- ISO20022.Camt053001.CreditorReferenceType2Choice
    class ISO20022.Camt053001.CurrencyExchange24 {
        + XchgRateBase  : Decimal
        + QtnDt  : DateTime
        + CtrctId  : String
        + XchgRate  : Decimal
        + UnitCcy  : String
        + TrgtCcy  : String
        + SrcCcy  : String
    }
    class ISO20022.Camt053001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Camt053001.DateAndPlaceOfBirth1 {
        + CtryOfBirth  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + BirthDt  : DateTime
    }
    class ISO20022.Camt053001.DateAndType1 {
        + Dt  : DateTime
        + Tp  : ISO20022.Camt053001.DateType2Choice
    }
    ISO20022.Camt053001.DateAndType1 *-- ISO20022.Camt053001.DateType2Choice
    class ISO20022.Camt053001.DateOrDateTimePeriod1Choice {
        + DtTm  : ISO20022.Camt053001.DateTimePeriod1
        + Dt  : ISO20022.Camt053001.DatePeriod2
    }
    ISO20022.Camt053001.DateOrDateTimePeriod1Choice *-- ISO20022.Camt053001.DateTimePeriod1
    ISO20022.Camt053001.DateOrDateTimePeriod1Choice *-- ISO20022.Camt053001.DatePeriod2
    class ISO20022.Camt053001.DatePeriod2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Camt053001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Camt053001.DateType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.DisplayCapabilities1 {
        + LineWidth  : String
        + NbOfLines  : String
        + DispTp  : String
    }
    class ISO20022.Camt053001.DocumentAdjustment1 {
        + AddtlInf  : String
        + Rsn  : String
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.DocumentAdjustment1 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.DocumentAmount1 {
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Tp  : ISO20022.Camt053001.DocumentAmountType1Choice
    }
    ISO20022.Camt053001.DocumentAmount1 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.DocumentAmount1 *-- ISO20022.Camt053001.DocumentAmountType1Choice
    class ISO20022.Camt053001.DocumentAmountType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.DocumentLineIdentification1 {
        + RltdDt  : DateTime
        + Nb  : String
        + Tp  : ISO20022.Camt053001.DocumentLineType1
    }
    ISO20022.Camt053001.DocumentLineIdentification1 *-- ISO20022.Camt053001.DocumentLineType1
    class ISO20022.Camt053001.DocumentLineInformation2 {
        + Amt  : ISO20022.Camt053001.RemittanceAmount4
        + Desc  : String
        + Id  : global::System.Collections.Generic.List~ISO20022.Camt053001.DocumentLineIdentification1~
    }
    ISO20022.Camt053001.DocumentLineInformation2 *-- ISO20022.Camt053001.RemittanceAmount4
    ISO20022.Camt053001.DocumentLineInformation2 *-- ISO20022.Camt053001.DocumentLineIdentification1
    class ISO20022.Camt053001.DocumentLineType1 {
        + Issr  : String
        + CdOrPrtry  : ISO20022.Camt053001.DocumentLineType1Choice
    }
    ISO20022.Camt053001.DocumentLineType1 *-- ISO20022.Camt053001.DocumentLineType1Choice
    class ISO20022.Camt053001.DocumentLineType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.DocumentType1 {
        + Issr  : String
        + CdOrPrtry  : ISO20022.Camt053001.DocumentType2Choice
    }
    ISO20022.Camt053001.DocumentType1 *-- ISO20022.Camt053001.DocumentType2Choice
    class ISO20022.Camt053001.DocumentType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.EntryDetails14 {
        + TxDtls  : global::System.Collections.Generic.List~ISO20022.Camt053001.EntryTransaction15~
        + Btch  : ISO20022.Camt053001.BatchInformation2
    }
    ISO20022.Camt053001.EntryDetails14 *-- ISO20022.Camt053001.EntryTransaction15
    ISO20022.Camt053001.EntryDetails14 *-- ISO20022.Camt053001.BatchInformation2
    class ISO20022.Camt053001.EntryStatus1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.EntryTransaction15 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt053001.SupplementaryData1~
        + AddtlTxInf  : String
        + InstrCpy  : String
        + CardTx  : ISO20022.Camt053001.CardTransaction18
        + CshDpst  : global::System.Collections.Generic.List~ISO20022.Camt053001.CashDeposit1~
        + UndrlygAllcn  : global::System.Collections.Generic.List~ISO20022.Camt053001.TransactionAllocation1~
        + SfkpgAcct  : ISO20022.Camt053001.SecuritiesAccount19
        + RltdCorpActn  : ISO20022.Camt053001.CorporateAction82
        + RtrInf  : ISO20022.Camt053001.PaymentReturnReason8
        + Tax  : ISO20022.Camt053001.TaxData1
        + FinInstrmId  : ISO20022.Camt053001.SecurityIdentification19
        + RltdQties  : global::System.Collections.Generic.List~ISO20022.Camt053001.TransactionQuantities4Choice~
        + RltdPric  : ISO20022.Camt053001.TransactionPrice4Choice
        + RltdDts  : ISO20022.Camt053001.TransactionDates3
        + RmtInf  : ISO20022.Camt053001.RemittanceInformation22
        + RltdRmtInf  : global::System.Collections.Generic.List~ISO20022.Camt053001.RemittanceLocation8~
        + Purp  : ISO20022.Camt053001.Purpose2Choice
        + PmtTpInf  : ISO20022.Camt053001.PaymentTypeInformation27
        + LclInstrm  : ISO20022.Camt053001.LocalInstrument2Choice
        + RltdAgts  : ISO20022.Camt053001.TransactionAgents6
        + RltdPties  : ISO20022.Camt053001.TransactionParties12
        + Intrst  : ISO20022.Camt053001.TransactionInterest4
        + Chrgs  : ISO20022.Camt053001.Charges15
        + BkTxCd  : ISO20022.Camt053001.BankTransactionCodeStructure4
        + Avlbty  : global::System.Collections.Generic.List~ISO20022.Camt053001.CashAvailability1~
        + AmtDtls  : ISO20022.Camt053001.AmountAndCurrencyExchange4
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Refs  : ISO20022.Camt053001.TransactionReferences6
    }
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.SupplementaryData1
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.CardTransaction18
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.CashDeposit1
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionAllocation1
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.SecuritiesAccount19
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.CorporateAction82
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.PaymentReturnReason8
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TaxData1
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.SecurityIdentification19
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionQuantities4Choice
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionPrice4Choice
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionDates3
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.RemittanceInformation22
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.RemittanceLocation8
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.Purpose2Choice
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.PaymentTypeInformation27
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.LocalInstrument2Choice
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionAgents6
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionParties12
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionInterest4
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.Charges15
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.BankTransactionCodeStructure4
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.CashAvailability1
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.AmountAndCurrencyExchange4
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.EntryTransaction15 *-- ISO20022.Camt053001.TransactionReferences6
    class ISO20022.Camt053001.FinancialIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.FinancialInstitutionIdentification23 {
        + Othr  : ISO20022.Camt053001.GenericFinancialIdentification1
        + PstlAdr  : ISO20022.Camt053001.PostalAddress27
        + Nm  : String
        + LEI  : String
        + ClrSysMmbId  : ISO20022.Camt053001.ClearingSystemMemberIdentification2
        + BICFI  : String
    }
    ISO20022.Camt053001.FinancialInstitutionIdentification23 *-- ISO20022.Camt053001.GenericFinancialIdentification1
    ISO20022.Camt053001.FinancialInstitutionIdentification23 *-- ISO20022.Camt053001.PostalAddress27
    ISO20022.Camt053001.FinancialInstitutionIdentification23 *-- ISO20022.Camt053001.ClearingSystemMemberIdentification2
    class ISO20022.Camt053001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Camt053001.FromToAmountRange1 {
        + ToAmt  : ISO20022.Camt053001.AmountRangeBoundary1
        + FrAmt  : ISO20022.Camt053001.AmountRangeBoundary1
    }
    ISO20022.Camt053001.FromToAmountRange1 *-- ISO20022.Camt053001.AmountRangeBoundary1
    ISO20022.Camt053001.FromToAmountRange1 *-- ISO20022.Camt053001.AmountRangeBoundary1
    class ISO20022.Camt053001.Garnishment4 {
        + MplyeeTermntnInd  : String
        + FmlyMdclInsrncInd  : String
        + RmtdAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Dt  : DateTime
        + RefNb  : String
        + GrnshmtAdmstr  : ISO20022.Camt053001.PartyIdentification272
        + Grnshee  : ISO20022.Camt053001.PartyIdentification272
        + Tp  : ISO20022.Camt053001.GarnishmentType1
    }
    ISO20022.Camt053001.Garnishment4 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.Garnishment4 *-- ISO20022.Camt053001.PartyIdentification272
    ISO20022.Camt053001.Garnishment4 *-- ISO20022.Camt053001.PartyIdentification272
    ISO20022.Camt053001.Garnishment4 *-- ISO20022.Camt053001.GarnishmentType1
    class ISO20022.Camt053001.GarnishmentType1 {
        + Issr  : String
        + CdOrPrtry  : ISO20022.Camt053001.GarnishmentType1Choice
    }
    ISO20022.Camt053001.GarnishmentType1 *-- ISO20022.Camt053001.GarnishmentType1Choice
    class ISO20022.Camt053001.GarnishmentType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Camt053001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Camt053001.GenericAccountIdentification1 *-- ISO20022.Camt053001.AccountSchemeName1Choice
    class ISO20022.Camt053001.GenericFinancialIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Camt053001.FinancialIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Camt053001.GenericFinancialIdentification1 *-- ISO20022.Camt053001.FinancialIdentificationSchemeName1Choice
    class ISO20022.Camt053001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Camt053001.GenericIdentification3 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Camt053001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Camt053001.GenericIdentification32 {
        + ShrtNm  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Camt053001.GenericOrganisationIdentification3 {
        + Issr  : String
        + SchmeNm  : ISO20022.Camt053001.OrganisationIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Camt053001.GenericOrganisationIdentification3 *-- ISO20022.Camt053001.OrganisationIdentificationSchemeName1Choice
    class ISO20022.Camt053001.GenericPersonIdentification2 {
        + Issr  : String
        + SchmeNm  : ISO20022.Camt053001.PersonIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Camt053001.GenericPersonIdentification2 *-- ISO20022.Camt053001.PersonIdentificationSchemeName1Choice
    class ISO20022.Camt053001.GroupHeader116 {
        # MsgId  : String
        + AddtlInf  : String
        + OrgnlBizQry  : ISO20022.Camt053001.OriginalBusinessQuery1
        + MsgPgntn  : ISO20022.Camt053001.Pagination1
        + MsgRcpt  : ISO20022.Camt053001.PartyIdentification272
        + CreDtTm  : DateTime
    }
    ISO20022.Camt053001.GroupHeader116 *-- ISO20022.Camt053001.OriginalBusinessQuery1
    ISO20022.Camt053001.GroupHeader116 *-- ISO20022.Camt053001.Pagination1
    ISO20022.Camt053001.GroupHeader116 *-- ISO20022.Camt053001.PartyIdentification272
    class ISO20022.Camt053001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice {
        + NEQAmt  : Decimal
        + EQAmt  : Decimal
        + FrToAmt  : ISO20022.Camt053001.FromToAmountRange1
        + ToAmt  : ISO20022.Camt053001.AmountRangeBoundary1
        + FrAmt  : ISO20022.Camt053001.AmountRangeBoundary1
    }
    ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice *-- ISO20022.Camt053001.FromToAmountRange1
    ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice *-- ISO20022.Camt053001.AmountRangeBoundary1
    ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice *-- ISO20022.Camt053001.AmountRangeBoundary1
    class ISO20022.Camt053001.InterestRecord2 {
        + Tax  : ISO20022.Camt053001.TaxCharges2
        + Rsn  : String
        + FrToDt  : ISO20022.Camt053001.DateTimePeriod1
        + Rate  : ISO20022.Camt053001.Rate4
        + Tp  : ISO20022.Camt053001.InterestType1Choice
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.InterestRecord2 *-- ISO20022.Camt053001.TaxCharges2
    ISO20022.Camt053001.InterestRecord2 *-- ISO20022.Camt053001.DateTimePeriod1
    ISO20022.Camt053001.InterestRecord2 *-- ISO20022.Camt053001.Rate4
    ISO20022.Camt053001.InterestRecord2 *-- ISO20022.Camt053001.InterestType1Choice
    ISO20022.Camt053001.InterestRecord2 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.InterestType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.InterestType1Code {
        OVRN = 
        INDY = 
    }
    class ISO20022.Camt053001.LocalInstrument2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.MessageIdentification2 {
        + MsgId  : String
        + MsgNmId  : String
    }
    class ISO20022.Camt053001.NameAndAddress18 {
        + Adr  : ISO20022.Camt053001.PostalAddress27
        + Nm  : String
    }
    ISO20022.Camt053001.NameAndAddress18 *-- ISO20022.Camt053001.PostalAddress27
    class ISO20022.Camt053001.NamePrefix2Code {
        MIKS = 
        MIST = 
        MISS = 
        MADM = 
        DOCT = 
    }
    class ISO20022.Camt053001.NumberAndSumOfTransactions1 {
        + Sum  : Decimal
        + NbOfNtries  : String
    }
    class ISO20022.Camt053001.NumberAndSumOfTransactions4 {
        + TtlNetNtry  : ISO20022.Camt053001.AmountAndDirection35
        + Sum  : Decimal
        + NbOfNtries  : String
    }
    ISO20022.Camt053001.NumberAndSumOfTransactions4 *-- ISO20022.Camt053001.AmountAndDirection35
    class ISO20022.Camt053001.OnLineCapability1Code {
        SMON = 
        ONLN = 
        OFLN = 
    }
    class ISO20022.Camt053001.OrganisationIdentification39 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Camt053001.GenericOrganisationIdentification3~
        + LEI  : String
        + AnyBIC  : String
    }
    ISO20022.Camt053001.OrganisationIdentification39 *-- ISO20022.Camt053001.GenericOrganisationIdentification3
    class ISO20022.Camt053001.OrganisationIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Camt053001.OriginalBusinessQuery1 {
        + CreDtTm  : DateTime
        + MsgNmId  : String
        + MsgId  : String
    }
    class ISO20022.Camt053001.OtherContact1 {
        + Id  : String
        + ChanlTp  : String
    }
    class ISO20022.Camt053001.OtherIdentification1 {
        + Tp  : ISO20022.Camt053001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Camt053001.OtherIdentification1 *-- ISO20022.Camt053001.IdentificationSource3Choice
    class ISO20022.Camt053001.POIComponentType1Code {
        PEDV = 
        SECM = 
        CHIT = 
        MRIT = 
        EMVO = 
        EMVK = 
        SOFT = 
    }
    class ISO20022.Camt053001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Camt053001.Party50Choice {
        + Agt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + Pty  : ISO20022.Camt053001.PartyIdentification272
    }
    ISO20022.Camt053001.Party50Choice *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.Party50Choice *-- ISO20022.Camt053001.PartyIdentification272
    class ISO20022.Camt053001.Party52Choice {
        + PrvtId  : ISO20022.Camt053001.PersonIdentification18
        + OrgId  : ISO20022.Camt053001.OrganisationIdentification39
    }
    ISO20022.Camt053001.Party52Choice *-- ISO20022.Camt053001.PersonIdentification18
    ISO20022.Camt053001.Party52Choice *-- ISO20022.Camt053001.OrganisationIdentification39
    class ISO20022.Camt053001.PartyIdentification272 {
        + CtctDtls  : ISO20022.Camt053001.Contact13
        + CtryOfRes  : String
        + Id  : ISO20022.Camt053001.Party52Choice
        + PstlAdr  : ISO20022.Camt053001.PostalAddress27
        + Nm  : String
    }
    ISO20022.Camt053001.PartyIdentification272 *-- ISO20022.Camt053001.Contact13
    ISO20022.Camt053001.PartyIdentification272 *-- ISO20022.Camt053001.Party52Choice
    ISO20022.Camt053001.PartyIdentification272 *-- ISO20022.Camt053001.PostalAddress27
    class ISO20022.Camt053001.PartyType3Code {
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Camt053001.PartyType4Code {
        TAXH = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
    }
    class ISO20022.Camt053001.PaymentCard4 {
        + AddtlCardData  : String
        + CardBrnd  : ISO20022.Camt053001.GenericIdentification1
        + CardCtryCd  : String
        + PlainCardData  : ISO20022.Camt053001.PlainCardData1
    }
    ISO20022.Camt053001.PaymentCard4 *-- ISO20022.Camt053001.GenericIdentification1
    ISO20022.Camt053001.PaymentCard4 *-- ISO20022.Camt053001.PlainCardData1
    class ISO20022.Camt053001.PaymentContext3 {
        + AuthntcnMtd  : ISO20022.Camt053001.CardholderAuthentication2
        + FllbckInd  : String
        + CardDataNtryMd  : String
        + AttndntLang  : String
        + AttndntMsgCpbl  : String
        + TxChanl  : String
        + TxEnvt  : String
        + AttndncCntxt  : String
        + OnLineCntxt  : String
        + CrdhldrPres  : String
        + CardPres  : String
    }
    ISO20022.Camt053001.PaymentContext3 *-- ISO20022.Camt053001.CardholderAuthentication2
    class ISO20022.Camt053001.PaymentReturnReason8 {
        + AddtlInf  : global::System.Collections.Generic.List~String~
        + Rsn  : ISO20022.Camt053001.ReturnReason5Choice
        + Orgtr  : ISO20022.Camt053001.PartyIdentification272
        + OrgnlBkTxCd  : ISO20022.Camt053001.BankTransactionCodeStructure4
    }
    ISO20022.Camt053001.PaymentReturnReason8 *-- ISO20022.Camt053001.ReturnReason5Choice
    ISO20022.Camt053001.PaymentReturnReason8 *-- ISO20022.Camt053001.PartyIdentification272
    ISO20022.Camt053001.PaymentReturnReason8 *-- ISO20022.Camt053001.BankTransactionCodeStructure4
    class ISO20022.Camt053001.PaymentTypeInformation27 {
        + CtgyPurp  : ISO20022.Camt053001.CategoryPurpose1Choice
        + SeqTp  : String
        + LclInstrm  : ISO20022.Camt053001.LocalInstrument2Choice
        + SvcLvl  : global::System.Collections.Generic.List~ISO20022.Camt053001.ServiceLevel8Choice~
        + ClrChanl  : String
        + InstrPrty  : String
    }
    ISO20022.Camt053001.PaymentTypeInformation27 *-- ISO20022.Camt053001.CategoryPurpose1Choice
    ISO20022.Camt053001.PaymentTypeInformation27 *-- ISO20022.Camt053001.LocalInstrument2Choice
    ISO20022.Camt053001.PaymentTypeInformation27 *-- ISO20022.Camt053001.ServiceLevel8Choice
    class ISO20022.Camt053001.PersonIdentification18 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Camt053001.GenericPersonIdentification2~
        + DtAndPlcOfBirth  : ISO20022.Camt053001.DateAndPlaceOfBirth1
    }
    ISO20022.Camt053001.PersonIdentification18 *-- ISO20022.Camt053001.GenericPersonIdentification2
    ISO20022.Camt053001.PersonIdentification18 *-- ISO20022.Camt053001.DateAndPlaceOfBirth1
    class ISO20022.Camt053001.PersonIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.PlainCardData1 {
        + CardSctyCd  : ISO20022.Camt053001.CardSecurityInformation1
        + TrckData  : global::System.Collections.Generic.List~ISO20022.Camt053001.TrackData1~
        + SvcCd  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PAN  : String
    }
    ISO20022.Camt053001.PlainCardData1 *-- ISO20022.Camt053001.CardSecurityInformation1
    ISO20022.Camt053001.PlainCardData1 *-- ISO20022.Camt053001.TrackData1
    class ISO20022.Camt053001.PointOfInteraction1 {
        + Cmpnt  : global::System.Collections.Generic.List~ISO20022.Camt053001.PointOfInteractionComponent1~
        + Cpblties  : ISO20022.Camt053001.PointOfInteractionCapabilities1
        + GrpId  : String
        + SysNm  : String
        + Id  : ISO20022.Camt053001.GenericIdentification32
    }
    ISO20022.Camt053001.PointOfInteraction1 *-- ISO20022.Camt053001.PointOfInteractionComponent1
    ISO20022.Camt053001.PointOfInteraction1 *-- ISO20022.Camt053001.PointOfInteractionCapabilities1
    ISO20022.Camt053001.PointOfInteraction1 *-- ISO20022.Camt053001.GenericIdentification32
    class ISO20022.Camt053001.PointOfInteractionCapabilities1 {
        + PrtLineWidth  : String
        + DispCpblties  : global::System.Collections.Generic.List~ISO20022.Camt053001.DisplayCapabilities1~
        + OnLineCpblties  : String
        + CrdhldrVrfctnCpblties  : global::System.Collections.Generic.List~String~
        + CardRdngCpblties  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Camt053001.PointOfInteractionCapabilities1 *-- ISO20022.Camt053001.DisplayCapabilities1
    class ISO20022.Camt053001.PointOfInteractionComponent1 {
        + ApprvlNb  : global::System.Collections.Generic.List~String~
        + SrlNb  : String
        + VrsnNb  : String
        + Mdl  : String
        + ManfctrId  : String
        + POICmpntTp  : String
    }
    class ISO20022.Camt053001.PostalAddress27 {
        + AdrLine  : global::System.Collections.Generic.List~String~
        + Ctry  : String
        + CtrySubDvsn  : String
        + DstrctNm  : String
        + TwnLctnNm  : String
        + TwnNm  : String
        + PstCd  : String
        + Room  : String
        + PstBx  : String
        + UnitNb  : String
        + Flr  : String
        + BldgNm  : String
        + BldgNb  : String
        + StrtNm  : String
        + SubDept  : String
        + Dept  : String
        + CareOf  : String
        + AdrTp  : ISO20022.Camt053001.AddressType3Choice
    }
    ISO20022.Camt053001.PostalAddress27 *-- ISO20022.Camt053001.AddressType3Choice
    class ISO20022.Camt053001.PreferredContactMethod2Code {
        PHON = 
        ONLI = 
        CELL = 
        LETT = 
        FAXX = 
        MAIL = 
    }
    class ISO20022.Camt053001.Price7 {
        + Val  : ISO20022.Camt053001.PriceRateOrAmount3Choice
        + Tp  : ISO20022.Camt053001.YieldedOrValueType1Choice
    }
    ISO20022.Camt053001.Price7 *-- ISO20022.Camt053001.PriceRateOrAmount3Choice
    ISO20022.Camt053001.Price7 *-- ISO20022.Camt053001.YieldedOrValueType1Choice
    class ISO20022.Camt053001.PriceRateOrAmount3Choice {
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Camt053001.PriceRateOrAmount3Choice *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Camt053001.PriceValueType1Code {
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Camt053001.Priority2Code {
        NORM = 
        HIGH = 
    }
    class ISO20022.Camt053001.Product2 {
        + AddtlPdctInf  : String
        + TaxTp  : String
        + PdctAmt  : Decimal
        + UnitPric  : Decimal
        + PdctQty  : Decimal
        + UnitOfMeasr  : String
        + PdctCd  : String
    }
    class ISO20022.Camt053001.ProprietaryAgent5 {
        + Agt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + Tp  : String
    }
    ISO20022.Camt053001.ProprietaryAgent5 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    class ISO20022.Camt053001.ProprietaryBankTransactionCodeStructure1 {
        + Issr  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.ProprietaryDate3 {
        + Dt  : ISO20022.Camt053001.DateAndDateTime2Choice
        + Tp  : String
    }
    ISO20022.Camt053001.ProprietaryDate3 *-- ISO20022.Camt053001.DateAndDateTime2Choice
    class ISO20022.Camt053001.ProprietaryParty6 {
        + Pty  : ISO20022.Camt053001.Party50Choice
        + Tp  : String
    }
    ISO20022.Camt053001.ProprietaryParty6 *-- ISO20022.Camt053001.Party50Choice
    class ISO20022.Camt053001.ProprietaryPrice2 {
        + Pric  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Tp  : String
    }
    ISO20022.Camt053001.ProprietaryPrice2 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.ProprietaryQuantity1 {
        + Qty  : String
        + Tp  : String
    }
    class ISO20022.Camt053001.ProprietaryReference1 {
        + Ref  : String
        + Tp  : String
    }
    class ISO20022.Camt053001.ProxyAccountIdentification1 {
        + Id  : String
        + Tp  : ISO20022.Camt053001.ProxyAccountType1Choice
    }
    ISO20022.Camt053001.ProxyAccountIdentification1 *-- ISO20022.Camt053001.ProxyAccountType1Choice
    class ISO20022.Camt053001.ProxyAccountType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.Purpose2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.Rate4 {
        + VldtyRg  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmountRange2
        + Tp  : ISO20022.Camt053001.RateType4Choice
    }
    ISO20022.Camt053001.Rate4 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmountRange2
    ISO20022.Camt053001.Rate4 *-- ISO20022.Camt053001.RateType4Choice
    class ISO20022.Camt053001.RateType4Choice {
        + Othr  : String
        + Pctg  : Decimal
    }
    class ISO20022.Camt053001.References74Choice {
        + OthrTxId  : String
        + TradId  : String
        + CmonId  : String
        + PoolId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + IntraBalMvmntId  : String
        + IntraPosMvmntId  : String
        + SctiesSttlmTxId  : String
    }
    class ISO20022.Camt053001.ReferredDocumentInformation8 {
        + LineDtls  : global::System.Collections.Generic.List~ISO20022.Camt053001.DocumentLineInformation2~
        + RltdDt  : ISO20022.Camt053001.DateAndType1
        + Nb  : String
        + Tp  : ISO20022.Camt053001.DocumentType1
    }
    ISO20022.Camt053001.ReferredDocumentInformation8 *-- ISO20022.Camt053001.DocumentLineInformation2
    ISO20022.Camt053001.ReferredDocumentInformation8 *-- ISO20022.Camt053001.DateAndType1
    ISO20022.Camt053001.ReferredDocumentInformation8 *-- ISO20022.Camt053001.DocumentType1
    class ISO20022.Camt053001.RemittanceAmount4 {
        + AdjstmntAmtAndRsn  : global::System.Collections.Generic.List~ISO20022.Camt053001.DocumentAdjustment1~
        + RmtAmtAndTp  : global::System.Collections.Generic.List~ISO20022.Camt053001.DocumentAmount1~
    }
    ISO20022.Camt053001.RemittanceAmount4 *-- ISO20022.Camt053001.DocumentAdjustment1
    ISO20022.Camt053001.RemittanceAmount4 *-- ISO20022.Camt053001.DocumentAmount1
    class ISO20022.Camt053001.RemittanceInformation22 {
        + Strd  : global::System.Collections.Generic.List~ISO20022.Camt053001.StructuredRemittanceInformation18~
        + Ustrd  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Camt053001.RemittanceInformation22 *-- ISO20022.Camt053001.StructuredRemittanceInformation18
    class ISO20022.Camt053001.RemittanceLocation8 {
        + RmtLctnDtls  : global::System.Collections.Generic.List~ISO20022.Camt053001.RemittanceLocationData2~
        + RmtId  : String
    }
    ISO20022.Camt053001.RemittanceLocation8 *-- ISO20022.Camt053001.RemittanceLocationData2
    class ISO20022.Camt053001.RemittanceLocationData2 {
        + PstlAdr  : ISO20022.Camt053001.NameAndAddress18
        + ElctrncAdr  : String
        + Mtd  : String
    }
    ISO20022.Camt053001.RemittanceLocationData2 *-- ISO20022.Camt053001.NameAndAddress18
    class ISO20022.Camt053001.RemittanceLocationMethod2Code {
        SMSM = 
        POST = 
        EMAL = 
        URID = 
        EDIC = 
        FAXI = 
    }
    class ISO20022.Camt053001.ReportEntry15 {
        + AddtlNtryInf  : String
        + NtryDtls  : global::System.Collections.Generic.List~ISO20022.Camt053001.EntryDetails14~
        + CardTx  : ISO20022.Camt053001.CardEntry5
        + Intrst  : ISO20022.Camt053001.TransactionInterest4
        + TechInptChanl  : ISO20022.Camt053001.TechnicalInputChannel1Choice
        + Chrgs  : ISO20022.Camt053001.Charges15
        + AmtDtls  : ISO20022.Camt053001.AmountAndCurrencyExchange4
        + AddtlInfInd  : ISO20022.Camt053001.MessageIdentification2
        + ComssnWvrInd  : String
        + BkTxCd  : ISO20022.Camt053001.BankTransactionCodeStructure4
        + Avlbty  : global::System.Collections.Generic.List~ISO20022.Camt053001.CashAvailability1~
        + AcctSvcrRef  : String
        + ValDt  : ISO20022.Camt053001.DateAndDateTime2Choice
        + BookgDt  : ISO20022.Camt053001.DateAndDateTime2Choice
        + Sts  : ISO20022.Camt053001.EntryStatus1Choice
        + RvslInd  : String
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + NtryRef  : String
    }
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.EntryDetails14
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.CardEntry5
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.TransactionInterest4
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.TechnicalInputChannel1Choice
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.Charges15
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.AmountAndCurrencyExchange4
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.MessageIdentification2
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.BankTransactionCodeStructure4
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.CashAvailability1
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.DateAndDateTime2Choice
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.DateAndDateTime2Choice
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.EntryStatus1Choice
    ISO20022.Camt053001.ReportEntry15 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.ReportingSource1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.ReturnReason5Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Camt053001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Camt053001.SecuritiesAccount19 *-- ISO20022.Camt053001.GenericIdentification30
    class ISO20022.Camt053001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Camt053001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Camt053001.SecurityIdentification19 *-- ISO20022.Camt053001.OtherIdentification1
    class ISO20022.Camt053001.SequenceRange1 {
        + ToSeq  : String
        + FrSeq  : String
    }
    class ISO20022.Camt053001.SequenceRange1Choice {
        + NEQSeq  : global::System.Collections.Generic.List~String~
        + EQSeq  : global::System.Collections.Generic.List~String~
        + FrToSeq  : global::System.Collections.Generic.List~ISO20022.Camt053001.SequenceRange1~
        + ToSeq  : String
        + FrSeq  : String
    }
    ISO20022.Camt053001.SequenceRange1Choice *-- ISO20022.Camt053001.SequenceRange1
    class ISO20022.Camt053001.SequenceType3Code {
        RPRE = 
        OOFF = 
        FNAL = 
        RCUR = 
        FRST = 
    }
    class ISO20022.Camt053001.ServiceLevel8Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.StructuredRemittanceInformation18 {
        + AddtlRmtInf  : global::System.Collections.Generic.List~String~
        + GrnshmtRmt  : ISO20022.Camt053001.Garnishment4
        + TaxRmt  : ISO20022.Camt053001.TaxData1
        + Invcee  : ISO20022.Camt053001.PartyIdentification272
        + Invcr  : ISO20022.Camt053001.PartyIdentification272
        + CdtrRefInf  : ISO20022.Camt053001.CreditorReferenceInformation3
        + RfrdDocAmt  : ISO20022.Camt053001.RemittanceAmount4
        + RfrdDocInf  : global::System.Collections.Generic.List~ISO20022.Camt053001.ReferredDocumentInformation8~
    }
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.Garnishment4
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.TaxData1
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.PartyIdentification272
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.PartyIdentification272
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.CreditorReferenceInformation3
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.RemittanceAmount4
    ISO20022.Camt053001.StructuredRemittanceInformation18 *-- ISO20022.Camt053001.ReferredDocumentInformation8
    class ISO20022.Camt053001.SupplementaryData1 {
        + Envlp  : ISO20022.Camt053001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Camt053001.SupplementaryData1 *-- ISO20022.Camt053001.SupplementaryDataEnvelope1
    class ISO20022.Camt053001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Camt053001.TaxAmount3 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Camt053001.TaxRecordDetails3~
        + TtlAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + TaxblBaseAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Rate  : Decimal
    }
    ISO20022.Camt053001.TaxAmount3 *-- ISO20022.Camt053001.TaxRecordDetails3
    ISO20022.Camt053001.TaxAmount3 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.TaxAmount3 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.TaxAuthorisation1 {
        + Nm  : String
        + Titl  : String
    }
    class ISO20022.Camt053001.TaxCharges2 {
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Rate  : Decimal
        + Id  : String
    }
    ISO20022.Camt053001.TaxCharges2 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.TaxData1 {
        + Rcrd  : global::System.Collections.Generic.List~ISO20022.Camt053001.TaxRecord3~
        + SeqNb  : Decimal
        + Dt  : DateTime
        + TtlTaxAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + TtlTaxblBaseAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Mtd  : String
        + RefNb  : String
        + AdmstnZone  : String
        + UltmtDbtr  : ISO20022.Camt053001.TaxParty2
        + Dbtr  : ISO20022.Camt053001.TaxParty2
        + Cdtr  : ISO20022.Camt053001.TaxParty1
    }
    ISO20022.Camt053001.TaxData1 *-- ISO20022.Camt053001.TaxRecord3
    ISO20022.Camt053001.TaxData1 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.TaxData1 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.TaxData1 *-- ISO20022.Camt053001.TaxParty2
    ISO20022.Camt053001.TaxData1 *-- ISO20022.Camt053001.TaxParty2
    ISO20022.Camt053001.TaxData1 *-- ISO20022.Camt053001.TaxParty1
    class ISO20022.Camt053001.TaxParty1 {
        + TaxTp  : String
        + RegnId  : String
        + TaxId  : String
    }
    class ISO20022.Camt053001.TaxParty2 {
        + Authstn  : ISO20022.Camt053001.TaxAuthorisation1
        + TaxTp  : String
        + RegnId  : String
        + TaxId  : String
    }
    ISO20022.Camt053001.TaxParty2 *-- ISO20022.Camt053001.TaxAuthorisation1
    class ISO20022.Camt053001.TaxPeriod3 {
        + FrToDt  : ISO20022.Camt053001.DatePeriod2
        + Tp  : String
        + Yr  : Int32
    }
    ISO20022.Camt053001.TaxPeriod3 *-- ISO20022.Camt053001.DatePeriod2
    class ISO20022.Camt053001.TaxRecord3 {
        + AddtlInf  : String
        + TaxAmt  : ISO20022.Camt053001.TaxAmount3
        + Prd  : ISO20022.Camt053001.TaxPeriod3
        + FrmsCd  : String
        + CertId  : String
        + DbtrSts  : String
        + CtgyDtls  : String
        + Ctgy  : String
        + Tp  : String
    }
    ISO20022.Camt053001.TaxRecord3 *-- ISO20022.Camt053001.TaxAmount3
    ISO20022.Camt053001.TaxRecord3 *-- ISO20022.Camt053001.TaxPeriod3
    class ISO20022.Camt053001.TaxRecordDetails3 {
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
        + Prd  : ISO20022.Camt053001.TaxPeriod3
    }
    ISO20022.Camt053001.TaxRecordDetails3 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Camt053001.TaxRecordDetails3 *-- ISO20022.Camt053001.TaxPeriod3
    class ISO20022.Camt053001.TaxRecordPeriod1Code {
        HLF2 = 
        HLF1 = 
        QTR4 = 
        QTR3 = 
        QTR2 = 
        QTR1 = 
        MM12 = 
        MM11 = 
        MM10 = 
        MM09 = 
        MM08 = 
        MM07 = 
        MM06 = 
        MM05 = 
        MM04 = 
        MM03 = 
        MM02 = 
        MM01 = 
    }
    class ISO20022.Camt053001.TechnicalInputChannel1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt053001.TotalTransactions6 {
        + TtlNtriesPerBkTxCd  : global::System.Collections.Generic.List~ISO20022.Camt053001.TotalsPerBankTransactionCode5~
        + TtlDbtNtries  : ISO20022.Camt053001.NumberAndSumOfTransactions1
        + TtlCdtNtries  : ISO20022.Camt053001.NumberAndSumOfTransactions1
        + TtlNtries  : ISO20022.Camt053001.NumberAndSumOfTransactions4
    }
    ISO20022.Camt053001.TotalTransactions6 *-- ISO20022.Camt053001.TotalsPerBankTransactionCode5
    ISO20022.Camt053001.TotalTransactions6 *-- ISO20022.Camt053001.NumberAndSumOfTransactions1
    ISO20022.Camt053001.TotalTransactions6 *-- ISO20022.Camt053001.NumberAndSumOfTransactions1
    ISO20022.Camt053001.TotalTransactions6 *-- ISO20022.Camt053001.NumberAndSumOfTransactions4
    class ISO20022.Camt053001.TotalsPerBankTransactionCode5 {
        + Dt  : ISO20022.Camt053001.DateAndDateTime2Choice
        + Avlbty  : global::System.Collections.Generic.List~ISO20022.Camt053001.CashAvailability1~
        + BkTxCd  : ISO20022.Camt053001.BankTransactionCodeStructure4
        + FcstInd  : String
        + DbtNtries  : ISO20022.Camt053001.NumberAndSumOfTransactions1
        + CdtNtries  : ISO20022.Camt053001.NumberAndSumOfTransactions1
        + TtlNetNtry  : ISO20022.Camt053001.AmountAndDirection35
        + Sum  : Decimal
        + NbOfNtries  : String
    }
    ISO20022.Camt053001.TotalsPerBankTransactionCode5 *-- ISO20022.Camt053001.DateAndDateTime2Choice
    ISO20022.Camt053001.TotalsPerBankTransactionCode5 *-- ISO20022.Camt053001.CashAvailability1
    ISO20022.Camt053001.TotalsPerBankTransactionCode5 *-- ISO20022.Camt053001.BankTransactionCodeStructure4
    ISO20022.Camt053001.TotalsPerBankTransactionCode5 *-- ISO20022.Camt053001.NumberAndSumOfTransactions1
    ISO20022.Camt053001.TotalsPerBankTransactionCode5 *-- ISO20022.Camt053001.NumberAndSumOfTransactions1
    ISO20022.Camt053001.TotalsPerBankTransactionCode5 *-- ISO20022.Camt053001.AmountAndDirection35
    class ISO20022.Camt053001.TrackData1 {
        + TrckVal  : String
        + TrckNb  : String
    }
    class ISO20022.Camt053001.TransactionAgents6 {
        + Prtry  : global::System.Collections.Generic.List~ISO20022.Camt053001.ProprietaryAgent5~
        + SttlmPlc  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + IssgAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + DlvrgAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + RcvgAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + IntrmyAgt3  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + IntrmyAgt2  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + IntrmyAgt1  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + CdtrAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + DbtrAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + InstdAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    }
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.ProprietaryAgent5
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt053001.TransactionAgents6 *-- ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8
    class ISO20022.Camt053001.TransactionAllocation1 {
        + RltdRefs  : global::System.Collections.Generic.List~ISO20022.Camt053001.References74Choice~
        + Ref  : String
        + Purp  : ISO20022.Camt053001.Purpose2Choice
        + Acct  : ISO20022.Camt053001.CashAccount40
        + CdtDbtInd  : String
        + Amt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.TransactionAllocation1 *-- ISO20022.Camt053001.References74Choice
    ISO20022.Camt053001.TransactionAllocation1 *-- ISO20022.Camt053001.Purpose2Choice
    ISO20022.Camt053001.TransactionAllocation1 *-- ISO20022.Camt053001.CashAccount40
    ISO20022.Camt053001.TransactionAllocation1 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.TransactionChannel1Code {
        TVPY = 
        ECOM = 
        TLPH = 
        MAIL = 
    }
    class ISO20022.Camt053001.TransactionDates3 {
        + Prtry  : global::System.Collections.Generic.List~ISO20022.Camt053001.ProprietaryDate3~
        + TxDtTm  : DateTime
        + EndDt  : DateTime
        + StartDt  : DateTime
        + IntrBkSttlmDt  : DateTime
        + TradDt  : DateTime
        + TradActvtyCtrctlSttlmDt  : DateTime
        + AccptncDtTm  : DateTime
    }
    ISO20022.Camt053001.TransactionDates3 *-- ISO20022.Camt053001.ProprietaryDate3
    class ISO20022.Camt053001.TransactionEnvironment1Code {
        PUBL = 
        PRIV = 
        MERC = 
    }
    class ISO20022.Camt053001.TransactionIdentifier1 {
        + TxRef  : String
        + TxDtTm  : DateTime
    }
    class ISO20022.Camt053001.TransactionInterest4 {
        + Rcrd  : global::System.Collections.Generic.List~ISO20022.Camt053001.InterestRecord2~
        + TtlIntrstAndTaxAmt  : ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Camt053001.TransactionInterest4 *-- ISO20022.Camt053001.InterestRecord2
    ISO20022.Camt053001.TransactionInterest4 *-- ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Camt053001.TransactionParties12 {
        + Prtry  : global::System.Collections.Generic.List~ISO20022.Camt053001.ProprietaryParty6~
        + TradgPty  : ISO20022.Camt053001.Party50Choice
        + UltmtCdtr  : ISO20022.Camt053001.Party50Choice
        + CdtrAcct  : ISO20022.Camt053001.CashAccount40
        + Cdtr  : ISO20022.Camt053001.Party50Choice
        + UltmtDbtr  : ISO20022.Camt053001.Party50Choice
        + DbtrAcct  : ISO20022.Camt053001.CashAccount40
        + Dbtr  : ISO20022.Camt053001.Party50Choice
        + InitgPty  : ISO20022.Camt053001.Party50Choice
    }
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.ProprietaryParty6
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.Party50Choice
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.Party50Choice
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.CashAccount40
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.Party50Choice
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.Party50Choice
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.CashAccount40
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.Party50Choice
    ISO20022.Camt053001.TransactionParties12 *-- ISO20022.Camt053001.Party50Choice
    class ISO20022.Camt053001.TransactionPrice4Choice {
        + Prtry  : global::System.Collections.Generic.List~ISO20022.Camt053001.ProprietaryPrice2~
        + DealPric  : ISO20022.Camt053001.Price7
    }
    ISO20022.Camt053001.TransactionPrice4Choice *-- ISO20022.Camt053001.ProprietaryPrice2
    ISO20022.Camt053001.TransactionPrice4Choice *-- ISO20022.Camt053001.Price7
    class ISO20022.Camt053001.TransactionQuantities4Choice {
        + Prtry  : ISO20022.Camt053001.ProprietaryQuantity1
        + OrgnlAndCurFaceAmt  : ISO20022.Camt053001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Camt053001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Camt053001.TransactionQuantities4Choice *-- ISO20022.Camt053001.ProprietaryQuantity1
    ISO20022.Camt053001.TransactionQuantities4Choice *-- ISO20022.Camt053001.OriginalAndCurrentQuantities1
    ISO20022.Camt053001.TransactionQuantities4Choice *-- ISO20022.Camt053001.FinancialInstrumentQuantity33Choice
    class ISO20022.Camt053001.TransactionReferences6 {
        + Prtry  : global::System.Collections.Generic.List~ISO20022.Camt053001.ProprietaryReference1~
        + PrcgId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
        + ClrSysRef  : String
        + ChqNb  : String
        + MndtId  : String
        + TxId  : String
        + UETR  : String
        + EndToEndId  : String
        + InstrId  : String
        + PmtInfId  : String
        + AcctSvcrRef  : String
        + MsgId  : String
    }
    ISO20022.Camt053001.TransactionReferences6 *-- ISO20022.Camt053001.ProprietaryReference1
    class ISO20022.Camt053001.UnitOfMeasure1Code {
        ACRE = 
        SQIN = 
        SQFO = 
        SQYA = 
        SQMI = 
        SMIL = 
        SCMT = 
        SMET = 
        ARES = 
        HECT = 
        SQKI = 
        YARD = 
        KMET = 
        MILE = 
        USPI = 
        GBPI = 
        USQA = 
        GBQA = 
        USOU = 
        GBOU = 
        MILI = 
        CELI = 
        LITR = 
        MMET = 
        CMET = 
        METR = 
        PUND = 
        KILO = 
        INCH = 
        GRAM = 
        USGA = 
        GBGA = 
        FOOT = 
        TONS = 
        PIEC = 
    }
    class ISO20022.Camt053001.UserInterface2Code {
        CDSP = 
        MDSP = 
    }
    class ISO20022.Camt053001.YieldedOrValueType1Choice {
        + ValTp  : String
        + Yldd  : String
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

## Value ISO20022.Camt053001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Camt053001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Camt053001.AccountInterest4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|ISO20022.Camt053001.TaxCharges2||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|FrToDt|ISO20022.Camt053001.DateTimePeriod1||XmlElement()||
|+|Rate|global::System.Collections.Generic.List<ISO20022.Camt053001.Rate4>||XmlElement()||
|+|Tp|ISO20022.Camt053001.InterestType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tax),validElement(FrToDt),validList("""Rate""",Rate),validElement(Rate),validElement(Tp))|

---

## Value ISO20022.Camt053001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.AccountStatement14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlStmtInf|String||XmlElement()||
|+|Ntry|global::System.Collections.Generic.List<ISO20022.Camt053001.ReportEntry15>||XmlElement()||
|+|TxsSummry|ISO20022.Camt053001.TotalTransactions6||XmlElement()||
|+|Bal|global::System.Collections.Generic.List<ISO20022.Camt053001.CashBalance8>||XmlElement()||
|+|Intrst|global::System.Collections.Generic.List<ISO20022.Camt053001.AccountInterest4>||XmlElement()||
|+|RltdAcct|ISO20022.Camt053001.CashAccount40||XmlElement()||
|+|Acct|ISO20022.Camt053001.CashAccount43||XmlElement()||
|+|RptgSrc|ISO20022.Camt053001.ReportingSource1Choice||XmlElement()||
|+|CpyDplctInd|String||XmlElement()||
|+|FrToDt|ISO20022.Camt053001.DateTimePeriod1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|LglSeqNb|Decimal||XmlElement()||
|+|RptgSeq|ISO20022.Camt053001.SequenceRange1Choice||XmlElement()||
|+|ElctrncSeqNb|Decimal||XmlElement()||
|+|StmtPgntn|ISO20022.Camt053001.Pagination1||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Ntry""",Ntry),validElement(Ntry),validElement(TxsSummry),validRequired("""Bal""",Bal),validList("""Bal""",Bal),validElement(Bal),validList("""Intrst""",Intrst),validElement(Intrst),validElement(RltdAcct),validElement(Acct),validElement(RptgSrc),validElement(FrToDt),validElement(RptgSeq),validElement(StmtPgntn))|

---

## Value ISO20022.Camt053001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Camt053001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmountRange2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Amt))|

---

## Enum ISO20022.Camt053001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Camt053001.AddressType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.AmountAndCurrencyExchange4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryAmt|global::System.Collections.Generic.List<ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6>||XmlElement()||
|+|AnncdPstngAmt|ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5||XmlElement()||
|+|CntrValAmt|ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5||XmlElement()||
|+|TxAmt|ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5||XmlElement()||
|+|InstdAmt|ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryAmt""",PrtryAmt),validElement(PrtryAmt),validElement(AnncdPstngAmt),validElement(CntrValAmt),validElement(TxAmt),validElement(InstdAmt))|

---

## Value ISO20022.Camt053001.AmountAndCurrencyExchangeDetails5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyXchg|ISO20022.Camt053001.CurrencyExchange24||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CcyXchg),validElement(Amt))|

---

## Value ISO20022.Camt053001.AmountAndCurrencyExchangeDetails6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyXchg|ISO20022.Camt053001.CurrencyExchange24||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CcyXchg),validElement(Amt))|

---

## Value ISO20022.Camt053001.AmountAndDirection35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.AmountRangeBoundary1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Incl|String||XmlElement()||
|+|BdryAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Camt053001.AttendanceContext1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UATT|Int32||XmlEnum("""UATT""")||
||SATT|Int32||XmlEnum("""SATT""")||
||ATTD|Int32||XmlEnum("""ATTD""")||

---

## Enum ISO20022.Camt053001.AuthenticationEntity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MERC|Int32||XmlEnum("""MERC""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ICCD|Int32||XmlEnum("""ICCD""")||

---

## Enum ISO20022.Camt053001.AuthenticationMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCNL|Int32||XmlEnum("""SCNL""")||
||SNCT|Int32||XmlEnum("""SNCT""")||
||SCRT|Int32||XmlEnum("""SCRT""")||
||MERC|Int32||XmlEnum("""MERC""")||
||MANU|Int32||XmlEnum("""MANU""")||
||PPSG|Int32||XmlEnum("""PPSG""")||
||CPSG|Int32||XmlEnum("""CPSG""")||
||FPIN|Int32||XmlEnum("""FPIN""")||
||NPIN|Int32||XmlEnum("""NPIN""")||
||BYPS|Int32||XmlEnum("""BYPS""")||
||UKNW|Int32||XmlEnum("""UKNW""")||

---

## Value ISO20022.Camt053001.BalanceSubType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.BalanceType10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.BalanceType13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubTp|ISO20022.Camt053001.BalanceSubType1Choice||XmlElement()||
|+|CdOrPrtry|ISO20022.Camt053001.BalanceType10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubTp),validElement(CdOrPrtry))|

---

## Entity ISO20022.Camt053001.BankToCustomerStatementV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt053001.SupplementaryData1>||XmlElement()||
|#|Stmt|global::System.Collections.Generic.List<ISO20022.Camt053001.AccountStatement14>||XmlElement()||
|#|GrpHdr|ISO20022.Camt053001.GroupHeader116||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Stmt""",Stmt),validList("""Stmt""",Stmt),validElement(Stmt),validElement(GrpHdr))|

---

## Value ISO20022.Camt053001.BankTransactionCodeStructure4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt053001.ProprietaryBankTransactionCodeStructure1||XmlElement()||
|+|Domn|ISO20022.Camt053001.BankTransactionCodeStructure5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Domn))|

---

## Value ISO20022.Camt053001.BankTransactionCodeStructure5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fmly|ISO20022.Camt053001.BankTransactionCodeStructure6||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Fmly))|

---

## Value ISO20022.Camt053001.BankTransactionCodeStructure6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubFmlyCd|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.BatchInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|TtlAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|PmtInfId|String||XmlElement()||
|+|MsgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlAmt),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15)"""))|

---

## Value ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BrnchId|ISO20022.Camt053001.BranchData5||XmlElement()||
|+|FinInstnId|ISO20022.Camt053001.FinancialInstitutionIdentification23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## Value ISO20022.Camt053001.BranchData5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Camt053001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""))|

---

## Enum ISO20022.Camt053001.CSCManagement1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NCSC|Int32||XmlEnum("""NCSC""")||
||UNRD|Int32||XmlEnum("""UNRD""")||
||BYPS|Int32||XmlEnum("""BYPS""")||
||PRST|Int32||XmlEnum("""PRST""")||

---

## Value ISO20022.Camt053001.CardAggregated2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxDtRg|ISO20022.Camt053001.DateOrDateTimePeriod1Choice||XmlElement()||
|+|SeqNbRg|ISO20022.Camt053001.CardSequenceNumberRange1||XmlElement()||
|+|SaleRcncltnId|String||XmlElement()||
|+|TxCtgy|String||XmlElement()||
|+|AddtlSvc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TxDtRg),validElement(SeqNbRg))|

---

## Enum ISO20022.Camt053001.CardDataReading1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ECTL|Int32||XmlEnum("""ECTL""")||
||CTLS|Int32||XmlEnum("""CTLS""")||
||DFLE|Int32||XmlEnum("""DFLE""")||
||CICC|Int32||XmlEnum("""CICC""")||
||MGST|Int32||XmlEnum("""MGST""")||
||BRCD|Int32||XmlEnum("""BRCD""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||TAGC|Int32||XmlEnum("""TAGC""")||

---

## Value ISO20022.Camt053001.CardEntry5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrePdAcct|ISO20022.Camt053001.CashAccount40||XmlElement()||
|+|AggtdNtry|ISO20022.Camt053001.CardAggregated2||XmlElement()||
|+|POI|ISO20022.Camt053001.PointOfInteraction1||XmlElement()||
|+|Card|ISO20022.Camt053001.PaymentCard4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrePdAcct),validElement(AggtdNtry),validElement(POI),validElement(Card))|

---

## Value ISO20022.Camt053001.CardIndividualTransaction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VldtnSeqNb|String||XmlElement()||
|+|VldtnDt|DateTime||XmlElement()||
|+|Pdct|ISO20022.Camt053001.Product2||XmlElement()||
|+|TxId|ISO20022.Camt053001.TransactionIdentifier1||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RePresntmntRsn|String||XmlElement()||
|+|SaleRefNb|String||XmlElement()||
|+|SaleRcncltnId|String||XmlElement()||
|+|TxCtgy|String||XmlElement()||
|+|AddtlSvc|String||XmlElement()||
|+|PmtCntxt|ISO20022.Camt053001.PaymentContext3||XmlElement()||
|+|ICCRltdData|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pdct),validElement(TxId),validElement(PmtCntxt))|

---

## Enum ISO20022.Camt053001.CardPaymentServiceType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VCAU|Int32||XmlEnum("""VCAU""")||
||UNAF|Int32||XmlEnum("""UNAF""")||
||SOAF|Int32||XmlEnum("""SOAF""")||
||RECP|Int32||XmlEnum("""RECP""")||
||PUCO|Int32||XmlEnum("""PUCO""")||
||NRES|Int32||XmlEnum("""NRES""")||
||LOYT|Int32||XmlEnum("""LOYT""")||
||INSP|Int32||XmlEnum("""INSP""")||
||GRTT|Int32||XmlEnum("""GRTT""")||
||DCCV|Int32||XmlEnum("""DCCV""")||
||AGGR|Int32||XmlEnum("""AGGR""")||

---

## Value ISO20022.Camt053001.CardSecurityInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CSCVal|String||XmlElement()||
|+|CSCMgmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CSCVal""",CSCVal,"""[0-9]{3,4)"""))|

---

## Value ISO20022.Camt053001.CardSequenceNumberRange1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastTx|String||XmlElement()||
|+|FrstTx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.CardTransaction18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrePdAcct|ISO20022.Camt053001.CashAccount40||XmlElement()||
|+|Tx|ISO20022.Camt053001.CardTransaction3Choice||XmlElement()||
|+|POI|ISO20022.Camt053001.PointOfInteraction1||XmlElement()||
|+|Card|ISO20022.Camt053001.PaymentCard4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrePdAcct),validElement(Tx),validElement(POI),validElement(Card))|

---

## Value ISO20022.Camt053001.CardTransaction3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indv|ISO20022.Camt053001.CardIndividualTransaction2||XmlElement()||
|+|Aggtd|ISO20022.Camt053001.CardAggregated2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indv),validElement(Aggtd),validChoice(Indv,Aggtd))|

---

## Value ISO20022.Camt053001.CardholderAuthentication2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnNtty|String||XmlElement()||
|+|AuthntcnMtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Camt053001.CardholderVerificationCapability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCEC|Int32||XmlEnum("""SCEC""")||
||CHDT|Int32||XmlEnum("""CHDT""")||
||PKIS|Int32||XmlEnum("""PKIS""")||
||APKI|Int32||XmlEnum("""APKI""")||
||FBIG|Int32||XmlEnum("""FBIG""")||
||MNVR|Int32||XmlEnum("""MNVR""")||
||FBIO|Int32||XmlEnum("""FBIO""")||
||FDSG|Int32||XmlEnum("""FDSG""")||
||FEPN|Int32||XmlEnum("""FEPN""")||
||FCPN|Int32||XmlEnum("""FCPN""")||
||NPIN|Int32||XmlEnum("""NPIN""")||
||MNSG|Int32||XmlEnum("""MNSG""")||

---

## Value ISO20022.Camt053001.CashAccount40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prxy|ISO20022.Camt053001.ProxyAccountIdentification1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.CashAccountType2Choice||XmlElement()||
|+|Id|ISO20022.Camt053001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Camt053001.CashAccount43


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Svcr|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|Ownr|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|Prxy|ISO20022.Camt053001.ProxyAccountIdentification1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.CashAccountType2Choice||XmlElement()||
|+|Id|ISO20022.Camt053001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Svcr),validElement(Ownr),validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Camt053001.CashAccountType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.CashAvailability1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Dt|ISO20022.Camt053001.CashAvailabilityDate1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Dt))|

---

## Value ISO20022.Camt053001.CashAvailabilityDate1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActlDt|DateTime||XmlElement()||
|+|NbOfDays|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NbOfDays""",NbOfDays,"""[\+]{0,1)[0-9]{1,15)"""),validChoice(ActlDt,NbOfDays))|

---

## Value ISO20022.Camt053001.CashBalance8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Avlbty|global::System.Collections.Generic.List<ISO20022.Camt053001.CashAvailability1>||XmlElement()||
|+|Dt|ISO20022.Camt053001.DateAndDateTime2Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtLine|global::System.Collections.Generic.List<ISO20022.Camt053001.CreditLine3>||XmlElement()||
|+|Tp|ISO20022.Camt053001.BalanceType13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Avlbty""",Avlbty),validElement(Avlbty),validElement(Dt),validElement(Amt),validList("""CdtLine""",CdtLine),validElement(CdtLine),validElement(Tp))|

---

## Value ISO20022.Camt053001.CashDeposit1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Camt053001.ActiveCurrencyAndAmount||XmlElement()||
|+|NbOfNotes|String||XmlElement()||
|+|NoteDnmtn|ISO20022.Camt053001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validPattern("""NbOfNotes""",NbOfNotes,"""[0-9]{1,15)"""),validElement(NoteDnmtn))|

---

## Value ISO20022.Camt053001.CategoryPurpose1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Camt053001.ChargeBearerType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SLEV|Int32||XmlEnum("""SLEV""")||
||SHAR|Int32||XmlEnum("""SHAR""")||
||CRED|Int32||XmlEnum("""CRED""")||
||DEBT|Int32||XmlEnum("""DEBT""")||

---

## Value ISO20022.Camt053001.ChargeType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt053001.GenericIdentification3||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.Charges15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rcrd|global::System.Collections.Generic.List<ISO20022.Camt053001.ChargesRecord8>||XmlElement()||
|+|TtlChrgsAndTaxAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rcrd""",Rcrd),validElement(Rcrd),validElement(TtlChrgsAndTaxAmt))|

---

## Value ISO20022.Camt053001.ChargesRecord8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|ISO20022.Camt053001.TaxCharges2||XmlElement()||
|+|Agt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|Br|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|Tp|ISO20022.Camt053001.ChargeType3Choice||XmlElement()||
|+|ChrgInclInd|String||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tax),validElement(Agt),validElement(Tp),validElement(Amt))|

---

## Enum ISO20022.Camt053001.ClearingChannel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOOK|Int32||XmlEnum("""BOOK""")||
||MPNS|Int32||XmlEnum("""MPNS""")||
||RTNS|Int32||XmlEnum("""RTNS""")||
||RTGS|Int32||XmlEnum("""RTGS""")||

---

## Value ISO20022.Camt053001.ClearingSystemIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.ClearingSystemMemberIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MmbId|String||XmlElement()||
|+|ClrSysId|ISO20022.Camt053001.ClearingSystemIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrSysId))|

---

## Value ISO20022.Camt053001.Contact13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdMtd|String||XmlElement()||
|+|Othr|global::System.Collections.Generic.List<ISO20022.Camt053001.OtherContact1>||XmlElement()||
|+|Dept|String||XmlElement()||
|+|Rspnsblty|String||XmlElement()||
|+|JobTitl|String||XmlElement()||
|+|EmailPurp|String||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|MobNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""MobNb""",MobNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Enum ISO20022.Camt053001.CopyDuplicate1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DUPL|Int32||XmlEnum("""DUPL""")||
||COPY|Int32||XmlEnum("""COPY""")||
||CODU|Int32||XmlEnum("""CODU""")||

---

## Value ISO20022.Camt053001.CorporateAction82


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|EvtTp|ISO20022.Camt053001.CorporateActionEventType104Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp))|

---

## Value ISO20022.Camt053001.CorporateActionEventType104Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt053001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Camt053001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Camt053001.CreditLine3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dt|ISO20022.Camt053001.DateAndDateTime2Choice||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Camt053001.CreditLineType1Choice||XmlElement()||
|+|Incl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Dt),validElement(Amt),validElement(Tp))|

---

## Value ISO20022.Camt053001.CreditLineType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.CreditorReferenceInformation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.CreditorReferenceType3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Camt053001.CreditorReferenceType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.CreditorReferenceType3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|CdOrPrtry|ISO20022.Camt053001.CreditorReferenceType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdOrPrtry))|

---

## Value ISO20022.Camt053001.CurrencyExchange24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XchgRateBase|Decimal||XmlElement()||
|+|QtnDt|DateTime||XmlElement()||
|+|CtrctId|String||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|UnitCcy|String||XmlElement()||
|+|TrgtCcy|String||XmlElement()||
|+|SrcCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3)"""),validPattern("""TrgtCcy""",TrgtCcy,"""[A-Z]{3,3)"""),validPattern("""SrcCcy""",SrcCcy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Camt053001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Camt053001.DateAndPlaceOfBirth1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfBirth|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Camt053001.DateAndType1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dt|DateTime||XmlElement()||
|+|Tp|ISO20022.Camt053001.DateType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Camt053001.DateOrDateTimePeriod1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|ISO20022.Camt053001.DateTimePeriod1||XmlElement()||
|+|Dt|ISO20022.Camt053001.DatePeriod2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtTm),validElement(Dt),validChoice(DtTm,Dt))|

---

## Value ISO20022.Camt053001.DatePeriod2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.DateType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.DisplayCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineWidth|String||XmlElement()||
|+|NbOfLines|String||XmlElement()||
|+|DispTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LineWidth""",LineWidth,"""[0-9]{1,3)"""),validPattern("""NbOfLines""",NbOfLines,"""[0-9]{1,3)"""))|

---

## Type ISO20022.Camt053001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BkToCstmrStmt|ISO20022.Camt053001.BankToCustomerStatementV13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BkToCstmrStmt))|

---

## Value ISO20022.Camt053001.DocumentAdjustment1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Camt053001.DocumentAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Camt053001.DocumentAmountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Tp))|

---

## Value ISO20022.Camt053001.DocumentAmountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.DocumentLineIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltdDt|DateTime||XmlElement()||
|+|Nb|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.DocumentLineType1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Camt053001.DocumentLineInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Camt053001.RemittanceAmount4||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|global::System.Collections.Generic.List<ISO20022.Camt053001.DocumentLineIdentification1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validRequired("""Id""",Id),validList("""Id""",Id),validElement(Id))|

---

## Value ISO20022.Camt053001.DocumentLineType1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|CdOrPrtry|ISO20022.Camt053001.DocumentLineType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdOrPrtry))|

---

## Value ISO20022.Camt053001.DocumentLineType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.DocumentType1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|CdOrPrtry|ISO20022.Camt053001.DocumentType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdOrPrtry))|

---

## Value ISO20022.Camt053001.DocumentType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.EntryDetails14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxDtls|global::System.Collections.Generic.List<ISO20022.Camt053001.EntryTransaction15>||XmlElement()||
|+|Btch|ISO20022.Camt053001.BatchInformation2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TxDtls""",TxDtls),validElement(TxDtls),validElement(Btch))|

---

## Value ISO20022.Camt053001.EntryStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.EntryTransaction15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt053001.SupplementaryData1>||XmlElement()||
|+|AddtlTxInf|String||XmlElement()||
|+|InstrCpy|String||XmlElement()||
|+|CardTx|ISO20022.Camt053001.CardTransaction18||XmlElement()||
|+|CshDpst|global::System.Collections.Generic.List<ISO20022.Camt053001.CashDeposit1>||XmlElement()||
|+|UndrlygAllcn|global::System.Collections.Generic.List<ISO20022.Camt053001.TransactionAllocation1>||XmlElement()||
|+|SfkpgAcct|ISO20022.Camt053001.SecuritiesAccount19||XmlElement()||
|+|RltdCorpActn|ISO20022.Camt053001.CorporateAction82||XmlElement()||
|+|RtrInf|ISO20022.Camt053001.PaymentReturnReason8||XmlElement()||
|+|Tax|ISO20022.Camt053001.TaxData1||XmlElement()||
|+|FinInstrmId|ISO20022.Camt053001.SecurityIdentification19||XmlElement()||
|+|RltdQties|global::System.Collections.Generic.List<ISO20022.Camt053001.TransactionQuantities4Choice>||XmlElement()||
|+|RltdPric|ISO20022.Camt053001.TransactionPrice4Choice||XmlElement()||
|+|RltdDts|ISO20022.Camt053001.TransactionDates3||XmlElement()||
|+|RmtInf|ISO20022.Camt053001.RemittanceInformation22||XmlElement()||
|+|RltdRmtInf|global::System.Collections.Generic.List<ISO20022.Camt053001.RemittanceLocation8>||XmlElement()||
|+|Purp|ISO20022.Camt053001.Purpose2Choice||XmlElement()||
|+|PmtTpInf|ISO20022.Camt053001.PaymentTypeInformation27||XmlElement()||
|+|LclInstrm|ISO20022.Camt053001.LocalInstrument2Choice||XmlElement()||
|+|RltdAgts|ISO20022.Camt053001.TransactionAgents6||XmlElement()||
|+|RltdPties|ISO20022.Camt053001.TransactionParties12||XmlElement()||
|+|Intrst|ISO20022.Camt053001.TransactionInterest4||XmlElement()||
|+|Chrgs|ISO20022.Camt053001.Charges15||XmlElement()||
|+|BkTxCd|ISO20022.Camt053001.BankTransactionCodeStructure4||XmlElement()||
|+|Avlbty|global::System.Collections.Generic.List<ISO20022.Camt053001.CashAvailability1>||XmlElement()||
|+|AmtDtls|ISO20022.Camt053001.AmountAndCurrencyExchange4||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Refs|ISO20022.Camt053001.TransactionReferences6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CardTx),validList("""CshDpst""",CshDpst),validElement(CshDpst),validList("""UndrlygAllcn""",UndrlygAllcn),validElement(UndrlygAllcn),validElement(SfkpgAcct),validElement(RltdCorpActn),validElement(RtrInf),validElement(Tax),validElement(FinInstrmId),validList("""RltdQties""",RltdQties),validElement(RltdQties),validElement(RltdPric),validElement(RltdDts),validElement(RmtInf),validList("""RltdRmtInf""",RltdRmtInf),validListMax("""RltdRmtInf""",RltdRmtInf,10),validElement(RltdRmtInf),validElement(Purp),validElement(PmtTpInf),validElement(LclInstrm),validElement(RltdAgts),validElement(RltdPties),validElement(Intrst),validElement(Chrgs),validElement(BkTxCd),validList("""Avlbty""",Avlbty),validElement(Avlbty),validElement(AmtDtls),validElement(Amt),validElement(Refs))|

---

## Value ISO20022.Camt053001.FinancialIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.FinancialInstitutionIdentification23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Camt053001.GenericFinancialIdentification1||XmlElement()||
|+|PstlAdr|ISO20022.Camt053001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|ClrSysMmbId|ISO20022.Camt053001.ClearingSystemMemberIdentification2||XmlElement()||
|+|BICFI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(PstlAdr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Camt053001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Camt053001.FromToAmountRange1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToAmt|ISO20022.Camt053001.AmountRangeBoundary1||XmlElement()||
|+|FrAmt|ISO20022.Camt053001.AmountRangeBoundary1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ToAmt),validElement(FrAmt))|

---

## Value ISO20022.Camt053001.Garnishment4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MplyeeTermntnInd|String||XmlElement()||
|+|FmlyMdclInsrncInd|String||XmlElement()||
|+|RmtdAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|RefNb|String||XmlElement()||
|+|GrnshmtAdmstr|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|Grnshee|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|Tp|ISO20022.Camt053001.GarnishmentType1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RmtdAmt),validElement(GrnshmtAdmstr),validElement(Grnshee),validElement(Tp))|

---

## Value ISO20022.Camt053001.GarnishmentType1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|CdOrPrtry|ISO20022.Camt053001.GarnishmentType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdOrPrtry))|

---

## Value ISO20022.Camt053001.GarnishmentType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Camt053001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Camt053001.GenericFinancialIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Camt053001.FinancialIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Camt053001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.GenericIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Camt053001.GenericIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.GenericOrganisationIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Camt053001.OrganisationIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Camt053001.GenericPersonIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Camt053001.PersonIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Entity ISO20022.Camt053001.GroupHeader116


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|OrgnlBizQry|ISO20022.Camt053001.OriginalBusinessQuery1||XmlElement()||
|+|MsgPgntn|ISO20022.Camt053001.Pagination1||XmlElement()||
|+|MsgRcpt|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlBizQry),validElement(MsgPgntn),validElement(MsgRcpt))|

---

## Value ISO20022.Camt053001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.ImpliedCurrencyAmountRange1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NEQAmt|Decimal||XmlElement()||
|+|EQAmt|Decimal||XmlElement()||
|+|FrToAmt|ISO20022.Camt053001.FromToAmountRange1||XmlElement()||
|+|ToAmt|ISO20022.Camt053001.AmountRangeBoundary1||XmlElement()||
|+|FrAmt|ISO20022.Camt053001.AmountRangeBoundary1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrToAmt),validElement(ToAmt),validElement(FrAmt),validChoice(NEQAmt,EQAmt,FrToAmt,ToAmt,FrAmt))|

---

## Value ISO20022.Camt053001.InterestRecord2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|ISO20022.Camt053001.TaxCharges2||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|FrToDt|ISO20022.Camt053001.DateTimePeriod1||XmlElement()||
|+|Rate|ISO20022.Camt053001.Rate4||XmlElement()||
|+|Tp|ISO20022.Camt053001.InterestType1Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tax),validElement(FrToDt),validElement(Rate),validElement(Tp),validElement(Amt))|

---

## Value ISO20022.Camt053001.InterestType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Camt053001.InterestType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OVRN|Int32||XmlEnum("""OVRN""")||
||INDY|Int32||XmlEnum("""INDY""")||

---

## Value ISO20022.Camt053001.LocalInstrument2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.MessageIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgId|String||XmlElement()||
|+|MsgNmId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.NameAndAddress18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Camt053001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Camt053001.NamePrefix2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MIKS|Int32||XmlEnum("""MIKS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MADM|Int32||XmlEnum("""MADM""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Camt053001.NumberAndSumOfTransactions1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sum|Decimal||XmlElement()||
|+|NbOfNtries|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NbOfNtries""",NbOfNtries,"""[0-9]{1,15)"""))|

---

## Value ISO20022.Camt053001.NumberAndSumOfTransactions4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlNetNtry|ISO20022.Camt053001.AmountAndDirection35||XmlElement()||
|+|Sum|Decimal||XmlElement()||
|+|NbOfNtries|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlNetNtry),validPattern("""NbOfNtries""",NbOfNtries,"""[0-9]{1,15)"""))|

---

## Enum ISO20022.Camt053001.OnLineCapability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SMON|Int32||XmlEnum("""SMON""")||
||ONLN|Int32||XmlEnum("""ONLN""")||
||OFLN|Int32||XmlEnum("""OFLN""")||

---

## Value ISO20022.Camt053001.OrganisationIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Camt053001.GenericOrganisationIdentification3>||XmlElement()||
|+|LEI|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Camt053001.OrganisationIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.OriginalBusinessQuery1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|MsgNmId|String||XmlElement()||
|+|MsgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.OtherContact1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|ChanlTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Camt053001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Camt053001.POIComponentType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PEDV|Int32||XmlEnum("""PEDV""")||
||SECM|Int32||XmlEnum("""SECM""")||
||CHIT|Int32||XmlEnum("""CHIT""")||
||MRIT|Int32||XmlEnum("""MRIT""")||
||EMVO|Int32||XmlEnum("""EMVO""")||
||EMVK|Int32||XmlEnum("""EMVK""")||
||SOFT|Int32||XmlEnum("""SOFT""")||

---

## Value ISO20022.Camt053001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Camt053001.Party50Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Agt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|Pty|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Agt),validElement(Pty),validChoice(Agt,Pty))|

---

## Value ISO20022.Camt053001.Party52Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrvtId|ISO20022.Camt053001.PersonIdentification18||XmlElement()||
|+|OrgId|ISO20022.Camt053001.OrganisationIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## Value ISO20022.Camt053001.PartyIdentification272


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtctDtls|ISO20022.Camt053001.Contact13||XmlElement()||
|+|CtryOfRes|String||XmlElement()||
|+|Id|ISO20022.Camt053001.Party52Choice||XmlElement()||
|+|PstlAdr|ISO20022.Camt053001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validPattern("""CtryOfRes""",CtryOfRes,"""[A-Z]{2,2)"""),validElement(Id),validElement(PstlAdr))|

---

## Enum ISO20022.Camt053001.PartyType3Code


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

## Enum ISO20022.Camt053001.PartyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAXH|Int32||XmlEnum("""TAXH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Camt053001.PaymentCard4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlCardData|String||XmlElement()||
|+|CardBrnd|ISO20022.Camt053001.GenericIdentification1||XmlElement()||
|+|CardCtryCd|String||XmlElement()||
|+|PlainCardData|ISO20022.Camt053001.PlainCardData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CardBrnd),validPattern("""CardCtryCd""",CardCtryCd,"""[0-9]{3)"""),validElement(PlainCardData))|

---

## Value ISO20022.Camt053001.PaymentContext3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnMtd|ISO20022.Camt053001.CardholderAuthentication2||XmlElement()||
|+|FllbckInd|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
|+|AttndntLang|String||XmlElement()||
|+|AttndntMsgCpbl|String||XmlElement()||
|+|TxChanl|String||XmlElement()||
|+|TxEnvt|String||XmlElement()||
|+|AttndncCntxt|String||XmlElement()||
|+|OnLineCntxt|String||XmlElement()||
|+|CrdhldrPres|String||XmlElement()||
|+|CardPres|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcnMtd),validPattern("""AttndntLang""",AttndntLang,"""[a-z]{2,2)"""))|

---

## Value ISO20022.Camt053001.PaymentReturnReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Rsn|ISO20022.Camt053001.ReturnReason5Choice||XmlElement()||
|+|Orgtr|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|OrgnlBkTxCd|ISO20022.Camt053001.BankTransactionCodeStructure4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn),validElement(Orgtr),validElement(OrgnlBkTxCd))|

---

## Value ISO20022.Camt053001.PaymentTypeInformation27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtgyPurp|ISO20022.Camt053001.CategoryPurpose1Choice||XmlElement()||
|+|SeqTp|String||XmlElement()||
|+|LclInstrm|ISO20022.Camt053001.LocalInstrument2Choice||XmlElement()||
|+|SvcLvl|global::System.Collections.Generic.List<ISO20022.Camt053001.ServiceLevel8Choice>||XmlElement()||
|+|ClrChanl|String||XmlElement()||
|+|InstrPrty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtgyPurp),validElement(LclInstrm),validList("""SvcLvl""",SvcLvl),validElement(SvcLvl))|

---

## Value ISO20022.Camt053001.PersonIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Camt053001.GenericPersonIdentification2>||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Camt053001.DateAndPlaceOfBirth1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validElement(DtAndPlcOfBirth))|

---

## Value ISO20022.Camt053001.PersonIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.PlainCardData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CardSctyCd|ISO20022.Camt053001.CardSecurityInformation1||XmlElement()||
|+|TrckData|global::System.Collections.Generic.List<ISO20022.Camt053001.TrackData1>||XmlElement()||
|+|SvcCd|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CardSctyCd),validList("""TrckData""",TrckData),validElement(TrckData),validPattern("""SvcCd""",SvcCd,"""[0-9]{3)"""),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3)"""),validPattern("""PAN""",PAN,"""[0-9]{8,28)"""))|

---

## Value ISO20022.Camt053001.PointOfInteraction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmpnt|global::System.Collections.Generic.List<ISO20022.Camt053001.PointOfInteractionComponent1>||XmlElement()||
|+|Cpblties|ISO20022.Camt053001.PointOfInteractionCapabilities1||XmlElement()||
|+|GrpId|String||XmlElement()||
|+|SysNm|String||XmlElement()||
|+|Id|ISO20022.Camt053001.GenericIdentification32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmpnt""",Cmpnt),validElement(Cmpnt),validElement(Cpblties),validElement(Id))|

---

## Value ISO20022.Camt053001.PointOfInteractionCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtLineWidth|String||XmlElement()||
|+|DispCpblties|global::System.Collections.Generic.List<ISO20022.Camt053001.DisplayCapabilities1>||XmlElement()||
|+|OnLineCpblties|String||XmlElement()||
|+|CrdhldrVrfctnCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CardRdngCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrtLineWidth""",PrtLineWidth,"""[0-9]{1,3)"""),validList("""DispCpblties""",DispCpblties),validElement(DispCpblties))|

---

## Value ISO20022.Camt053001.PointOfInteractionComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApprvlNb|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|VrsnNb|String||XmlElement()||
|+|Mdl|String||XmlElement()||
|+|ManfctrId|String||XmlElement()||
|+|POICmpntTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.PostalAddress27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|DstrctNm|String||XmlElement()||
|+|TwnLctnNm|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|Room|String||XmlElement()||
|+|PstBx|String||XmlElement()||
|+|UnitNb|String||XmlElement()||
|+|Flr|String||XmlElement()||
|+|BldgNm|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|SubDept|String||XmlElement()||
|+|Dept|String||XmlElement()||
|+|CareOf|String||XmlElement()||
|+|AdrTp|ISO20022.Camt053001.AddressType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AdrLine""",AdrLine,7),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(AdrTp))|

---

## Enum ISO20022.Camt053001.PreferredContactMethod2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHON|Int32||XmlEnum("""PHON""")||
||ONLI|Int32||XmlEnum("""ONLI""")||
||CELL|Int32||XmlEnum("""CELL""")||
||LETT|Int32||XmlEnum("""LETT""")||
||FAXX|Int32||XmlEnum("""FAXX""")||
||MAIL|Int32||XmlEnum("""MAIL""")||

---

## Value ISO20022.Camt053001.Price7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Camt053001.PriceRateOrAmount3Choice||XmlElement()||
|+|Tp|ISO20022.Camt053001.YieldedOrValueType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Camt053001.PriceRateOrAmount3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Enum ISO20022.Camt053001.PriceValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Camt053001.Priority2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORM|Int32||XmlEnum("""NORM""")||
||HIGH|Int32||XmlEnum("""HIGH""")||

---

## Value ISO20022.Camt053001.Product2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlPdctInf|String||XmlElement()||
|+|TaxTp|String||XmlElement()||
|+|PdctAmt|Decimal||XmlElement()||
|+|UnitPric|Decimal||XmlElement()||
|+|PdctQty|Decimal||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.ProprietaryAgent5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Agt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Agt))|

---

## Value ISO20022.Camt053001.ProprietaryBankTransactionCodeStructure1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.ProprietaryDate3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dt|ISO20022.Camt053001.DateAndDateTime2Choice||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Dt))|

---

## Value ISO20022.Camt053001.ProprietaryParty6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty|ISO20022.Camt053001.Party50Choice||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty))|

---

## Value ISO20022.Camt053001.ProprietaryPrice2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pric|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pric))|

---

## Value ISO20022.Camt053001.ProprietaryQuantity1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.ProprietaryReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.ProxyAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.ProxyAccountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Camt053001.ProxyAccountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.Purpose2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.Rate4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VldtyRg|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmountRange2||XmlElement()||
|+|Tp|ISO20022.Camt053001.RateType4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(VldtyRg),validElement(Tp))|

---

## Value ISO20022.Camt053001.RateType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|String||XmlElement()||
|+|Pctg|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Othr,Pctg))|

---

## Value ISO20022.Camt053001.References74Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrTxId|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|IntraBalMvmntId|String||XmlElement()||
|+|IntraPosMvmntId|String||XmlElement()||
|+|SctiesSttlmTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(OthrTxId,TradId,CmonId,PoolId,CtrPtyMktInfrstrctrTxId,MktInfrstrctrTxId,AcctSvcrTxId,IntraBalMvmntId,IntraPosMvmntId,SctiesSttlmTxId))|

---

## Value ISO20022.Camt053001.ReferredDocumentInformation8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineDtls|global::System.Collections.Generic.List<ISO20022.Camt053001.DocumentLineInformation2>||XmlElement()||
|+|RltdDt|ISO20022.Camt053001.DateAndType1||XmlElement()||
|+|Nb|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.DocumentType1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineDtls""",LineDtls),validElement(LineDtls),validElement(RltdDt),validElement(Tp))|

---

## Value ISO20022.Camt053001.RemittanceAmount4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdjstmntAmtAndRsn|global::System.Collections.Generic.List<ISO20022.Camt053001.DocumentAdjustment1>||XmlElement()||
|+|RmtAmtAndTp|global::System.Collections.Generic.List<ISO20022.Camt053001.DocumentAmount1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AdjstmntAmtAndRsn""",AdjstmntAmtAndRsn),validElement(AdjstmntAmtAndRsn),validList("""RmtAmtAndTp""",RmtAmtAndTp),validElement(RmtAmtAndTp))|

---

## Value ISO20022.Camt053001.RemittanceInformation22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Strd|global::System.Collections.Generic.List<ISO20022.Camt053001.StructuredRemittanceInformation18>||XmlElement()||
|+|Ustrd|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Strd""",Strd),validElement(Strd))|

---

## Value ISO20022.Camt053001.RemittanceLocation8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RmtLctnDtls|global::System.Collections.Generic.List<ISO20022.Camt053001.RemittanceLocationData2>||XmlElement()||
|+|RmtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RmtLctnDtls""",RmtLctnDtls),validElement(RmtLctnDtls))|

---

## Value ISO20022.Camt053001.RemittanceLocationData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Camt053001.NameAndAddress18||XmlElement()||
|+|ElctrncAdr|String||XmlElement()||
|+|Mtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr))|

---

## Enum ISO20022.Camt053001.RemittanceLocationMethod2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SMSM|Int32||XmlEnum("""SMSM""")||
||POST|Int32||XmlEnum("""POST""")||
||EMAL|Int32||XmlEnum("""EMAL""")||
||URID|Int32||XmlEnum("""URID""")||
||EDIC|Int32||XmlEnum("""EDIC""")||
||FAXI|Int32||XmlEnum("""FAXI""")||

---

## Value ISO20022.Camt053001.ReportEntry15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlNtryInf|String||XmlElement()||
|+|NtryDtls|global::System.Collections.Generic.List<ISO20022.Camt053001.EntryDetails14>||XmlElement()||
|+|CardTx|ISO20022.Camt053001.CardEntry5||XmlElement()||
|+|Intrst|ISO20022.Camt053001.TransactionInterest4||XmlElement()||
|+|TechInptChanl|ISO20022.Camt053001.TechnicalInputChannel1Choice||XmlElement()||
|+|Chrgs|ISO20022.Camt053001.Charges15||XmlElement()||
|+|AmtDtls|ISO20022.Camt053001.AmountAndCurrencyExchange4||XmlElement()||
|+|AddtlInfInd|ISO20022.Camt053001.MessageIdentification2||XmlElement()||
|+|ComssnWvrInd|String||XmlElement()||
|+|BkTxCd|ISO20022.Camt053001.BankTransactionCodeStructure4||XmlElement()||
|+|Avlbty|global::System.Collections.Generic.List<ISO20022.Camt053001.CashAvailability1>||XmlElement()||
|+|AcctSvcrRef|String||XmlElement()||
|+|ValDt|ISO20022.Camt053001.DateAndDateTime2Choice||XmlElement()||
|+|BookgDt|ISO20022.Camt053001.DateAndDateTime2Choice||XmlElement()||
|+|Sts|ISO20022.Camt053001.EntryStatus1Choice||XmlElement()||
|+|RvslInd|String||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|NtryRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""NtryDtls""",NtryDtls),validElement(NtryDtls),validElement(CardTx),validElement(Intrst),validElement(TechInptChanl),validElement(Chrgs),validElement(AmtDtls),validElement(AddtlInfInd),validElement(BkTxCd),validList("""Avlbty""",Avlbty),validElement(Avlbty),validElement(ValDt),validElement(BookgDt),validElement(Sts),validElement(Amt))|

---

## Value ISO20022.Camt053001.ReportingSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.ReturnReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Camt053001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Camt053001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Camt053001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Camt053001.SequenceRange1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToSeq|String||XmlElement()||
|+|FrSeq|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.SequenceRange1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NEQSeq|global::System.Collections.Generic.List<String>||XmlElement()||
|+|EQSeq|global::System.Collections.Generic.List<String>||XmlElement()||
|+|FrToSeq|global::System.Collections.Generic.List<ISO20022.Camt053001.SequenceRange1>||XmlElement()||
|+|ToSeq|String||XmlElement()||
|+|FrSeq|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NEQSeq""",NEQSeq),validRequired("""EQSeq""",EQSeq),validRequired("""FrToSeq""",FrToSeq),validList("""FrToSeq""",FrToSeq),validElement(FrToSeq),validChoice(NEQSeq,EQSeq,FrToSeq,ToSeq,FrSeq))|

---

## Enum ISO20022.Camt053001.SequenceType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RPRE|Int32||XmlEnum("""RPRE""")||
||OOFF|Int32||XmlEnum("""OOFF""")||
||FNAL|Int32||XmlEnum("""FNAL""")||
||RCUR|Int32||XmlEnum("""RCUR""")||
||FRST|Int32||XmlEnum("""FRST""")||

---

## Value ISO20022.Camt053001.ServiceLevel8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.StructuredRemittanceInformation18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRmtInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|GrnshmtRmt|ISO20022.Camt053001.Garnishment4||XmlElement()||
|+|TaxRmt|ISO20022.Camt053001.TaxData1||XmlElement()||
|+|Invcee|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|Invcr|ISO20022.Camt053001.PartyIdentification272||XmlElement()||
|+|CdtrRefInf|ISO20022.Camt053001.CreditorReferenceInformation3||XmlElement()||
|+|RfrdDocAmt|ISO20022.Camt053001.RemittanceAmount4||XmlElement()||
|+|RfrdDocInf|global::System.Collections.Generic.List<ISO20022.Camt053001.ReferredDocumentInformation8>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AddtlRmtInf""",AddtlRmtInf,3),validElement(GrnshmtRmt),validElement(TaxRmt),validElement(Invcee),validElement(Invcr),validElement(CdtrRefInf),validElement(RfrdDocAmt),validList("""RfrdDocInf""",RfrdDocInf),validElement(RfrdDocInf))|

---

## Value ISO20022.Camt053001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Camt053001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Camt053001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.TaxAmount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Camt053001.TaxRecordDetails3>||XmlElement()||
|+|TtlAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|TaxblBaseAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls),validElement(TtlAmt),validElement(TaxblBaseAmt))|

---

## Value ISO20022.Camt053001.TaxAuthorisation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Titl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.TaxCharges2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Camt053001.TaxData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rcrd|global::System.Collections.Generic.List<ISO20022.Camt053001.TaxRecord3>||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|TtlTaxAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|TtlTaxblBaseAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Mtd|String||XmlElement()||
|+|RefNb|String||XmlElement()||
|+|AdmstnZone|String||XmlElement()||
|+|UltmtDbtr|ISO20022.Camt053001.TaxParty2||XmlElement()||
|+|Dbtr|ISO20022.Camt053001.TaxParty2||XmlElement()||
|+|Cdtr|ISO20022.Camt053001.TaxParty1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rcrd""",Rcrd),validElement(Rcrd),validElement(TtlTaxAmt),validElement(TtlTaxblBaseAmt),validElement(UltmtDbtr),validElement(Dbtr),validElement(Cdtr))|

---

## Value ISO20022.Camt053001.TaxParty1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxTp|String||XmlElement()||
|+|RegnId|String||XmlElement()||
|+|TaxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.TaxParty2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Authstn|ISO20022.Camt053001.TaxAuthorisation1||XmlElement()||
|+|TaxTp|String||XmlElement()||
|+|RegnId|String||XmlElement()||
|+|TaxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Authstn))|

---

## Value ISO20022.Camt053001.TaxPeriod3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrToDt|ISO20022.Camt053001.DatePeriod2||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Yr|Int32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrToDt))|

---

## Value ISO20022.Camt053001.TaxRecord3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|TaxAmt|ISO20022.Camt053001.TaxAmount3||XmlElement()||
|+|Prd|ISO20022.Camt053001.TaxPeriod3||XmlElement()||
|+|FrmsCd|String||XmlElement()||
|+|CertId|String||XmlElement()||
|+|DbtrSts|String||XmlElement()||
|+|CtgyDtls|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxAmt),validElement(Prd))|

---

## Value ISO20022.Camt053001.TaxRecordDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Prd|ISO20022.Camt053001.TaxPeriod3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Prd))|

---

## Enum ISO20022.Camt053001.TaxRecordPeriod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HLF2|Int32||XmlEnum("""HLF2""")||
||HLF1|Int32||XmlEnum("""HLF1""")||
||QTR4|Int32||XmlEnum("""QTR4""")||
||QTR3|Int32||XmlEnum("""QTR3""")||
||QTR2|Int32||XmlEnum("""QTR2""")||
||QTR1|Int32||XmlEnum("""QTR1""")||
||MM12|Int32||XmlEnum("""MM12""")||
||MM11|Int32||XmlEnum("""MM11""")||
||MM10|Int32||XmlEnum("""MM10""")||
||MM09|Int32||XmlEnum("""MM09""")||
||MM08|Int32||XmlEnum("""MM08""")||
||MM07|Int32||XmlEnum("""MM07""")||
||MM06|Int32||XmlEnum("""MM06""")||
||MM05|Int32||XmlEnum("""MM05""")||
||MM04|Int32||XmlEnum("""MM04""")||
||MM03|Int32||XmlEnum("""MM03""")||
||MM02|Int32||XmlEnum("""MM02""")||
||MM01|Int32||XmlEnum("""MM01""")||

---

## Value ISO20022.Camt053001.TechnicalInputChannel1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt053001.TotalTransactions6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlNtriesPerBkTxCd|global::System.Collections.Generic.List<ISO20022.Camt053001.TotalsPerBankTransactionCode5>||XmlElement()||
|+|TtlDbtNtries|ISO20022.Camt053001.NumberAndSumOfTransactions1||XmlElement()||
|+|TtlCdtNtries|ISO20022.Camt053001.NumberAndSumOfTransactions1||XmlElement()||
|+|TtlNtries|ISO20022.Camt053001.NumberAndSumOfTransactions4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TtlNtriesPerBkTxCd""",TtlNtriesPerBkTxCd),validElement(TtlNtriesPerBkTxCd),validElement(TtlDbtNtries),validElement(TtlCdtNtries),validElement(TtlNtries))|

---

## Value ISO20022.Camt053001.TotalsPerBankTransactionCode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dt|ISO20022.Camt053001.DateAndDateTime2Choice||XmlElement()||
|+|Avlbty|global::System.Collections.Generic.List<ISO20022.Camt053001.CashAvailability1>||XmlElement()||
|+|BkTxCd|ISO20022.Camt053001.BankTransactionCodeStructure4||XmlElement()||
|+|FcstInd|String||XmlElement()||
|+|DbtNtries|ISO20022.Camt053001.NumberAndSumOfTransactions1||XmlElement()||
|+|CdtNtries|ISO20022.Camt053001.NumberAndSumOfTransactions1||XmlElement()||
|+|TtlNetNtry|ISO20022.Camt053001.AmountAndDirection35||XmlElement()||
|+|Sum|Decimal||XmlElement()||
|+|NbOfNtries|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Dt),validList("""Avlbty""",Avlbty),validElement(Avlbty),validElement(BkTxCd),validElement(DbtNtries),validElement(CdtNtries),validElement(TtlNetNtry),validPattern("""NbOfNtries""",NbOfNtries,"""[0-9]{1,15)"""))|

---

## Value ISO20022.Camt053001.TrackData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrckVal|String||XmlElement()||
|+|TrckNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TrckNb""",TrckNb,"""[0-9]"""))|

---

## Value ISO20022.Camt053001.TransactionAgents6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|global::System.Collections.Generic.List<ISO20022.Camt053001.ProprietaryAgent5>||XmlElement()||
|+|SttlmPlc|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IssgAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DlvrgAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|RcvgAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IntrmyAgt3|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IntrmyAgt2|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IntrmyAgt1|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|CdtrAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DbtrAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstdAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Camt053001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Prtry""",Prtry),validElement(Prtry),validElement(SttlmPlc),validElement(IssgAgt),validElement(DlvrgAgt),validElement(RcvgAgt),validElement(IntrmyAgt3),validElement(IntrmyAgt2),validElement(IntrmyAgt1),validElement(CdtrAgt),validElement(DbtrAgt),validElement(InstdAgt),validElement(InstgAgt))|

---

## Value ISO20022.Camt053001.TransactionAllocation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltdRefs|global::System.Collections.Generic.List<ISO20022.Camt053001.References74Choice>||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Purp|ISO20022.Camt053001.Purpose2Choice||XmlElement()||
|+|Acct|ISO20022.Camt053001.CashAccount40||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RltdRefs""",RltdRefs),validElement(RltdRefs),validElement(Purp),validElement(Acct),validElement(Amt))|

---

## Enum ISO20022.Camt053001.TransactionChannel1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TVPY|Int32||XmlEnum("""TVPY""")||
||ECOM|Int32||XmlEnum("""ECOM""")||
||TLPH|Int32||XmlEnum("""TLPH""")||
||MAIL|Int32||XmlEnum("""MAIL""")||

---

## Value ISO20022.Camt053001.TransactionDates3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|global::System.Collections.Generic.List<ISO20022.Camt053001.ProprietaryDate3>||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
|+|EndDt|DateTime||XmlElement()||
|+|StartDt|DateTime||XmlElement()||
|+|IntrBkSttlmDt|DateTime||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
|+|TradActvtyCtrctlSttlmDt|DateTime||XmlElement()||
|+|AccptncDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Prtry""",Prtry),validElement(Prtry))|

---

## Enum ISO20022.Camt053001.TransactionEnvironment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Camt053001.TransactionIdentifier1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRef|String||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt053001.TransactionInterest4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rcrd|global::System.Collections.Generic.List<ISO20022.Camt053001.InterestRecord2>||XmlElement()||
|+|TtlIntrstAndTaxAmt|ISO20022.Camt053001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rcrd""",Rcrd),validElement(Rcrd),validElement(TtlIntrstAndTaxAmt))|

---

## Value ISO20022.Camt053001.TransactionParties12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|global::System.Collections.Generic.List<ISO20022.Camt053001.ProprietaryParty6>||XmlElement()||
|+|TradgPty|ISO20022.Camt053001.Party50Choice||XmlElement()||
|+|UltmtCdtr|ISO20022.Camt053001.Party50Choice||XmlElement()||
|+|CdtrAcct|ISO20022.Camt053001.CashAccount40||XmlElement()||
|+|Cdtr|ISO20022.Camt053001.Party50Choice||XmlElement()||
|+|UltmtDbtr|ISO20022.Camt053001.Party50Choice||XmlElement()||
|+|DbtrAcct|ISO20022.Camt053001.CashAccount40||XmlElement()||
|+|Dbtr|ISO20022.Camt053001.Party50Choice||XmlElement()||
|+|InitgPty|ISO20022.Camt053001.Party50Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Prtry""",Prtry),validElement(Prtry),validElement(TradgPty),validElement(UltmtCdtr),validElement(CdtrAcct),validElement(Cdtr),validElement(UltmtDbtr),validElement(DbtrAcct),validElement(Dbtr),validElement(InitgPty))|

---

## Value ISO20022.Camt053001.TransactionPrice4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|global::System.Collections.Generic.List<ISO20022.Camt053001.ProprietaryPrice2>||XmlElement()||
|+|DealPric|ISO20022.Camt053001.Price7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Prtry""",Prtry),validList("""Prtry""",Prtry),validElement(Prtry),validElement(DealPric),validChoice(Prtry,DealPric))|

---

## Value ISO20022.Camt053001.TransactionQuantities4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt053001.ProprietaryQuantity1||XmlElement()||
|+|OrgnlAndCurFaceAmt|ISO20022.Camt053001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Camt053001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(OrgnlAndCurFaceAmt),validElement(Qty),validChoice(Prtry,OrgnlAndCurFaceAmt,Qty))|

---

## Value ISO20022.Camt053001.TransactionReferences6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|global::System.Collections.Generic.List<ISO20022.Camt053001.ProprietaryReference1>||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
|+|ClrSysRef|String||XmlElement()||
|+|ChqNb|String||XmlElement()||
|+|MndtId|String||XmlElement()||
|+|TxId|String||XmlElement()||
|+|UETR|String||XmlElement()||
|+|EndToEndId|String||XmlElement()||
|+|InstrId|String||XmlElement()||
|+|PmtInfId|String||XmlElement()||
|+|AcctSvcrRef|String||XmlElement()||
|+|MsgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Prtry""",Prtry),validElement(Prtry),validPattern("""UETR""",UETR,"""[a-f0-9]{8)-[a-f0-9]{4)-4[a-f0-9]{3)-[89ab][a-f0-9]{3)-[a-f0-9]{12)"""))|

---

## Enum ISO20022.Camt053001.UnitOfMeasure1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACRE|Int32||XmlEnum("""ACRE""")||
||SQIN|Int32||XmlEnum("""SQIN""")||
||SQFO|Int32||XmlEnum("""SQFO""")||
||SQYA|Int32||XmlEnum("""SQYA""")||
||SQMI|Int32||XmlEnum("""SQMI""")||
||SMIL|Int32||XmlEnum("""SMIL""")||
||SCMT|Int32||XmlEnum("""SCMT""")||
||SMET|Int32||XmlEnum("""SMET""")||
||ARES|Int32||XmlEnum("""ARES""")||
||HECT|Int32||XmlEnum("""HECT""")||
||SQKI|Int32||XmlEnum("""SQKI""")||
||YARD|Int32||XmlEnum("""YARD""")||
||KMET|Int32||XmlEnum("""KMET""")||
||MILE|Int32||XmlEnum("""MILE""")||
||USPI|Int32||XmlEnum("""USPI""")||
||GBPI|Int32||XmlEnum("""GBPI""")||
||USQA|Int32||XmlEnum("""USQA""")||
||GBQA|Int32||XmlEnum("""GBQA""")||
||USOU|Int32||XmlEnum("""USOU""")||
||GBOU|Int32||XmlEnum("""GBOU""")||
||MILI|Int32||XmlEnum("""MILI""")||
||CELI|Int32||XmlEnum("""CELI""")||
||LITR|Int32||XmlEnum("""LITR""")||
||MMET|Int32||XmlEnum("""MMET""")||
||CMET|Int32||XmlEnum("""CMET""")||
||METR|Int32||XmlEnum("""METR""")||
||PUND|Int32||XmlEnum("""PUND""")||
||KILO|Int32||XmlEnum("""KILO""")||
||INCH|Int32||XmlEnum("""INCH""")||
||GRAM|Int32||XmlEnum("""GRAM""")||
||USGA|Int32||XmlEnum("""USGA""")||
||GBGA|Int32||XmlEnum("""GBGA""")||
||FOOT|Int32||XmlEnum("""FOOT""")||
||TONS|Int32||XmlEnum("""TONS""")||
||PIEC|Int32||XmlEnum("""PIEC""")||

---

## Enum ISO20022.Camt053001.UserInterface2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDSP|Int32||XmlEnum("""CDSP""")||
||MDSP|Int32||XmlEnum("""MDSP""")||

---

## Value ISO20022.Camt053001.YieldedOrValueType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValTp|String||XmlElement()||
|+|Yldd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(ValTp,Yldd))|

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

