# colr.020.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr020001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr020001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Colr020001.AlternatePartyIdentification7 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Colr020001.IdentificationType42Choice
    }
    ISO20022.Colr020001.AlternatePartyIdentification7 *-- ISO20022.Colr020001.IdentificationType42Choice
    class ISO20022.Colr020001.AmountAndDirection44 {
        + FXDtls  : ISO20022.Colr020001.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Colr020001.AmountAndDirection44 *-- ISO20022.Colr020001.ForeignExchangeTerms23
    ISO20022.Colr020001.AmountAndDirection44 *-- ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Colr020001.AmountAndDirection44 *-- ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Colr020001.AmountAndDirection49 {
        + FXDtls  : ISO20022.Colr020001.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Colr020001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr020001.AmountAndDirection49 *-- ISO20022.Colr020001.ForeignExchangeTerms23
    ISO20022.Colr020001.AmountAndDirection49 *-- ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Colr020001.AmountAndDirection49 *-- ISO20022.Colr020001.ActiveCurrencyAndAmount
    class ISO20022.Colr020001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Colr020001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Colr020001.BlockChainAddressWallet3 *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.CancellationReason29 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Colr020001.CancellationReason38Choice
    }
    ISO20022.Colr020001.CancellationReason29 *-- ISO20022.Colr020001.CancellationReason38Choice
    class ISO20022.Colr020001.CancellationReason38Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.CancellationReason38Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.CancellationStatus29Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Colr020001.CancellationReason29~
        + NoSpcfdRsn  : String
    }
    ISO20022.Colr020001.CancellationStatus29Choice *-- ISO20022.Colr020001.CancellationReason29
    class ISO20022.Colr020001.CancellationStatus30Choice {
        + Prtry  : ISO20022.Colr020001.ProprietaryStatusAndReason6
        + Rjctd  : ISO20022.Colr020001.RejectionStatus34Choice
        + Pdg  : ISO20022.Colr020001.PendingStatus56Choice
        + Prcd  : ISO20022.Colr020001.ProprietaryReason4
        + Canc  : ISO20022.Colr020001.CancellationStatus29Choice
    }
    ISO20022.Colr020001.CancellationStatus30Choice *-- ISO20022.Colr020001.ProprietaryStatusAndReason6
    ISO20022.Colr020001.CancellationStatus30Choice *-- ISO20022.Colr020001.RejectionStatus34Choice
    ISO20022.Colr020001.CancellationStatus30Choice *-- ISO20022.Colr020001.PendingStatus56Choice
    ISO20022.Colr020001.CancellationStatus30Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.CancellationStatus30Choice *-- ISO20022.Colr020001.CancellationStatus29Choice
    class ISO20022.Colr020001.CancelledStatusReason17Code {
        CANS = 
        CSUB = 
        OTHR = 
        CANI = 
    }
    class ISO20022.Colr020001.CashAccountIdentification5Choice {
        + Prtry  : String
        + IBAN  : String
    }
    class ISO20022.Colr020001.CashMovement7 {
        + TrptyAgtSvcPrvdrCshMvmntId  : String
        + ClntCshMvmntId  : String
        + PosTp  : String
        + CshMvmntApprvd  : String
        + CollMvmnt  : String
        + MvmntSts  : ISO20022.Colr020001.ProprietaryStatusAndReason6
        + CshAcct  : ISO20022.Colr020001.CashAccountIdentification5Choice
        + CshAmt  : ISO20022.Colr020001.ActiveCurrencyAndAmount
        + CshMvmnt  : String
    }
    ISO20022.Colr020001.CashMovement7 *-- ISO20022.Colr020001.ProprietaryStatusAndReason6
    ISO20022.Colr020001.CashMovement7 *-- ISO20022.Colr020001.CashAccountIdentification5Choice
    ISO20022.Colr020001.CashMovement7 *-- ISO20022.Colr020001.ActiveCurrencyAndAmount
    class ISO20022.Colr020001.ClosingDate4Choice {
        + Cd  : ISO20022.Colr020001.Date3Choice
        + Dt  : ISO20022.Colr020001.DateAndDateTime2Choice
    }
    ISO20022.Colr020001.ClosingDate4Choice *-- ISO20022.Colr020001.Date3Choice
    ISO20022.Colr020001.ClosingDate4Choice *-- ISO20022.Colr020001.DateAndDateTime2Choice
    class ISO20022.Colr020001.CollateralAmount14 {
        + UdsptdTx  : ISO20022.Colr020001.AmountAndDirection49
        + ValSght  : ISO20022.Colr020001.AmountAndDirection49
        + Acrd  : ISO20022.Colr020001.AmountAndDirection49
        + Termntn  : ISO20022.Colr020001.AmountAndDirection49
        + Tx  : ISO20022.Colr020001.AmountAndDirection49
    }
    ISO20022.Colr020001.CollateralAmount14 *-- ISO20022.Colr020001.AmountAndDirection49
    ISO20022.Colr020001.CollateralAmount14 *-- ISO20022.Colr020001.AmountAndDirection49
    ISO20022.Colr020001.CollateralAmount14 *-- ISO20022.Colr020001.AmountAndDirection49
    ISO20022.Colr020001.CollateralAmount14 *-- ISO20022.Colr020001.AmountAndDirection49
    ISO20022.Colr020001.CollateralAmount14 *-- ISO20022.Colr020001.AmountAndDirection49
    class ISO20022.Colr020001.CollateralDate2 {
        + SttlmDt  : DateTime
        + ReqdExctnDt  : ISO20022.Colr020001.DateAndDateTime2Choice
        + TradDt  : DateTime
    }
    ISO20022.Colr020001.CollateralDate2 *-- ISO20022.Colr020001.DateAndDateTime2Choice
    class ISO20022.Colr020001.CollateralParameters12 {
        + SttlmApprvd  : String
        + CollApprvd  : String
        + AutomtcAllcn  : String
        + Prty  : ISO20022.Colr020001.GenericIdentification30
        + SttlmPrc  : ISO20022.Colr020001.GenericIdentification30
        + CollSd  : String
        + XpsrTp  : ISO20022.Colr020001.ExposureType23Choice
        + CollInstrTp  : ISO20022.Colr020001.CollateralTransactionType1Choice
    }
    ISO20022.Colr020001.CollateralParameters12 *-- ISO20022.Colr020001.GenericIdentification30
    ISO20022.Colr020001.CollateralParameters12 *-- ISO20022.Colr020001.GenericIdentification30
    ISO20022.Colr020001.CollateralParameters12 *-- ISO20022.Colr020001.ExposureType23Choice
    ISO20022.Colr020001.CollateralParameters12 *-- ISO20022.Colr020001.CollateralTransactionType1Choice
    class ISO20022.Colr020001.CollateralParties8 {
        + TrptyAgt  : ISO20022.Colr020001.PartyIdentification136
        + ClntPtyB  : ISO20022.Colr020001.PartyIdentificationAndAccount193
        + PtyB  : ISO20022.Colr020001.PartyIdentificationAndAccount203
        + ClntPtyA  : ISO20022.Colr020001.PartyIdentificationAndAccount193
        + PtyA  : ISO20022.Colr020001.PartyIdentificationAndAccount202
    }
    ISO20022.Colr020001.CollateralParties8 *-- ISO20022.Colr020001.PartyIdentification136
    ISO20022.Colr020001.CollateralParties8 *-- ISO20022.Colr020001.PartyIdentificationAndAccount193
    ISO20022.Colr020001.CollateralParties8 *-- ISO20022.Colr020001.PartyIdentificationAndAccount203
    ISO20022.Colr020001.CollateralParties8 *-- ISO20022.Colr020001.PartyIdentificationAndAccount193
    ISO20022.Colr020001.CollateralParties8 *-- ISO20022.Colr020001.PartyIdentificationAndAccount202
    class ISO20022.Colr020001.CollateralRole1Code {
        TAKE = 
        GIVE = 
    }
    class ISO20022.Colr020001.CollateralTransactionType1Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.CollateralTransactionType1Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.CollateralTransactionType1Code {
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
    class ISO20022.Colr020001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Colr020001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Colr020001.Date3Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.Date3Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr020001.DateType2Code {
        OPEN = 
    }
    class ISO20022.Colr020001.DealTransactionDetails7 {
        + DealDtlsAmt  : ISO20022.Colr020001.CollateralAmount14
        + ClsgDt  : ISO20022.Colr020001.ClosingDate4Choice
    }
    ISO20022.Colr020001.DealTransactionDetails7 *-- ISO20022.Colr020001.CollateralAmount14
    ISO20022.Colr020001.DealTransactionDetails7 *-- ISO20022.Colr020001.ClosingDate4Choice
    class ISO20022.Colr020001.ExposureType14Code {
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
    class ISO20022.Colr020001.ExposureType23Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.ExposureType23Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Colr020001.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Colr020001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Colr020001.ForeignExchangeTerms23 *-- ISO20022.Colr020001.ActiveCurrencyAndAmount
    class ISO20022.Colr020001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr020001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr020001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Colr020001.IdentificationType42Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.IdentificationType42Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.MatchingStatus33Choice {
        + Prtry  : ISO20022.Colr020001.ProprietaryStatusAndReason6
        + Umtchd  : ISO20022.Colr020001.UnmatchedStatus22Choice
        + Mtchd  : ISO20022.Colr020001.ProprietaryReason4
    }
    ISO20022.Colr020001.MatchingStatus33Choice *-- ISO20022.Colr020001.ProprietaryStatusAndReason6
    ISO20022.Colr020001.MatchingStatus33Choice *-- ISO20022.Colr020001.UnmatchedStatus22Choice
    ISO20022.Colr020001.MatchingStatus33Choice *-- ISO20022.Colr020001.ProprietaryReason4
    class ISO20022.Colr020001.NameAndAddress5 {
        + Adr  : ISO20022.Colr020001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Colr020001.NameAndAddress5 *-- ISO20022.Colr020001.PostalAddress1
    class ISO20022.Colr020001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Colr020001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Colr020001.OtherIdentification1 {
        + Tp  : ISO20022.Colr020001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Colr020001.OtherIdentification1 *-- ISO20022.Colr020001.IdentificationSource3Choice
    class ISO20022.Colr020001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Colr020001.PartyIdentification120Choice {
        + NmAndAdr  : ISO20022.Colr020001.NameAndAddress5
        + PrtryId  : ISO20022.Colr020001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr020001.PartyIdentification120Choice *-- ISO20022.Colr020001.NameAndAddress5
    ISO20022.Colr020001.PartyIdentification120Choice *-- ISO20022.Colr020001.GenericIdentification36
    class ISO20022.Colr020001.PartyIdentification136 {
        + LEI  : String
        + Id  : ISO20022.Colr020001.PartyIdentification120Choice
    }
    ISO20022.Colr020001.PartyIdentification136 *-- ISO20022.Colr020001.PartyIdentification120Choice
    class ISO20022.Colr020001.PartyIdentificationAndAccount193 {
        + AltrnId  : ISO20022.Colr020001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr020001.PartyIdentification120Choice
    }
    ISO20022.Colr020001.PartyIdentificationAndAccount193 *-- ISO20022.Colr020001.AlternatePartyIdentification7
    ISO20022.Colr020001.PartyIdentificationAndAccount193 *-- ISO20022.Colr020001.PartyIdentification120Choice
    class ISO20022.Colr020001.PartyIdentificationAndAccount202 {
        + PtyCpcty  : ISO20022.Colr020001.TradingPartyCapacity5Choice
        + AcctOwnr  : ISO20022.Colr020001.PartyIdentification136
        + BlckChainAdrOrWllt  : ISO20022.Colr020001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr020001.SecuritiesAccount19
        + AltrnId  : ISO20022.Colr020001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr020001.PartyIdentification120Choice
    }
    ISO20022.Colr020001.PartyIdentificationAndAccount202 *-- ISO20022.Colr020001.TradingPartyCapacity5Choice
    ISO20022.Colr020001.PartyIdentificationAndAccount202 *-- ISO20022.Colr020001.PartyIdentification136
    ISO20022.Colr020001.PartyIdentificationAndAccount202 *-- ISO20022.Colr020001.BlockChainAddressWallet3
    ISO20022.Colr020001.PartyIdentificationAndAccount202 *-- ISO20022.Colr020001.SecuritiesAccount19
    ISO20022.Colr020001.PartyIdentificationAndAccount202 *-- ISO20022.Colr020001.AlternatePartyIdentification7
    ISO20022.Colr020001.PartyIdentificationAndAccount202 *-- ISO20022.Colr020001.PartyIdentification120Choice
    class ISO20022.Colr020001.PartyIdentificationAndAccount203 {
        + PtyCpcty  : ISO20022.Colr020001.TradingPartyCapacity5Choice
        + BlckChainAdrOrWllt  : ISO20022.Colr020001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr020001.SecuritiesAccount19
        + AltrnId  : ISO20022.Colr020001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr020001.PartyIdentification120Choice
    }
    ISO20022.Colr020001.PartyIdentificationAndAccount203 *-- ISO20022.Colr020001.TradingPartyCapacity5Choice
    ISO20022.Colr020001.PartyIdentificationAndAccount203 *-- ISO20022.Colr020001.BlockChainAddressWallet3
    ISO20022.Colr020001.PartyIdentificationAndAccount203 *-- ISO20022.Colr020001.SecuritiesAccount19
    ISO20022.Colr020001.PartyIdentificationAndAccount203 *-- ISO20022.Colr020001.AlternatePartyIdentification7
    ISO20022.Colr020001.PartyIdentificationAndAccount203 *-- ISO20022.Colr020001.PartyIdentification120Choice
    class ISO20022.Colr020001.PendingReason17Code {
        CONF = 
    }
    class ISO20022.Colr020001.PendingReason27 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Colr020001.PendingReason52Choice
    }
    ISO20022.Colr020001.PendingReason27 *-- ISO20022.Colr020001.PendingReason52Choice
    class ISO20022.Colr020001.PendingReason52Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.PendingReason52Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.PendingStatus56Choice {
        + Rsn  : ISO20022.Colr020001.PendingReason27
        + NoSpcfdRsn  : String
    }
    ISO20022.Colr020001.PendingStatus56Choice *-- ISO20022.Colr020001.PendingReason27
    class ISO20022.Colr020001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Colr020001.ProcessingStatus82Choice {
        + Prtry  : ISO20022.Colr020001.ProprietaryStatusAndReason6
        + CxlReq  : ISO20022.Colr020001.ProprietaryReason4
        + PdgCxl  : ISO20022.Colr020001.PendingStatus56Choice
        + Canc  : ISO20022.Colr020001.CancellationStatus29Choice
        + Rjctd  : ISO20022.Colr020001.RejectionStatus33Choice
        + Futr  : ISO20022.Colr020001.ProprietaryReason4
        + Prcd  : ISO20022.Colr020001.ProprietaryReason4
    }
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.ProprietaryStatusAndReason6
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.PendingStatus56Choice
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.CancellationStatus29Choice
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.RejectionStatus33Choice
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.ProcessingStatus82Choice *-- ISO20022.Colr020001.ProprietaryReason4
    class ISO20022.Colr020001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Colr020001.GenericIdentification30
    }
    ISO20022.Colr020001.ProprietaryReason4 *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Colr020001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Colr020001.GenericIdentification30
    }
    ISO20022.Colr020001.ProprietaryStatusAndReason6 *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.ProprietaryStatusAndReason6 *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.Quantity51Choice {
        + OrgnlAndCurFace  : ISO20022.Colr020001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Colr020001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Colr020001.Quantity51Choice *-- ISO20022.Colr020001.OriginalAndCurrentQuantities1
    ISO20022.Colr020001.Quantity51Choice *-- ISO20022.Colr020001.FinancialInstrumentQuantity33Choice
    class ISO20022.Colr020001.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Colr020001.RejectionReason39Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.RejectionReason39Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.RejectionReason40Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.RejectionReason40Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.RejectionReason54 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Colr020001.RejectionReason39Choice
    }
    ISO20022.Colr020001.RejectionReason54 *-- ISO20022.Colr020001.RejectionReason39Choice
    class ISO20022.Colr020001.RejectionReason55 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Colr020001.RejectionReason40Choice
    }
    ISO20022.Colr020001.RejectionReason55 *-- ISO20022.Colr020001.RejectionReason40Choice
    class ISO20022.Colr020001.RejectionReason62Code {
        CTRA = 
        NFCA = 
        NRJN = 
        ICTT = 
        TABC = 
        NRGM = 
        TXAC = 
        REPA = 
        TMAC = 
        IRIT = 
        IPBI = 
        IEXT = 
        IESP = 
        NCRR = 
        DDAT = 
        DTRD = 
        TERM = 
        CSAC = 
        DCBR = 
        LBDR = 
        SEPR = 
        REDT = 
        SAFB = 
        SAFA = 
        LATE = 
        ITPA = 
        PTYB = 
        PTYA = 
        IIND = 
        CCTI = 
        CCIX = 
        ADEA = 
        REFE = 
    }
    class ISO20022.Colr020001.RejectionReason63Code {
        NRJN = 
        RREP = 
        RSET = 
        DPRG = 
        DCAN = 
        REDT = 
        SAFB = 
        SAFA = 
        ITPA = 
        LATE = 
        PTYB = 
        PTYA = 
        IIND = 
        CCTI = 
        CCIX = 
        ADEA = 
        REFE = 
    }
    class ISO20022.Colr020001.RejectionStatus33Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Colr020001.RejectionReason54~
        + NoSpcfdRsn  : String
    }
    ISO20022.Colr020001.RejectionStatus33Choice *-- ISO20022.Colr020001.RejectionReason54
    class ISO20022.Colr020001.RejectionStatus34Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Colr020001.RejectionReason55~
        + NoSpcfdRsn  : String
    }
    ISO20022.Colr020001.RejectionStatus34Choice *-- ISO20022.Colr020001.RejectionReason55
    class ISO20022.Colr020001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Colr020001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Colr020001.SecuritiesAccount19 *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.SecuritiesMovement8 {
        + MrgndVal  : ISO20022.Colr020001.AmountAndDirection44
        + TrptyAgtSvcPrvdrSctiesMvmntId  : String
        + ClntSctiesMvmntId  : String
        + BlckChainAdrOrWllt  : ISO20022.Colr020001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr020001.SecuritiesAccount19
        + PosTp  : String
        + SctiesMvmntsApprvd  : String
        + CollMvmnt  : String
        + MvmntSts  : ISO20022.Colr020001.SecuritiesMovementStatus1Choice
        + SctiesQty  : ISO20022.Colr020001.Quantity51Choice
        + FinInstrmId  : ISO20022.Colr020001.SecurityIdentification19
        + SctiesMvmntTp  : String
    }
    ISO20022.Colr020001.SecuritiesMovement8 *-- ISO20022.Colr020001.AmountAndDirection44
    ISO20022.Colr020001.SecuritiesMovement8 *-- ISO20022.Colr020001.BlockChainAddressWallet3
    ISO20022.Colr020001.SecuritiesMovement8 *-- ISO20022.Colr020001.SecuritiesAccount19
    ISO20022.Colr020001.SecuritiesMovement8 *-- ISO20022.Colr020001.SecuritiesMovementStatus1Choice
    ISO20022.Colr020001.SecuritiesMovement8 *-- ISO20022.Colr020001.Quantity51Choice
    ISO20022.Colr020001.SecuritiesMovement8 *-- ISO20022.Colr020001.SecurityIdentification19
    class ISO20022.Colr020001.SecuritiesMovementStatus1Choice {
        + Wait  : ISO20022.Colr020001.ProprietaryReason4
        + Tax  : ISO20022.Colr020001.ProprietaryReason4
        + Elgblty  : ISO20022.Colr020001.ProprietaryReason4
        + MnlyAccptd  : ISO20022.Colr020001.ProprietaryReason4
        + Pdg  : ISO20022.Colr020001.ProprietaryReason4
        + Futr  : ISO20022.Colr020001.ProprietaryReason4
        + Excld  : ISO20022.Colr020001.ProprietaryReason4
        + Ccy  : ISO20022.Colr020001.ProprietaryReason4
        + Csh  : ISO20022.Colr020001.ProprietaryReason4
        + Amt  : ISO20022.Colr020001.ProprietaryReason4
    }
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    ISO20022.Colr020001.SecuritiesMovementStatus1Choice *-- ISO20022.Colr020001.ProprietaryReason4
    class ISO20022.Colr020001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Colr020001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Colr020001.SecurityIdentification19 *-- ISO20022.Colr020001.OtherIdentification1
    class ISO20022.Colr020001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr020001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr020001.SupplementaryData1 *-- ISO20022.Colr020001.SupplementaryDataEnvelope1
    class ISO20022.Colr020001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Colr020001.TradingCapacity7Code {
        PRIN = 
        AGEN = 
    }
    class ISO20022.Colr020001.TradingPartyCapacity5Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.TradingPartyCapacity5Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.TransactionIdentifications46 {
        + CmonTxId  : String
        + CtrPtyCollTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + ClntCollTxId  : String
        + ClntCollInstrId  : String
    }
    class ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr020001.SupplementaryData1~
        # CshMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr020001.CashMovement7~
        # SctiesMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr020001.SecuritiesMovement8~
        # DealTxDt  : ISO20022.Colr020001.CollateralDate2
        # DealTxDtls  : ISO20022.Colr020001.DealTransactionDetails7
        # CollPties  : ISO20022.Colr020001.CollateralParties8
        # GnlParams  : ISO20022.Colr020001.CollateralParameters12
        # CxlPrcgSts  : ISO20022.Colr020001.CancellationStatus30Choice
        # MtchgSts  : ISO20022.Colr020001.MatchingStatus33Choice
        # InstrPrcgSts  : ISO20022.Colr020001.ProcessingStatus82Choice
        # Pgntn  : ISO20022.Colr020001.Pagination1
        # CxlReqRef  : String
        # TxInstrId  : ISO20022.Colr020001.TransactionIdentifications46
    }
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.SupplementaryData1
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CashMovement7
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.SecuritiesMovement8
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CollateralDate2
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.DealTransactionDetails7
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CollateralParties8
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CollateralParameters12
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CancellationStatus30Choice
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.MatchingStatus33Choice
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.ProcessingStatus82Choice
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.Pagination1
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.TransactionIdentifications46
    class ISO20022.Colr020001.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Colr020001.UnmatchedReason15Code {
        SEPR = 
        TENO = 
        CRYD = 
        LBKD = 
        CSAC = 
        PYFQ = 
        INPD = 
        TERM = 
        TFRT = 
        CMIS = 
        REDT = 
        DTRD = 
        EXPO = 
        EGSP = 
        MNTP = 
        TXAM = 
        TXCY = 
        TMCY = 
        RATE = 
        RITP = 
        SPRD = 
        OFRF = 
        OPTP = 
        TMOP = 
        DCBS = 
        CPCA = 
    }
    class ISO20022.Colr020001.UnmatchedReason21 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Colr020001.UnmatchedReason30Choice
    }
    ISO20022.Colr020001.UnmatchedReason21 *-- ISO20022.Colr020001.UnmatchedReason30Choice
    class ISO20022.Colr020001.UnmatchedReason30Choice {
        + Prtry  : ISO20022.Colr020001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr020001.UnmatchedReason30Choice *-- ISO20022.Colr020001.GenericIdentification30
    class ISO20022.Colr020001.UnmatchedStatus22Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Colr020001.UnmatchedReason21~
        + NoSpcfdRsn  : String
    }
    ISO20022.Colr020001.UnmatchedStatus22Choice *-- ISO20022.Colr020001.UnmatchedReason21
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

## Value ISO20022.Colr020001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Colr020001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Colr020001.AlternatePartyIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Colr020001.IdentificationType42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Colr020001.AmountAndDirection44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Colr020001.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Colr020001.AmountAndDirection49


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Colr020001.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Colr020001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Colr020001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Colr020001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr020001.CancellationReason29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Colr020001.CancellationReason38Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Colr020001.CancellationReason38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.CancellationStatus29Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Colr020001.CancellationReason29>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Colr020001.CancellationStatus30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.ProprietaryStatusAndReason6||XmlElement()||
|+|Rjctd|ISO20022.Colr020001.RejectionStatus34Choice||XmlElement()||
|+|Pdg|ISO20022.Colr020001.PendingStatus56Choice||XmlElement()||
|+|Prcd|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Canc|ISO20022.Colr020001.CancellationStatus29Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Rjctd),validElement(Pdg),validElement(Prcd),validElement(Canc),validChoice(Prtry,Rjctd,Pdg,Prcd,Canc))|

---

## Enum ISO20022.Colr020001.CancelledStatusReason17Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CANS|Int32||XmlEnum("""CANS""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Colr020001.CashAccountIdentification5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,IBAN))|

---

## Value ISO20022.Colr020001.CashMovement7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgtSvcPrvdrCshMvmntId|String||XmlElement()||
|+|ClntCshMvmntId|String||XmlElement()||
|+|PosTp|String||XmlElement()||
|+|CshMvmntApprvd|String||XmlElement()||
|+|CollMvmnt|String||XmlElement()||
|+|MvmntSts|ISO20022.Colr020001.ProprietaryStatusAndReason6||XmlElement()||
|+|CshAcct|ISO20022.Colr020001.CashAccountIdentification5Choice||XmlElement()||
|+|CshAmt|ISO20022.Colr020001.ActiveCurrencyAndAmount||XmlElement()||
|+|CshMvmnt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MvmntSts),validElement(CshAcct),validElement(CshAmt))|

---

## Value ISO20022.Colr020001.ClosingDate4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Colr020001.Date3Choice||XmlElement()||
|+|Dt|ISO20022.Colr020001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Colr020001.CollateralAmount14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UdsptdTx|ISO20022.Colr020001.AmountAndDirection49||XmlElement()||
|+|ValSght|ISO20022.Colr020001.AmountAndDirection49||XmlElement()||
|+|Acrd|ISO20022.Colr020001.AmountAndDirection49||XmlElement()||
|+|Termntn|ISO20022.Colr020001.AmountAndDirection49||XmlElement()||
|+|Tx|ISO20022.Colr020001.AmountAndDirection49||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UdsptdTx),validElement(ValSght),validElement(Acrd),validElement(Termntn),validElement(Tx))|

---

## Value ISO20022.Colr020001.CollateralDate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmDt|DateTime||XmlElement()||
|+|ReqdExctnDt|ISO20022.Colr020001.DateAndDateTime2Choice||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqdExctnDt))|

---

## Value ISO20022.Colr020001.CollateralParameters12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmApprvd|String||XmlElement()||
|+|CollApprvd|String||XmlElement()||
|+|AutomtcAllcn|String||XmlElement()||
|+|Prty|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|SttlmPrc|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|CollSd|String||XmlElement()||
|+|XpsrTp|ISO20022.Colr020001.ExposureType23Choice||XmlElement()||
|+|CollInstrTp|ISO20022.Colr020001.CollateralTransactionType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prty),validElement(SttlmPrc),validElement(XpsrTp),validElement(CollInstrTp))|

---

## Value ISO20022.Colr020001.CollateralParties8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|ISO20022.Colr020001.PartyIdentification136||XmlElement()||
|+|ClntPtyB|ISO20022.Colr020001.PartyIdentificationAndAccount193||XmlElement()||
|+|PtyB|ISO20022.Colr020001.PartyIdentificationAndAccount203||XmlElement()||
|+|ClntPtyA|ISO20022.Colr020001.PartyIdentificationAndAccount193||XmlElement()||
|+|PtyA|ISO20022.Colr020001.PartyIdentificationAndAccount202||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyAgt),validElement(ClntPtyB),validElement(PtyB),validElement(ClntPtyA),validElement(PtyA))|

---

## Enum ISO20022.Colr020001.CollateralRole1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||GIVE|Int32||XmlEnum("""GIVE""")||

---

## Value ISO20022.Colr020001.CollateralTransactionType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr020001.CollateralTransactionType1Code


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

## Enum ISO20022.Colr020001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Enum ISO20022.Colr020001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Colr020001.Date3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Enum ISO20022.Colr020001.DateType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Value ISO20022.Colr020001.DealTransactionDetails7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DealDtlsAmt|ISO20022.Colr020001.CollateralAmount14||XmlElement()||
|+|ClsgDt|ISO20022.Colr020001.ClosingDate4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DealDtlsAmt),validElement(ClsgDt))|

---

## Type ISO20022.Colr020001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyCollTxInstrPrcgStsAdvc|ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyCollTxInstrPrcgStsAdvc))|

---

## Enum ISO20022.Colr020001.ExposureType14Code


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

## Value ISO20022.Colr020001.ExposureType23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Colr020001.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Colr020001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr020001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Colr020001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr020001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.IdentificationType42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.MatchingStatus33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.ProprietaryStatusAndReason6||XmlElement()||
|+|Umtchd|ISO20022.Colr020001.UnmatchedStatus22Choice||XmlElement()||
|+|Mtchd|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Umtchd),validElement(Mtchd),validChoice(Prtry,Umtchd,Mtchd))|

---

## Value ISO20022.Colr020001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr020001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Colr020001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Colr020001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr020001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Colr020001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr020001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Colr020001.PartyIdentification120Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr020001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Colr020001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr020001.PartyIdentification136


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr020001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr020001.PartyIdentificationAndAccount193


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|ISO20022.Colr020001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr020001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr020001.PartyIdentificationAndAccount202


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Colr020001.TradingPartyCapacity5Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Colr020001.PartyIdentification136||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr020001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr020001.SecuritiesAccount19||XmlElement()||
|+|AltrnId|ISO20022.Colr020001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr020001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr020001.PartyIdentificationAndAccount203


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Colr020001.TradingPartyCapacity5Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr020001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr020001.SecuritiesAccount19||XmlElement()||
|+|AltrnId|ISO20022.Colr020001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr020001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Enum ISO20022.Colr020001.PendingReason17Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CONF|Int32||XmlEnum("""CONF""")||

---

## Value ISO20022.Colr020001.PendingReason27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Colr020001.PendingReason52Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Colr020001.PendingReason52Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.PendingStatus56Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|ISO20022.Colr020001.PendingReason27||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Colr020001.PostalAddress1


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

## Value ISO20022.Colr020001.ProcessingStatus82Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.ProprietaryStatusAndReason6||XmlElement()||
|+|CxlReq|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|PdgCxl|ISO20022.Colr020001.PendingStatus56Choice||XmlElement()||
|+|Canc|ISO20022.Colr020001.CancellationStatus29Choice||XmlElement()||
|+|Rjctd|ISO20022.Colr020001.RejectionStatus33Choice||XmlElement()||
|+|Futr|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Prcd|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(CxlReq),validElement(PdgCxl),validElement(Canc),validElement(Rjctd),validElement(Futr),validElement(Prcd),validChoice(Prtry,CxlReq,PdgCxl,Canc,Rjctd,Futr,Prcd))|

---

## Value ISO20022.Colr020001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Colr020001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Colr020001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Colr020001.Quantity51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Colr020001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Colr020001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Enum ISO20022.Colr020001.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Colr020001.RejectionReason39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.RejectionReason40Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.RejectionReason54


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Colr020001.RejectionReason39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Colr020001.RejectionReason55


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Colr020001.RejectionReason40Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Colr020001.RejectionReason62Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTRA|Int32||XmlEnum("""CTRA""")||
||NFCA|Int32||XmlEnum("""NFCA""")||
||NRJN|Int32||XmlEnum("""NRJN""")||
||ICTT|Int32||XmlEnum("""ICTT""")||
||TABC|Int32||XmlEnum("""TABC""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||TXAC|Int32||XmlEnum("""TXAC""")||
||REPA|Int32||XmlEnum("""REPA""")||
||TMAC|Int32||XmlEnum("""TMAC""")||
||IRIT|Int32||XmlEnum("""IRIT""")||
||IPBI|Int32||XmlEnum("""IPBI""")||
||IEXT|Int32||XmlEnum("""IEXT""")||
||IESP|Int32||XmlEnum("""IESP""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||TERM|Int32||XmlEnum("""TERM""")||
||CSAC|Int32||XmlEnum("""CSAC""")||
||DCBR|Int32||XmlEnum("""DCBR""")||
||LBDR|Int32||XmlEnum("""LBDR""")||
||SEPR|Int32||XmlEnum("""SEPR""")||
||REDT|Int32||XmlEnum("""REDT""")||
||SAFB|Int32||XmlEnum("""SAFB""")||
||SAFA|Int32||XmlEnum("""SAFA""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ITPA|Int32||XmlEnum("""ITPA""")||
||PTYB|Int32||XmlEnum("""PTYB""")||
||PTYA|Int32||XmlEnum("""PTYA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||CCTI|Int32||XmlEnum("""CCTI""")||
||CCIX|Int32||XmlEnum("""CCIX""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||REFE|Int32||XmlEnum("""REFE""")||

---

## Enum ISO20022.Colr020001.RejectionReason63Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRJN|Int32||XmlEnum("""NRJN""")||
||RREP|Int32||XmlEnum("""RREP""")||
||RSET|Int32||XmlEnum("""RSET""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||REDT|Int32||XmlEnum("""REDT""")||
||SAFB|Int32||XmlEnum("""SAFB""")||
||SAFA|Int32||XmlEnum("""SAFA""")||
||ITPA|Int32||XmlEnum("""ITPA""")||
||LATE|Int32||XmlEnum("""LATE""")||
||PTYB|Int32||XmlEnum("""PTYB""")||
||PTYA|Int32||XmlEnum("""PTYA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||CCTI|Int32||XmlEnum("""CCTI""")||
||CCIX|Int32||XmlEnum("""CCIX""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||REFE|Int32||XmlEnum("""REFE""")||

---

## Value ISO20022.Colr020001.RejectionStatus33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Colr020001.RejectionReason54>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Colr020001.RejectionStatus34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Colr020001.RejectionReason55>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Colr020001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr020001.SecuritiesMovement8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MrgndVal|ISO20022.Colr020001.AmountAndDirection44||XmlElement()||
|+|TrptyAgtSvcPrvdrSctiesMvmntId|String||XmlElement()||
|+|ClntSctiesMvmntId|String||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr020001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr020001.SecuritiesAccount19||XmlElement()||
|+|PosTp|String||XmlElement()||
|+|SctiesMvmntsApprvd|String||XmlElement()||
|+|CollMvmnt|String||XmlElement()||
|+|MvmntSts|ISO20022.Colr020001.SecuritiesMovementStatus1Choice||XmlElement()||
|+|SctiesQty|ISO20022.Colr020001.Quantity51Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Colr020001.SecurityIdentification19||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MrgndVal),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(MvmntSts),validElement(SctiesQty),validElement(FinInstrmId))|

---

## Value ISO20022.Colr020001.SecuritiesMovementStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Wait|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Tax|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Elgblty|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|MnlyAccptd|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Pdg|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Futr|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Excld|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Ccy|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Csh|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
|+|Amt|ISO20022.Colr020001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Wait),validElement(Tax),validElement(Elgblty),validElement(MnlyAccptd),validElement(Pdg),validElement(Futr),validElement(Excld),validElement(Ccy),validElement(Csh),validElement(Amt),validChoice(Wait,Tax,Elgblty,MnlyAccptd,Pdg,Futr,Excld,Ccy,Csh,Amt))|

---

## Value ISO20022.Colr020001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Colr020001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Colr020001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr020001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr020001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Colr020001.TradingCapacity7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIN|Int32||XmlEnum("""PRIN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Value ISO20022.Colr020001.TradingPartyCapacity5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.TransactionIdentifications46


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmonTxId|String||XmlElement()||
|+|CtrPtyCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|ClntCollTxId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr020001.SupplementaryData1>||XmlElement()||
|#|CshMvmnt|global::System.Collections.Generic.List<ISO20022.Colr020001.CashMovement7>||XmlElement()||
|#|SctiesMvmnt|global::System.Collections.Generic.List<ISO20022.Colr020001.SecuritiesMovement8>||XmlElement()||
|#|DealTxDt|ISO20022.Colr020001.CollateralDate2||XmlElement()||
|#|DealTxDtls|ISO20022.Colr020001.DealTransactionDetails7||XmlElement()||
|#|CollPties|ISO20022.Colr020001.CollateralParties8||XmlElement()||
|#|GnlParams|ISO20022.Colr020001.CollateralParameters12||XmlElement()||
|#|CxlPrcgSts|ISO20022.Colr020001.CancellationStatus30Choice||XmlElement()||
|#|MtchgSts|ISO20022.Colr020001.MatchingStatus33Choice||XmlElement()||
|#|InstrPrcgSts|ISO20022.Colr020001.ProcessingStatus82Choice||XmlElement()||
|#|Pgntn|ISO20022.Colr020001.Pagination1||XmlElement()||
|#|CxlReqRef|String||XmlElement()||
|#|TxInstrId|ISO20022.Colr020001.TransactionIdentifications46||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""CshMvmnt""",CshMvmnt),validElement(CshMvmnt),validList("""SctiesMvmnt""",SctiesMvmnt),validElement(SctiesMvmnt),validElement(DealTxDt),validElement(DealTxDtls),validElement(CollPties),validElement(GnlParams),validElement(CxlPrcgSts),validElement(MtchgSts),validElement(InstrPrcgSts),validElement(Pgntn),validElement(TxInstrId))|

---

## Enum ISO20022.Colr020001.TypeOfIdentification1Code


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

## Enum ISO20022.Colr020001.UnmatchedReason15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SEPR|Int32||XmlEnum("""SEPR""")||
||TENO|Int32||XmlEnum("""TENO""")||
||CRYD|Int32||XmlEnum("""CRYD""")||
||LBKD|Int32||XmlEnum("""LBKD""")||
||CSAC|Int32||XmlEnum("""CSAC""")||
||PYFQ|Int32||XmlEnum("""PYFQ""")||
||INPD|Int32||XmlEnum("""INPD""")||
||TERM|Int32||XmlEnum("""TERM""")||
||TFRT|Int32||XmlEnum("""TFRT""")||
||CMIS|Int32||XmlEnum("""CMIS""")||
||REDT|Int32||XmlEnum("""REDT""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||EXPO|Int32||XmlEnum("""EXPO""")||
||EGSP|Int32||XmlEnum("""EGSP""")||
||MNTP|Int32||XmlEnum("""MNTP""")||
||TXAM|Int32||XmlEnum("""TXAM""")||
||TXCY|Int32||XmlEnum("""TXCY""")||
||TMCY|Int32||XmlEnum("""TMCY""")||
||RATE|Int32||XmlEnum("""RATE""")||
||RITP|Int32||XmlEnum("""RITP""")||
||SPRD|Int32||XmlEnum("""SPRD""")||
||OFRF|Int32||XmlEnum("""OFRF""")||
||OPTP|Int32||XmlEnum("""OPTP""")||
||TMOP|Int32||XmlEnum("""TMOP""")||
||DCBS|Int32||XmlEnum("""DCBS""")||
||CPCA|Int32||XmlEnum("""CPCA""")||

---

## Value ISO20022.Colr020001.UnmatchedReason21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Colr020001.UnmatchedReason30Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Colr020001.UnmatchedReason30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr020001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr020001.UnmatchedStatus22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Colr020001.UnmatchedReason21>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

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

