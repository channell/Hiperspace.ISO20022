# acmt.003.001.08
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Acmt003001.Account23 {
        + RltdAcctDtls  : ISO20022.Acmt003001.GenericIdentification1
        + AcctId  : String
    }
    ISO20022.Acmt003001.Account23 *-- ISO20022.Acmt003001.GenericIdentification1
    class ISO20022.Acmt003001.Account32 {
        + AcctSvcr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Id  : String
    }
    ISO20022.Acmt003001.Account32 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.AccountDesignation1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.AccountDesignation1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.AccountIdentification4Choice {
        + Othr  : ISO20022.Acmt003001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Acmt003001.AccountIdentification4Choice *-- ISO20022.Acmt003001.GenericAccountIdentification1
    class ISO20022.Acmt003001.AccountIdentificationAndName5 {
        + Nm  : String
        + Id  : ISO20022.Acmt003001.AccountIdentification4Choice
    }
    ISO20022.Acmt003001.AccountIdentificationAndName5 *-- ISO20022.Acmt003001.AccountIdentification4Choice
    class ISO20022.Acmt003001.AccountModificationInstructionV08 {
        # MsgId  : ISO20022.Acmt003001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.Extension1~
        + MktPrctcVrsn  : ISO20022.Acmt003001.MarketPracticeVersion1
        + ModfdAddtlInf  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope45~
        + ModfdSvcLvlAgrmt  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope44~
        + ModfdCshSttlm  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CashSettlement4~
        + ModfdWdrwlInvstmtPlan  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope41~
        + ModfdSvgsInvstmtPlan  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope41~
        + ModfdIsseAllcn  : ISO20022.Acmt003001.ModificationScope21
        + ModfdPlcmnt  : ISO20022.Acmt003001.ModificationScope43
        + ModfdIntrmies  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope40~
        + ModfdAcctPties  : global::System.Collections.Generic.List~ISO20022.Acmt003001.AccountParties18~
        + ModfdInvstmtAcct  : ISO20022.Acmt003001.InvestmentAccount75
        + InvstmtAcctSelctn  : ISO20022.Acmt003001.AccountSelection3Choice
        + InstrDtls  : ISO20022.Acmt003001.InvestmentAccountModification4
        + PrvsRef  : ISO20022.Acmt003001.AdditionalReference13
    }
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.MessageIdentification1
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.Extension1
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.MarketPracticeVersion1
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope45
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope44
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.CashSettlement4
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope41
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope41
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope21
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope43
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.ModificationScope40
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.AccountParties18
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.InvestmentAccount75
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.AccountSelection3Choice
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.InvestmentAccountModification4
    ISO20022.Acmt003001.AccountModificationInstructionV08 *-- ISO20022.Acmt003001.AdditionalReference13
    class ISO20022.Acmt003001.AccountOwner3Choice {
        + OrgOwnrId  : ISO20022.Acmt003001.PartyIdentification220
        + IndvOwnrId  : ISO20022.Acmt003001.IndividualPersonIdentification3Choice
    }
    ISO20022.Acmt003001.AccountOwner3Choice *-- ISO20022.Acmt003001.PartyIdentification220
    ISO20022.Acmt003001.AccountOwner3Choice *-- ISO20022.Acmt003001.IndividualPersonIdentification3Choice
    class ISO20022.Acmt003001.AccountOwnershipType4Code {
        SIGL = 
        RGIC = 
        ONIS = 
        NFPO = 
        NOMI = 
        LLCO = 
        JOIN = 
        COMO = 
        JOIT = 
        GOVO = 
        TRUS = 
        PART = 
        EURE = 
        CUST = 
        CORP = 
        ENTR = 
        LIPA = 
        UNCO = 
    }
    class ISO20022.Acmt003001.AccountParties13Choice {
        + JntOwnr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + Nmnee  : ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
        + Trstee  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + PmryOwnr  : ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    }
    ISO20022.Acmt003001.AccountParties13Choice *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties13Choice *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties13Choice *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties13Choice *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    class ISO20022.Acmt003001.AccountParties18 {
        + RegdShrhldrNm  : ISO20022.Acmt003001.RegisteredShareholderName1Choice
        + Prtctr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + SnrMggOffcl  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + Sttlr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + Grntr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + OthrPty  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ExtendedParty15~
        + Admstr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + SucssrOnDth  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + CtdnForMnr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + LglGuardn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + PwrOfAttny  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + Bnfcry  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + ScndryOwnr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17~
        + PrncplAcctPty  : ISO20022.Acmt003001.AccountParties13Choice
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.RegisteredShareholderName1Choice
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.ExtendedParty15
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    ISO20022.Acmt003001.AccountParties18 *-- ISO20022.Acmt003001.AccountParties13Choice
    class ISO20022.Acmt003001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Acmt003001.AccountSelection3Choice {
        + OthrAcctSelctnData  : ISO20022.Acmt003001.InvestmentAccount76
        + AcctId  : String
    }
    ISO20022.Acmt003001.AccountSelection3Choice *-- ISO20022.Acmt003001.InvestmentAccount76
    class ISO20022.Acmt003001.AccountStatusUpdateInstruction1 {
        + UpdInstrRsn  : ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1Choice
        + UpdInstr  : ISO20022.Acmt003001.AccountStatusUpdateInstruction1Choice
    }
    ISO20022.Acmt003001.AccountStatusUpdateInstruction1 *-- ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1Choice
    ISO20022.Acmt003001.AccountStatusUpdateInstruction1 *-- ISO20022.Acmt003001.AccountStatusUpdateInstruction1Choice
    class ISO20022.Acmt003001.AccountStatusUpdateInstruction1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt003001.AccountStatusUpdateInstruction1Choice *-- ISO20022.Acmt003001.GenericIdentification36
    class ISO20022.Acmt003001.AccountStatusUpdateInstruction1Code {
        REAC = 
        CLOS = 
    }
    class ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt003001.AccountStatusUpdateInstructionReason2Choice
    }
    ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1 *-- ISO20022.Acmt003001.AccountStatusUpdateInstructionReason2Choice
    class ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1Choice *-- ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1
    class ISO20022.Acmt003001.AccountStatusUpdateInstructionReason2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt003001.AccountStatusUpdateInstructionReason2Choice *-- ISO20022.Acmt003001.GenericIdentification36
    class ISO20022.Acmt003001.AccountStatusUpdateRequestReason1Code {
        CLOE = 
    }
    class ISO20022.Acmt003001.AccountType2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.AccountType2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.AccountUsageType2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.AccountUsageType2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.AccountUsageType2Code {
        TRDP = 
        SETP = 
        ISSP = 
        INVE = 
    }
    class ISO20022.Acmt003001.AccountingStatus1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.AccountingStatus1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.AccountingStatus1Code {
        NDOM = 
        YDOM = 
    }
    class ISO20022.Acmt003001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Acmt003001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Acmt003001.AdditionalReference13 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Ref  : String
    }
    ISO20022.Acmt003001.AdditionalReference13 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.AdditiononalInformation13 {
        + Prd  : ISO20022.Acmt003001.DateTimePeriod2
        + Sts  : ISO20022.Acmt003001.RestrictionStatus1Choice
        + Rgltr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Tp  : String
        + AcctVldtn  : String
        + AddtlInf  : String
        + Lmttn  : String
    }
    ISO20022.Acmt003001.AdditiononalInformation13 *-- ISO20022.Acmt003001.DateTimePeriod2
    ISO20022.Acmt003001.AdditiononalInformation13 *-- ISO20022.Acmt003001.RestrictionStatus1Choice
    ISO20022.Acmt003001.AdditiononalInformation13 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.AddressType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.AddressType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.AddressType1Code {
        BIZZ = 
        HOME = 
    }
    class ISO20022.Acmt003001.AddressType2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.AddressType2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Acmt003001.AlternateSecurityIdentification7 {
        + IdSrc  : ISO20022.Acmt003001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Acmt003001.AlternateSecurityIdentification7 *-- ISO20022.Acmt003001.IdentificationSource1Choice
    class ISO20022.Acmt003001.BlockedHoldingDetails2 {
        + HldgCertNb  : String
        + PrtlHldgUnits  : Decimal
        + BlckdHldg  : String
    }
    class ISO20022.Acmt003001.BlockedReason2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.BlockedReason2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.BlockedReason2Code {
        TRAN = 
        SANC = 
        TRPE = 
        PLDG = 
        PCOM = 
        MORT = 
        CNFS = 
        CMMT = 
        BKRP = 
    }
    class ISO20022.Acmt003001.BlockedStatusReason2 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.BlockedReason2Choice~
        + Blckd  : String
        + TxTp  : ISO20022.Acmt003001.TransactionType5Choice
    }
    ISO20022.Acmt003001.BlockedStatusReason2 *-- ISO20022.Acmt003001.BlockedReason2Choice
    ISO20022.Acmt003001.BlockedStatusReason2 *-- ISO20022.Acmt003001.TransactionType5Choice
    class ISO20022.Acmt003001.BlockedStatusReason2Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.BlockedStatusReason2~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt003001.BlockedStatusReason2Choice *-- ISO20022.Acmt003001.BlockedStatusReason2
    class ISO20022.Acmt003001.BranchData4 {
        + PstlAdr  : ISO20022.Acmt003001.PostalAddress1
        + Nm  : String
        + Id  : String
    }
    ISO20022.Acmt003001.BranchData4 *-- ISO20022.Acmt003001.PostalAddress1
    class ISO20022.Acmt003001.CRSForm1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CRSForm1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CRSFormType1Code {
        CER7 = 
        CER2 = 
        CER1 = 
        CER8 = 
        CER6 = 
        CER5 = 
        CER3 = 
        CER4 = 
    }
    class ISO20022.Acmt003001.CRSSource1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CRSSource1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CRSSourceStatus1Code {
        DECL = 
        CALC = 
    }
    class ISO20022.Acmt003001.CRSStatus1Code {
        C114 = 
        C113 = 
        C112 = 
        C111 = 
        C110 = 
        C109 = 
        C108 = 
        C107 = 
        C106 = 
        C105 = 
        C104 = 
        C103 = 
        C102 = 
        C101 = 
    }
    class ISO20022.Acmt003001.CRSStatus3Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CRSStatus3Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CRSStatus4 {
        + XcptnlRptgCtry  : String
        + Src  : ISO20022.Acmt003001.CRSSource1Choice
        + Tp  : ISO20022.Acmt003001.CRSStatus3Choice
    }
    ISO20022.Acmt003001.CRSStatus4 *-- ISO20022.Acmt003001.CRSSource1Choice
    ISO20022.Acmt003001.CRSStatus4 *-- ISO20022.Acmt003001.CRSStatus3Choice
    class ISO20022.Acmt003001.CardType1Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Acmt003001.CashAccount204 {
        + DvddPctg  : Decimal
        + CshAcctDsgnt  : ISO20022.Acmt003001.AccountDesignation1Choice
        + CshAcctPurp  : ISO20022.Acmt003001.CashAccountType3Choice
        + SttlmInstrRsn  : ISO20022.Acmt003001.SettlementInstructionReason1Choice
        + CdtDbt  : String
        + InvstmtAcctTp  : ISO20022.Acmt003001.AccountType2Choice
        + AcctOwnrOthrId  : global::System.Collections.Generic.List~ISO20022.Acmt003001.GenericIdentification82~
        + AcctSvcrBrnch  : ISO20022.Acmt003001.BranchData4
        + AcctSvcr  : ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice
        + AcctOwnr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Id  : ISO20022.Acmt003001.AccountIdentificationAndName5
        + SttlmCcy  : String
    }
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.AccountDesignation1Choice
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.CashAccountType3Choice
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.SettlementInstructionReason1Choice
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.AccountType2Choice
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.GenericIdentification82
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.BranchData4
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    ISO20022.Acmt003001.CashAccount204 *-- ISO20022.Acmt003001.AccountIdentificationAndName5
    class ISO20022.Acmt003001.CashAccountType3Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CashAccountType3Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CashAccountType5Code {
        SEGT = 
        MARR = 
        SETT = 
        COLL = 
        LEND = 
    }
    class ISO20022.Acmt003001.CashSettlement4 {
        + OthrCshSttlmDtls  : global::System.Collections.Generic.List~ISO20022.Acmt003001.PaymentInstrument17~
        + CshAcctDtls  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CashAccount204~
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.CashSettlement4 *-- ISO20022.Acmt003001.PaymentInstrument17
    ISO20022.Acmt003001.CashSettlement4 *-- ISO20022.Acmt003001.CashAccount204
    class ISO20022.Acmt003001.CertificateType2Code {
        PKIC = 
        PRAD = 
        PASS = 
        LREF = 
        INCU = 
        IDEN = 
        GOST = 
        DFOR = 
        DVLC = 
        AMLC = 
    }
    class ISO20022.Acmt003001.CertificationType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CertificationType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.Cheque4 {
        + PyeeId  : ISO20022.Acmt003001.NameAndAddress5
    }
    ISO20022.Acmt003001.Cheque4 *-- ISO20022.Acmt003001.NameAndAddress5
    class ISO20022.Acmt003001.CitizenshipInformation2 {
        + MnrInd  : String
        + Ntlty  : String
    }
    class ISO20022.Acmt003001.CivilStatus1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CivilStatus1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CivilStatus1Code {
        WIDO = 
        UNIO = 
        SING = 
        SEPA = 
        MARR = 
        LDIV = 
        DIVO = 
    }
    class ISO20022.Acmt003001.ClearingSystemMemberIdentification4Choice {
        + AUBSBs  : String
        + AUBSBx  : String
        + HKNCC  : String
        + ZANCC  : String
        + ESNCC  : String
        + DEBLZ  : String
        + CHSIC  : String
        + CACPA  : String
        + ATBLZ  : String
        + ITNCC  : String
        + RUCB  : String
        + PTNCC  : String
        + USFW  : String
        + CHBC  : String
        + USCH  : String
        + GBSC  : String
        + IENSC  : String
        + NZNCC  : String
        + USCHU  : String
    }
    class ISO20022.Acmt003001.Collateral1Code {
        NCOL = 
        COLL = 
    }
    class ISO20022.Acmt003001.CommunicationAddress6 {
        + URLAdr  : String
        + TlxAdr  : String
        + FaxNb  : String
        + Mob  : String
        + Phne  : String
        + Email  : String
        + AdrTp  : ISO20022.Acmt003001.AddressType1Choice
    }
    ISO20022.Acmt003001.CommunicationAddress6 *-- ISO20022.Acmt003001.AddressType1Choice
    class ISO20022.Acmt003001.CommunicationMethod1Code {
        PROP = 
        EMAL = 
        FAXI = 
        SWMX = 
        SWMT = 
    }
    class ISO20022.Acmt003001.CommunicationMethod3Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CommunicationMethod3Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CompanyLink1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CompanyLink1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.CompanyLink1Code {
        RELA = 
        PCOM = 
        MEMB = 
        PART = 
        BROK = 
        AGEN = 
    }
    class ISO20022.Acmt003001.ConductClassification1Code {
        STAN = 
        RCLT = 
        NSTA = 
    }
    class ISO20022.Acmt003001.ConsolidationType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.ConsolidationType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.ConsolidationType1Code {
        PART = 
        GENL = 
    }
    class ISO20022.Acmt003001.CountryAndResidentialStatusType2 {
        + ResdtlSts  : String
        + Ctry  : String
    }
    class ISO20022.Acmt003001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Acmt003001.CustomerConductClassification1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.CustomerConductClassification1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.DataBaseCheck1 {
        + Id  : String
        + DBChck  : String
    }
    class ISO20022.Acmt003001.DataModification1Code {
        DELT = 
        UPDT = 
        INSE = 
    }
    class ISO20022.Acmt003001.DataModification2Code {
        DELT = 
        INSE = 
    }
    class ISO20022.Acmt003001.DateAndAmount1 {
        + Amt  : ISO20022.Acmt003001.ActiveCurrencyAndAmount
        + Dt  : DateTime
    }
    ISO20022.Acmt003001.DateAndAmount1 *-- ISO20022.Acmt003001.ActiveCurrencyAndAmount
    class ISO20022.Acmt003001.DateAndDateTime1Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Acmt003001.DateTimePeriod2 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Acmt003001.DeMinimus1Choice {
        + DeMnmsNotAplbl  : ISO20022.Acmt003001.DeMinimusNotApplicable1
        + DeMnmsAplbl  : ISO20022.Acmt003001.DeMinimusApplicable1
    }
    ISO20022.Acmt003001.DeMinimus1Choice *-- ISO20022.Acmt003001.DeMinimusNotApplicable1
    ISO20022.Acmt003001.DeMinimus1Choice *-- ISO20022.Acmt003001.DeMinimusApplicable1
    class ISO20022.Acmt003001.DeMinimusApplicable1 {
        + Pctg  : Decimal
        + NewIssePrmssn  : String
    }
    class ISO20022.Acmt003001.DeMinimusNotApplicable1 {
        + RstrctdPrsnRsn  : String
    }
    class ISO20022.Acmt003001.DirectDebitMandate7 {
        + MndtId  : String
        + RegnId  : String
        + CdtrAgtBrnch  : ISO20022.Acmt003001.BranchData4
        + CdtrAgt  : ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice
        + DbtrAgtBrnch  : ISO20022.Acmt003001.BranchData4
        + DbtrAgt  : ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice
        + Cdtr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + DbtrNtlRegnNb  : String
        + DbtrTaxIdNb  : String
        + Dbtr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + DbtrAcct  : ISO20022.Acmt003001.AccountIdentificationAndName5
    }
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.BranchData4
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.BranchData4
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    ISO20022.Acmt003001.DirectDebitMandate7 *-- ISO20022.Acmt003001.AccountIdentificationAndName5
    class ISO20022.Acmt003001.DistributionPolicy1Code {
        ACCU = 
        DIST = 
    }
    class ISO20022.Acmt003001.DocumentToSend4 {
        + MtdOfTrnsmssn  : ISO20022.Acmt003001.CommunicationMethod3Choice
        + Rcpt  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Tp  : String
    }
    ISO20022.Acmt003001.DocumentToSend4 *-- ISO20022.Acmt003001.CommunicationMethod3Choice
    ISO20022.Acmt003001.DocumentToSend4 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.Eligible1Code {
        NELI = 
        ELIG = 
    }
    class ISO20022.Acmt003001.EventFrequency10Code {
        ADHO = 
        DAIL = 
    }
    class ISO20022.Acmt003001.EventFrequency1Code {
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
    class ISO20022.Acmt003001.EventFrequency8Code {
        WEEK = 
        TWMN = 
        SEMI = 
        QUTR = 
        OVNG = 
        ONDE = 
        MNTH = 
        INDA = 
        TYEA = 
        TOWK = 
        TOMN = 
        FOMN = 
        DAIL = 
        YEAR = 
        ADHO = 
    }
    class ISO20022.Acmt003001.EventFrequency9Code {
        NONE = 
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
    class ISO20022.Acmt003001.ExtendedParty15 {
        + OthrPtyDtls  : ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
        + XtndedPtyRole  : String
    }
    ISO20022.Acmt003001.ExtendedParty15 *-- ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17
    class ISO20022.Acmt003001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Acmt003001.FATCAForm1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.FATCAForm1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.FATCAFormType1Code {
        CER6 = 
        CER4 = 
        CER3 = 
        CER2 = 
        CER1 = 
        CER7 = 
        CER5 = 
    }
    class ISO20022.Acmt003001.FATCASource1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.FATCASource1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.FATCASourceStatus1Code {
        DECL = 
        CALC = 
    }
    class ISO20022.Acmt003001.FATCAStatus1Code {
        F206 = 
        F205 = 
        F204 = 
        F203 = 
        F202 = 
        F201 = 
        F105 = 
        F104 = 
        F103 = 
        F102 = 
        F101 = 
    }
    class ISO20022.Acmt003001.FATCAStatus2 {
        + Src  : ISO20022.Acmt003001.FATCASource1Choice
        + Tp  : ISO20022.Acmt003001.FATCAStatus2Choice
    }
    ISO20022.Acmt003001.FATCAStatus2 *-- ISO20022.Acmt003001.FATCASource1Choice
    ISO20022.Acmt003001.FATCAStatus2 *-- ISO20022.Acmt003001.FATCAStatus2Choice
    class ISO20022.Acmt003001.FATCAStatus2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.FATCAStatus2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice {
        + PrtryId  : ISO20022.Acmt003001.SimpleIdentificationInformation4
        + ClrSysMmbId  : ISO20022.Acmt003001.ClearingSystemMemberIdentification4Choice
        + BICFI  : String
        + NmAndAdr  : ISO20022.Acmt003001.NameAndAddress5
    }
    ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice *-- ISO20022.Acmt003001.SimpleIdentificationInformation4
    ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice *-- ISO20022.Acmt003001.ClearingSystemMemberIdentification4Choice
    ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice *-- ISO20022.Acmt003001.NameAndAddress5
    class ISO20022.Acmt003001.FinancialInstrument55 {
        + PdctGrp  : String
        + DstrbtnPlcy  : String
        + SctiesForm  : String
        + ClssTp  : String
        + SplmtryId  : String
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Acmt003001.SecurityIdentification25Choice
    }
    ISO20022.Acmt003001.FinancialInstrument55 *-- ISO20022.Acmt003001.SecurityIdentification25Choice
    class ISO20022.Acmt003001.FinancialInstrument87 {
        + OprlSts  : String
        + FndIntntn  : String
        + FndOwnrsh  : String
        + ThrdPtyRghts  : ISO20022.Acmt003001.ThirdPartyRights2
        + Coll  : String
        + Pldgg  : String
        + BlckdHldgDtls  : ISO20022.Acmt003001.BlockedHoldingDetails2
        + PdctGrp  : String
        + DstrbtnPlcy  : String
        + SctiesForm  : String
        + ClssTp  : String
        + SplmtryId  : String
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Acmt003001.SecurityIdentification25Choice
    }
    ISO20022.Acmt003001.FinancialInstrument87 *-- ISO20022.Acmt003001.ThirdPartyRights2
    ISO20022.Acmt003001.FinancialInstrument87 *-- ISO20022.Acmt003001.BlockedHoldingDetails2
    ISO20022.Acmt003001.FinancialInstrument87 *-- ISO20022.Acmt003001.SecurityIdentification25Choice
    class ISO20022.Acmt003001.FiscalYear1Choice {
        + EndDt  : DateTime
        + StartDt  : DateTime
    }
    class ISO20022.Acmt003001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Acmt003001.Frequency20Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.Frequency20Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.FundCashAccount4Code {
        CPEN = 
        PPEN = 
        CSDP = 
        CSDM = 
        ICSA = 
        TOFF = 
        CSDO = 
        SRSA = 
        CPFS = 
        CPFO = 
        HEDG = 
    }
    class ISO20022.Acmt003001.FundIntention1Code {
        NQUA = 
        YQUA = 
    }
    class ISO20022.Acmt003001.FundOwnership1Code {
        NALL = 
        YALL = 
    }
    class ISO20022.Acmt003001.GDPRData1 {
        + CnsntDt  : DateTime
        + CnsntInd  : String
        + CnsntTp  : ISO20022.Acmt003001.GDPRDataConsent1Choice
    }
    ISO20022.Acmt003001.GDPRData1 *-- ISO20022.Acmt003001.GDPRDataConsent1Choice
    class ISO20022.Acmt003001.GDPRDataConsent1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.GDPRDataConsent1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.GDPRDataConsent1Code {
        DP02 = 
        DP01 = 
        DP03 = 
        DP00 = 
    }
    class ISO20022.Acmt003001.Gender1Code {
        MALE = 
        FEMA = 
    }
    class ISO20022.Acmt003001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Acmt003001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Acmt003001.GenericAccountIdentification1 *-- ISO20022.Acmt003001.AccountSchemeName1Choice
    class ISO20022.Acmt003001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Acmt003001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Acmt003001.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Acmt003001.GenericIdentification81 {
        + IdTp  : ISO20022.Acmt003001.OtherIdentification3Choice
        + Id  : String
    }
    ISO20022.Acmt003001.GenericIdentification81 *-- ISO20022.Acmt003001.OtherIdentification3Choice
    class ISO20022.Acmt003001.GenericIdentification82 {
        + IssrCtry  : String
        + Stat  : String
        + XpryDt  : DateTime
        + IsseDt  : DateTime
        + Issr  : String
        + Tp  : ISO20022.Acmt003001.OtherIdentification3Choice
        + Id  : String
    }
    ISO20022.Acmt003001.GenericIdentification82 *-- ISO20022.Acmt003001.OtherIdentification3Choice
    class ISO20022.Acmt003001.HighFrequencyTradingProfile1 {
        + CnsldtnTp  : ISO20022.Acmt003001.ConsolidationType1Choice
        + SttlmFrqcy  : ISO20022.Acmt003001.SettlementFrequency1Choice
        + Dt  : DateTime
    }
    ISO20022.Acmt003001.HighFrequencyTradingProfile1 *-- ISO20022.Acmt003001.ConsolidationType1Choice
    ISO20022.Acmt003001.HighFrequencyTradingProfile1 *-- ISO20022.Acmt003001.SettlementFrequency1Choice
    class ISO20022.Acmt003001.Holding1Code {
        PRTH = 
        NPRH = 
        CERT = 
    }
    class ISO20022.Acmt003001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Acmt003001.IncomePreference2Code {
        SECU = 
        CASH = 
    }
    class ISO20022.Acmt003001.IndividualPerson29 {
        + PstlAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.PostalAddress21~
        + Nm  : String
        + MddlNm  : String
        + GvnNm  : String
        + NmPrfx  : ISO20022.Acmt003001.NamePrefix1Choice
    }
    ISO20022.Acmt003001.IndividualPerson29 *-- ISO20022.Acmt003001.PostalAddress21
    ISO20022.Acmt003001.IndividualPerson29 *-- ISO20022.Acmt003001.NamePrefix1Choice
    class ISO20022.Acmt003001.IndividualPerson35 {
        + BirthDt  : DateTime
        + Gndr  : String
        + Nm  : String
        + MddlNm  : String
        + GvnNm  : String
    }
    class ISO20022.Acmt003001.IndividualPerson38 {
        + GDPRData  : global::System.Collections.Generic.List~ISO20022.Acmt003001.GDPRData1~
        + FmlyInf  : ISO20022.Acmt003001.PersonalInformation1
        + EdctnLvl  : String
        + CvlSts  : ISO20022.Acmt003001.CivilStatus1Choice
        + DthDt  : DateTime
        + PltclyXpsdPrsn  : ISO20022.Acmt003001.PoliticallyExposedPerson1
        + BizFctn  : String
        + EmplngCpny  : String
        + ModfdCtznsh  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope39~
        + ModfdPstlAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope34~
        + Prfssn  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + CtryOfBirth  : String
        + BirthDt  : DateTime
        + Gndr  : String
        + NmSfx  : String
        + Nm  : String
        + MddlNm  : String
        + GvnNm  : String
        + NmPrfx  : ISO20022.Acmt003001.NamePrefix1Choice
    }
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.GDPRData1
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.PersonalInformation1
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.CivilStatus1Choice
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.PoliticallyExposedPerson1
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.ModificationScope39
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.ModificationScope34
    ISO20022.Acmt003001.IndividualPerson38 *-- ISO20022.Acmt003001.NamePrefix1Choice
    class ISO20022.Acmt003001.IndividualPersonIdentification3Choice {
        + PrsnNm  : ISO20022.Acmt003001.IndividualPerson35
        + IdNb  : ISO20022.Acmt003001.GenericIdentification81
    }
    ISO20022.Acmt003001.IndividualPersonIdentification3Choice *-- ISO20022.Acmt003001.IndividualPerson35
    ISO20022.Acmt003001.IndividualPersonIdentification3Choice *-- ISO20022.Acmt003001.GenericIdentification81
    class ISO20022.Acmt003001.InformationDistribution1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.InformationDistribution1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.InformationDistribution2Code {
        PAPR = 
        NONE = 
        ELEC = 
    }
    class ISO20022.Acmt003001.InitialAmount1Choice {
        + Amt  : ISO20022.Acmt003001.ActiveCurrencyAndAmount
        + InitlNbOfInstlmts  : Decimal
    }
    ISO20022.Acmt003001.InitialAmount1Choice *-- ISO20022.Acmt003001.ActiveCurrencyAndAmount
    class ISO20022.Acmt003001.Insurance1Code {
        PDIS = 
        LIFE = 
    }
    class ISO20022.Acmt003001.InsuranceType2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.InsuranceType2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.Intermediary46 {
        + NmAndAdr  : ISO20022.Acmt003001.NameAndAddress4
        + ScndryComAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CommunicationAddress6~
        + PmryComAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CommunicationAddress6~
        + Role  : ISO20022.Acmt003001.PartyRole2Choice
        + WvdTrlrComssnInd  : String
        + Acct  : ISO20022.Acmt003001.Account32
        + LglNttyIdr  : String
        + Id  : ISO20022.Acmt003001.PartyIdentification177Choice
    }
    ISO20022.Acmt003001.Intermediary46 *-- ISO20022.Acmt003001.NameAndAddress4
    ISO20022.Acmt003001.Intermediary46 *-- ISO20022.Acmt003001.CommunicationAddress6
    ISO20022.Acmt003001.Intermediary46 *-- ISO20022.Acmt003001.CommunicationAddress6
    ISO20022.Acmt003001.Intermediary46 *-- ISO20022.Acmt003001.PartyRole2Choice
    ISO20022.Acmt003001.Intermediary46 *-- ISO20022.Acmt003001.Account32
    ISO20022.Acmt003001.Intermediary46 *-- ISO20022.Acmt003001.PartyIdentification177Choice
    class ISO20022.Acmt003001.Intermediary47 {
        + Acct  : ISO20022.Acmt003001.Account32
        + LglNttyIdr  : String
        + Id  : ISO20022.Acmt003001.PartyIdentification125Choice
    }
    ISO20022.Acmt003001.Intermediary47 *-- ISO20022.Acmt003001.Account32
    ISO20022.Acmt003001.Intermediary47 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.InvestmentAccount75 {
        + FsclYr  : ISO20022.Acmt003001.FiscalYear1Choice
        + ModfdInvstrPrfl  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope46~
        + Lblty  : ISO20022.Acmt003001.Liability1Choice
        + PrcgOrdr  : String
        + NegInd  : String
        + ClsgDt  : ISO20022.Acmt003001.DateAndDateTime1Choice
        + OpngDt  : ISO20022.Acmt003001.DateAndDateTime1Choice
        + AcctgSts  : ISO20022.Acmt003001.AccountingStatus1Choice
        + PwrOfAttnyLvlOfCtrl  : ISO20022.Acmt003001.LevelOfControl1Choice
        + ThrdPtyRghts  : ISO20022.Acmt003001.ThirdPartyRights2
        + Coll  : String
        + Pldgg  : String
        + InvstmtAcctCtgy  : ISO20022.Acmt003001.InvestmentAccountCategory1Choice
        + TxChanlTp  : ISO20022.Acmt003001.TransactionChannelType1Choice
        + AcctSgntrDtTm  : ISO20022.Acmt003001.DateAndDateTime1Choice
        + FrgnStsCertfctn  : String
        + AcctUsgTp  : ISO20022.Acmt003001.AccountUsageType2Choice
        + BlckdSts  : ISO20022.Acmt003001.BlockedStatusReason2Choice
        + AcctSvcr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + RndgDtls  : ISO20022.Acmt003001.RoundingParameters1
        + ModfdFinInstrmDtls  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope42~
        + FndFmlyNm  : String
        + ReqrdSgntriesNb  : Decimal
        + AcmltnRghtRef  : String
        + LttrInttDtls  : ISO20022.Acmt003001.LetterIntent1
        + TaxRptg  : global::System.Collections.Generic.List~ISO20022.Acmt003001.TaxReporting3~
        + TaxWhldgMtd  : String
        + RinvstmtDtls  : global::System.Collections.Generic.List~ISO20022.Acmt003001.Reinvestment4~
        + IncmPref  : String
        + Lang  : String
        + RefCcy  : String
        + StmtFrqcy  : ISO20022.Acmt003001.StatementFrequencyReason2Choice
        + TaxXmptn  : ISO20022.Acmt003001.TaxExemptionReason2Choice
        + OwnrshTp  : ISO20022.Acmt003001.OwnershipType2Choice
        + Tp  : ISO20022.Acmt003001.AccountType2Choice
        + Dsgnt  : String
        + Nm  : String
        + AcctStsUpdInstr  : ISO20022.Acmt003001.AccountStatusUpdateInstruction1
    }
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.FiscalYear1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.ModificationScope46
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.Liability1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.DateAndDateTime1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.DateAndDateTime1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.AccountingStatus1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.LevelOfControl1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.ThirdPartyRights2
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.InvestmentAccountCategory1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.TransactionChannelType1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.DateAndDateTime1Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.AccountUsageType2Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.BlockedStatusReason2Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.RoundingParameters1
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.ModificationScope42
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.LetterIntent1
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.TaxReporting3
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.Reinvestment4
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.StatementFrequencyReason2Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.TaxExemptionReason2Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.OwnershipType2Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.AccountType2Choice
    ISO20022.Acmt003001.InvestmentAccount75 *-- ISO20022.Acmt003001.AccountStatusUpdateInstruction1
    class ISO20022.Acmt003001.InvestmentAccount76 {
        + AcctSvcr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Intrmy  : global::System.Collections.Generic.List~ISO20022.Acmt003001.Intermediary47~
        + AcctOwnr  : ISO20022.Acmt003001.AccountOwner3Choice
        + SctyDtls  : ISO20022.Acmt003001.FinancialInstrument55
        + FndFmlyNm  : String
        + FndTp  : String
        + Dsgnt  : String
        + Nm  : String
    }
    ISO20022.Acmt003001.InvestmentAccount76 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    ISO20022.Acmt003001.InvestmentAccount76 *-- ISO20022.Acmt003001.Intermediary47
    ISO20022.Acmt003001.InvestmentAccount76 *-- ISO20022.Acmt003001.AccountOwner3Choice
    ISO20022.Acmt003001.InvestmentAccount76 *-- ISO20022.Acmt003001.FinancialInstrument55
    class ISO20022.Acmt003001.InvestmentAccountCategory1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.InvestmentAccountCategory1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.InvestmentAccountCategory1Code {
        RETA = 
        MAND = 
    }
    class ISO20022.Acmt003001.InvestmentAccountModification4 {
        + ExstgAcctId  : global::System.Collections.Generic.List~ISO20022.Acmt003001.Account23~
        + CtrPtyRef  : ISO20022.Acmt003001.AdditionalReference13
        + ClntRef  : String
        + AcctApplId  : String
        + ModRsn  : String
    }
    ISO20022.Acmt003001.InvestmentAccountModification4 *-- ISO20022.Acmt003001.Account23
    ISO20022.Acmt003001.InvestmentAccountModification4 *-- ISO20022.Acmt003001.AdditionalReference13
    class ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 {
        + CtrlgPty  : String
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Acmt003001.AdditiononalInformation13~
        + AcctgSts  : ISO20022.Acmt003001.AccountingStatus1Choice
        + AddtlRgltryInf  : ISO20022.Acmt003001.RegulatoryInformation1
        + ScndryComAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CommunicationAddress6~
        + PmryComAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CommunicationAddress6~
        + ElctrncMlngSvcRef  : String
        + CpnyLk  : ISO20022.Acmt003001.CompanyLink1Choice
        + WorkgCptl  : ISO20022.Acmt003001.DateAndAmount1
        + EqtyVal  : ISO20022.Acmt003001.DateAndAmount1
        + MntryWlth  : ISO20022.Acmt003001.DateAndAmount1
        + CtryAndResdtlSts  : ISO20022.Acmt003001.CountryAndResidentialStatusType2
        + MailTp  : ISO20022.Acmt003001.MailType1Choice
        + Lang  : String
        + TaxRptg  : global::System.Collections.Generic.List~ISO20022.Acmt003001.TaxReporting3~
        + TaxXmptn  : ISO20022.Acmt003001.TaxExemptionReason2Choice
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Acmt003001.GenericIdentification82~
        + CRSRptgDt  : DateTime
        + CRSSts  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CRSStatus4~
        + CRSFormTp  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CRSForm1Choice~
        + FATCARptgDt  : DateTime
        + FATCASts  : global::System.Collections.Generic.List~ISO20022.Acmt003001.FATCAStatus2~
        + FATCAFormTp  : global::System.Collections.Generic.List~ISO20022.Acmt003001.FATCAForm1Choice~
        + Ntfctn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.Notification2~
        + MiFIDClssfctn  : ISO20022.Acmt003001.MiFIDClassification1
        + SgntryRghtInd  : String
        + FsclXmptn  : String
        + ClntId  : String
        + OwnrshBnfcryRate  : ISO20022.Acmt003001.OwnershipBeneficiaryRate1
        + ModfdInvstrPrflVldtn  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope27~
        + MnyLndrgChck  : ISO20022.Acmt003001.MoneyLaunderingCheck1Choice
        + Pty  : ISO20022.Acmt003001.Party48Choice
    }
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.AdditiononalInformation13
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.AccountingStatus1Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.RegulatoryInformation1
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.CommunicationAddress6
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.CommunicationAddress6
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.CompanyLink1Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.DateAndAmount1
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.DateAndAmount1
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.DateAndAmount1
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.CountryAndResidentialStatusType2
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.MailType1Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.TaxReporting3
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.TaxExemptionReason2Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.GenericIdentification82
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.CRSStatus4
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.CRSForm1Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.FATCAStatus2
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.FATCAForm1Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.Notification2
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.MiFIDClassification1
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.OwnershipBeneficiaryRate1
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.ModificationScope27
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.MoneyLaunderingCheck1Choice
    ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17 *-- ISO20022.Acmt003001.Party48Choice
    class ISO20022.Acmt003001.InvestmentFundRole6Code {
        TRAN = 
        TRAG = 
        REGI = 
        PAYI = 
        INVS = 
        INVE = 
        INTR = 
        FTAG = 
        FNBR = 
        FMCO = 
        FIAG = 
        FIAD = 
        FACT = 
        DIST = 
        DATP = 
        CUST = 
        CONC = 
        CACO = 
    }
    class ISO20022.Acmt003001.InvestmentFundRole7Code {
        INVS = 
        INVE = 
        FACT = 
        CACO = 
        CUST = 
        TRAG = 
        PAYI = 
        INTR = 
        FMCO = 
        DIST = 
        CONC = 
    }
    class ISO20022.Acmt003001.InvestmentFundTransactionType1Code {
        SUAA = 
        SSPL = 
        RDIV = 
        RWPL = 
        REAA = 
        OTHR = 
        INSP = 
        DIVI = 
        CROO = 
        CROI = 
        CAEV = 
        DIVP = 
        CWIT = 
        CDEP = 
        REDM = 
        SUBS = 
        TOUT = 
        TRIN = 
        SWIO = 
        BUYI = 
        SELL = 
        ALLL = 
    }
    class ISO20022.Acmt003001.InvestmentPlan16 {
        + InstlmtMgrRole  : ISO20022.Acmt003001.PartyRole4Choice
        + PlanSts  : ISO20022.Acmt003001.PlanStatus2Choice
        + InsrncCover  : ISO20022.Acmt003001.InsuranceType2Choice
        + SLAChrgAndComssnRef  : String
        + PdctId  : String
        + RltdCtrctRef  : String
        + CtrctRef  : String
        + ModfdCshSttlm  : global::System.Collections.Generic.List~ISO20022.Acmt003001.CashSettlement4~
        + SctyDtls  : global::System.Collections.Generic.List~ISO20022.Acmt003001.Repartition6~
        + RndgDrctn  : String
        + TtlNbOfInstlmts  : Decimal
        + InitlAmt  : ISO20022.Acmt003001.InitialAmount1Choice
        + IncmPref  : String
        + GrssAmtInd  : String
        + Qty  : ISO20022.Acmt003001.UnitsOrAmount1Choice
        + EndDt  : DateTime
        + StartDt  : DateTime
        + Frqcy  : ISO20022.Acmt003001.Frequency20Choice
    }
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.PartyRole4Choice
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.PlanStatus2Choice
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.InsuranceType2Choice
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.CashSettlement4
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.Repartition6
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.InitialAmount1Choice
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.UnitsOrAmount1Choice
    ISO20022.Acmt003001.InvestmentPlan16 *-- ISO20022.Acmt003001.Frequency20Choice
    class ISO20022.Acmt003001.InvestorProfile2 {
        + MktMakr  : ISO20022.Acmt003001.MarketMakerProfile2
        + HghFrqcyTradg  : ISO20022.Acmt003001.HighFrequencyTradingProfile1
        + Trsr  : ISO20022.Acmt003001.TreasuryProfile1
        + Sts  : ISO20022.Acmt003001.InvestorProfileStatus1Choice
        + Tp  : ISO20022.Acmt003001.ProfileType1Choice
    }
    ISO20022.Acmt003001.InvestorProfile2 *-- ISO20022.Acmt003001.MarketMakerProfile2
    ISO20022.Acmt003001.InvestorProfile2 *-- ISO20022.Acmt003001.HighFrequencyTradingProfile1
    ISO20022.Acmt003001.InvestorProfile2 *-- ISO20022.Acmt003001.TreasuryProfile1
    ISO20022.Acmt003001.InvestorProfile2 *-- ISO20022.Acmt003001.InvestorProfileStatus1Choice
    ISO20022.Acmt003001.InvestorProfile2 *-- ISO20022.Acmt003001.ProfileType1Choice
    class ISO20022.Acmt003001.InvestorProfileStatus1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.InvestorProfileStatus1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.InvestorProfileStatus1Code {
        SUPS = 
        PEND = 
        PSUS = 
        NAPP = 
        ANLY = 
        ADMI = 
        ENBG = 
        ENAB = 
        DISG = 
        DISA = 
    }
    class ISO20022.Acmt003001.KYCCheckType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.KYCCheckType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.KnowYourCustomerCheckType1Code {
        SIMP = 
        ORDN = 
        ENHA = 
    }
    class ISO20022.Acmt003001.LetterIntent1 {
        + EndDt  : DateTime
        + StartDt  : DateTime
        + Amt  : ISO20022.Acmt003001.ActiveCurrencyAnd13DecimalAmount
        + LttrInttRef  : String
    }
    ISO20022.Acmt003001.LetterIntent1 *-- ISO20022.Acmt003001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Acmt003001.LevelOfControl1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.LevelOfControl1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.LevelOfControl1Code {
        VIEW = 
        TRAN = 
    }
    class ISO20022.Acmt003001.Liability1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.Liability1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.Liability1Code {
        BROK = 
        INVE = 
    }
    class ISO20022.Acmt003001.MailType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.MailType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.MailType1Code {
        REGM = 
        ORDM = 
        AIRM = 
    }
    class ISO20022.Acmt003001.MarketMakerProfile2 {
        + Dscnt  : Decimal
        + MaxSprd  : Decimal
        + Cmplc  : String
        + CtrctPrd  : ISO20022.Acmt003001.DateTimePeriod2
    }
    ISO20022.Acmt003001.MarketMakerProfile2 *-- ISO20022.Acmt003001.DateTimePeriod2
    class ISO20022.Acmt003001.MarketPracticeVersion1 {
        + Nb  : String
        + Dt  : String
        + Nm  : String
    }
    class ISO20022.Acmt003001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Acmt003001.MiFIDClassification1 {
        + Nrrtv  : String
        + Clssfctn  : String
    }
    class ISO20022.Acmt003001.ModificationScope21 {
        + IsseAllcn  : ISO20022.Acmt003001.NewIssueAllocation2
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope21 *-- ISO20022.Acmt003001.NewIssueAllocation2
    class ISO20022.Acmt003001.ModificationScope27 {
        + InvstrPrflVldtn  : ISO20022.Acmt003001.PartyProfileInformation5
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope27 *-- ISO20022.Acmt003001.PartyProfileInformation5
    class ISO20022.Acmt003001.ModificationScope34 {
        + PstlAdr  : ISO20022.Acmt003001.PostalAddress21
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope34 *-- ISO20022.Acmt003001.PostalAddress21
    class ISO20022.Acmt003001.ModificationScope39 {
        + Ctznsh  : ISO20022.Acmt003001.CitizenshipInformation2
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope39 *-- ISO20022.Acmt003001.CitizenshipInformation2
    class ISO20022.Acmt003001.ModificationScope40 {
        + Intrmy  : ISO20022.Acmt003001.Intermediary46
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope40 *-- ISO20022.Acmt003001.Intermediary46
    class ISO20022.Acmt003001.ModificationScope41 {
        + InvstmtPlan  : ISO20022.Acmt003001.InvestmentPlan16
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope41 *-- ISO20022.Acmt003001.InvestmentPlan16
    class ISO20022.Acmt003001.ModificationScope42 {
        + FinInstrmDtls  : ISO20022.Acmt003001.FinancialInstrument87
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope42 *-- ISO20022.Acmt003001.FinancialInstrument87
    class ISO20022.Acmt003001.ModificationScope43 {
        + Plcmnt  : ISO20022.Acmt003001.ReferredAgent3
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope43 *-- ISO20022.Acmt003001.ReferredAgent3
    class ISO20022.Acmt003001.ModificationScope44 {
        + SvcLvlAgrmt  : ISO20022.Acmt003001.DocumentToSend4
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope44 *-- ISO20022.Acmt003001.DocumentToSend4
    class ISO20022.Acmt003001.ModificationScope45 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Acmt003001.AdditiononalInformation13~
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope45 *-- ISO20022.Acmt003001.AdditiononalInformation13
    class ISO20022.Acmt003001.ModificationScope46 {
        + InvstrPrfl  : ISO20022.Acmt003001.InvestorProfile2
        + ModScpIndctn  : String
    }
    ISO20022.Acmt003001.ModificationScope46 *-- ISO20022.Acmt003001.InvestorProfile2
    class ISO20022.Acmt003001.MoneyLaunderingCheck1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.MoneyLaunderingCheck1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.MoneyLaunderingCheck1Code {
        POEP = 
        AUTH = 
        CLMO = 
        EXEM = 
        NOTC = 
        PASS = 
    }
    class ISO20022.Acmt003001.NameAndAddress15 {
        + PstlAdr  : ISO20022.Acmt003001.PostalAddress21
        + Nm  : String
    }
    ISO20022.Acmt003001.NameAndAddress15 *-- ISO20022.Acmt003001.PostalAddress21
    class ISO20022.Acmt003001.NameAndAddress4 {
        + Adr  : ISO20022.Acmt003001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Acmt003001.NameAndAddress4 *-- ISO20022.Acmt003001.PostalAddress1
    class ISO20022.Acmt003001.NameAndAddress5 {
        + Adr  : ISO20022.Acmt003001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Acmt003001.NameAndAddress5 *-- ISO20022.Acmt003001.PostalAddress1
    class ISO20022.Acmt003001.NamePrefix1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.NamePrefix1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.NamePrefix1Code {
        MADM = 
        MISS = 
        MIST = 
        DOCT = 
    }
    class ISO20022.Acmt003001.NewIssueAllocation2 {
        + DeMnms  : ISO20022.Acmt003001.DeMinimus1Choice
        + XmptPrsnRsn  : String
        + Rstrctd  : String
    }
    ISO20022.Acmt003001.NewIssueAllocation2 *-- ISO20022.Acmt003001.DeMinimus1Choice
    class ISO20022.Acmt003001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Acmt003001.Notification2 {
        + DstrbtnTp  : ISO20022.Acmt003001.InformationDistribution1Choice
        + Reqrd  : String
        + NtfctnTp  : String
    }
    ISO20022.Acmt003001.Notification2 *-- ISO20022.Acmt003001.InformationDistribution1Choice
    class ISO20022.Acmt003001.OperationalStatus1Code {
        SPEC = 
        ENAB = 
    }
    class ISO20022.Acmt003001.OrderOriginatorEligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Acmt003001.Organisation23 {
        + PstlAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.PostalAddress21~
        + ShrtNm  : String
        + Nm  : String
    }
    ISO20022.Acmt003001.Organisation23 *-- ISO20022.Acmt003001.PostalAddress21
    class ISO20022.Acmt003001.Organisation40 {
        + PlcOfListg  : global::System.Collections.Generic.List~String~
        + TpOfOrg  : ISO20022.Acmt003001.OrganisationType1Choice
        + ModfdPstlAdr  : global::System.Collections.Generic.List~ISO20022.Acmt003001.ModificationScope34~
        + RegnDt  : DateTime
        + RegnCtry  : String
        + Purp  : String
        + LglNttyIdr  : String
        + Id  : ISO20022.Acmt003001.PartyIdentification177Choice
        + ShrtNm  : String
        + Nm  : String
    }
    ISO20022.Acmt003001.Organisation40 *-- ISO20022.Acmt003001.OrganisationType1Choice
    ISO20022.Acmt003001.Organisation40 *-- ISO20022.Acmt003001.ModificationScope34
    ISO20022.Acmt003001.Organisation40 *-- ISO20022.Acmt003001.PartyIdentification177Choice
    class ISO20022.Acmt003001.OrganisationType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.OrganisationType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.OrganisationType1Code {
        PFUN = 
        PUBL = 
        PRIV = 
        IFUN = 
    }
    class ISO20022.Acmt003001.OtherIdentification3Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.OtherIdentification3Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.OwnershipBeneficiaryRate1 {
        + Frctn  : String
        + Rate  : Decimal
    }
    class ISO20022.Acmt003001.OwnershipType2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.OwnershipType2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.Party48Choice {
        + IndvPrsn  : ISO20022.Acmt003001.IndividualPerson38
        + Org  : ISO20022.Acmt003001.Organisation40
    }
    ISO20022.Acmt003001.Party48Choice *-- ISO20022.Acmt003001.IndividualPerson38
    ISO20022.Acmt003001.Party48Choice *-- ISO20022.Acmt003001.Organisation40
    class ISO20022.Acmt003001.PartyIdentification125Choice {
        + NmAndAdr  : ISO20022.Acmt003001.NameAndAddress5
        + PrtryId  : ISO20022.Acmt003001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Acmt003001.PartyIdentification125Choice *-- ISO20022.Acmt003001.NameAndAddress5
    ISO20022.Acmt003001.PartyIdentification125Choice *-- ISO20022.Acmt003001.GenericIdentification1
    class ISO20022.Acmt003001.PartyIdentification177Choice {
        + PrtryId  : ISO20022.Acmt003001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Acmt003001.PartyIdentification177Choice *-- ISO20022.Acmt003001.GenericIdentification1
    class ISO20022.Acmt003001.PartyIdentification182Choice {
        + NtlRegnNb  : String
        + TaxIdNb  : String
        + NmAndAdr  : ISO20022.Acmt003001.NameAndAddress15
        + PrtryId  : ISO20022.Acmt003001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Acmt003001.PartyIdentification182Choice *-- ISO20022.Acmt003001.NameAndAddress15
    ISO20022.Acmt003001.PartyIdentification182Choice *-- ISO20022.Acmt003001.GenericIdentification1
    class ISO20022.Acmt003001.PartyIdentification220 {
        + LglNttyIdr  : String
        + Id  : ISO20022.Acmt003001.PartyIdentification182Choice
    }
    ISO20022.Acmt003001.PartyIdentification220 *-- ISO20022.Acmt003001.PartyIdentification182Choice
    class ISO20022.Acmt003001.PartyIdentificationType7Code {
        GIIN = 
        INCL = 
        NINV = 
        EMID = 
        DRLC = 
        AREG = 
        CPFA = 
        ITIN = 
        GTIN = 
        GUNL = 
        SRSA = 
        SOCS = 
        POCD = 
        PASS = 
        OTHR = 
        NRIN = 
        IDCD = 
        ATIN = 
    }
    class ISO20022.Acmt003001.PartyProfileInformation5 {
        + KnowYourCstmrDBChck  : ISO20022.Acmt003001.DataBaseCheck1
        + KnowYourCstmrChckTp  : ISO20022.Acmt003001.KYCCheckType1Choice
        + RskLvl  : ISO20022.Acmt003001.RiskLevel2Choice
        + CstmrCndctClssfctn  : ISO20022.Acmt003001.CustomerConductClassification1Choice
        + SrcOfWlth  : String
        + SlryRg  : String
        + NxtRvsnDt  : DateTime
        + ChckngFrqcy  : String
        + ChckngDt  : DateTime
        + CertTp  : ISO20022.Acmt003001.CertificationType1Choice
        + RspnsblPty  : String
        + ChckngPty  : String
        + VldtngPty  : String
        + CertfctnInd  : String
    }
    ISO20022.Acmt003001.PartyProfileInformation5 *-- ISO20022.Acmt003001.DataBaseCheck1
    ISO20022.Acmt003001.PartyProfileInformation5 *-- ISO20022.Acmt003001.KYCCheckType1Choice
    ISO20022.Acmt003001.PartyProfileInformation5 *-- ISO20022.Acmt003001.RiskLevel2Choice
    ISO20022.Acmt003001.PartyProfileInformation5 *-- ISO20022.Acmt003001.CustomerConductClassification1Choice
    ISO20022.Acmt003001.PartyProfileInformation5 *-- ISO20022.Acmt003001.CertificationType1Choice
    class ISO20022.Acmt003001.PartyRole1Code {
        INVS = 
        CUST = 
    }
    class ISO20022.Acmt003001.PartyRole2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.PartyRole2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.PartyRole4Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.PartyRole4Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.PartyRole5Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.PartyRole5Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.PaymentCard29 {
        + SeqNb  : String
        + SctyCd  : String
        + CardIssrId  : ISO20022.Acmt003001.PartyIdentification125Choice
        + CardIssrNm  : String
        + XpryDt  : String
        + StartDt  : String
        + HldrNm  : String
        + Nb  : String
        + Tp  : String
    }
    ISO20022.Acmt003001.PaymentCard29 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.PaymentInstrument17 {
        + IntrstPmtInstrm  : ISO20022.Acmt003001.PaymentInstrument19Choice
        + SvgsPlanPmtInstrm  : ISO20022.Acmt003001.PaymentInstrument24Choice
        + DvddPmtInstrm  : ISO20022.Acmt003001.PaymentInstrument19Choice
        + RedPmtInstrm  : ISO20022.Acmt003001.PaymentInstrument19Choice
        + SbcptPmtInstrm  : ISO20022.Acmt003001.PaymentInstrument24Choice
        + DvddPctg  : Decimal
        + SttlmCcy  : String
    }
    ISO20022.Acmt003001.PaymentInstrument17 *-- ISO20022.Acmt003001.PaymentInstrument19Choice
    ISO20022.Acmt003001.PaymentInstrument17 *-- ISO20022.Acmt003001.PaymentInstrument24Choice
    ISO20022.Acmt003001.PaymentInstrument17 *-- ISO20022.Acmt003001.PaymentInstrument19Choice
    ISO20022.Acmt003001.PaymentInstrument17 *-- ISO20022.Acmt003001.PaymentInstrument19Choice
    ISO20022.Acmt003001.PaymentInstrument17 *-- ISO20022.Acmt003001.PaymentInstrument24Choice
    class ISO20022.Acmt003001.PaymentInstrument19Choice {
        + BkrsDrftDtls  : ISO20022.Acmt003001.Cheque4
        + ChqDtls  : ISO20022.Acmt003001.Cheque4
    }
    ISO20022.Acmt003001.PaymentInstrument19Choice *-- ISO20022.Acmt003001.Cheque4
    ISO20022.Acmt003001.PaymentInstrument19Choice *-- ISO20022.Acmt003001.Cheque4
    class ISO20022.Acmt003001.PaymentInstrument24Choice {
        + BkrsDrft  : String
        + Chq  : String
        + DrctDbtDtls  : ISO20022.Acmt003001.DirectDebitMandate7
        + PmtCardDtls  : ISO20022.Acmt003001.PaymentCard29
    }
    ISO20022.Acmt003001.PaymentInstrument24Choice *-- ISO20022.Acmt003001.DirectDebitMandate7
    ISO20022.Acmt003001.PaymentInstrument24Choice *-- ISO20022.Acmt003001.PaymentCard29
    class ISO20022.Acmt003001.PersonalInformation1 {
        + NmOfPrtnr  : String
        + MdnNmOfMthr  : String
        + NmOfFthr  : String
    }
    class ISO20022.Acmt003001.PlanStatus1Code {
        SUSP = 
        CLOS = 
        ACTV = 
    }
    class ISO20022.Acmt003001.PlanStatus2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.PlanStatus2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.PoliticalExposureType2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.PoliticalExposureType2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.PoliticalExposureType2Code {
        PEXF = 
        PEXD = 
        YPEX = 
        NPEX = 
    }
    class ISO20022.Acmt003001.PoliticallyExposedPerson1 {
        + PltclyXpsdPrsnSts  : ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Choice
        + PltclyXpsdPrsnTp  : ISO20022.Acmt003001.PoliticalExposureType2Choice
    }
    ISO20022.Acmt003001.PoliticallyExposedPerson1 *-- ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Choice
    ISO20022.Acmt003001.PoliticallyExposedPerson1 *-- ISO20022.Acmt003001.PoliticalExposureType2Choice
    class ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Code {
        PE02 = 
        PE01 = 
        PE03 = 
    }
    class ISO20022.Acmt003001.PositionEffect3Code {
        LIFO = 
        FIFO = 
    }
    class ISO20022.Acmt003001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Acmt003001.PostalAddress21 {
        + Ctry  : String
        + Stat  : String
        + TwnNm  : String
        + Vllg  : String
        + DstrctNm  : String
        + PstCd  : String
        + SuiteId  : String
        + Flr  : String
        + SdInBldg  : String
        + PstBx  : String
        + BldgNm  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + CareOf  : String
        + RegnAdrInd  : String
        + MlngInd  : String
        + AdrTp  : ISO20022.Acmt003001.AddressType2Choice
    }
    ISO20022.Acmt003001.PostalAddress21 *-- ISO20022.Acmt003001.AddressType2Choice
    class ISO20022.Acmt003001.ProfileType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.ProfileType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.ProfileType1Code {
        TREA = 
        MAKE = 
        HFTR = 
        HEDG = 
    }
    class ISO20022.Acmt003001.Provided1Code {
        PROV = 
        NPRO = 
    }
    class ISO20022.Acmt003001.Rank1Code {
        SECO = 
        PRIM = 
    }
    class ISO20022.Acmt003001.Referred1Code {
        UKNW = 
        NRFR = 
        REFR = 
    }
    class ISO20022.Acmt003001.ReferredAgent3 {
        + RfrdPlcmntAgt  : ISO20022.Acmt003001.PartyIdentification125Choice
        + Rfrd  : String
    }
    ISO20022.Acmt003001.ReferredAgent3 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.RegisteredShareholderName1Choice {
        + Org  : ISO20022.Acmt003001.Organisation23
        + IndvPrsn  : ISO20022.Acmt003001.IndividualPerson29
    }
    ISO20022.Acmt003001.RegisteredShareholderName1Choice *-- ISO20022.Acmt003001.Organisation23
    ISO20022.Acmt003001.RegisteredShareholderName1Choice *-- ISO20022.Acmt003001.IndividualPerson29
    class ISO20022.Acmt003001.RegulatoryInformation1 {
        + Othr  : String
        + Grp  : String
        + Brnch  : String
        + Sctr  : String
    }
    class ISO20022.Acmt003001.Reinvestment4 {
        + RinvstmtPctg  : Decimal
        + ReqdNAVCcy  : String
        + FinInstrmDtls  : ISO20022.Acmt003001.FinancialInstrument87
    }
    ISO20022.Acmt003001.Reinvestment4 *-- ISO20022.Acmt003001.FinancialInstrument87
    class ISO20022.Acmt003001.Repartition6 {
        + CcyOfPlan  : String
        + FinInstrm  : ISO20022.Acmt003001.FinancialInstrument87
        + Qty  : ISO20022.Acmt003001.UnitsOrAmountOrPercentage1Choice
    }
    ISO20022.Acmt003001.Repartition6 *-- ISO20022.Acmt003001.FinancialInstrument87
    ISO20022.Acmt003001.Repartition6 *-- ISO20022.Acmt003001.UnitsOrAmountOrPercentage1Choice
    class ISO20022.Acmt003001.ResidentialStatus1Code {
        NRES = 
        PRES = 
        RESI = 
    }
    class ISO20022.Acmt003001.RestrictionStatus1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.RestrictionStatus1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.RestrictionStatus1Code {
        INAC = 
        ACTV = 
    }
    class ISO20022.Acmt003001.RiskLevel1Code {
        MEDM = 
        LOWW = 
        HIGH = 
    }
    class ISO20022.Acmt003001.RiskLevel2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.RiskLevel2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.RoundingDirection1Code {
        DIST = 
        STAN = 
        RDWN = 
        RDUP = 
    }
    class ISO20022.Acmt003001.RoundingParameters1 {
        + RndgDrctn  : String
        + RndgMdlus  : Decimal
    }
    class ISO20022.Acmt003001.SecurityIdentification25Choice {
        + OthrPrtryId  : ISO20022.Acmt003001.AlternateSecurityIdentification7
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
    ISO20022.Acmt003001.SecurityIdentification25Choice *-- ISO20022.Acmt003001.AlternateSecurityIdentification7
    class ISO20022.Acmt003001.SettlementFrequency1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.SettlementFrequency1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.SettlementInstructionReason1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.SettlementInstructionReason1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.SettlementInstructionReason1Code {
        CORP = 
        WTHP = 
        SUBS = 
        SELL = 
        BUYI = 
        SAVE = 
        REDM = 
        SAVP = 
        INTE = 
        DIVI = 
        CHAR = 
        CSHO = 
        ALLL = 
        CSHI = 
    }
    class ISO20022.Acmt003001.SimpleIdentificationInformation4 {
        + Id  : String
    }
    class ISO20022.Acmt003001.StatementFrequencyReason2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.StatementFrequencyReason2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.TaxExemptReason3Code {
        OANR = 
        TANR = 
        ADMI = 
        RIHO = 
        REFU = 
        PENF = 
        ORDR = 
        FORP = 
        DOME = 
        DIPL = 
        ASSO = 
        MINO = 
        INCA = 
        FORE = 
        EIOP = 
        EIFP = 
        RCIP = 
        RCRF = 
        RIAN = 
        RIRA = 
        E457X = 
        E403B = 
        SIRA = 
        E401K = 
        PFSP = 
        KEOG = 
        IRAR = 
        IRAC = 
        DECP = 
        NFQP = 
        NFPI = 
        ECYE = 
        EPRY = 
        EMCY = 
        EMPY = 
        ASTR = 
        PRYP = 
        CUYP = 
        IISA = 
        SISA = 
        MISA = 
        MASA = 
        NONE = 
    }
    class ISO20022.Acmt003001.TaxExemptionReason2Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.TaxExemptionReason2Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.TaxReporting3 {
        + Desc  : String
        + CshAcctDtls  : ISO20022.Acmt003001.CashAccount204
        + TaxRcpt  : ISO20022.Acmt003001.PartyIdentification125Choice
        + TaxPyer  : ISO20022.Acmt003001.PartyIdentification125Choice
        + TaxRate  : Decimal
        + TaxtnCtry  : String
    }
    ISO20022.Acmt003001.TaxReporting3 *-- ISO20022.Acmt003001.CashAccount204
    ISO20022.Acmt003001.TaxReporting3 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    ISO20022.Acmt003001.TaxReporting3 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.TaxWithholdingMethod3Code {
        WTRE = 
        WTHD = 
        WHCO = 
        CRTF = 
        REPT = 
        EXMT = 
        ACCT = 
        INVE = 
        MITX = 
    }
    class ISO20022.Acmt003001.ThirdPartyRights2 {
        + Desc  : String
        + Amt  : ISO20022.Acmt003001.ActiveCurrencyAndAmount
        + LglNttyIdr  : String
        + Hldr  : ISO20022.Acmt003001.PartyIdentification125Choice
        + DtTm  : DateTime
        + Tp  : String
    }
    ISO20022.Acmt003001.ThirdPartyRights2 *-- ISO20022.Acmt003001.ActiveCurrencyAndAmount
    ISO20022.Acmt003001.ThirdPartyRights2 *-- ISO20022.Acmt003001.PartyIdentification125Choice
    class ISO20022.Acmt003001.TransactionChannel2Code {
        BRAN = 
        HOBA = 
        FIAD = 
    }
    class ISO20022.Acmt003001.TransactionChannelType1Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.TransactionChannelType1Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.TransactionType5Choice {
        + Prtry  : ISO20022.Acmt003001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt003001.TransactionType5Choice *-- ISO20022.Acmt003001.GenericIdentification47
    class ISO20022.Acmt003001.TreasuryProfile1 {
        + Rate  : Decimal
        + TradrTp  : ISO20022.Acmt003001.PartyRole5Choice
        + Dt  : DateTime
    }
    ISO20022.Acmt003001.TreasuryProfile1 *-- ISO20022.Acmt003001.PartyRole5Choice
    class ISO20022.Acmt003001.UnitsOrAmount1Choice {
        + Unit  : Decimal
        + Amt  : ISO20022.Acmt003001.ActiveCurrencyAndAmount
    }
    ISO20022.Acmt003001.UnitsOrAmount1Choice *-- ISO20022.Acmt003001.ActiveCurrencyAndAmount
    class ISO20022.Acmt003001.UnitsOrAmountOrPercentage1Choice {
        + Pctg  : Decimal
        + Unit  : Decimal
        + Amt  : ISO20022.Acmt003001.ActiveCurrencyAndAmount
    }
    ISO20022.Acmt003001.UnitsOrAmountOrPercentage1Choice *-- ISO20022.Acmt003001.ActiveCurrencyAndAmount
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

## Value ISO20022.Acmt003001.Account23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltdAcctDtls|ISO20022.Acmt003001.GenericIdentification1||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RltdAcctDtls))|

---

## Value ISO20022.Acmt003001.Account32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSvcr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSvcr))|

---

## Value ISO20022.Acmt003001.AccountDesignation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Acmt003001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Acmt003001.AccountIdentificationAndName5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Entity ISO20022.Acmt003001.AccountModificationInstructionV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt003001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Acmt003001.Extension1>||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Acmt003001.MarketPracticeVersion1||XmlElement()||
|+|ModfdAddtlInf|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope45>||XmlElement()||
|+|ModfdSvcLvlAgrmt|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope44>||XmlElement()||
|+|ModfdCshSttlm|global::System.Collections.Generic.List<ISO20022.Acmt003001.CashSettlement4>||XmlElement()||
|+|ModfdWdrwlInvstmtPlan|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope41>||XmlElement()||
|+|ModfdSvgsInvstmtPlan|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope41>||XmlElement()||
|+|ModfdIsseAllcn|ISO20022.Acmt003001.ModificationScope21||XmlElement()||
|+|ModfdPlcmnt|ISO20022.Acmt003001.ModificationScope43||XmlElement()||
|+|ModfdIntrmies|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope40>||XmlElement()||
|+|ModfdAcctPties|global::System.Collections.Generic.List<ISO20022.Acmt003001.AccountParties18>||XmlElement()||
|+|ModfdInvstmtAcct|ISO20022.Acmt003001.InvestmentAccount75||XmlElement()||
|+|InvstmtAcctSelctn|ISO20022.Acmt003001.AccountSelection3Choice||XmlElement()||
|+|InstrDtls|ISO20022.Acmt003001.InvestmentAccountModification4||XmlElement()||
|+|PrvsRef|ISO20022.Acmt003001.AdditionalReference13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validList("""ModfdAddtlInf""",ModfdAddtlInf),validElement(ModfdAddtlInf),validList("""ModfdSvcLvlAgrmt""",ModfdSvcLvlAgrmt),validListMax("""ModfdSvcLvlAgrmt""",ModfdSvcLvlAgrmt,30),validElement(ModfdSvcLvlAgrmt),validList("""ModfdCshSttlm""",ModfdCshSttlm),validListMax("""ModfdCshSttlm""",ModfdCshSttlm,8),validElement(ModfdCshSttlm),validList("""ModfdWdrwlInvstmtPlan""",ModfdWdrwlInvstmtPlan),validListMax("""ModfdWdrwlInvstmtPlan""",ModfdWdrwlInvstmtPlan,10),validElement(ModfdWdrwlInvstmtPlan),validList("""ModfdSvgsInvstmtPlan""",ModfdSvgsInvstmtPlan),validListMax("""ModfdSvgsInvstmtPlan""",ModfdSvgsInvstmtPlan,50),validElement(ModfdSvgsInvstmtPlan),validElement(ModfdIsseAllcn),validElement(ModfdPlcmnt),validList("""ModfdIntrmies""",ModfdIntrmies),validElement(ModfdIntrmies),validList("""ModfdAcctPties""",ModfdAcctPties),validElement(ModfdAcctPties),validElement(ModfdInvstmtAcct),validElement(InvstmtAcctSelctn),validElement(InstrDtls),validElement(PrvsRef),validElement(MsgId))|

---

## Value ISO20022.Acmt003001.AccountOwner3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgOwnrId|ISO20022.Acmt003001.PartyIdentification220||XmlElement()||
|+|IndvOwnrId|ISO20022.Acmt003001.IndividualPersonIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgOwnrId),validElement(IndvOwnrId),validChoice(OrgOwnrId,IndvOwnrId))|

---

## Enum ISO20022.Acmt003001.AccountOwnershipType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SIGL|Int32||XmlEnum("""SIGL""")||
||RGIC|Int32||XmlEnum("""RGIC""")||
||ONIS|Int32||XmlEnum("""ONIS""")||
||NFPO|Int32||XmlEnum("""NFPO""")||
||NOMI|Int32||XmlEnum("""NOMI""")||
||LLCO|Int32||XmlEnum("""LLCO""")||
||JOIN|Int32||XmlEnum("""JOIN""")||
||COMO|Int32||XmlEnum("""COMO""")||
||JOIT|Int32||XmlEnum("""JOIT""")||
||GOVO|Int32||XmlEnum("""GOVO""")||
||TRUS|Int32||XmlEnum("""TRUS""")||
||PART|Int32||XmlEnum("""PART""")||
||EURE|Int32||XmlEnum("""EURE""")||
||CUST|Int32||XmlEnum("""CUST""")||
||CORP|Int32||XmlEnum("""CORP""")||
||ENTR|Int32||XmlEnum("""ENTR""")||
||LIPA|Int32||XmlEnum("""LIPA""")||
||UNCO|Int32||XmlEnum("""UNCO""")||

---

## Value ISO20022.Acmt003001.AccountParties13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|JntOwnr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|Nmnee|ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17||XmlElement()||
|+|Trstee|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|PmryOwnr|ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""JntOwnr""",JntOwnr),validList("""JntOwnr""",JntOwnr),validListMax("""JntOwnr""",JntOwnr,5),validElement(JntOwnr),validElement(Nmnee),validRequired("""Trstee""",Trstee),validList("""Trstee""",Trstee),validListMax("""Trstee""",Trstee,5),validElement(Trstee),validElement(PmryOwnr),validChoice(JntOwnr,Nmnee,Trstee,PmryOwnr))|

---

## Value ISO20022.Acmt003001.AccountParties18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegdShrhldrNm|ISO20022.Acmt003001.RegisteredShareholderName1Choice||XmlElement()||
|+|Prtctr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|SnrMggOffcl|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|Sttlr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|Grntr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|OthrPty|global::System.Collections.Generic.List<ISO20022.Acmt003001.ExtendedParty15>||XmlElement()||
|+|Admstr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|SucssrOnDth|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|CtdnForMnr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|LglGuardn|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|PwrOfAttny|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|Bnfcry|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|ScndryOwnr|global::System.Collections.Generic.List<ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17>||XmlElement()||
|+|PrncplAcctPty|ISO20022.Acmt003001.AccountParties13Choice||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RegdShrhldrNm),validList("""Prtctr""",Prtctr),validElement(Prtctr),validList("""SnrMggOffcl""",SnrMggOffcl),validElement(SnrMggOffcl),validList("""Sttlr""",Sttlr),validElement(Sttlr),validList("""Grntr""",Grntr),validElement(Grntr),validList("""OthrPty""",OthrPty),validElement(OthrPty),validList("""Admstr""",Admstr),validElement(Admstr),validList("""SucssrOnDth""",SucssrOnDth),validElement(SucssrOnDth),validList("""CtdnForMnr""",CtdnForMnr),validElement(CtdnForMnr),validList("""LglGuardn""",LglGuardn),validElement(LglGuardn),validList("""PwrOfAttny""",PwrOfAttny),validElement(PwrOfAttny),validList("""Bnfcry""",Bnfcry),validElement(Bnfcry),validList("""ScndryOwnr""",ScndryOwnr),validElement(ScndryOwnr),validElement(PrncplAcctPty))|

---

## Value ISO20022.Acmt003001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.AccountSelection3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrAcctSelctnData|ISO20022.Acmt003001.InvestmentAccount76||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrAcctSelctnData),validChoice(OthrAcctSelctnData,AcctId))|

---

## Value ISO20022.Acmt003001.AccountStatusUpdateInstruction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UpdInstrRsn|ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1Choice||XmlElement()||
|+|UpdInstr|ISO20022.Acmt003001.AccountStatusUpdateInstruction1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UpdInstrRsn),validElement(UpdInstr))|

---

## Value ISO20022.Acmt003001.AccountStatusUpdateInstruction1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.AccountStatusUpdateInstruction1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REAC|Int32||XmlEnum("""REAC""")||
||CLOS|Int32||XmlEnum("""CLOS""")||

---

## Value ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt003001.AccountStatusUpdateInstructionReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt003001.AccountStatusUpdateInstructionReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Acmt003001.AccountStatusUpdateInstructionReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.AccountStatusUpdateRequestReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLOE|Int32||XmlEnum("""CLOE""")||

---

## Value ISO20022.Acmt003001.AccountType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.AccountUsageType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.AccountUsageType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRDP|Int32||XmlEnum("""TRDP""")||
||SETP|Int32||XmlEnum("""SETP""")||
||ISSP|Int32||XmlEnum("""ISSP""")||
||INVE|Int32||XmlEnum("""INVE""")||

---

## Value ISO20022.Acmt003001.AccountingStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.AccountingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NDOM|Int32||XmlEnum("""NDOM""")||
||YDOM|Int32||XmlEnum("""YDOM""")||

---

## Value ISO20022.Acmt003001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Acmt003001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Acmt003001.AdditionalReference13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Value ISO20022.Acmt003001.AdditiononalInformation13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prd|ISO20022.Acmt003001.DateTimePeriod2||XmlElement()||
|+|Sts|ISO20022.Acmt003001.RestrictionStatus1Choice||XmlElement()||
|+|Rgltr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Tp|String||XmlElement()||
|+|AcctVldtn|String||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|Lmttn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prd),validElement(Sts),validElement(Rgltr))|

---

## Value ISO20022.Acmt003001.AddressType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.AddressType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||

---

## Value ISO20022.Acmt003001.AddressType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Acmt003001.AlternateSecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Acmt003001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Value ISO20022.Acmt003001.BlockedHoldingDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HldgCertNb|String||XmlElement()||
|+|PrtlHldgUnits|Decimal||XmlElement()||
|+|BlckdHldg|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.BlockedReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.BlockedReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAN|Int32||XmlEnum("""TRAN""")||
||SANC|Int32||XmlEnum("""SANC""")||
||TRPE|Int32||XmlEnum("""TRPE""")||
||PLDG|Int32||XmlEnum("""PLDG""")||
||PCOM|Int32||XmlEnum("""PCOM""")||
||MORT|Int32||XmlEnum("""MORT""")||
||CNFS|Int32||XmlEnum("""CNFS""")||
||CMMT|Int32||XmlEnum("""CMMT""")||
||BKRP|Int32||XmlEnum("""BKRP""")||

---

## Value ISO20022.Acmt003001.BlockedStatusReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt003001.BlockedReason2Choice>||XmlElement()||
|+|Blckd|String||XmlElement()||
|+|TxTp|ISO20022.Acmt003001.TransactionType5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn),validElement(TxTp))|

---

## Value ISO20022.Acmt003001.BlockedStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt003001.BlockedStatusReason2>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Acmt003001.BranchData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Acmt003001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr))|

---

## Value ISO20022.Acmt003001.CRSForm1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.CRSFormType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CER7|Int32||XmlEnum("""CER7""")||
||CER2|Int32||XmlEnum("""CER2""")||
||CER1|Int32||XmlEnum("""CER1""")||
||CER8|Int32||XmlEnum("""CER8""")||
||CER6|Int32||XmlEnum("""CER6""")||
||CER5|Int32||XmlEnum("""CER5""")||
||CER3|Int32||XmlEnum("""CER3""")||
||CER4|Int32||XmlEnum("""CER4""")||

---

## Value ISO20022.Acmt003001.CRSSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.CRSSourceStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DECL|Int32||XmlEnum("""DECL""")||
||CALC|Int32||XmlEnum("""CALC""")||

---

## Enum ISO20022.Acmt003001.CRSStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||C114|Int32||XmlEnum("""C114""")||
||C113|Int32||XmlEnum("""C113""")||
||C112|Int32||XmlEnum("""C112""")||
||C111|Int32||XmlEnum("""C111""")||
||C110|Int32||XmlEnum("""C110""")||
||C109|Int32||XmlEnum("""C109""")||
||C108|Int32||XmlEnum("""C108""")||
||C107|Int32||XmlEnum("""C107""")||
||C106|Int32||XmlEnum("""C106""")||
||C105|Int32||XmlEnum("""C105""")||
||C104|Int32||XmlEnum("""C104""")||
||C103|Int32||XmlEnum("""C103""")||
||C102|Int32||XmlEnum("""C102""")||
||C101|Int32||XmlEnum("""C101""")||

---

## Value ISO20022.Acmt003001.CRSStatus3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.CRSStatus4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XcptnlRptgCtry|String||XmlElement()||
|+|Src|ISO20022.Acmt003001.CRSSource1Choice||XmlElement()||
|+|Tp|ISO20022.Acmt003001.CRSStatus3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""XcptnlRptgCtry""",XcptnlRptgCtry,"""[A-Z]{2,2}"""),validElement(Src),validElement(Tp))|

---

## Enum ISO20022.Acmt003001.CardType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Acmt003001.CashAccount204


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DvddPctg|Decimal||XmlElement()||
|+|CshAcctDsgnt|ISO20022.Acmt003001.AccountDesignation1Choice||XmlElement()||
|+|CshAcctPurp|ISO20022.Acmt003001.CashAccountType3Choice||XmlElement()||
|+|SttlmInstrRsn|ISO20022.Acmt003001.SettlementInstructionReason1Choice||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|InvstmtAcctTp|ISO20022.Acmt003001.AccountType2Choice||XmlElement()||
|+|AcctOwnrOthrId|global::System.Collections.Generic.List<ISO20022.Acmt003001.GenericIdentification82>||XmlElement()||
|+|AcctSvcrBrnch|ISO20022.Acmt003001.BranchData4||XmlElement()||
|+|AcctSvcr|ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Id|ISO20022.Acmt003001.AccountIdentificationAndName5||XmlElement()||
|+|SttlmCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshAcctDsgnt),validElement(CshAcctPurp),validElement(SttlmInstrRsn),validElement(InvstmtAcctTp),validList("""AcctOwnrOthrId""",AcctOwnrOthrId),validElement(AcctOwnrOthrId),validElement(AcctSvcrBrnch),validElement(AcctSvcr),validElement(AcctOwnr),validElement(Id),validPattern("""SttlmCcy""",SttlmCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Acmt003001.CashAccountType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.CashAccountType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SEGT|Int32||XmlEnum("""SEGT""")||
||MARR|Int32||XmlEnum("""MARR""")||
||SETT|Int32||XmlEnum("""SETT""")||
||COLL|Int32||XmlEnum("""COLL""")||
||LEND|Int32||XmlEnum("""LEND""")||

---

## Value ISO20022.Acmt003001.CashSettlement4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCshSttlmDtls|global::System.Collections.Generic.List<ISO20022.Acmt003001.PaymentInstrument17>||XmlElement()||
|+|CshAcctDtls|global::System.Collections.Generic.List<ISO20022.Acmt003001.CashAccount204>||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrCshSttlmDtls""",OthrCshSttlmDtls),validElement(OthrCshSttlmDtls),validList("""CshAcctDtls""",CshAcctDtls),validElement(CshAcctDtls))|

---

## Enum ISO20022.Acmt003001.CertificateType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PKIC|Int32||XmlEnum("""PKIC""")||
||PRAD|Int32||XmlEnum("""PRAD""")||
||PASS|Int32||XmlEnum("""PASS""")||
||LREF|Int32||XmlEnum("""LREF""")||
||INCU|Int32||XmlEnum("""INCU""")||
||IDEN|Int32||XmlEnum("""IDEN""")||
||GOST|Int32||XmlEnum("""GOST""")||
||DFOR|Int32||XmlEnum("""DFOR""")||
||DVLC|Int32||XmlEnum("""DVLC""")||
||AMLC|Int32||XmlEnum("""AMLC""")||

---

## Value ISO20022.Acmt003001.CertificationType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.Cheque4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PyeeId|ISO20022.Acmt003001.NameAndAddress5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PyeeId))|

---

## Value ISO20022.Acmt003001.CitizenshipInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MnrInd|String||XmlElement()||
|+|Ntlty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.CivilStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.CivilStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WIDO|Int32||XmlEnum("""WIDO""")||
||UNIO|Int32||XmlEnum("""UNIO""")||
||SING|Int32||XmlEnum("""SING""")||
||SEPA|Int32||XmlEnum("""SEPA""")||
||MARR|Int32||XmlEnum("""MARR""")||
||LDIV|Int32||XmlEnum("""LDIV""")||
||DIVO|Int32||XmlEnum("""DIVO""")||

---

## Value ISO20022.Acmt003001.ClearingSystemMemberIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AUBSBs|String||XmlElement()||
|+|AUBSBx|String||XmlElement()||
|+|HKNCC|String||XmlElement()||
|+|ZANCC|String||XmlElement()||
|+|ESNCC|String||XmlElement()||
|+|DEBLZ|String||XmlElement()||
|+|CHSIC|String||XmlElement()||
|+|CACPA|String||XmlElement()||
|+|ATBLZ|String||XmlElement()||
|+|ITNCC|String||XmlElement()||
|+|RUCB|String||XmlElement()||
|+|PTNCC|String||XmlElement()||
|+|USFW|String||XmlElement()||
|+|CHBC|String||XmlElement()||
|+|USCH|String||XmlElement()||
|+|GBSC|String||XmlElement()||
|+|IENSC|String||XmlElement()||
|+|NZNCC|String||XmlElement()||
|+|USCHU|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AUBSBs""",AUBSBs,"""AU[0-9]{6,6}"""),validPattern("""AUBSBx""",AUBSBx,"""AU[0-9]{6,6}"""),validPattern("""HKNCC""",HKNCC,"""HK[0-9]{3,3}"""),validPattern("""ZANCC""",ZANCC,"""ZA[0-9]{6,6}"""),validPattern("""ESNCC""",ESNCC,"""ES[0-9]{8,9}"""),validPattern("""DEBLZ""",DEBLZ,"""BL[0-9]{8,8}"""),validPattern("""CHSIC""",CHSIC,"""SW[0-9]{6,6}"""),validPattern("""CACPA""",CACPA,"""CA[0-9]{9,9}"""),validPattern("""ATBLZ""",ATBLZ,"""AT[0-9]{5,5}"""),validPattern("""ITNCC""",ITNCC,"""IT[0-9]{10,10}"""),validPattern("""RUCB""",RUCB,"""RU[0-9]{9,9}"""),validPattern("""PTNCC""",PTNCC,"""PT[0-9]{8,8}"""),validPattern("""USFW""",USFW,"""FW[0-9]{9,9}"""),validPattern("""CHBC""",CHBC,"""SW[0-9]{3,5}"""),validPattern("""USCH""",USCH,"""CP[0-9]{4,4}"""),validPattern("""GBSC""",GBSC,"""SC[0-9]{6,6}"""),validPattern("""IENSC""",IENSC,"""IE[0-9]{6,6}"""),validPattern("""NZNCC""",NZNCC,"""NZ[0-9]{6,6}"""),validPattern("""USCHU""",USCHU,"""CH[0-9]{6,6}"""),validChoice(AUBSBs,AUBSBx,HKNCC,ZANCC,ESNCC,DEBLZ,CHSIC,CACPA,ATBLZ,ITNCC,RUCB,PTNCC,USFW,CHBC,USCH,GBSC,IENSC,NZNCC,USCHU))|

---

## Enum ISO20022.Acmt003001.Collateral1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NCOL|Int32||XmlEnum("""NCOL""")||
||COLL|Int32||XmlEnum("""COLL""")||

---

## Value ISO20022.Acmt003001.CommunicationAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|URLAdr|String||XmlElement()||
|+|TlxAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|Mob|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|AdrTp|ISO20022.Acmt003001.AddressType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""Mob""",Mob,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""Phne""",Phne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validElement(AdrTp))|

---

## Enum ISO20022.Acmt003001.CommunicationMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROP|Int32||XmlEnum("""PROP""")||
||EMAL|Int32||XmlEnum("""EMAL""")||
||FAXI|Int32||XmlEnum("""FAXI""")||
||SWMX|Int32||XmlEnum("""SWMX""")||
||SWMT|Int32||XmlEnum("""SWMT""")||

---

## Value ISO20022.Acmt003001.CommunicationMethod3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.CompanyLink1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.CompanyLink1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RELA|Int32||XmlEnum("""RELA""")||
||PCOM|Int32||XmlEnum("""PCOM""")||
||MEMB|Int32||XmlEnum("""MEMB""")||
||PART|Int32||XmlEnum("""PART""")||
||BROK|Int32||XmlEnum("""BROK""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Enum ISO20022.Acmt003001.ConductClassification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STAN|Int32||XmlEnum("""STAN""")||
||RCLT|Int32||XmlEnum("""RCLT""")||
||NSTA|Int32||XmlEnum("""NSTA""")||

---

## Value ISO20022.Acmt003001.ConsolidationType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.ConsolidationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||GENL|Int32||XmlEnum("""GENL""")||

---

## Value ISO20022.Acmt003001.CountryAndResidentialStatusType2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ResdtlSts|String||XmlElement()||
|+|Ctry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""))|

---

## Enum ISO20022.Acmt003001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Acmt003001.CustomerConductClassification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.DataBaseCheck1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|DBChck|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Acmt003001.DataModification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||UPDT|Int32||XmlEnum("""UPDT""")||
||INSE|Int32||XmlEnum("""INSE""")||

---

## Enum ISO20022.Acmt003001.DataModification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||INSE|Int32||XmlEnum("""INSE""")||

---

## Value ISO20022.Acmt003001.DateAndAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Acmt003001.ActiveCurrencyAndAmount||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Acmt003001.DateAndDateTime1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Acmt003001.DateTimePeriod2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.DeMinimus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DeMnmsNotAplbl|ISO20022.Acmt003001.DeMinimusNotApplicable1||XmlElement()||
|+|DeMnmsAplbl|ISO20022.Acmt003001.DeMinimusApplicable1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DeMnmsNotAplbl),validElement(DeMnmsAplbl),validChoice(DeMnmsNotAplbl,DeMnmsAplbl))|

---

## Value ISO20022.Acmt003001.DeMinimusApplicable1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pctg|Decimal||XmlElement()||
|+|NewIssePrmssn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.DeMinimusNotApplicable1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RstrctdPrsnRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.DirectDebitMandate7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MndtId|String||XmlElement()||
|+|RegnId|String||XmlElement()||
|+|CdtrAgtBrnch|ISO20022.Acmt003001.BranchData4||XmlElement()||
|+|CdtrAgt|ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice||XmlElement()||
|+|DbtrAgtBrnch|ISO20022.Acmt003001.BranchData4||XmlElement()||
|+|DbtrAgt|ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice||XmlElement()||
|+|Cdtr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|DbtrNtlRegnNb|String||XmlElement()||
|+|DbtrTaxIdNb|String||XmlElement()||
|+|Dbtr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|DbtrAcct|ISO20022.Acmt003001.AccountIdentificationAndName5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAgtBrnch),validElement(CdtrAgt),validElement(DbtrAgtBrnch),validElement(DbtrAgt),validElement(Cdtr),validElement(Dbtr),validElement(DbtrAcct))|

---

## Enum ISO20022.Acmt003001.DistributionPolicy1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACCU|Int32||XmlEnum("""ACCU""")||
||DIST|Int32||XmlEnum("""DIST""")||

---

## Type ISO20022.Acmt003001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctModInstr|ISO20022.Acmt003001.AccountModificationInstructionV08||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctModInstr))|

---

## Value ISO20022.Acmt003001.DocumentToSend4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MtdOfTrnsmssn|ISO20022.Acmt003001.CommunicationMethod3Choice||XmlElement()||
|+|Rcpt|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MtdOfTrnsmssn),validElement(Rcpt))|

---

## Enum ISO20022.Acmt003001.Eligible1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NELI|Int32||XmlEnum("""NELI""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Enum ISO20022.Acmt003001.EventFrequency10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADHO|Int32||XmlEnum("""ADHO""")||
||DAIL|Int32||XmlEnum("""DAIL""")||

---

## Enum ISO20022.Acmt003001.EventFrequency1Code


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

## Enum ISO20022.Acmt003001.EventFrequency8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||TWMN|Int32||XmlEnum("""TWMN""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||ONDE|Int32||XmlEnum("""ONDE""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||INDA|Int32||XmlEnum("""INDA""")||
||TYEA|Int32||XmlEnum("""TYEA""")||
||TOWK|Int32||XmlEnum("""TOWK""")||
||TOMN|Int32||XmlEnum("""TOMN""")||
||FOMN|Int32||XmlEnum("""FOMN""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||YEAR|Int32||XmlEnum("""YEAR""")||
||ADHO|Int32||XmlEnum("""ADHO""")||

---

## Enum ISO20022.Acmt003001.EventFrequency9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NONE|Int32||XmlEnum("""NONE""")||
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

## Value ISO20022.Acmt003001.ExtendedParty15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPtyDtls|ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17||XmlElement()||
|+|XtndedPtyRole|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPtyDtls))|

---

## Value ISO20022.Acmt003001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.FATCAForm1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.FATCAFormType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CER6|Int32||XmlEnum("""CER6""")||
||CER4|Int32||XmlEnum("""CER4""")||
||CER3|Int32||XmlEnum("""CER3""")||
||CER2|Int32||XmlEnum("""CER2""")||
||CER1|Int32||XmlEnum("""CER1""")||
||CER7|Int32||XmlEnum("""CER7""")||
||CER5|Int32||XmlEnum("""CER5""")||

---

## Value ISO20022.Acmt003001.FATCASource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.FATCASourceStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DECL|Int32||XmlEnum("""DECL""")||
||CALC|Int32||XmlEnum("""CALC""")||

---

## Enum ISO20022.Acmt003001.FATCAStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||F206|Int32||XmlEnum("""F206""")||
||F205|Int32||XmlEnum("""F205""")||
||F204|Int32||XmlEnum("""F204""")||
||F203|Int32||XmlEnum("""F203""")||
||F202|Int32||XmlEnum("""F202""")||
||F201|Int32||XmlEnum("""F201""")||
||F105|Int32||XmlEnum("""F105""")||
||F104|Int32||XmlEnum("""F104""")||
||F103|Int32||XmlEnum("""F103""")||
||F102|Int32||XmlEnum("""F102""")||
||F101|Int32||XmlEnum("""F101""")||

---

## Value ISO20022.Acmt003001.FATCAStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Src|ISO20022.Acmt003001.FATCASource1Choice||XmlElement()||
|+|Tp|ISO20022.Acmt003001.FATCAStatus2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Src),validElement(Tp))|

---

## Value ISO20022.Acmt003001.FATCAStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.FinancialInstitutionIdentification11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Acmt003001.SimpleIdentificationInformation4||XmlElement()||
|+|ClrSysMmbId|ISO20022.Acmt003001.ClearingSystemMemberIdentification4Choice||XmlElement()||
|+|BICFI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Acmt003001.NameAndAddress5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validElement(NmAndAdr),validChoice(PrtryId,ClrSysMmbId,BICFI,NmAndAdr))|

---

## Value ISO20022.Acmt003001.FinancialInstrument55


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdctGrp|String||XmlElement()||
|+|DstrbtnPlcy|String||XmlElement()||
|+|SctiesForm|String||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|SplmtryId|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Acmt003001.FinancialInstrument87


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OprlSts|String||XmlElement()||
|+|FndIntntn|String||XmlElement()||
|+|FndOwnrsh|String||XmlElement()||
|+|ThrdPtyRghts|ISO20022.Acmt003001.ThirdPartyRights2||XmlElement()||
|+|Coll|String||XmlElement()||
|+|Pldgg|String||XmlElement()||
|+|BlckdHldgDtls|ISO20022.Acmt003001.BlockedHoldingDetails2||XmlElement()||
|+|PdctGrp|String||XmlElement()||
|+|DstrbtnPlcy|String||XmlElement()||
|+|SctiesForm|String||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|SplmtryId|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ThrdPtyRghts),validElement(BlckdHldgDtls),validElement(Id))|

---

## Value ISO20022.Acmt003001.FiscalYear1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EndDt|DateTime||XmlElement()||
|+|StartDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(EndDt,StartDt))|

---

## Enum ISO20022.Acmt003001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Acmt003001.Frequency20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.FundCashAccount4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CPEN|Int32||XmlEnum("""CPEN""")||
||PPEN|Int32||XmlEnum("""PPEN""")||
||CSDP|Int32||XmlEnum("""CSDP""")||
||CSDM|Int32||XmlEnum("""CSDM""")||
||ICSA|Int32||XmlEnum("""ICSA""")||
||TOFF|Int32||XmlEnum("""TOFF""")||
||CSDO|Int32||XmlEnum("""CSDO""")||
||SRSA|Int32||XmlEnum("""SRSA""")||
||CPFS|Int32||XmlEnum("""CPFS""")||
||CPFO|Int32||XmlEnum("""CPFO""")||
||HEDG|Int32||XmlEnum("""HEDG""")||

---

## Enum ISO20022.Acmt003001.FundIntention1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NQUA|Int32||XmlEnum("""NQUA""")||
||YQUA|Int32||XmlEnum("""YQUA""")||

---

## Enum ISO20022.Acmt003001.FundOwnership1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NALL|Int32||XmlEnum("""NALL""")||
||YALL|Int32||XmlEnum("""YALL""")||

---

## Value ISO20022.Acmt003001.GDPRData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CnsntDt|DateTime||XmlElement()||
|+|CnsntInd|String||XmlElement()||
|+|CnsntTp|ISO20022.Acmt003001.GDPRDataConsent1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnsntTp))|

---

## Value ISO20022.Acmt003001.GDPRDataConsent1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.GDPRDataConsent1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DP02|Int32||XmlEnum("""DP02""")||
||DP01|Int32||XmlEnum("""DP01""")||
||DP03|Int32||XmlEnum("""DP03""")||
||DP00|Int32||XmlEnum("""DP00""")||

---

## Enum ISO20022.Acmt003001.Gender1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MALE|Int32||XmlEnum("""MALE""")||
||FEMA|Int32||XmlEnum("""FEMA""")||

---

## Value ISO20022.Acmt003001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Acmt003001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Acmt003001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Acmt003001.GenericIdentification81


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|ISO20022.Acmt003001.OtherIdentification3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdTp))|

---

## Value ISO20022.Acmt003001.GenericIdentification82


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IssrCtry|String||XmlElement()||
|+|Stat|String||XmlElement()||
|+|XpryDt|DateTime||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|ISO20022.Acmt003001.OtherIdentification3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IssrCtry""",IssrCtry,"""[A-Z]{2,2}"""),validElement(Tp))|

---

## Value ISO20022.Acmt003001.HighFrequencyTradingProfile1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CnsldtnTp|ISO20022.Acmt003001.ConsolidationType1Choice||XmlElement()||
|+|SttlmFrqcy|ISO20022.Acmt003001.SettlementFrequency1Choice||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnsldtnTp),validElement(SttlmFrqcy))|

---

## Enum ISO20022.Acmt003001.Holding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRTH|Int32||XmlEnum("""PRTH""")||
||NPRH|Int32||XmlEnum("""NPRH""")||
||CERT|Int32||XmlEnum("""CERT""")||

---

## Value ISO20022.Acmt003001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2}"""),validChoice(Prtry,Dmst))|

---

## Enum ISO20022.Acmt003001.IncomePreference2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECU|Int32||XmlEnum("""SECU""")||
||CASH|Int32||XmlEnum("""CASH""")||

---

## Value ISO20022.Acmt003001.IndividualPerson29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.PostalAddress21>||XmlElement()||
|+|Nm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|NmPrfx|ISO20022.Acmt003001.NamePrefix1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""PstlAdr""",PstlAdr),validList("""PstlAdr""",PstlAdr),validListMax("""PstlAdr""",PstlAdr,5),validElement(PstlAdr),validElement(NmPrfx))|

---

## Value ISO20022.Acmt003001.IndividualPerson35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BirthDt|DateTime||XmlElement()||
|+|Gndr|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.IndividualPerson38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GDPRData|global::System.Collections.Generic.List<ISO20022.Acmt003001.GDPRData1>||XmlElement()||
|+|FmlyInf|ISO20022.Acmt003001.PersonalInformation1||XmlElement()||
|+|EdctnLvl|String||XmlElement()||
|+|CvlSts|ISO20022.Acmt003001.CivilStatus1Choice||XmlElement()||
|+|DthDt|DateTime||XmlElement()||
|+|PltclyXpsdPrsn|ISO20022.Acmt003001.PoliticallyExposedPerson1||XmlElement()||
|+|BizFctn|String||XmlElement()||
|+|EmplngCpny|String||XmlElement()||
|+|ModfdCtznsh|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope39>||XmlElement()||
|+|ModfdPstlAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope34>||XmlElement()||
|+|Prfssn|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|CtryOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
|+|Gndr|String||XmlElement()||
|+|NmSfx|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|NmPrfx|ISO20022.Acmt003001.NamePrefix1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""GDPRData""",GDPRData),validElement(GDPRData),validElement(FmlyInf),validElement(CvlSts),validElement(PltclyXpsdPrsn),validList("""ModfdCtznsh""",ModfdCtznsh),validListMax("""ModfdCtznsh""",ModfdCtznsh,3),validElement(ModfdCtznsh),validList("""ModfdPstlAdr""",ModfdPstlAdr),validElement(ModfdPstlAdr),validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2}"""),validElement(NmPrfx))|

---

## Value ISO20022.Acmt003001.IndividualPersonIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrsnNm|ISO20022.Acmt003001.IndividualPerson35||XmlElement()||
|+|IdNb|ISO20022.Acmt003001.GenericIdentification81||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrsnNm),validElement(IdNb),validChoice(PrsnNm,IdNb))|

---

## Value ISO20022.Acmt003001.InformationDistribution1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.InformationDistribution2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PAPR|Int32||XmlEnum("""PAPR""")||
||NONE|Int32||XmlEnum("""NONE""")||
||ELEC|Int32||XmlEnum("""ELEC""")||

---

## Value ISO20022.Acmt003001.InitialAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Acmt003001.ActiveCurrencyAndAmount||XmlElement()||
|+|InitlNbOfInstlmts|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,InitlNbOfInstlmts))|

---

## Enum ISO20022.Acmt003001.Insurance1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PDIS|Int32||XmlEnum("""PDIS""")||
||LIFE|Int32||XmlEnum("""LIFE""")||

---

## Value ISO20022.Acmt003001.InsuranceType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.Intermediary46


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Acmt003001.NameAndAddress4||XmlElement()||
|+|ScndryComAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.CommunicationAddress6>||XmlElement()||
|+|PmryComAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.CommunicationAddress6>||XmlElement()||
|+|Role|ISO20022.Acmt003001.PartyRole2Choice||XmlElement()||
|+|WvdTrlrComssnInd|String||XmlElement()||
|+|Acct|ISO20022.Acmt003001.Account32||XmlElement()||
|+|LglNttyIdr|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.PartyIdentification177Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validList("""ScndryComAdr""",ScndryComAdr),validElement(ScndryComAdr),validList("""PmryComAdr""",PmryComAdr),validElement(PmryComAdr),validElement(Role),validElement(Acct),validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Acmt003001.Intermediary47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Acct|ISO20022.Acmt003001.Account32||XmlElement()||
|+|LglNttyIdr|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Acct),validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Acmt003001.InvestmentAccount75


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FsclYr|ISO20022.Acmt003001.FiscalYear1Choice||XmlElement()||
|+|ModfdInvstrPrfl|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope46>||XmlElement()||
|+|Lblty|ISO20022.Acmt003001.Liability1Choice||XmlElement()||
|+|PrcgOrdr|String||XmlElement()||
|+|NegInd|String||XmlElement()||
|+|ClsgDt|ISO20022.Acmt003001.DateAndDateTime1Choice||XmlElement()||
|+|OpngDt|ISO20022.Acmt003001.DateAndDateTime1Choice||XmlElement()||
|+|AcctgSts|ISO20022.Acmt003001.AccountingStatus1Choice||XmlElement()||
|+|PwrOfAttnyLvlOfCtrl|ISO20022.Acmt003001.LevelOfControl1Choice||XmlElement()||
|+|ThrdPtyRghts|ISO20022.Acmt003001.ThirdPartyRights2||XmlElement()||
|+|Coll|String||XmlElement()||
|+|Pldgg|String||XmlElement()||
|+|InvstmtAcctCtgy|ISO20022.Acmt003001.InvestmentAccountCategory1Choice||XmlElement()||
|+|TxChanlTp|ISO20022.Acmt003001.TransactionChannelType1Choice||XmlElement()||
|+|AcctSgntrDtTm|ISO20022.Acmt003001.DateAndDateTime1Choice||XmlElement()||
|+|FrgnStsCertfctn|String||XmlElement()||
|+|AcctUsgTp|ISO20022.Acmt003001.AccountUsageType2Choice||XmlElement()||
|+|BlckdSts|ISO20022.Acmt003001.BlockedStatusReason2Choice||XmlElement()||
|+|AcctSvcr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|RndgDtls|ISO20022.Acmt003001.RoundingParameters1||XmlElement()||
|+|ModfdFinInstrmDtls|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope42>||XmlElement()||
|+|FndFmlyNm|String||XmlElement()||
|+|ReqrdSgntriesNb|Decimal||XmlElement()||
|+|AcmltnRghtRef|String||XmlElement()||
|+|LttrInttDtls|ISO20022.Acmt003001.LetterIntent1||XmlElement()||
|+|TaxRptg|global::System.Collections.Generic.List<ISO20022.Acmt003001.TaxReporting3>||XmlElement()||
|+|TaxWhldgMtd|String||XmlElement()||
|+|RinvstmtDtls|global::System.Collections.Generic.List<ISO20022.Acmt003001.Reinvestment4>||XmlElement()||
|+|IncmPref|String||XmlElement()||
|+|Lang|String||XmlElement()||
|+|RefCcy|String||XmlElement()||
|+|StmtFrqcy|ISO20022.Acmt003001.StatementFrequencyReason2Choice||XmlElement()||
|+|TaxXmptn|ISO20022.Acmt003001.TaxExemptionReason2Choice||XmlElement()||
|+|OwnrshTp|ISO20022.Acmt003001.OwnershipType2Choice||XmlElement()||
|+|Tp|ISO20022.Acmt003001.AccountType2Choice||XmlElement()||
|+|Dsgnt|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|AcctStsUpdInstr|ISO20022.Acmt003001.AccountStatusUpdateInstruction1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FsclYr),validList("""ModfdInvstrPrfl""",ModfdInvstrPrfl),validElement(ModfdInvstrPrfl),validElement(Lblty),validElement(ClsgDt),validElement(OpngDt),validElement(AcctgSts),validElement(PwrOfAttnyLvlOfCtrl),validElement(ThrdPtyRghts),validElement(InvstmtAcctCtgy),validElement(TxChanlTp),validElement(AcctSgntrDtTm),validElement(AcctUsgTp),validElement(BlckdSts),validElement(AcctSvcr),validElement(RndgDtls),validList("""ModfdFinInstrmDtls""",ModfdFinInstrmDtls),validElement(ModfdFinInstrmDtls),validElement(LttrInttDtls),validList("""TaxRptg""",TaxRptg),validElement(TaxRptg),validList("""RinvstmtDtls""",RinvstmtDtls),validElement(RinvstmtDtls),validPattern("""RefCcy""",RefCcy,"""[A-Z]{3,3}"""),validElement(StmtFrqcy),validElement(TaxXmptn),validElement(OwnrshTp),validElement(Tp),validElement(AcctStsUpdInstr))|

---

## Value ISO20022.Acmt003001.InvestmentAccount76


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSvcr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Intrmy|global::System.Collections.Generic.List<ISO20022.Acmt003001.Intermediary47>||XmlElement()||
|+|AcctOwnr|ISO20022.Acmt003001.AccountOwner3Choice||XmlElement()||
|+|SctyDtls|ISO20022.Acmt003001.FinancialInstrument55||XmlElement()||
|+|FndFmlyNm|String||XmlElement()||
|+|FndTp|String||XmlElement()||
|+|Dsgnt|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSvcr),validList("""Intrmy""",Intrmy),validElement(Intrmy),validElement(AcctOwnr),validElement(SctyDtls))|

---

## Value ISO20022.Acmt003001.InvestmentAccountCategory1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.InvestmentAccountCategory1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RETA|Int32||XmlEnum("""RETA""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Acmt003001.InvestmentAccountModification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ExstgAcctId|global::System.Collections.Generic.List<ISO20022.Acmt003001.Account23>||XmlElement()||
|+|CtrPtyRef|ISO20022.Acmt003001.AdditionalReference13||XmlElement()||
|+|ClntRef|String||XmlElement()||
|+|AcctApplId|String||XmlElement()||
|+|ModRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""ExstgAcctId""",ExstgAcctId),validElement(ExstgAcctId),validElement(CtrPtyRef))|

---

## Value ISO20022.Acmt003001.InvestmentAccountOwnershipInformation17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtrlgPty|String||XmlElement()||
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Acmt003001.AdditiononalInformation13>||XmlElement()||
|+|AcctgSts|ISO20022.Acmt003001.AccountingStatus1Choice||XmlElement()||
|+|AddtlRgltryInf|ISO20022.Acmt003001.RegulatoryInformation1||XmlElement()||
|+|ScndryComAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.CommunicationAddress6>||XmlElement()||
|+|PmryComAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.CommunicationAddress6>||XmlElement()||
|+|ElctrncMlngSvcRef|String||XmlElement()||
|+|CpnyLk|ISO20022.Acmt003001.CompanyLink1Choice||XmlElement()||
|+|WorkgCptl|ISO20022.Acmt003001.DateAndAmount1||XmlElement()||
|+|EqtyVal|ISO20022.Acmt003001.DateAndAmount1||XmlElement()||
|+|MntryWlth|ISO20022.Acmt003001.DateAndAmount1||XmlElement()||
|+|CtryAndResdtlSts|ISO20022.Acmt003001.CountryAndResidentialStatusType2||XmlElement()||
|+|MailTp|ISO20022.Acmt003001.MailType1Choice||XmlElement()||
|+|Lang|String||XmlElement()||
|+|TaxRptg|global::System.Collections.Generic.List<ISO20022.Acmt003001.TaxReporting3>||XmlElement()||
|+|TaxXmptn|ISO20022.Acmt003001.TaxExemptionReason2Choice||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Acmt003001.GenericIdentification82>||XmlElement()||
|+|CRSRptgDt|DateTime||XmlElement()||
|+|CRSSts|global::System.Collections.Generic.List<ISO20022.Acmt003001.CRSStatus4>||XmlElement()||
|+|CRSFormTp|global::System.Collections.Generic.List<ISO20022.Acmt003001.CRSForm1Choice>||XmlElement()||
|+|FATCARptgDt|DateTime||XmlElement()||
|+|FATCASts|global::System.Collections.Generic.List<ISO20022.Acmt003001.FATCAStatus2>||XmlElement()||
|+|FATCAFormTp|global::System.Collections.Generic.List<ISO20022.Acmt003001.FATCAForm1Choice>||XmlElement()||
|+|Ntfctn|global::System.Collections.Generic.List<ISO20022.Acmt003001.Notification2>||XmlElement()||
|+|MiFIDClssfctn|ISO20022.Acmt003001.MiFIDClassification1||XmlElement()||
|+|SgntryRghtInd|String||XmlElement()||
|+|FsclXmptn|String||XmlElement()||
|+|ClntId|String||XmlElement()||
|+|OwnrshBnfcryRate|ISO20022.Acmt003001.OwnershipBeneficiaryRate1||XmlElement()||
|+|ModfdInvstrPrflVldtn|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope27>||XmlElement()||
|+|MnyLndrgChck|ISO20022.Acmt003001.MoneyLaunderingCheck1Choice||XmlElement()||
|+|Pty|ISO20022.Acmt003001.Party48Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(AcctgSts),validElement(AddtlRgltryInf),validList("""ScndryComAdr""",ScndryComAdr),validElement(ScndryComAdr),validList("""PmryComAdr""",PmryComAdr),validElement(PmryComAdr),validElement(CpnyLk),validElement(WorkgCptl),validElement(EqtyVal),validElement(MntryWlth),validElement(CtryAndResdtlSts),validElement(MailTp),validList("""TaxRptg""",TaxRptg),validElement(TaxRptg),validElement(TaxXmptn),validList("""OthrId""",OthrId),validElement(OthrId),validList("""CRSSts""",CRSSts),validElement(CRSSts),validList("""CRSFormTp""",CRSFormTp),validElement(CRSFormTp),validList("""FATCASts""",FATCASts),validElement(FATCASts),validList("""FATCAFormTp""",FATCAFormTp),validElement(FATCAFormTp),validList("""Ntfctn""",Ntfctn),validElement(Ntfctn),validElement(MiFIDClssfctn),validElement(OwnrshBnfcryRate),validList("""ModfdInvstrPrflVldtn""",ModfdInvstrPrflVldtn),validElement(ModfdInvstrPrflVldtn),validElement(MnyLndrgChck),validElement(Pty))|

---

## Enum ISO20022.Acmt003001.InvestmentFundRole6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAN|Int32||XmlEnum("""TRAN""")||
||TRAG|Int32||XmlEnum("""TRAG""")||
||REGI|Int32||XmlEnum("""REGI""")||
||PAYI|Int32||XmlEnum("""PAYI""")||
||INVS|Int32||XmlEnum("""INVS""")||
||INVE|Int32||XmlEnum("""INVE""")||
||INTR|Int32||XmlEnum("""INTR""")||
||FTAG|Int32||XmlEnum("""FTAG""")||
||FNBR|Int32||XmlEnum("""FNBR""")||
||FMCO|Int32||XmlEnum("""FMCO""")||
||FIAG|Int32||XmlEnum("""FIAG""")||
||FIAD|Int32||XmlEnum("""FIAD""")||
||FACT|Int32||XmlEnum("""FACT""")||
||DIST|Int32||XmlEnum("""DIST""")||
||DATP|Int32||XmlEnum("""DATP""")||
||CUST|Int32||XmlEnum("""CUST""")||
||CONC|Int32||XmlEnum("""CONC""")||
||CACO|Int32||XmlEnum("""CACO""")||

---

## Enum ISO20022.Acmt003001.InvestmentFundRole7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INVS|Int32||XmlEnum("""INVS""")||
||INVE|Int32||XmlEnum("""INVE""")||
||FACT|Int32||XmlEnum("""FACT""")||
||CACO|Int32||XmlEnum("""CACO""")||
||CUST|Int32||XmlEnum("""CUST""")||
||TRAG|Int32||XmlEnum("""TRAG""")||
||PAYI|Int32||XmlEnum("""PAYI""")||
||INTR|Int32||XmlEnum("""INTR""")||
||FMCO|Int32||XmlEnum("""FMCO""")||
||DIST|Int32||XmlEnum("""DIST""")||
||CONC|Int32||XmlEnum("""CONC""")||

---

## Enum ISO20022.Acmt003001.InvestmentFundTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUAA|Int32||XmlEnum("""SUAA""")||
||SSPL|Int32||XmlEnum("""SSPL""")||
||RDIV|Int32||XmlEnum("""RDIV""")||
||RWPL|Int32||XmlEnum("""RWPL""")||
||REAA|Int32||XmlEnum("""REAA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||INSP|Int32||XmlEnum("""INSP""")||
||DIVI|Int32||XmlEnum("""DIVI""")||
||CROO|Int32||XmlEnum("""CROO""")||
||CROI|Int32||XmlEnum("""CROI""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||DIVP|Int32||XmlEnum("""DIVP""")||
||CWIT|Int32||XmlEnum("""CWIT""")||
||CDEP|Int32||XmlEnum("""CDEP""")||
||REDM|Int32||XmlEnum("""REDM""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||TOUT|Int32||XmlEnum("""TOUT""")||
||TRIN|Int32||XmlEnum("""TRIN""")||
||SWIO|Int32||XmlEnum("""SWIO""")||
||BUYI|Int32||XmlEnum("""BUYI""")||
||SELL|Int32||XmlEnum("""SELL""")||
||ALLL|Int32||XmlEnum("""ALLL""")||

---

## Value ISO20022.Acmt003001.InvestmentPlan16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstlmtMgrRole|ISO20022.Acmt003001.PartyRole4Choice||XmlElement()||
|+|PlanSts|ISO20022.Acmt003001.PlanStatus2Choice||XmlElement()||
|+|InsrncCover|ISO20022.Acmt003001.InsuranceType2Choice||XmlElement()||
|+|SLAChrgAndComssnRef|String||XmlElement()||
|+|PdctId|String||XmlElement()||
|+|RltdCtrctRef|String||XmlElement()||
|+|CtrctRef|String||XmlElement()||
|+|ModfdCshSttlm|global::System.Collections.Generic.List<ISO20022.Acmt003001.CashSettlement4>||XmlElement()||
|+|SctyDtls|global::System.Collections.Generic.List<ISO20022.Acmt003001.Repartition6>||XmlElement()||
|+|RndgDrctn|String||XmlElement()||
|+|TtlNbOfInstlmts|Decimal||XmlElement()||
|+|InitlAmt|ISO20022.Acmt003001.InitialAmount1Choice||XmlElement()||
|+|IncmPref|String||XmlElement()||
|+|GrssAmtInd|String||XmlElement()||
|+|Qty|ISO20022.Acmt003001.UnitsOrAmount1Choice||XmlElement()||
|+|EndDt|DateTime||XmlElement()||
|+|StartDt|DateTime||XmlElement()||
|+|Frqcy|ISO20022.Acmt003001.Frequency20Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstlmtMgrRole),validElement(PlanSts),validElement(InsrncCover),validList("""ModfdCshSttlm""",ModfdCshSttlm),validListMax("""ModfdCshSttlm""",ModfdCshSttlm,8),validElement(ModfdCshSttlm),validRequired("""SctyDtls""",SctyDtls),validList("""SctyDtls""",SctyDtls),validListMax("""SctyDtls""",SctyDtls,50),validElement(SctyDtls),validElement(InitlAmt),validElement(Qty),validElement(Frqcy))|

---

## Value ISO20022.Acmt003001.InvestorProfile2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MktMakr|ISO20022.Acmt003001.MarketMakerProfile2||XmlElement()||
|+|HghFrqcyTradg|ISO20022.Acmt003001.HighFrequencyTradingProfile1||XmlElement()||
|+|Trsr|ISO20022.Acmt003001.TreasuryProfile1||XmlElement()||
|+|Sts|ISO20022.Acmt003001.InvestorProfileStatus1Choice||XmlElement()||
|+|Tp|ISO20022.Acmt003001.ProfileType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MktMakr),validElement(HghFrqcyTradg),validElement(Trsr),validElement(Sts),validElement(Tp))|

---

## Value ISO20022.Acmt003001.InvestorProfileStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.InvestorProfileStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUPS|Int32||XmlEnum("""SUPS""")||
||PEND|Int32||XmlEnum("""PEND""")||
||PSUS|Int32||XmlEnum("""PSUS""")||
||NAPP|Int32||XmlEnum("""NAPP""")||
||ANLY|Int32||XmlEnum("""ANLY""")||
||ADMI|Int32||XmlEnum("""ADMI""")||
||ENBG|Int32||XmlEnum("""ENBG""")||
||ENAB|Int32||XmlEnum("""ENAB""")||
||DISG|Int32||XmlEnum("""DISG""")||
||DISA|Int32||XmlEnum("""DISA""")||

---

## Value ISO20022.Acmt003001.KYCCheckType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.KnowYourCustomerCheckType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SIMP|Int32||XmlEnum("""SIMP""")||
||ORDN|Int32||XmlEnum("""ORDN""")||
||ENHA|Int32||XmlEnum("""ENHA""")||

---

## Value ISO20022.Acmt003001.LetterIntent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EndDt|DateTime||XmlElement()||
|+|StartDt|DateTime||XmlElement()||
|+|Amt|ISO20022.Acmt003001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|LttrInttRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Acmt003001.LevelOfControl1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.LevelOfControl1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VIEW|Int32||XmlEnum("""VIEW""")||
||TRAN|Int32||XmlEnum("""TRAN""")||

---

## Value ISO20022.Acmt003001.Liability1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.Liability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BROK|Int32||XmlEnum("""BROK""")||
||INVE|Int32||XmlEnum("""INVE""")||

---

## Value ISO20022.Acmt003001.MailType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.MailType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGM|Int32||XmlEnum("""REGM""")||
||ORDM|Int32||XmlEnum("""ORDM""")||
||AIRM|Int32||XmlEnum("""AIRM""")||

---

## Value ISO20022.Acmt003001.MarketMakerProfile2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dscnt|Decimal||XmlElement()||
|+|MaxSprd|Decimal||XmlElement()||
|+|Cmplc|String||XmlElement()||
|+|CtrctPrd|ISO20022.Acmt003001.DateTimePeriod2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtrctPrd))|

---

## Value ISO20022.Acmt003001.MarketPracticeVersion1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|String||XmlElement()||
|+|Dt|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.MiFIDClassification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nrrtv|String||XmlElement()||
|+|Clssfctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.ModificationScope21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IsseAllcn|ISO20022.Acmt003001.NewIssueAllocation2||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IsseAllcn))|

---

## Value ISO20022.Acmt003001.ModificationScope27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InvstrPrflVldtn|ISO20022.Acmt003001.PartyProfileInformation5||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InvstrPrflVldtn))|

---

## Value ISO20022.Acmt003001.ModificationScope34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Acmt003001.PostalAddress21||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr))|

---

## Value ISO20022.Acmt003001.ModificationScope39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctznsh|ISO20022.Acmt003001.CitizenshipInformation2||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ctznsh))|

---

## Value ISO20022.Acmt003001.ModificationScope40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Intrmy|ISO20022.Acmt003001.Intermediary46||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Intrmy))|

---

## Value ISO20022.Acmt003001.ModificationScope41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InvstmtPlan|ISO20022.Acmt003001.InvestmentPlan16||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InvstmtPlan))|

---

## Value ISO20022.Acmt003001.ModificationScope42


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmDtls|ISO20022.Acmt003001.FinancialInstrument87||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmDtls))|

---

## Value ISO20022.Acmt003001.ModificationScope43


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Plcmnt|ISO20022.Acmt003001.ReferredAgent3||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Plcmnt))|

---

## Value ISO20022.Acmt003001.ModificationScope44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SvcLvlAgrmt|ISO20022.Acmt003001.DocumentToSend4||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SvcLvlAgrmt))|

---

## Value ISO20022.Acmt003001.ModificationScope45


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Acmt003001.AdditiononalInformation13>||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AddtlInf""",AddtlInf),validList("""AddtlInf""",AddtlInf),validElement(AddtlInf))|

---

## Value ISO20022.Acmt003001.ModificationScope46


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InvstrPrfl|ISO20022.Acmt003001.InvestorProfile2||XmlElement()||
|+|ModScpIndctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InvstrPrfl))|

---

## Value ISO20022.Acmt003001.MoneyLaunderingCheck1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.MoneyLaunderingCheck1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POEP|Int32||XmlEnum("""POEP""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||CLMO|Int32||XmlEnum("""CLMO""")||
||EXEM|Int32||XmlEnum("""EXEM""")||
||NOTC|Int32||XmlEnum("""NOTC""")||
||PASS|Int32||XmlEnum("""PASS""")||

---

## Value ISO20022.Acmt003001.NameAndAddress15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Acmt003001.PostalAddress21||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr))|

---

## Value ISO20022.Acmt003001.NameAndAddress4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Acmt003001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Acmt003001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Acmt003001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Acmt003001.NamePrefix1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.NamePrefix1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MADM|Int32||XmlEnum("""MADM""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Acmt003001.NewIssueAllocation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DeMnms|ISO20022.Acmt003001.DeMinimus1Choice||XmlElement()||
|+|XmptPrsnRsn|String||XmlElement()||
|+|Rstrctd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DeMnms))|

---

## Enum ISO20022.Acmt003001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Acmt003001.Notification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DstrbtnTp|ISO20022.Acmt003001.InformationDistribution1Choice||XmlElement()||
|+|Reqrd|String||XmlElement()||
|+|NtfctnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DstrbtnTp))|

---

## Enum ISO20022.Acmt003001.OperationalStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SPEC|Int32||XmlEnum("""SPEC""")||
||ENAB|Int32||XmlEnum("""ENAB""")||

---

## Enum ISO20022.Acmt003001.OrderOriginatorEligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Acmt003001.Organisation23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.PostalAddress21>||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""PstlAdr""",PstlAdr),validList("""PstlAdr""",PstlAdr),validListMax("""PstlAdr""",PstlAdr,5),validElement(PstlAdr))|

---

## Value ISO20022.Acmt003001.Organisation40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PlcOfListg|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TpOfOrg|ISO20022.Acmt003001.OrganisationType1Choice||XmlElement()||
|+|ModfdPstlAdr|global::System.Collections.Generic.List<ISO20022.Acmt003001.ModificationScope34>||XmlElement()||
|+|RegnDt|DateTime||XmlElement()||
|+|RegnCtry|String||XmlElement()||
|+|Purp|String||XmlElement()||
|+|LglNttyIdr|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.PartyIdentification177Choice||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4}"""),validElement(TpOfOrg),validList("""ModfdPstlAdr""",ModfdPstlAdr),validElement(ModfdPstlAdr),validPattern("""RegnCtry""",RegnCtry,"""[A-Z]{2,2}"""),validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Acmt003001.OrganisationType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.OrganisationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PFUN|Int32||XmlEnum("""PFUN""")||
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||
||IFUN|Int32||XmlEnum("""IFUN""")||

---

## Value ISO20022.Acmt003001.OtherIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.OwnershipBeneficiaryRate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Frctn|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.OwnershipType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.Party48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndvPrsn|ISO20022.Acmt003001.IndividualPerson38||XmlElement()||
|+|Org|ISO20022.Acmt003001.Organisation40||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IndvPrsn),validElement(Org),validChoice(IndvPrsn,Org))|

---

## Value ISO20022.Acmt003001.PartyIdentification125Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Acmt003001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Acmt003001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Acmt003001.PartyIdentification177Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Acmt003001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Acmt003001.PartyIdentification182Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtlRegnNb|String||XmlElement()||
|+|TaxIdNb|String||XmlElement()||
|+|NmAndAdr|ISO20022.Acmt003001.NameAndAddress15||XmlElement()||
|+|PrtryId|ISO20022.Acmt003001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NtlRegnNb,TaxIdNb,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Acmt003001.PartyIdentification220


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LglNttyIdr|String||XmlElement()||
|+|Id|ISO20022.Acmt003001.PartyIdentification182Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Enum ISO20022.Acmt003001.PartyIdentificationType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GIIN|Int32||XmlEnum("""GIIN""")||
||INCL|Int32||XmlEnum("""INCL""")||
||NINV|Int32||XmlEnum("""NINV""")||
||EMID|Int32||XmlEnum("""EMID""")||
||DRLC|Int32||XmlEnum("""DRLC""")||
||AREG|Int32||XmlEnum("""AREG""")||
||CPFA|Int32||XmlEnum("""CPFA""")||
||ITIN|Int32||XmlEnum("""ITIN""")||
||GTIN|Int32||XmlEnum("""GTIN""")||
||GUNL|Int32||XmlEnum("""GUNL""")||
||SRSA|Int32||XmlEnum("""SRSA""")||
||SOCS|Int32||XmlEnum("""SOCS""")||
||POCD|Int32||XmlEnum("""POCD""")||
||PASS|Int32||XmlEnum("""PASS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NRIN|Int32||XmlEnum("""NRIN""")||
||IDCD|Int32||XmlEnum("""IDCD""")||
||ATIN|Int32||XmlEnum("""ATIN""")||

---

## Value ISO20022.Acmt003001.PartyProfileInformation5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KnowYourCstmrDBChck|ISO20022.Acmt003001.DataBaseCheck1||XmlElement()||
|+|KnowYourCstmrChckTp|ISO20022.Acmt003001.KYCCheckType1Choice||XmlElement()||
|+|RskLvl|ISO20022.Acmt003001.RiskLevel2Choice||XmlElement()||
|+|CstmrCndctClssfctn|ISO20022.Acmt003001.CustomerConductClassification1Choice||XmlElement()||
|+|SrcOfWlth|String||XmlElement()||
|+|SlryRg|String||XmlElement()||
|+|NxtRvsnDt|DateTime||XmlElement()||
|+|ChckngFrqcy|String||XmlElement()||
|+|ChckngDt|DateTime||XmlElement()||
|+|CertTp|ISO20022.Acmt003001.CertificationType1Choice||XmlElement()||
|+|RspnsblPty|String||XmlElement()||
|+|ChckngPty|String||XmlElement()||
|+|VldtngPty|String||XmlElement()||
|+|CertfctnInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KnowYourCstmrDBChck),validElement(KnowYourCstmrChckTp),validElement(RskLvl),validElement(CstmrCndctClssfctn),validElement(CertTp))|

---

## Enum ISO20022.Acmt003001.PartyRole1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INVS|Int32||XmlEnum("""INVS""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Value ISO20022.Acmt003001.PartyRole2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.PartyRole4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.PartyRole5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.PaymentCard29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SeqNb|String||XmlElement()||
|+|SctyCd|String||XmlElement()||
|+|CardIssrId|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|CardIssrNm|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|StartDt|String||XmlElement()||
|+|HldrNm|String||XmlElement()||
|+|Nb|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CardIssrId))|

---

## Value ISO20022.Acmt003001.PaymentInstrument17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntrstPmtInstrm|ISO20022.Acmt003001.PaymentInstrument19Choice||XmlElement()||
|+|SvgsPlanPmtInstrm|ISO20022.Acmt003001.PaymentInstrument24Choice||XmlElement()||
|+|DvddPmtInstrm|ISO20022.Acmt003001.PaymentInstrument19Choice||XmlElement()||
|+|RedPmtInstrm|ISO20022.Acmt003001.PaymentInstrument19Choice||XmlElement()||
|+|SbcptPmtInstrm|ISO20022.Acmt003001.PaymentInstrument24Choice||XmlElement()||
|+|DvddPctg|Decimal||XmlElement()||
|+|SttlmCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntrstPmtInstrm),validElement(SvgsPlanPmtInstrm),validElement(DvddPmtInstrm),validElement(RedPmtInstrm),validElement(SbcptPmtInstrm),validPattern("""SttlmCcy""",SttlmCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Acmt003001.PaymentInstrument19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BkrsDrftDtls|ISO20022.Acmt003001.Cheque4||XmlElement()||
|+|ChqDtls|ISO20022.Acmt003001.Cheque4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BkrsDrftDtls),validElement(ChqDtls),validChoice(BkrsDrftDtls,ChqDtls))|

---

## Value ISO20022.Acmt003001.PaymentInstrument24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BkrsDrft|String||XmlElement()||
|+|Chq|String||XmlElement()||
|+|DrctDbtDtls|ISO20022.Acmt003001.DirectDebitMandate7||XmlElement()||
|+|PmtCardDtls|ISO20022.Acmt003001.PaymentCard29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DrctDbtDtls),validElement(PmtCardDtls),validChoice(BkrsDrft,Chq,DrctDbtDtls,PmtCardDtls))|

---

## Value ISO20022.Acmt003001.PersonalInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmOfPrtnr|String||XmlElement()||
|+|MdnNmOfMthr|String||XmlElement()||
|+|NmOfFthr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Acmt003001.PlanStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUSP|Int32||XmlEnum("""SUSP""")||
||CLOS|Int32||XmlEnum("""CLOS""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Value ISO20022.Acmt003001.PlanStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.PoliticalExposureType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.PoliticalExposureType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PEXF|Int32||XmlEnum("""PEXF""")||
||PEXD|Int32||XmlEnum("""PEXD""")||
||YPEX|Int32||XmlEnum("""YPEX""")||
||NPEX|Int32||XmlEnum("""NPEX""")||

---

## Value ISO20022.Acmt003001.PoliticallyExposedPerson1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PltclyXpsdPrsnSts|ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Choice||XmlElement()||
|+|PltclyXpsdPrsnTp|ISO20022.Acmt003001.PoliticalExposureType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PltclyXpsdPrsnSts),validElement(PltclyXpsdPrsnTp))|

---

## Value ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.PoliticallyExposedPersonStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PE02|Int32||XmlEnum("""PE02""")||
||PE01|Int32||XmlEnum("""PE01""")||
||PE03|Int32||XmlEnum("""PE03""")||

---

## Enum ISO20022.Acmt003001.PositionEffect3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LIFO|Int32||XmlEnum("""LIFO""")||
||FIFO|Int32||XmlEnum("""FIFO""")||

---

## Value ISO20022.Acmt003001.PostalAddress1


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

## Value ISO20022.Acmt003001.PostalAddress21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|Stat|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|Vllg|String||XmlElement()||
|+|DstrctNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|SuiteId|String||XmlElement()||
|+|Flr|String||XmlElement()||
|+|SdInBldg|String||XmlElement()||
|+|PstBx|String||XmlElement()||
|+|BldgNm|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CareOf|String||XmlElement()||
|+|RegnAdrInd|String||XmlElement()||
|+|MlngInd|String||XmlElement()||
|+|AdrTp|ISO20022.Acmt003001.AddressType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validListMax("""AdrLine""",AdrLine,5),validElement(AdrTp))|

---

## Value ISO20022.Acmt003001.ProfileType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.ProfileType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TREA|Int32||XmlEnum("""TREA""")||
||MAKE|Int32||XmlEnum("""MAKE""")||
||HFTR|Int32||XmlEnum("""HFTR""")||
||HEDG|Int32||XmlEnum("""HEDG""")||

---

## Enum ISO20022.Acmt003001.Provided1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROV|Int32||XmlEnum("""PROV""")||
||NPRO|Int32||XmlEnum("""NPRO""")||

---

## Enum ISO20022.Acmt003001.Rank1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECO|Int32||XmlEnum("""SECO""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Enum ISO20022.Acmt003001.Referred1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKNW|Int32||XmlEnum("""UKNW""")||
||NRFR|Int32||XmlEnum("""NRFR""")||
||REFR|Int32||XmlEnum("""REFR""")||

---

## Value ISO20022.Acmt003001.ReferredAgent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RfrdPlcmntAgt|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|Rfrd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RfrdPlcmntAgt))|

---

## Value ISO20022.Acmt003001.RegisteredShareholderName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Org|ISO20022.Acmt003001.Organisation23||XmlElement()||
|+|IndvPrsn|ISO20022.Acmt003001.IndividualPerson29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Org),validElement(IndvPrsn),validChoice(Org,IndvPrsn))|

---

## Value ISO20022.Acmt003001.RegulatoryInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|String||XmlElement()||
|+|Grp|String||XmlElement()||
|+|Brnch|String||XmlElement()||
|+|Sctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.Reinvestment4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RinvstmtPctg|Decimal||XmlElement()||
|+|ReqdNAVCcy|String||XmlElement()||
|+|FinInstrmDtls|ISO20022.Acmt003001.FinancialInstrument87||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ReqdNAVCcy""",ReqdNAVCcy,"""[A-Z]{3,3}"""),validElement(FinInstrmDtls))|

---

## Value ISO20022.Acmt003001.Repartition6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyOfPlan|String||XmlElement()||
|+|FinInstrm|ISO20022.Acmt003001.FinancialInstrument87||XmlElement()||
|+|Qty|ISO20022.Acmt003001.UnitsOrAmountOrPercentage1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CcyOfPlan""",CcyOfPlan,"""[A-Z]{3,3}"""),validElement(FinInstrm),validElement(Qty))|

---

## Enum ISO20022.Acmt003001.ResidentialStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRES|Int32||XmlEnum("""NRES""")||
||PRES|Int32||XmlEnum("""PRES""")||
||RESI|Int32||XmlEnum("""RESI""")||

---

## Value ISO20022.Acmt003001.RestrictionStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.RestrictionStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INAC|Int32||XmlEnum("""INAC""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Enum ISO20022.Acmt003001.RiskLevel1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MEDM|Int32||XmlEnum("""MEDM""")||
||LOWW|Int32||XmlEnum("""LOWW""")||
||HIGH|Int32||XmlEnum("""HIGH""")||

---

## Value ISO20022.Acmt003001.RiskLevel2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.RoundingDirection1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DIST|Int32||XmlEnum("""DIST""")||
||STAN|Int32||XmlEnum("""STAN""")||
||RDWN|Int32||XmlEnum("""RDWN""")||
||RDUP|Int32||XmlEnum("""RDUP""")||

---

## Value ISO20022.Acmt003001.RoundingParameters1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RndgDrctn|String||XmlElement()||
|+|RndgMdlus|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.SecurityIdentification25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPrtryId|ISO20022.Acmt003001.AlternateSecurityIdentification7||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPrtryId),validPattern("""Blmbrg""",Blmbrg,"""(BBG)[BCDFGHJKLMNPQRSTVWXYZ\d]{8}\d"""),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validChoice(OthrPrtryId,Cmon,Belgn,SCVM,Vlrn,Dtch,Wrtppr,QUICK,CTA,Blmbrg,TckrSymb,RIC,CUSIP,SEDOL,ISIN))|

---

## Value ISO20022.Acmt003001.SettlementFrequency1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.SettlementInstructionReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.SettlementInstructionReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CORP|Int32||XmlEnum("""CORP""")||
||WTHP|Int32||XmlEnum("""WTHP""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||SELL|Int32||XmlEnum("""SELL""")||
||BUYI|Int32||XmlEnum("""BUYI""")||
||SAVE|Int32||XmlEnum("""SAVE""")||
||REDM|Int32||XmlEnum("""REDM""")||
||SAVP|Int32||XmlEnum("""SAVP""")||
||INTE|Int32||XmlEnum("""INTE""")||
||DIVI|Int32||XmlEnum("""DIVI""")||
||CHAR|Int32||XmlEnum("""CHAR""")||
||CSHO|Int32||XmlEnum("""CSHO""")||
||ALLL|Int32||XmlEnum("""ALLL""")||
||CSHI|Int32||XmlEnum("""CSHI""")||

---

## Value ISO20022.Acmt003001.SimpleIdentificationInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt003001.StatementFrequencyReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt003001.TaxExemptReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OANR|Int32||XmlEnum("""OANR""")||
||TANR|Int32||XmlEnum("""TANR""")||
||ADMI|Int32||XmlEnum("""ADMI""")||
||RIHO|Int32||XmlEnum("""RIHO""")||
||REFU|Int32||XmlEnum("""REFU""")||
||PENF|Int32||XmlEnum("""PENF""")||
||ORDR|Int32||XmlEnum("""ORDR""")||
||FORP|Int32||XmlEnum("""FORP""")||
||DOME|Int32||XmlEnum("""DOME""")||
||DIPL|Int32||XmlEnum("""DIPL""")||
||ASSO|Int32||XmlEnum("""ASSO""")||
||MINO|Int32||XmlEnum("""MINO""")||
||INCA|Int32||XmlEnum("""INCA""")||
||FORE|Int32||XmlEnum("""FORE""")||
||EIOP|Int32||XmlEnum("""EIOP""")||
||EIFP|Int32||XmlEnum("""EIFP""")||
||RCIP|Int32||XmlEnum("""RCIP""")||
||RCRF|Int32||XmlEnum("""RCRF""")||
||RIAN|Int32||XmlEnum("""RIAN""")||
||RIRA|Int32||XmlEnum("""RIRA""")||
||E457X|Int32||XmlEnum("""457X""")||
||E403B|Int32||XmlEnum("""403B""")||
||SIRA|Int32||XmlEnum("""SIRA""")||
||E401K|Int32||XmlEnum("""401K""")||
||PFSP|Int32||XmlEnum("""PFSP""")||
||KEOG|Int32||XmlEnum("""KEOG""")||
||IRAR|Int32||XmlEnum("""IRAR""")||
||IRAC|Int32||XmlEnum("""IRAC""")||
||DECP|Int32||XmlEnum("""DECP""")||
||NFQP|Int32||XmlEnum("""NFQP""")||
||NFPI|Int32||XmlEnum("""NFPI""")||
||ECYE|Int32||XmlEnum("""ECYE""")||
||EPRY|Int32||XmlEnum("""EPRY""")||
||EMCY|Int32||XmlEnum("""EMCY""")||
||EMPY|Int32||XmlEnum("""EMPY""")||
||ASTR|Int32||XmlEnum("""ASTR""")||
||PRYP|Int32||XmlEnum("""PRYP""")||
||CUYP|Int32||XmlEnum("""CUYP""")||
||IISA|Int32||XmlEnum("""IISA""")||
||SISA|Int32||XmlEnum("""SISA""")||
||MISA|Int32||XmlEnum("""MISA""")||
||MASA|Int32||XmlEnum("""MASA""")||
||NONE|Int32||XmlEnum("""NONE""")||

---

## Value ISO20022.Acmt003001.TaxExemptionReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.TaxReporting3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|CshAcctDtls|ISO20022.Acmt003001.CashAccount204||XmlElement()||
|+|TaxRcpt|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|TaxPyer|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|TaxRate|Decimal||XmlElement()||
|+|TaxtnCtry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshAcctDtls),validElement(TaxRcpt),validElement(TaxPyer),validPattern("""TaxtnCtry""",TaxtnCtry,"""[A-Z]{2,2}"""))|

---

## Enum ISO20022.Acmt003001.TaxWithholdingMethod3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WTRE|Int32||XmlEnum("""WTRE""")||
||WTHD|Int32||XmlEnum("""WTHD""")||
||WHCO|Int32||XmlEnum("""WHCO""")||
||CRTF|Int32||XmlEnum("""CRTF""")||
||REPT|Int32||XmlEnum("""REPT""")||
||EXMT|Int32||XmlEnum("""EXMT""")||
||ACCT|Int32||XmlEnum("""ACCT""")||
||INVE|Int32||XmlEnum("""INVE""")||
||MITX|Int32||XmlEnum("""MITX""")||

---

## Value ISO20022.Acmt003001.ThirdPartyRights2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Amt|ISO20022.Acmt003001.ActiveCurrencyAndAmount||XmlElement()||
|+|LglNttyIdr|String||XmlElement()||
|+|Hldr|ISO20022.Acmt003001.PartyIdentification125Choice||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Hldr))|

---

## Enum ISO20022.Acmt003001.TransactionChannel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BRAN|Int32||XmlEnum("""BRAN""")||
||HOBA|Int32||XmlEnum("""HOBA""")||
||FIAD|Int32||XmlEnum("""FIAD""")||

---

## Value ISO20022.Acmt003001.TransactionChannelType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.TransactionType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt003001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt003001.TreasuryProfile1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|TradrTp|ISO20022.Acmt003001.PartyRole5Choice||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TradrTp))|

---

## Value ISO20022.Acmt003001.UnitsOrAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Unit|Decimal||XmlElement()||
|+|Amt|ISO20022.Acmt003001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Unit,Amt))|

---

## Value ISO20022.Acmt003001.UnitsOrAmountOrPercentage1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pctg|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
|+|Amt|ISO20022.Acmt003001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Pctg,Unit,Amt))|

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

