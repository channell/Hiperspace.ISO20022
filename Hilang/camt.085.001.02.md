# camt.085.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Camt085001.AccountIdentification4Choice {
        + Othr  : ISO20022.Camt085001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Camt085001.AccountIdentification4Choice *-- ISO20022.Camt085001.GenericAccountIdentification1
    class ISO20022.Camt085001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt085001.AcknowledgedAcceptedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Camt085001.AcknowledgementReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Camt085001.AcknowledgedAcceptedStatus21Choice *-- ISO20022.Camt085001.AcknowledgementReason9
    class ISO20022.Camt085001.AcknowledgementReason12Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.AcknowledgementReason12Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.AcknowledgementReason5Code {
        LATE = 
        RQWV = 
        NSTP = 
        CDRE = 
        CDRG = 
        CDCY = 
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Camt085001.AcknowledgementReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Camt085001.AcknowledgementReason12Choice
    }
    ISO20022.Camt085001.AcknowledgementReason9 *-- ISO20022.Camt085001.AcknowledgementReason12Choice
    class ISO20022.Camt085001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Camt085001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Camt085001.AddressType3Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.AddressType3Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.Amount2Choice {
        + AmtWthCcy  : ISO20022.Camt085001.ActiveCurrencyAndAmount
        + AmtWthtCcy  : Decimal
    }
    ISO20022.Camt085001.Amount2Choice *-- ISO20022.Camt085001.ActiveCurrencyAndAmount
    class ISO20022.Camt085001.AmountAndDirection5 {
        + CdtDbt  : String
        + Amt  : ISO20022.Camt085001.ActiveCurrencyAndAmount
    }
    ISO20022.Camt085001.AmountAndDirection5 *-- ISO20022.Camt085001.ActiveCurrencyAndAmount
    class ISO20022.Camt085001.AmountAndQuantityBreakdown1 {
        + CshSubBalTp  : ISO20022.Camt085001.GenericIdentification30
        + LotQty  : ISO20022.Camt085001.FinancialInstrumentQuantity1Choice
        + LotAmt  : ISO20022.Camt085001.AmountAndDirection5
        + LotNb  : ISO20022.Camt085001.GenericIdentification37
    }
    ISO20022.Camt085001.AmountAndQuantityBreakdown1 *-- ISO20022.Camt085001.GenericIdentification30
    ISO20022.Camt085001.AmountAndQuantityBreakdown1 *-- ISO20022.Camt085001.FinancialInstrumentQuantity1Choice
    ISO20022.Camt085001.AmountAndQuantityBreakdown1 *-- ISO20022.Camt085001.AmountAndDirection5
    ISO20022.Camt085001.AmountAndQuantityBreakdown1 *-- ISO20022.Camt085001.GenericIdentification37
    class ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8 {
        + BrnchId  : ISO20022.Camt085001.BranchData5
        + FinInstnId  : ISO20022.Camt085001.FinancialInstitutionIdentification23
    }
    ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8 *-- ISO20022.Camt085001.BranchData5
    ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8 *-- ISO20022.Camt085001.FinancialInstitutionIdentification23
    class ISO20022.Camt085001.BranchData5 {
        + PstlAdr  : ISO20022.Camt085001.PostalAddress27
        + Nm  : String
        + LEI  : String
        + Id  : String
    }
    ISO20022.Camt085001.BranchData5 *-- ISO20022.Camt085001.PostalAddress27
    class ISO20022.Camt085001.CancellationReason19Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.CancellationReason19Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.CancellationReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Camt085001.CancellationReason19Choice
    }
    ISO20022.Camt085001.CancellationReason9 *-- ISO20022.Camt085001.CancellationReason19Choice
    class ISO20022.Camt085001.CancellationStatus14Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Camt085001.CancellationReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Camt085001.CancellationStatus14Choice *-- ISO20022.Camt085001.CancellationReason9
    class ISO20022.Camt085001.CancelledStatusReason13Code {
        CTHP = 
        OTHR = 
        SCEX = 
        CORP = 
        CANZ = 
        CANT = 
        CXLR = 
        CSUB = 
        CANS = 
        CANI = 
    }
    class ISO20022.Camt085001.CashAccount40 {
        + Prxy  : ISO20022.Camt085001.ProxyAccountIdentification1
        + Nm  : String
        + Ccy  : String
        + Tp  : ISO20022.Camt085001.CashAccountType2Choice
        + Id  : ISO20022.Camt085001.AccountIdentification4Choice
    }
    ISO20022.Camt085001.CashAccount40 *-- ISO20022.Camt085001.ProxyAccountIdentification1
    ISO20022.Camt085001.CashAccount40 *-- ISO20022.Camt085001.CashAccountType2Choice
    ISO20022.Camt085001.CashAccount40 *-- ISO20022.Camt085001.AccountIdentification4Choice
    class ISO20022.Camt085001.CashAccountType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt085001.CashBalanceType3Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.CashBalanceType3Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3 {
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Camt085001.AmountAndQuantityBreakdown1~
        + Tp  : ISO20022.Camt085001.CashBalanceType3Choice
    }
    ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3 *-- ISO20022.Camt085001.AmountAndQuantityBreakdown1
    ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3 *-- ISO20022.Camt085001.CashBalanceType3Choice
    class ISO20022.Camt085001.ClearingSystemIdentification2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt085001.ClearingSystemMemberIdentification2 {
        + MmbId  : String
        + ClrSysId  : ISO20022.Camt085001.ClearingSystemIdentification2Choice
    }
    ISO20022.Camt085001.ClearingSystemMemberIdentification2 *-- ISO20022.Camt085001.ClearingSystemIdentification2Choice
    class ISO20022.Camt085001.CopyDuplicate1Code {
        DUPL = 
        COPY = 
        CODU = 
    }
    class ISO20022.Camt085001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Camt085001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Camt085001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Camt085001.DocumentIdentification51 {
        + MsgRcpt  : ISO20022.Camt085001.PartyIdentification136
        + MsgOrgtr  : ISO20022.Camt085001.PartyIdentification136
        + CpyDplct  : String
        + CreDtTm  : ISO20022.Camt085001.DateAndDateTime2Choice
        + Id  : String
    }
    ISO20022.Camt085001.DocumentIdentification51 *-- ISO20022.Camt085001.PartyIdentification136
    ISO20022.Camt085001.DocumentIdentification51 *-- ISO20022.Camt085001.PartyIdentification136
    ISO20022.Camt085001.DocumentIdentification51 *-- ISO20022.Camt085001.DateAndDateTime2Choice
    class ISO20022.Camt085001.DocumentNumber5Choice {
        + PrtryNb  : ISO20022.Camt085001.GenericIdentification36
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Camt085001.DocumentNumber5Choice *-- ISO20022.Camt085001.GenericIdentification36
    class ISO20022.Camt085001.EventFrequency7Code {
        ONDE = 
        OVNG = 
        TWMN = 
        TOWK = 
        TOMN = 
        QUTR = 
        SEMI = 
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Camt085001.FailingReason3Code {
        INBC = 
        PRSY = 
        CERT = 
        SETS = 
        REGT = 
        PRCY = 
        LIQU = 
        LATE = 
        LAAW = 
        FROZ = 
        DKNY = 
        DISA = 
        DENO = 
        CLHT = 
        BOTH = 
        BENO = 
        PHCK = 
        OTHR = 
        IAAD = 
        MINO = 
        CPEC = 
        SBLO = 
        CYCL = 
        BATC = 
        SDUT = 
        REFS = 
        NCON = 
        MONY = 
        LALO = 
        LACK = 
        LINK = 
        INCA = 
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NOFX = 
        PART = 
        PREA = 
        GLOB = 
        MUNO = 
        CLAC = 
        NEWI = 
        CHAS = 
        BLOC = 
        DOCC = 
        MLAT = 
        DOCY = 
        STCD = 
        PHSE = 
        AWSH = 
        OBJT = 
        CAIS = 
        CANR = 
        ADEA = 
        CLAT = 
        BYIY = 
        AWMO = 
    }
    class ISO20022.Camt085001.FailingReason7 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Camt085001.FailingReason7Choice
    }
    ISO20022.Camt085001.FailingReason7 *-- ISO20022.Camt085001.FailingReason7Choice
    class ISO20022.Camt085001.FailingReason7Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.FailingReason7Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.FailingStatus9Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Camt085001.FailingReason7~
        + NoSpcfdRsn  : String
    }
    ISO20022.Camt085001.FailingStatus9Choice *-- ISO20022.Camt085001.FailingReason7
    class ISO20022.Camt085001.FinancialIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt085001.FinancialInstitutionIdentification23 {
        + Othr  : ISO20022.Camt085001.GenericFinancialIdentification1
        + PstlAdr  : ISO20022.Camt085001.PostalAddress27
        + Nm  : String
        + LEI  : String
        + ClrSysMmbId  : ISO20022.Camt085001.ClearingSystemMemberIdentification2
        + BICFI  : String
    }
    ISO20022.Camt085001.FinancialInstitutionIdentification23 *-- ISO20022.Camt085001.GenericFinancialIdentification1
    ISO20022.Camt085001.FinancialInstitutionIdentification23 *-- ISO20022.Camt085001.PostalAddress27
    ISO20022.Camt085001.FinancialInstitutionIdentification23 *-- ISO20022.Camt085001.ClearingSystemMemberIdentification2
    class ISO20022.Camt085001.FinancialInstrumentQuantity1Choice {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Camt085001.Frequency22Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.Frequency22Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Camt085001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Camt085001.GenericAccountIdentification1 *-- ISO20022.Camt085001.AccountSchemeName1Choice
    class ISO20022.Camt085001.GenericFinancialIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Camt085001.FinancialIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Camt085001.GenericFinancialIdentification1 *-- ISO20022.Camt085001.FinancialIdentificationSchemeName1Choice
    class ISO20022.Camt085001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Camt085001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Camt085001.GenericIdentification37 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 {
        # Mvmnts  : global::System.Collections.Generic.List~ISO20022.Camt085001.IntraBalancePending5~
        # CshAcctSvcr  : ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8
        # CshAcctOwnr  : ISO20022.Camt085001.SystemPartyIdentification8
        # CshAcct  : ISO20022.Camt085001.CashAccount40
        # RptGnlDtls  : ISO20022.Camt085001.IntraBalanceReport6
        # Pgntn  : ISO20022.Camt085001.Pagination1
        # Id  : ISO20022.Camt085001.DocumentIdentification51
    }
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.IntraBalancePending5
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.SystemPartyIdentification8
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.CashAccount40
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.IntraBalanceReport6
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.Pagination1
    ISO20022.Camt085001.IntraBalanceMovementPendingReportV02 *-- ISO20022.Camt085001.DocumentIdentification51
    class ISO20022.Camt085001.IntraBalancePending5 {
        + Mvmnt  : global::System.Collections.Generic.List~ISO20022.Camt085001.IntraBalancePending6~
        + StsAndRsn  : ISO20022.Camt085001.PendingStatusAndReason2
    }
    ISO20022.Camt085001.IntraBalancePending5 *-- ISO20022.Camt085001.IntraBalancePending6
    ISO20022.Camt085001.IntraBalancePending5 *-- ISO20022.Camt085001.PendingStatusAndReason2
    class ISO20022.Camt085001.IntraBalancePending6 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt085001.SupplementaryData1~
        + InstrPrcgAddtlDtls  : String
        + CreDtTm  : DateTime
        + MsgOrgtr  : ISO20022.Camt085001.SystemPartyIdentification8
        + Prty  : ISO20022.Camt085001.PriorityNumeric4Choice
        + Lnkgs  : global::System.Collections.Generic.List~ISO20022.Camt085001.Linkages57~
        + CshSubBalId  : ISO20022.Camt085001.GenericIdentification37
        + StsDt  : DateTime
        + IntnddSttlmDt  : ISO20022.Camt085001.DateAndDateTime2Choice
        + SttlmAmt  : ISO20022.Camt085001.Amount2Choice
        + BalTo  : ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3
        + BalFr  : ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3
        + CorpActnEvtId  : String
        + PoolId  : String
        + PrcrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
        + StsAndRsn  : ISO20022.Camt085001.PendingStatusAndReason2
    }
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.SupplementaryData1
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.SystemPartyIdentification8
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.PriorityNumeric4Choice
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.Linkages57
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.GenericIdentification37
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.DateAndDateTime2Choice
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.Amount2Choice
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3
    ISO20022.Camt085001.IntraBalancePending6 *-- ISO20022.Camt085001.PendingStatusAndReason2
    class ISO20022.Camt085001.IntraBalanceReport6 {
        + ActvtyInd  : String
        + UpdTp  : ISO20022.Camt085001.UpdateType15Choice
        + Frqcy  : ISO20022.Camt085001.Frequency22Choice
        + RptPrd  : ISO20022.Camt085001.Period7Choice
        + RptDtTm  : ISO20022.Camt085001.DateAndDateTime2Choice
        + RptId  : String
        + QryRef  : String
        + RptNb  : ISO20022.Camt085001.Number3Choice
    }
    ISO20022.Camt085001.IntraBalanceReport6 *-- ISO20022.Camt085001.UpdateType15Choice
    ISO20022.Camt085001.IntraBalanceReport6 *-- ISO20022.Camt085001.Frequency22Choice
    ISO20022.Camt085001.IntraBalanceReport6 *-- ISO20022.Camt085001.Period7Choice
    ISO20022.Camt085001.IntraBalanceReport6 *-- ISO20022.Camt085001.DateAndDateTime2Choice
    ISO20022.Camt085001.IntraBalanceReport6 *-- ISO20022.Camt085001.Number3Choice
    class ISO20022.Camt085001.Linkages57 {
        + RefOwnr  : ISO20022.Camt085001.PartyIdentification127Choice
        + Ref  : ISO20022.Camt085001.References34Choice
        + MsgNb  : ISO20022.Camt085001.DocumentNumber5Choice
        + PrcgPos  : ISO20022.Camt085001.ProcessingPosition7Choice
    }
    ISO20022.Camt085001.Linkages57 *-- ISO20022.Camt085001.PartyIdentification127Choice
    ISO20022.Camt085001.Linkages57 *-- ISO20022.Camt085001.References34Choice
    ISO20022.Camt085001.Linkages57 *-- ISO20022.Camt085001.DocumentNumber5Choice
    ISO20022.Camt085001.Linkages57 *-- ISO20022.Camt085001.ProcessingPosition7Choice
    class ISO20022.Camt085001.NameAndAddress5 {
        + Adr  : ISO20022.Camt085001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Camt085001.NameAndAddress5 *-- ISO20022.Camt085001.PostalAddress1
    class ISO20022.Camt085001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Camt085001.Number3Choice {
        + Lng  : String
        + Shrt  : String
    }
    class ISO20022.Camt085001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Camt085001.PartyIdentification120Choice {
        + NmAndAdr  : ISO20022.Camt085001.NameAndAddress5
        + PrtryId  : ISO20022.Camt085001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Camt085001.PartyIdentification120Choice *-- ISO20022.Camt085001.NameAndAddress5
    ISO20022.Camt085001.PartyIdentification120Choice *-- ISO20022.Camt085001.GenericIdentification36
    class ISO20022.Camt085001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Camt085001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Camt085001.PartyIdentification127Choice *-- ISO20022.Camt085001.GenericIdentification36
    class ISO20022.Camt085001.PartyIdentification136 {
        + LEI  : String
        + Id  : ISO20022.Camt085001.PartyIdentification120Choice
    }
    ISO20022.Camt085001.PartyIdentification136 *-- ISO20022.Camt085001.PartyIdentification120Choice
    class ISO20022.Camt085001.PendingReason10Code {
        INBC = 
        PRSY = 
        CERT = 
        SETS = 
        REGT = 
        PRCY = 
        LIQU = 
        LATE = 
        LAAW = 
        FROZ = 
        DKNY = 
        DISA = 
        DENO = 
        CLHT = 
        BOTH = 
        BENO = 
        PHCK = 
        OTHR = 
        IAAD = 
        MINO = 
        CPEC = 
        SBLO = 
        CYCL = 
        BATC = 
        SDUT = 
        REFS = 
        NCON = 
        MONY = 
        LALO = 
        LACK = 
        FUTU = 
        LINK = 
        INCA = 
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NOFX = 
        NMAS = 
        PART = 
        PREA = 
        GLOB = 
        MUNO = 
        CLAC = 
        NEWI = 
        CHAS = 
        BLOC = 
        DOCC = 
        DOCY = 
        TAMM = 
        PHSE = 
        AWSH = 
        REFU = 
        CAIS = 
        ADEA = 
        AWMO = 
    }
    class ISO20022.Camt085001.PendingReason14 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Camt085001.PendingReason26Choice
    }
    ISO20022.Camt085001.PendingReason14 *-- ISO20022.Camt085001.PendingReason26Choice
    class ISO20022.Camt085001.PendingReason26Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.PendingReason26Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.PendingStatus36Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Camt085001.PendingReason14~
        + NoSpcfdRsn  : String
    }
    ISO20022.Camt085001.PendingStatus36Choice *-- ISO20022.Camt085001.PendingReason14
    class ISO20022.Camt085001.PendingStatusAndReason2 {
        + SttlmSts  : global::System.Collections.Generic.List~ISO20022.Camt085001.SettlementStatus16Choice~
        + PrcgSts  : global::System.Collections.Generic.List~ISO20022.Camt085001.ProcessingStatus66Choice~
    }
    ISO20022.Camt085001.PendingStatusAndReason2 *-- ISO20022.Camt085001.SettlementStatus16Choice
    ISO20022.Camt085001.PendingStatusAndReason2 *-- ISO20022.Camt085001.ProcessingStatus66Choice
    class ISO20022.Camt085001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Camt085001.Period7Choice {
        + FrDtToDt  : ISO20022.Camt085001.Period2
        + FrDtTmToDtTm  : ISO20022.Camt085001.DateTimePeriod1
    }
    ISO20022.Camt085001.Period7Choice *-- ISO20022.Camt085001.Period2
    ISO20022.Camt085001.Period7Choice *-- ISO20022.Camt085001.DateTimePeriod1
    class ISO20022.Camt085001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Camt085001.PostalAddress27 {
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
        + AdrTp  : ISO20022.Camt085001.AddressType3Choice
    }
    ISO20022.Camt085001.PostalAddress27 *-- ISO20022.Camt085001.AddressType3Choice
    class ISO20022.Camt085001.PriorityNumeric4Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Nmrc  : String
    }
    ISO20022.Camt085001.PriorityNumeric4Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.ProcessingPosition3Code {
        INFO = 
        BEFO = 
        WITH = 
        AFTE = 
    }
    class ISO20022.Camt085001.ProcessingPosition7Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.ProcessingPosition7Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.ProcessingStatus66Choice {
        + Prtry  : ISO20022.Camt085001.ProprietaryStatusAndReason6
        + Canc  : ISO20022.Camt085001.CancellationStatus14Choice
        + Rpr  : ISO20022.Camt085001.RejectionOrRepairStatus38Choice
        + AckdAccptd  : ISO20022.Camt085001.AcknowledgedAcceptedStatus21Choice
    }
    ISO20022.Camt085001.ProcessingStatus66Choice *-- ISO20022.Camt085001.ProprietaryStatusAndReason6
    ISO20022.Camt085001.ProcessingStatus66Choice *-- ISO20022.Camt085001.CancellationStatus14Choice
    ISO20022.Camt085001.ProcessingStatus66Choice *-- ISO20022.Camt085001.RejectionOrRepairStatus38Choice
    ISO20022.Camt085001.ProcessingStatus66Choice *-- ISO20022.Camt085001.AcknowledgedAcceptedStatus21Choice
    class ISO20022.Camt085001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Camt085001.GenericIdentification30
    }
    ISO20022.Camt085001.ProprietaryReason4 *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Camt085001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Camt085001.GenericIdentification30
    }
    ISO20022.Camt085001.ProprietaryStatusAndReason6 *-- ISO20022.Camt085001.ProprietaryReason4
    ISO20022.Camt085001.ProprietaryStatusAndReason6 *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.ProxyAccountIdentification1 {
        + Id  : String
        + Tp  : ISO20022.Camt085001.ProxyAccountType1Choice
    }
    ISO20022.Camt085001.ProxyAccountIdentification1 *-- ISO20022.Camt085001.ProxyAccountType1Choice
    class ISO20022.Camt085001.ProxyAccountType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt085001.References34Choice {
        + OthrTxId  : String
        + PoolId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + IntraBalMvmntId  : String
        + IntraPosMvmntId  : String
        + SctiesSttlmTxId  : String
    }
    class ISO20022.Camt085001.RejectionAndRepairReason32Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.RejectionAndRepairReason32Choice *-- ISO20022.Camt085001.GenericIdentification30
    class ISO20022.Camt085001.RejectionOrRepairReason32 {
        + AddtlRsnInf  : String
        + Cd  : global::System.Collections.Generic.List~ISO20022.Camt085001.RejectionAndRepairReason32Choice~
    }
    ISO20022.Camt085001.RejectionOrRepairReason32 *-- ISO20022.Camt085001.RejectionAndRepairReason32Choice
    class ISO20022.Camt085001.RejectionOrRepairStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Camt085001.RejectionOrRepairReason32~
        + NoSpcfdRsn  : String
    }
    ISO20022.Camt085001.RejectionOrRepairStatus38Choice *-- ISO20022.Camt085001.RejectionOrRepairReason32
    class ISO20022.Camt085001.RejectionReason33Code {
        MUNO = 
        MINO = 
        DSEC = 
        DQUA = 
        OTHR = 
        REFE = 
        DDAT = 
        CAEV = 
        MONY = 
        VALR = 
        INVN = 
        INVB = 
        INVL = 
        LATE = 
        NCRR = 
        DMON = 
        ADEA = 
        CASH = 
    }
    class ISO20022.Camt085001.SettlementStatus16Choice {
        + Prtry  : ISO20022.Camt085001.ProprietaryStatusAndReason6
        + Flng  : ISO20022.Camt085001.FailingStatus9Choice
        + Pdg  : ISO20022.Camt085001.PendingStatus36Choice
    }
    ISO20022.Camt085001.SettlementStatus16Choice *-- ISO20022.Camt085001.ProprietaryStatusAndReason6
    ISO20022.Camt085001.SettlementStatus16Choice *-- ISO20022.Camt085001.FailingStatus9Choice
    ISO20022.Camt085001.SettlementStatus16Choice *-- ISO20022.Camt085001.PendingStatus36Choice
    class ISO20022.Camt085001.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Camt085001.SupplementaryData1 {
        + Envlp  : ISO20022.Camt085001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Camt085001.SupplementaryData1 *-- ISO20022.Camt085001.SupplementaryDataEnvelope1
    class ISO20022.Camt085001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Camt085001.SystemPartyIdentification8 {
        + RspnsblPtyId  : ISO20022.Camt085001.PartyIdentification136
        + Id  : ISO20022.Camt085001.PartyIdentification136
    }
    ISO20022.Camt085001.SystemPartyIdentification8 *-- ISO20022.Camt085001.PartyIdentification136
    ISO20022.Camt085001.SystemPartyIdentification8 *-- ISO20022.Camt085001.PartyIdentification136
    class ISO20022.Camt085001.UpdateType15Choice {
        + Prtry  : ISO20022.Camt085001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Camt085001.UpdateType15Choice *-- ISO20022.Camt085001.GenericIdentification30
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

## Value ISO20022.Camt085001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Camt085001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Camt085001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.AcknowledgedAcceptedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Camt085001.AcknowledgementReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Camt085001.AcknowledgementReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Camt085001.AcknowledgementReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LATE|Int32||XmlEnum("""LATE""")||
||RQWV|Int32||XmlEnum("""RQWV""")||
||NSTP|Int32||XmlEnum("""NSTP""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Camt085001.AcknowledgementReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Camt085001.AcknowledgementReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Camt085001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Camt085001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Camt085001.AddressType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.Amount2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtWthCcy|ISO20022.Camt085001.ActiveCurrencyAndAmount||XmlElement()||
|+|AmtWthtCcy|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtWthCcy),validChoice(AmtWthCcy,AmtWthtCcy))|

---

## Value ISO20022.Camt085001.AmountAndDirection5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbt|String||XmlElement()||
|+|Amt|ISO20022.Camt085001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Camt085001.AmountAndQuantityBreakdown1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CshSubBalTp|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|LotQty|ISO20022.Camt085001.FinancialInstrumentQuantity1Choice||XmlElement()||
|+|LotAmt|ISO20022.Camt085001.AmountAndDirection5||XmlElement()||
|+|LotNb|ISO20022.Camt085001.GenericIdentification37||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshSubBalTp),validElement(LotQty),validElement(LotAmt),validElement(LotNb))|

---

## Value ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BrnchId|ISO20022.Camt085001.BranchData5||XmlElement()||
|+|FinInstnId|ISO20022.Camt085001.FinancialInstitutionIdentification23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## Value ISO20022.Camt085001.BranchData5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Camt085001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""))|

---

## Value ISO20022.Camt085001.CancellationReason19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.CancellationReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Camt085001.CancellationReason19Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Camt085001.CancellationStatus14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Camt085001.CancellationReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Camt085001.CancelledStatusReason13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTHP|Int32||XmlEnum("""CTHP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SCEX|Int32||XmlEnum("""SCEX""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CANZ|Int32||XmlEnum("""CANZ""")||
||CANT|Int32||XmlEnum("""CANT""")||
||CXLR|Int32||XmlEnum("""CXLR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Camt085001.CashAccount40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prxy|ISO20022.Camt085001.ProxyAccountIdentification1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Tp|ISO20022.Camt085001.CashAccountType2Choice||XmlElement()||
|+|Id|ISO20022.Camt085001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Camt085001.CashAccountType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.CashBalanceType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Camt085001.AmountAndQuantityBreakdown1>||XmlElement()||
|+|Tp|ISO20022.Camt085001.CashBalanceType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(Tp))|

---

## Value ISO20022.Camt085001.ClearingSystemIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.ClearingSystemMemberIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MmbId|String||XmlElement()||
|+|ClrSysId|ISO20022.Camt085001.ClearingSystemIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrSysId))|

---

## Enum ISO20022.Camt085001.CopyDuplicate1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DUPL|Int32||XmlEnum("""DUPL""")||
||COPY|Int32||XmlEnum("""COPY""")||
||CODU|Int32||XmlEnum("""CODU""")||

---

## Enum ISO20022.Camt085001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Camt085001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Camt085001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Camt085001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraBalMvmntPdgRpt|ISO20022.Camt085001.IntraBalanceMovementPendingReportV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntraBalMvmntPdgRpt))|

---

## Value ISO20022.Camt085001.DocumentIdentification51


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgRcpt|ISO20022.Camt085001.PartyIdentification136||XmlElement()||
|+|MsgOrgtr|ISO20022.Camt085001.PartyIdentification136||XmlElement()||
|+|CpyDplct|String||XmlElement()||
|+|CreDtTm|ISO20022.Camt085001.DateAndDateTime2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgRcpt),validElement(MsgOrgtr),validElement(CreDtTm))|

---

## Value ISO20022.Camt085001.DocumentNumber5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Camt085001.GenericIdentification36||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Enum ISO20022.Camt085001.EventFrequency7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONDE|Int32||XmlEnum("""ONDE""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||TWMN|Int32||XmlEnum("""TWMN""")||
||TOWK|Int32||XmlEnum("""TOWK""")||
||TOMN|Int32||XmlEnum("""TOMN""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Enum ISO20022.Camt085001.FailingReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBC|Int32||XmlEnum("""INBC""")||
||PRSY|Int32||XmlEnum("""PRSY""")||
||CERT|Int32||XmlEnum("""CERT""")||
||SETS|Int32||XmlEnum("""SETS""")||
||REGT|Int32||XmlEnum("""REGT""")||
||PRCY|Int32||XmlEnum("""PRCY""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LAAW|Int32||XmlEnum("""LAAW""")||
||FROZ|Int32||XmlEnum("""FROZ""")||
||DKNY|Int32||XmlEnum("""DKNY""")||
||DISA|Int32||XmlEnum("""DISA""")||
||DENO|Int32||XmlEnum("""DENO""")||
||CLHT|Int32||XmlEnum("""CLHT""")||
||BOTH|Int32||XmlEnum("""BOTH""")||
||BENO|Int32||XmlEnum("""BENO""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||MINO|Int32||XmlEnum("""MINO""")||
||CPEC|Int32||XmlEnum("""CPEC""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||BATC|Int32||XmlEnum("""BATC""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||REFS|Int32||XmlEnum("""REFS""")||
||NCON|Int32||XmlEnum("""NCON""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||LINK|Int32||XmlEnum("""LINK""")||
||INCA|Int32||XmlEnum("""INCA""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||PART|Int32||XmlEnum("""PART""")||
||PREA|Int32||XmlEnum("""PREA""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||NEWI|Int32||XmlEnum("""NEWI""")||
||CHAS|Int32||XmlEnum("""CHAS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||MLAT|Int32||XmlEnum("""MLAT""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||STCD|Int32||XmlEnum("""STCD""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||AWSH|Int32||XmlEnum("""AWSH""")||
||OBJT|Int32||XmlEnum("""OBJT""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||CANR|Int32||XmlEnum("""CANR""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Camt085001.FailingReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Camt085001.FailingReason7Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Camt085001.FailingReason7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.FailingStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Camt085001.FailingReason7>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Camt085001.FinancialIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.FinancialInstitutionIdentification23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Camt085001.GenericFinancialIdentification1||XmlElement()||
|+|PstlAdr|ISO20022.Camt085001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|ClrSysMmbId|ISO20022.Camt085001.ClearingSystemMemberIdentification2||XmlElement()||
|+|BICFI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(PstlAdr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Camt085001.FinancialInstrumentQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Camt085001.Frequency22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Camt085001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Camt085001.GenericFinancialIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Camt085001.FinancialIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Camt085001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Camt085001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt085001.GenericIdentification37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Camt085001.IntraBalanceMovementPendingReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Mvmnts|global::System.Collections.Generic.List<ISO20022.Camt085001.IntraBalancePending5>||XmlElement()||
|#|CshAcctSvcr|ISO20022.Camt085001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|CshAcctOwnr|ISO20022.Camt085001.SystemPartyIdentification8||XmlElement()||
|#|CshAcct|ISO20022.Camt085001.CashAccount40||XmlElement()||
|#|RptGnlDtls|ISO20022.Camt085001.IntraBalanceReport6||XmlElement()||
|#|Pgntn|ISO20022.Camt085001.Pagination1||XmlElement()||
|#|Id|ISO20022.Camt085001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Mvmnts""",Mvmnts),validElement(Mvmnts),validElement(CshAcctSvcr),validElement(CshAcctOwnr),validElement(CshAcct),validElement(RptGnlDtls),validElement(Pgntn),validElement(Id))|

---

## Value ISO20022.Camt085001.IntraBalancePending5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Mvmnt|global::System.Collections.Generic.List<ISO20022.Camt085001.IntraBalancePending6>||XmlElement()||
|+|StsAndRsn|ISO20022.Camt085001.PendingStatusAndReason2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Mvmnt""",Mvmnt),validList("""Mvmnt""",Mvmnt),validElement(Mvmnt),validElement(StsAndRsn))|

---

## Value ISO20022.Camt085001.IntraBalancePending6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt085001.SupplementaryData1>||XmlElement()||
|+|InstrPrcgAddtlDtls|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|MsgOrgtr|ISO20022.Camt085001.SystemPartyIdentification8||XmlElement()||
|+|Prty|ISO20022.Camt085001.PriorityNumeric4Choice||XmlElement()||
|+|Lnkgs|global::System.Collections.Generic.List<ISO20022.Camt085001.Linkages57>||XmlElement()||
|+|CshSubBalId|ISO20022.Camt085001.GenericIdentification37||XmlElement()||
|+|StsDt|DateTime||XmlElement()||
|+|IntnddSttlmDt|ISO20022.Camt085001.DateAndDateTime2Choice||XmlElement()||
|+|SttlmAmt|ISO20022.Camt085001.Amount2Choice||XmlElement()||
|+|BalTo|ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3||XmlElement()||
|+|BalFr|ISO20022.Camt085001.CashSubBalanceTypeAndQuantityBreakdown3||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
|+|StsAndRsn|ISO20022.Camt085001.PendingStatusAndReason2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(MsgOrgtr),validElement(Prty),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(CshSubBalId),validElement(IntnddSttlmDt),validElement(SttlmAmt),validElement(BalTo),validElement(BalFr),validElement(StsAndRsn))|

---

## Value ISO20022.Camt085001.IntraBalanceReport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtyInd|String||XmlElement()||
|+|UpdTp|ISO20022.Camt085001.UpdateType15Choice||XmlElement()||
|+|Frqcy|ISO20022.Camt085001.Frequency22Choice||XmlElement()||
|+|RptPrd|ISO20022.Camt085001.Period7Choice||XmlElement()||
|+|RptDtTm|ISO20022.Camt085001.DateAndDateTime2Choice||XmlElement()||
|+|RptId|String||XmlElement()||
|+|QryRef|String||XmlElement()||
|+|RptNb|ISO20022.Camt085001.Number3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UpdTp),validElement(Frqcy),validElement(RptPrd),validElement(RptDtTm),validElement(RptNb))|

---

## Value ISO20022.Camt085001.Linkages57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RefOwnr|ISO20022.Camt085001.PartyIdentification127Choice||XmlElement()||
|+|Ref|ISO20022.Camt085001.References34Choice||XmlElement()||
|+|MsgNb|ISO20022.Camt085001.DocumentNumber5Choice||XmlElement()||
|+|PrcgPos|ISO20022.Camt085001.ProcessingPosition7Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefOwnr),validElement(Ref),validElement(MsgNb),validElement(PrcgPos))|

---

## Value ISO20022.Camt085001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Camt085001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Camt085001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Camt085001.Number3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|String||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lng""",Lng,"""[0-9]{5)"""),validPattern("""Shrt""",Shrt,"""[0-9]{3)"""),validChoice(Lng,Shrt))|

---

## Value ISO20022.Camt085001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Camt085001.PartyIdentification120Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Camt085001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Camt085001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Camt085001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Camt085001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Camt085001.PartyIdentification136


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Camt085001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(Id))|

---

## Enum ISO20022.Camt085001.PendingReason10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBC|Int32||XmlEnum("""INBC""")||
||PRSY|Int32||XmlEnum("""PRSY""")||
||CERT|Int32||XmlEnum("""CERT""")||
||SETS|Int32||XmlEnum("""SETS""")||
||REGT|Int32||XmlEnum("""REGT""")||
||PRCY|Int32||XmlEnum("""PRCY""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LAAW|Int32||XmlEnum("""LAAW""")||
||FROZ|Int32||XmlEnum("""FROZ""")||
||DKNY|Int32||XmlEnum("""DKNY""")||
||DISA|Int32||XmlEnum("""DISA""")||
||DENO|Int32||XmlEnum("""DENO""")||
||CLHT|Int32||XmlEnum("""CLHT""")||
||BOTH|Int32||XmlEnum("""BOTH""")||
||BENO|Int32||XmlEnum("""BENO""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||MINO|Int32||XmlEnum("""MINO""")||
||CPEC|Int32||XmlEnum("""CPEC""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||BATC|Int32||XmlEnum("""BATC""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||REFS|Int32||XmlEnum("""REFS""")||
||NCON|Int32||XmlEnum("""NCON""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||LINK|Int32||XmlEnum("""LINK""")||
||INCA|Int32||XmlEnum("""INCA""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||NMAS|Int32||XmlEnum("""NMAS""")||
||PART|Int32||XmlEnum("""PART""")||
||PREA|Int32||XmlEnum("""PREA""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||NEWI|Int32||XmlEnum("""NEWI""")||
||CHAS|Int32||XmlEnum("""CHAS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||TAMM|Int32||XmlEnum("""TAMM""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||AWSH|Int32||XmlEnum("""AWSH""")||
||REFU|Int32||XmlEnum("""REFU""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Camt085001.PendingReason14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Camt085001.PendingReason26Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Camt085001.PendingReason26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.PendingStatus36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Camt085001.PendingReason14>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Camt085001.PendingStatusAndReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmSts|global::System.Collections.Generic.List<ISO20022.Camt085001.SettlementStatus16Choice>||XmlElement()||
|+|PrcgSts|global::System.Collections.Generic.List<ISO20022.Camt085001.ProcessingStatus66Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SttlmSts""",SttlmSts),validElement(SttlmSts),validList("""PrcgSts""",PrcgSts),validElement(PrcgSts))|

---

## Value ISO20022.Camt085001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt085001.Period7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Camt085001.Period2||XmlElement()||
|+|FrDtTmToDtTm|ISO20022.Camt085001.DateTimePeriod1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validElement(FrDtTmToDtTm),validChoice(FrDtToDt,FrDtTmToDtTm))|

---

## Value ISO20022.Camt085001.PostalAddress1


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

## Value ISO20022.Camt085001.PostalAddress27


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
|+|AdrTp|ISO20022.Camt085001.AddressType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AdrLine""",AdrLine,7),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(AdrTp))|

---

## Value ISO20022.Camt085001.PriorityNumeric4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""Nmrc""",Nmrc,"""[0-9]{4)"""),validChoice(Prtry,Nmrc))|

---

## Enum ISO20022.Camt085001.ProcessingPosition3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFO|Int32||XmlEnum("""INFO""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||WITH|Int32||XmlEnum("""WITH""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Camt085001.ProcessingPosition7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.ProcessingStatus66Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.ProprietaryStatusAndReason6||XmlElement()||
|+|Canc|ISO20022.Camt085001.CancellationStatus14Choice||XmlElement()||
|+|Rpr|ISO20022.Camt085001.RejectionOrRepairStatus38Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Camt085001.AcknowledgedAcceptedStatus21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Canc),validElement(Rpr),validElement(AckdAccptd),validChoice(Prtry,Canc,Rpr,AckdAccptd))|

---

## Value ISO20022.Camt085001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Camt085001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Camt085001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Camt085001.ProxyAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Camt085001.ProxyAccountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Camt085001.ProxyAccountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.References34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrTxId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|IntraBalMvmntId|String||XmlElement()||
|+|IntraPosMvmntId|String||XmlElement()||
|+|SctiesSttlmTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(OthrTxId,PoolId,MktInfrstrctrTxId,AcctSvcrTxId,IntraBalMvmntId,IntraPosMvmntId,SctiesSttlmTxId))|

---

## Value ISO20022.Camt085001.RejectionAndRepairReason32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt085001.RejectionOrRepairReason32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|global::System.Collections.Generic.List<ISO20022.Camt085001.RejectionAndRepairReason32Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cd""",Cd),validElement(Cd))|

---

## Value ISO20022.Camt085001.RejectionOrRepairStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Camt085001.RejectionOrRepairReason32>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Camt085001.RejectionReason33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MUNO|Int32||XmlEnum("""MUNO""")||
||MINO|Int32||XmlEnum("""MINO""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||REFE|Int32||XmlEnum("""REFE""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||MONY|Int32||XmlEnum("""MONY""")||
||VALR|Int32||XmlEnum("""VALR""")||
||INVN|Int32||XmlEnum("""INVN""")||
||INVB|Int32||XmlEnum("""INVB""")||
||INVL|Int32||XmlEnum("""INVL""")||
||LATE|Int32||XmlEnum("""LATE""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||DMON|Int32||XmlEnum("""DMON""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||CASH|Int32||XmlEnum("""CASH""")||

---

## Value ISO20022.Camt085001.SettlementStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.ProprietaryStatusAndReason6||XmlElement()||
|+|Flng|ISO20022.Camt085001.FailingStatus9Choice||XmlElement()||
|+|Pdg|ISO20022.Camt085001.PendingStatus36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Enum ISO20022.Camt085001.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Camt085001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Camt085001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Camt085001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt085001.SystemPartyIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RspnsblPtyId|ISO20022.Camt085001.PartyIdentification136||XmlElement()||
|+|Id|ISO20022.Camt085001.PartyIdentification136||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RspnsblPtyId),validElement(Id))|

---

## Value ISO20022.Camt085001.UpdateType15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt085001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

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

