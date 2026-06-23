# setr.009.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr009001.Account22 {
        + AcctSvcr  : ISO20022.Setr009001.PartyIdentification113
        + Id  : String
    }
    ISO20022.Setr009001.Account22 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.AccountIdentification4Choice {
        + Othr  : ISO20022.Setr009001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Setr009001.AccountIdentification4Choice *-- ISO20022.Setr009001.GenericAccountIdentification1
    class ISO20022.Setr009001.AccountIdentificationAndName5 {
        + Nm  : String
        + Id  : ISO20022.Setr009001.AccountIdentification4Choice
    }
    ISO20022.Setr009001.AccountIdentificationAndName5 *-- ISO20022.Setr009001.AccountIdentification4Choice
    class ISO20022.Setr009001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr009001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr009001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr009001.AdditionalReference8 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Setr009001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr009001.AdditionalReference8 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.AdditionalReference9 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Setr009001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr009001.AdditionalReference9 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Setr009001.AlternateSecurityIdentification7 {
        + IdSrc  : ISO20022.Setr009001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Setr009001.AlternateSecurityIdentification7 *-- ISO20022.Setr009001.IdentificationSource1Choice
    class ISO20022.Setr009001.BeneficiaryCertificationCompletion1Code {
        PHYS = 
        ELEC = 
        NCER = 
    }
    class ISO20022.Setr009001.BestExecution1Code {
        BTEX = 
    }
    class ISO20022.Setr009001.BranchData {
        + PstlAdr  : ISO20022.Setr009001.PostalAddress1
        + Nm  : String
        + Id  : String
    }
    ISO20022.Setr009001.BranchData *-- ISO20022.Setr009001.PostalAddress1
    class ISO20022.Setr009001.CancellationRight1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.CancellationRight1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.CancellationRight1Code {
        NOIN = 
        NOWA = 
        NOXO = 
        VALI = 
    }
    class ISO20022.Setr009001.CardType1Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Setr009001.ChargeBasis2Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.ChargeBasis2Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.ChargeOrCommissionDiscount1 {
        + Bsis  : ISO20022.Setr009001.WaivingInstruction2Choice
        + Rate  : Decimal
        + Amt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr009001.ChargeOrCommissionDiscount1 *-- ISO20022.Setr009001.WaivingInstruction2Choice
    ISO20022.Setr009001.ChargeOrCommissionDiscount1 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    class ISO20022.Setr009001.ChargeType5Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.ChargeType5Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.Cheque9 {
        + DrwrId  : ISO20022.Setr009001.PartyIdentification113
        + DrweeId  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + PyeeId  : ISO20022.Setr009001.PartyIdentification113
        + Nb  : String
    }
    ISO20022.Setr009001.Cheque9 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.Cheque9 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.Cheque9 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.ClearingSystemMemberIdentificationChoice {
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
    class ISO20022.Setr009001.ConductClassification1Code {
        STAN = 
        RCLT = 
        NSTA = 
    }
    class ISO20022.Setr009001.CopyInformation4 {
        + OrgnlRcvr  : String
        + CpyInd  : String
    }
    class ISO20022.Setr009001.CountryAndResidentialStatusType2 {
        + ResdtlSts  : String
        + Ctry  : String
    }
    class ISO20022.Setr009001.CreditTransfer8 {
        + CdtrAcct  : ISO20022.Setr009001.AccountIdentificationAndName5
        + Cdtr  : ISO20022.Setr009001.PartyIdentification113
        + CdtrAgtAcct  : ISO20022.Setr009001.AccountIdentificationAndName5
        + CdtrAgt  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + IntrmyAgt2Acct  : ISO20022.Setr009001.AccountIdentificationAndName5
        + IntrmyAgt2  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + IntrmyAgt1Acct  : ISO20022.Setr009001.AccountIdentificationAndName5
        + IntrmyAgt1  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + DbtrAgtAcct  : ISO20022.Setr009001.AccountIdentificationAndName5
        + DbtrAgt  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + DbtrAcct  : ISO20022.Setr009001.AccountIdentificationAndName5
        + Dbtr  : ISO20022.Setr009001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    ISO20022.Setr009001.CreditTransfer8 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.CustomerConductClassification1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.CustomerConductClassification1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.DateAndDateTimeChoice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Setr009001.DateFormat42Choice {
        + YrMnthDay  : DateTime
        + YrMnth  : String
    }
    class ISO20022.Setr009001.DeliveringPartiesAndAccount16 {
        + DlvrgAgtDtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
        + DlvrrsIntrmy2Dtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
        + DlvrrsIntrmy1Dtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
        + DlvrrsCtdnDtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
    }
    ISO20022.Setr009001.DeliveringPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    ISO20022.Setr009001.DeliveringPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    ISO20022.Setr009001.DeliveringPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    ISO20022.Setr009001.DeliveringPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    class ISO20022.Setr009001.DeliveryParameters3 {
        + IssdCertNb  : String
        + Adr  : ISO20022.Setr009001.NameAndAddress4
    }
    ISO20022.Setr009001.DeliveryParameters3 *-- ISO20022.Setr009001.NameAndAddress4
    class ISO20022.Setr009001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Setr009001.DirectDebitMandate6 {
        + MndtId  : String
        + RegnId  : String
        + CdtrAgtBrnch  : ISO20022.Setr009001.BranchData
        + CdtrAgt  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + DbtrAgtBrnch  : ISO20022.Setr009001.BranchData
        + DbtrAgt  : ISO20022.Setr009001.FinancialInstitutionIdentification10
        + Cdtr  : ISO20022.Setr009001.PartyIdentification113
        + DbtrNtlRegnNb  : String
        + DbtrTaxIdNb  : String
        + Dbtr  : ISO20022.Setr009001.PartyIdentification113
        + DbtrAcct  : ISO20022.Setr009001.AccountIdentificationAndName5
    }
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.BranchData
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.BranchData
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.FinancialInstitutionIdentification10
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.DirectDebitMandate6 *-- ISO20022.Setr009001.AccountIdentificationAndName5
    class ISO20022.Setr009001.DistributionPolicy1Code {
        ACCU = 
        DIST = 
    }
    class ISO20022.Setr009001.EUCapitalGain2Code {
        UKWN = 
        EUSO = 
        EUSI = 
    }
    class ISO20022.Setr009001.EUCapitalGain3Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.EUCapitalGain3Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.EUDividendStatus1Code {
        UKWN = 
        DIVO = 
        DIVI = 
    }
    class ISO20022.Setr009001.EUDividendStatusType2Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.EUDividendStatusType2Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.Equalisation1 {
        + Rate  : Decimal
        + Amt  : ISO20022.Setr009001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Setr009001.Equalisation1 *-- ISO20022.Setr009001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Setr009001.ExemptionReason1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.ExemptionReason1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Setr009001.Fee2 {
        + InftvInd  : String
        + RcptId  : ISO20022.Setr009001.PartyIdentification113
        + NonStdSLARef  : String
        + ApldRate  : Decimal
        + ApldAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + DscntDtls  : ISO20022.Setr009001.ChargeOrCommissionDiscount1
        + StdRate  : Decimal
        + StdAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Bsis  : ISO20022.Setr009001.ChargeBasis2Choice
        + Tp  : ISO20022.Setr009001.ChargeType5Choice
    }
    ISO20022.Setr009001.Fee2 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.Fee2 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.Fee2 *-- ISO20022.Setr009001.ChargeOrCommissionDiscount1
    ISO20022.Setr009001.Fee2 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.Fee2 *-- ISO20022.Setr009001.ChargeBasis2Choice
    ISO20022.Setr009001.Fee2 *-- ISO20022.Setr009001.ChargeType5Choice
    class ISO20022.Setr009001.FinancialAdvice1Code {
        UKWN = 
        NREC = 
        RECE = 
    }
    class ISO20022.Setr009001.FinancialInstitutionIdentification10 {
        + LEI  : String
        + Pty  : ISO20022.Setr009001.FinancialInstitutionIdentification8Choice
    }
    ISO20022.Setr009001.FinancialInstitutionIdentification10 *-- ISO20022.Setr009001.FinancialInstitutionIdentification8Choice
    class ISO20022.Setr009001.FinancialInstitutionIdentification8Choice {
        + PrtryId  : String
        + ClrSysMmbId  : ISO20022.Setr009001.ClearingSystemMemberIdentificationChoice
        + BICFI  : String
        + NmAndAdr  : ISO20022.Setr009001.NameAndAddress5
    }
    ISO20022.Setr009001.FinancialInstitutionIdentification8Choice *-- ISO20022.Setr009001.ClearingSystemMemberIdentificationChoice
    ISO20022.Setr009001.FinancialInstitutionIdentification8Choice *-- ISO20022.Setr009001.NameAndAddress5
    class ISO20022.Setr009001.FinancialInstrument57 {
        + SrsId  : ISO20022.Setr009001.Series1
        + PdctGrp  : String
        + DstrbtnPlcy  : String
        + SctiesForm  : String
        + ClssTp  : String
        + SplmtryId  : String
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Setr009001.SecurityIdentification25Choice
    }
    ISO20022.Setr009001.FinancialInstrument57 *-- ISO20022.Setr009001.Series1
    ISO20022.Setr009001.FinancialInstrument57 *-- ISO20022.Setr009001.SecurityIdentification25Choice
    class ISO20022.Setr009001.ForeignExchangeTerms33 {
        + QtgInstn  : ISO20022.Setr009001.PartyIdentification113
        + QtnDt  : DateTime
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
        + FrAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + ToAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr009001.ForeignExchangeTerms33 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.ForeignExchangeTerms33 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.ForeignExchangeTerms33 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    class ISO20022.Setr009001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Setr009001.FundCashAccount2Code {
        SRSA = 
        CPFS = 
        CPFO = 
        CASH = 
    }
    class ISO20022.Setr009001.FundOrderType4Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.FundOrderType4Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.FundOrderType5Code {
        CWSP = 
        SWSP = 
        NCPN = 
        NSPN = 
    }
    class ISO20022.Setr009001.FundOrderType8Code {
        WIDP = 
        STAF = 
        RDIV = 
        RGSU = 
        RGSV = 
        PREA = 
        INVP = 
        BEDB = 
    }
    class ISO20022.Setr009001.FundSettlementParameters12 {
        + DlvrgSdDtls  : ISO20022.Setr009001.DeliveringPartiesAndAccount16
        + RcvgSdDtls  : ISO20022.Setr009001.ReceivingPartiesAndAccount16
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Setr009001.SettlementTransactionCondition30Choice~
        + TradTxCond  : global::System.Collections.Generic.List~ISO20022.Setr009001.TradeTransactionCondition8Choice~
        + SctiesSttlmSysId  : String
        + SfkpgPlc  : ISO20022.Setr009001.SafekeepingPlaceFormat8Choice
        + SttlmPlc  : ISO20022.Setr009001.PartyIdentification113
        + SttlmDt  : DateTime
    }
    ISO20022.Setr009001.FundSettlementParameters12 *-- ISO20022.Setr009001.DeliveringPartiesAndAccount16
    ISO20022.Setr009001.FundSettlementParameters12 *-- ISO20022.Setr009001.ReceivingPartiesAndAccount16
    ISO20022.Setr009001.FundSettlementParameters12 *-- ISO20022.Setr009001.SettlementTransactionCondition30Choice
    ISO20022.Setr009001.FundSettlementParameters12 *-- ISO20022.Setr009001.TradeTransactionCondition8Choice
    ISO20022.Setr009001.FundSettlementParameters12 *-- ISO20022.Setr009001.SafekeepingPlaceFormat8Choice
    ISO20022.Setr009001.FundSettlementParameters12 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Setr009001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Setr009001.GenericAccountIdentification1 *-- ISO20022.Setr009001.AccountSchemeName1Choice
    class ISO20022.Setr009001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Setr009001.GenericIdentification164 {
        + Issr  : String
        + IdTp  : ISO20022.Setr009001.OtherIdentification3Choice
        + Id  : String
    }
    ISO20022.Setr009001.GenericIdentification164 *-- ISO20022.Setr009001.OtherIdentification3Choice
    class ISO20022.Setr009001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr009001.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr009001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Setr009001.GenericIdentification30
    }
    ISO20022.Setr009001.GenericIdentification78 *-- ISO20022.Setr009001.GenericIdentification30
    class ISO20022.Setr009001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Setr009001.IncomePreference1Code {
        DRIP = 
        CASH = 
    }
    class ISO20022.Setr009001.IndividualPerson31 {
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Setr009001.GenericIdentification164~
        + BnfcryCertfctnCmpltn  : String
        + CtryAndResdtlSts  : ISO20022.Setr009001.CountryAndResidentialStatusType2
        + BirthDt  : DateTime
        + Nm  : String
    }
    ISO20022.Setr009001.IndividualPerson31 *-- ISO20022.Setr009001.GenericIdentification164
    ISO20022.Setr009001.IndividualPerson31 *-- ISO20022.Setr009001.CountryAndResidentialStatusType2
    class ISO20022.Setr009001.InformativeTax1 {
        + IndvTax  : global::System.Collections.Generic.List~ISO20022.Setr009001.Tax32~
        + PctgOfDebtClm  : Decimal
        + EUDvddSts  : ISO20022.Setr009001.EUDividendStatusType2Choice
        + EUCptlGn  : ISO20022.Setr009001.EUCapitalGain3Choice
        + TaxblIncmPerDvdd  : ISO20022.Setr009001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr009001.InformativeTax1 *-- ISO20022.Setr009001.Tax32
    ISO20022.Setr009001.InformativeTax1 *-- ISO20022.Setr009001.EUDividendStatusType2Choice
    ISO20022.Setr009001.InformativeTax1 *-- ISO20022.Setr009001.EUCapitalGain3Choice
    ISO20022.Setr009001.InformativeTax1 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    class ISO20022.Setr009001.Intermediary39 {
        + Role  : ISO20022.Setr009001.InvestmentFundRole2Choice
        + TradgPtyCpcty  : String
        + OrdrOrgtrElgblty  : String
        + Acct  : ISO20022.Setr009001.Account22
        + Id  : ISO20022.Setr009001.PartyIdentification113
    }
    ISO20022.Setr009001.Intermediary39 *-- ISO20022.Setr009001.InvestmentFundRole2Choice
    ISO20022.Setr009001.Intermediary39 *-- ISO20022.Setr009001.Account22
    ISO20022.Setr009001.Intermediary39 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.InvestmentAccount58 {
        + SubAcctDtls  : ISO20022.Setr009001.SubAccount6
        + OrdrOrgtrElgblty  : String
        + AcctSvcr  : ISO20022.Setr009001.PartyIdentification113
        + OwnrId  : global::System.Collections.Generic.List~ISO20022.Setr009001.PartyIdentification113~
        + AcctDsgnt  : String
        + AcctNm  : String
        + AcctId  : String
    }
    ISO20022.Setr009001.InvestmentAccount58 *-- ISO20022.Setr009001.SubAccount6
    ISO20022.Setr009001.InvestmentAccount58 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.InvestmentAccount58 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.InvestmentAccount60 {
        + Tp  : ISO20022.Setr009001.InvestmentAccountType1Choice
        + AcctId  : String
    }
    ISO20022.Setr009001.InvestmentAccount60 *-- ISO20022.Setr009001.InvestmentAccountType1Choice
    class ISO20022.Setr009001.InvestmentAccountType1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.InvestmentAccountType1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.InvestmentFundFee1Code {
        PENA = 
        REGF = 
        UCIC = 
        SWIT = 
        SHIP = 
        CHAR = 
        PREM = 
        POST = 
        ADDF = 
        INIT = 
        FEND = 
        DLEV = 
        CBCH = 
        CDSC = 
        CDPL = 
        COMM = 
        BRKF = 
        BEND = 
    }
    class ISO20022.Setr009001.InvestmentFundRole2Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.InvestmentFundRole2Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.InvestmentFundRole2Code {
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
    class ISO20022.Setr009001.InvestmentFundsOrderBreakdown2 {
        + Amt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + OrdrBrkdwnTp  : ISO20022.Setr009001.OrderBreakdownType1Choice
    }
    ISO20022.Setr009001.InvestmentFundsOrderBreakdown2 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.InvestmentFundsOrderBreakdown2 *-- ISO20022.Setr009001.OrderBreakdownType1Choice
    class ISO20022.Setr009001.LateReport1Code {
        LAT2 = 
        LAT1 = 
    }
    class ISO20022.Setr009001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Setr009001.NameAndAddress4 {
        + Adr  : ISO20022.Setr009001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Setr009001.NameAndAddress4 *-- ISO20022.Setr009001.PostalAddress1
    class ISO20022.Setr009001.NameAndAddress5 {
        + Adr  : ISO20022.Setr009001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Setr009001.NameAndAddress5 *-- ISO20022.Setr009001.PostalAddress1
    class ISO20022.Setr009001.NegotiatedTrade1Code {
        UNKW = 
        NNGO = 
        NEGO = 
    }
    class ISO20022.Setr009001.OrderBreakdownType1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.OrderBreakdownType1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.OrderOriginatorEligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Setr009001.OrderWaiver1 {
        + InfVal  : String
        + OrdrWvrRsn  : global::System.Collections.Generic.List~ISO20022.Setr009001.OrderWaiverReason3Choice~
    }
    ISO20022.Setr009001.OrderWaiver1 *-- ISO20022.Setr009001.OrderWaiverReason3Choice
    class ISO20022.Setr009001.OrderWaiverReason1Code {
        COMW = 
        CUTO = 
        BMIN = 
        FEND = 
        LATE = 
    }
    class ISO20022.Setr009001.OrderWaiverReason3Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.OrderWaiverReason3Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.OtherIdentification3Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.OtherIdentification3Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.PartyIdentification113 {
        + LEI  : String
        + Pty  : ISO20022.Setr009001.PartyIdentification90Choice
    }
    ISO20022.Setr009001.PartyIdentification113 *-- ISO20022.Setr009001.PartyIdentification90Choice
    class ISO20022.Setr009001.PartyIdentification90Choice {
        + NmAndAdr  : ISO20022.Setr009001.NameAndAddress5
        + PrtryId  : ISO20022.Setr009001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Setr009001.PartyIdentification90Choice *-- ISO20022.Setr009001.NameAndAddress5
    ISO20022.Setr009001.PartyIdentification90Choice *-- ISO20022.Setr009001.GenericIdentification1
    class ISO20022.Setr009001.PartyIdentificationAndAccount147 {
        + AcctId  : String
        + PtyId  : ISO20022.Setr009001.PartyIdentification113
    }
    ISO20022.Setr009001.PartyIdentificationAndAccount147 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.PartyIdentificationType7Code {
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
    class ISO20022.Setr009001.PaymentCard25 {
        + SeqNb  : String
        + SctyCd  : String
        + CardIssrId  : ISO20022.Setr009001.PartyIdentification113
        + CardIssrNm  : String
        + XpryDt  : String
        + StartDt  : String
        + HldrNm  : String
        + Nb  : String
        + Tp  : String
    }
    ISO20022.Setr009001.PaymentCard25 *-- ISO20022.Setr009001.PartyIdentification113
    class ISO20022.Setr009001.PaymentInstrument20Choice {
        + CshAcctDtls  : ISO20022.Setr009001.InvestmentAccount60
        + BkrsDrftDtls  : ISO20022.Setr009001.Cheque9
        + ChqDtls  : ISO20022.Setr009001.Cheque9
        + DrctDbtDtls  : ISO20022.Setr009001.DirectDebitMandate6
        + CdtTrfDtls  : ISO20022.Setr009001.CreditTransfer8
        + PmtCardDtls  : ISO20022.Setr009001.PaymentCard25
    }
    ISO20022.Setr009001.PaymentInstrument20Choice *-- ISO20022.Setr009001.InvestmentAccount60
    ISO20022.Setr009001.PaymentInstrument20Choice *-- ISO20022.Setr009001.Cheque9
    ISO20022.Setr009001.PaymentInstrument20Choice *-- ISO20022.Setr009001.Cheque9
    ISO20022.Setr009001.PaymentInstrument20Choice *-- ISO20022.Setr009001.DirectDebitMandate6
    ISO20022.Setr009001.PaymentInstrument20Choice *-- ISO20022.Setr009001.CreditTransfer8
    ISO20022.Setr009001.PaymentInstrument20Choice *-- ISO20022.Setr009001.PaymentCard25
    class ISO20022.Setr009001.PaymentTransaction70 {
        + PmtInstrm  : ISO20022.Setr009001.PaymentInstrument20Choice
    }
    ISO20022.Setr009001.PaymentTransaction70 *-- ISO20022.Setr009001.PaymentInstrument20Choice
    class ISO20022.Setr009001.PlaceOfTradeIdentification1Choice {
        + OverTheCntr  : String
        + Pty  : String
        + Xchg  : String
        + Ctry  : String
    }
    class ISO20022.Setr009001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Setr009001.PriceMethod1Code {
        HIST = 
        FORW = 
    }
    class ISO20022.Setr009001.PriceValue1 {
        + Amt  : ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Setr009001.PriceValue1 *-- ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Setr009001.ProfitAndLoss2Choice {
        + Loss  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Prft  : ISO20022.Setr009001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr009001.ProfitAndLoss2Choice *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.ProfitAndLoss2Choice *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    class ISO20022.Setr009001.ReceivingPartiesAndAccount16 {
        + RcvgAgtDtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
        + RcvrsIntrmy2Dtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
        + RcvrsIntrmy1Dtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
        + RcvrsCtdnDtls  : ISO20022.Setr009001.PartyIdentificationAndAccount147
    }
    ISO20022.Setr009001.ReceivingPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    ISO20022.Setr009001.ReceivingPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    ISO20022.Setr009001.ReceivingPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    ISO20022.Setr009001.ReceivingPartiesAndAccount16 *-- ISO20022.Setr009001.PartyIdentificationAndAccount147
    class ISO20022.Setr009001.ResidentialStatus1Code {
        NRES = 
        PRES = 
        RESI = 
    }
    class ISO20022.Setr009001.RoundingDirection2Code {
        RDWN = 
        RDUP = 
    }
    class ISO20022.Setr009001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Setr009001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Setr009001.SafekeepingPlaceFormat8Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification78
        + TpAndId  : ISO20022.Setr009001.SafekeepingPlaceTypeAndAnyBICIdentifier1
        + Ctry  : String
        + Id  : ISO20022.Setr009001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Setr009001.SafekeepingPlaceFormat8Choice *-- ISO20022.Setr009001.GenericIdentification78
    ISO20022.Setr009001.SafekeepingPlaceFormat8Choice *-- ISO20022.Setr009001.SafekeepingPlaceTypeAndAnyBICIdentifier1
    ISO20022.Setr009001.SafekeepingPlaceFormat8Choice *-- ISO20022.Setr009001.SafekeepingPlaceTypeAndText6
    class ISO20022.Setr009001.SafekeepingPlaceTypeAndAnyBICIdentifier1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Setr009001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Setr009001.SecurityIdentification25Choice {
        + OthrPrtryId  : ISO20022.Setr009001.AlternateSecurityIdentification7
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
    ISO20022.Setr009001.SecurityIdentification25Choice *-- ISO20022.Setr009001.AlternateSecurityIdentification7
    class ISO20022.Setr009001.Series1 {
        + SrsNm  : String
        + SrsDt  : ISO20022.Setr009001.DateFormat42Choice
    }
    ISO20022.Setr009001.Series1 *-- ISO20022.Setr009001.DateFormat42Choice
    class ISO20022.Setr009001.SettlementTransactionCondition11Code {
        NOMC = 
    }
    class ISO20022.Setr009001.SettlementTransactionCondition30Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr009001.SettlementTransactionCondition30Choice *-- ISO20022.Setr009001.GenericIdentification30
    class ISO20022.Setr009001.SignatureType1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.SignatureType1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.SignatureType2Code {
        ORIG = 
        NONE = 
        ELEC = 
        DIGI = 
    }
    class ISO20022.Setr009001.SourceOfCash1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.SourceOfCash1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.SourceOfCash1Code {
        WINS = 
        SELF = 
        SVGS = 
        SALE = 
        SEAQ = 
        REPY = 
        REDM = 
        REST = 
        INLQ = 
        INHE = 
        GIFT = 
        EMIN = 
        COMP = 
        CASH = 
        ALMY = 
    }
    class ISO20022.Setr009001.SubAccount6 {
        + AcctDsgnt  : String
        + Chrtc  : String
        + Nm  : String
        + Id  : String
    }
    class ISO20022.Setr009001.SubscriptionBulkExecution4 {
        + BlkCshSttlmDtls  : ISO20022.Setr009001.PaymentTransaction70
        + TtlSttlmAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + ReqdNAVCcy  : String
        + ReqdSttlmCcy  : String
        + IndvExctnDtls  : global::System.Collections.Generic.List~ISO20022.Setr009001.SubscriptionExecution12~
        + FinInstrmDtls  : ISO20022.Setr009001.FinancialInstrument57
        + CxlRght  : ISO20022.Setr009001.CancellationRight1Choice
        + ReqdFutrTradDt  : DateTime
        + RcvdDtTm  : DateTime
        + OrdrDtTm  : DateTime
        + PlcOfTrad  : ISO20022.Setr009001.PlaceOfTradeIdentification1Choice
        + MstrRef  : String
        + AmdmntInd  : String
    }
    ISO20022.Setr009001.SubscriptionBulkExecution4 *-- ISO20022.Setr009001.PaymentTransaction70
    ISO20022.Setr009001.SubscriptionBulkExecution4 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.SubscriptionBulkExecution4 *-- ISO20022.Setr009001.SubscriptionExecution12
    ISO20022.Setr009001.SubscriptionBulkExecution4 *-- ISO20022.Setr009001.FinancialInstrument57
    ISO20022.Setr009001.SubscriptionBulkExecution4 *-- ISO20022.Setr009001.CancellationRight1Choice
    ISO20022.Setr009001.SubscriptionBulkExecution4 *-- ISO20022.Setr009001.PlaceOfTradeIdentification1Choice
    class ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 {
        # MsgId  : ISO20022.Setr009001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr009001.Extension1~
        + CpyDtls  : ISO20022.Setr009001.CopyInformation4
        + BlkExctnDtls  : ISO20022.Setr009001.SubscriptionBulkExecution4
        + RltdRef  : ISO20022.Setr009001.AdditionalReference8
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Setr009001.AdditionalReference8~
        + PoolRef  : ISO20022.Setr009001.AdditionalReference9
    }
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.MessageIdentification1
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.Extension1
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.CopyInformation4
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.SubscriptionBulkExecution4
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.AdditionalReference8
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.AdditionalReference8
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.AdditionalReference9
    class ISO20022.Setr009001.SubscriptionExecution12 {
        + OrdrWvrDtls  : ISO20022.Setr009001.OrderWaiver1
        + SgntrTp  : ISO20022.Setr009001.SignatureType1Choice
        + TxChanlTp  : ISO20022.Setr009001.TransactionChannelType1Choice
        + CstmrCndctClssfctn  : ISO20022.Setr009001.CustomerConductClassification1Choice
        + SrcOfCsh  : global::System.Collections.Generic.List~ISO20022.Setr009001.SourceOfCash1Choice~
        + Equlstn  : ISO20022.Setr009001.Equalisation1
        + RltdPtyDtls  : global::System.Collections.Generic.List~ISO20022.Setr009001.Intermediary39~
        + PrtlSttlmOfCsh  : Decimal
        + LateRpt  : String
        + NgtdTrad  : String
        + FinAdvc  : String
        + PrtlSttlmOfUnits  : Decimal
        + NonStdSttlmInf  : String
        + CshSttlmDtls  : ISO20022.Setr009001.PaymentTransaction70
        + SbcptIntrst  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Rfnd  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + StffClntBrkdwn  : global::System.Collections.Generic.List~ISO20022.Setr009001.InvestmentFundsOrderBreakdown2~
        + PhysDlvryDtls  : ISO20022.Setr009001.DeliveryParameters3
        + PhysDlvryInd  : String
        + SttlmAndCtdyDtls  : ISO20022.Setr009001.FundSettlementParameters12
        + InftvTaxDtls  : ISO20022.Setr009001.InformativeTax1
        + TxOvrhd  : ISO20022.Setr009001.TotalFeesAndTaxes40
        + AcmltnRghtRef  : String
        + LttrInttRef  : String
        + IncmPref  : String
        + FXDtls  : global::System.Collections.Generic.List~ISO20022.Setr009001.ForeignExchangeTerms33~
        + IntrmPrftAmt  : ISO20022.Setr009001.ProfitAndLoss2Choice
        + CumDvddInd  : String
        + BestExctn  : String
        + PrtlyExctdInd  : String
        + SttlmMtd  : String
        + CshSttlmDt  : DateTime
        + SttlmAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + InftvPricDtls  : global::System.Collections.Generic.List~ISO20022.Setr009001.UnitPrice22~
        + DealgPricDtls  : ISO20022.Setr009001.UnitPrice22
        + TradDtTm  : ISO20022.Setr009001.DateAndDateTimeChoice
        + GrssAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + NetAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Rndg  : String
        + UnitsNb  : Decimal
        + BnfcryDtls  : global::System.Collections.Generic.List~ISO20022.Setr009001.IndividualPerson31~
        + InvstmtAcctDtls  : ISO20022.Setr009001.InvestmentAccount58
        + OrdrTp  : global::System.Collections.Generic.List~ISO20022.Setr009001.FundOrderType4Choice~
        + DealRef  : String
        + ClntRef  : String
        + OrdrRef  : String
    }
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.OrderWaiver1
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.SignatureType1Choice
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.TransactionChannelType1Choice
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.CustomerConductClassification1Choice
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.SourceOfCash1Choice
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.Equalisation1
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.Intermediary39
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.PaymentTransaction70
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.InvestmentFundsOrderBreakdown2
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.DeliveryParameters3
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.FundSettlementParameters12
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.InformativeTax1
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.TotalFeesAndTaxes40
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ForeignExchangeTerms33
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ProfitAndLoss2Choice
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.UnitPrice22
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.UnitPrice22
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.DateAndDateTimeChoice
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.IndividualPerson31
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.InvestmentAccount58
    ISO20022.Setr009001.SubscriptionExecution12 *-- ISO20022.Setr009001.FundOrderType4Choice
    class ISO20022.Setr009001.Tax31 {
        + TaxClctnDtls  : ISO20022.Setr009001.TaxCalculationInformation10
        + RcptId  : ISO20022.Setr009001.PartyIdentification113
        + Ctry  : String
        + ApldRate  : Decimal
        + ApldAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Tp  : ISO20022.Setr009001.TaxType3Choice
    }
    ISO20022.Setr009001.Tax31 *-- ISO20022.Setr009001.TaxCalculationInformation10
    ISO20022.Setr009001.Tax31 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.Tax31 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.Tax31 *-- ISO20022.Setr009001.TaxType3Choice
    class ISO20022.Setr009001.Tax32 {
        + TaxClctnDtls  : ISO20022.Setr009001.TaxCalculationInformation10
        + RcptId  : ISO20022.Setr009001.PartyIdentification113
        + XmptnRsn  : ISO20022.Setr009001.ExemptionReason1Choice
        + XmptnInd  : String
        + Ctry  : String
        + InftvRate  : Decimal
        + InftvAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Tp  : ISO20022.Setr009001.TaxType3Choice
    }
    ISO20022.Setr009001.Tax32 *-- ISO20022.Setr009001.TaxCalculationInformation10
    ISO20022.Setr009001.Tax32 *-- ISO20022.Setr009001.PartyIdentification113
    ISO20022.Setr009001.Tax32 *-- ISO20022.Setr009001.ExemptionReason1Choice
    ISO20022.Setr009001.Tax32 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.Tax32 *-- ISO20022.Setr009001.TaxType3Choice
    class ISO20022.Setr009001.TaxBasis1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.TaxBasis1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.TaxCalculationInformation10 {
        + TaxblAmt  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + Bsis  : ISO20022.Setr009001.TaxBasis1Choice
    }
    ISO20022.Setr009001.TaxCalculationInformation10 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.TaxCalculationInformation10 *-- ISO20022.Setr009001.TaxBasis1Choice
    class ISO20022.Setr009001.TaxExemptReason1Code {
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
    class ISO20022.Setr009001.TaxType17Code {
        ZWIS = 
        AKT2 = 
        AKT1 = 
        EUTR = 
        COAX = 
        GIFT = 
        CTAX = 
        SOSU = 
        INHT = 
        WTAX = 
        STAM = 
        INPO = 
        NKAP = 
        KAPA = 
        WITH = 
        STAT = 
        NATI = 
        PROV = 
    }
    class ISO20022.Setr009001.TaxType3Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.TaxType3Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.TaxableIncomePerShareCalculated2Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.TaxableIncomePerShareCalculated2Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.TaxableIncomePerShareCalculated2Code {
        UKWN = 
        TSIN = 
        TSIY = 
    }
    class ISO20022.Setr009001.TaxationBasis2Code {
        PERU = 
        FLAT = 
    }
    class ISO20022.Setr009001.TaxationBasis5Code {
        PERU = 
        NAVP = 
        NEAM = 
        GRAM = 
        FLAT = 
    }
    class ISO20022.Setr009001.TotalFeesAndTaxes40 {
        + IndvTax  : global::System.Collections.Generic.List~ISO20022.Setr009001.Tax31~
        + IndvFee  : global::System.Collections.Generic.List~ISO20022.Setr009001.Fee2~
        + ComrclAgrmtRef  : String
        + TtlTaxs  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + TtlFees  : ISO20022.Setr009001.ActiveCurrencyAndAmount
        + TtlOvrhdApld  : ISO20022.Setr009001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr009001.TotalFeesAndTaxes40 *-- ISO20022.Setr009001.Tax31
    ISO20022.Setr009001.TotalFeesAndTaxes40 *-- ISO20022.Setr009001.Fee2
    ISO20022.Setr009001.TotalFeesAndTaxes40 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.TotalFeesAndTaxes40 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    ISO20022.Setr009001.TotalFeesAndTaxes40 *-- ISO20022.Setr009001.ActiveCurrencyAndAmount
    class ISO20022.Setr009001.TradeTransactionCondition5Code {
        CCPN = 
        XCPN = 
    }
    class ISO20022.Setr009001.TradeTransactionCondition8Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr009001.TradeTransactionCondition8Choice *-- ISO20022.Setr009001.GenericIdentification30
    class ISO20022.Setr009001.TradingCapacity8Code {
        PRIN = 
        AGEN = 
    }
    class ISO20022.Setr009001.TransactionChannel2Code {
        BRAN = 
        HOBA = 
        FIAD = 
    }
    class ISO20022.Setr009001.TransactionChannelType1Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.TransactionChannelType1Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.TypeOfPrice10Code {
        ACTU = 
        DDVR = 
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
    class ISO20022.Setr009001.TypeOfPrice46Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.TypeOfPrice46Choice *-- ISO20022.Setr009001.GenericIdentification47
    class ISO20022.Setr009001.UnitPrice22 {
        + PricDiffRsn  : String
        + TaxblIncmPerShrClctd  : ISO20022.Setr009001.TaxableIncomePerShareCalculated2Choice
        + TaxblIncmPerShr  : ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount
        + NbOfDaysAcrd  : Decimal
        + PricMtd  : String
        + Val  : ISO20022.Setr009001.PriceValue1
        + Tp  : ISO20022.Setr009001.TypeOfPrice46Choice
    }
    ISO20022.Setr009001.UnitPrice22 *-- ISO20022.Setr009001.TaxableIncomePerShareCalculated2Choice
    ISO20022.Setr009001.UnitPrice22 *-- ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Setr009001.UnitPrice22 *-- ISO20022.Setr009001.PriceValue1
    ISO20022.Setr009001.UnitPrice22 *-- ISO20022.Setr009001.TypeOfPrice46Choice
    class ISO20022.Setr009001.WaivingInstruction1Code {
        WIUN = 
        WICA = 
    }
    class ISO20022.Setr009001.WaivingInstruction2Choice {
        + Prtry  : ISO20022.Setr009001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr009001.WaivingInstruction2Choice *-- ISO20022.Setr009001.GenericIdentification47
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

## Value ISO20022.Setr009001.Account22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSvcr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSvcr))|

---

## Value ISO20022.Setr009001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Setr009001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Setr009001.AccountIdentificationAndName5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Setr009001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Setr009001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr009001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr009001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr009001.AdditionalReference8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Value ISO20022.Setr009001.AdditionalReference9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Setr009001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Setr009001.AlternateSecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Setr009001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Enum ISO20022.Setr009001.BeneficiaryCertificationCompletion1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHYS|Int32||XmlEnum("""PHYS""")||
||ELEC|Int32||XmlEnum("""ELEC""")||
||NCER|Int32||XmlEnum("""NCER""")||

---

## Enum ISO20022.Setr009001.BestExecution1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BTEX|Int32||XmlEnum("""BTEX""")||

---

## Value ISO20022.Setr009001.BranchData


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Setr009001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr))|

---

## Value ISO20022.Setr009001.CancellationRight1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.CancellationRight1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOIN|Int32||XmlEnum("""NOIN""")||
||NOWA|Int32||XmlEnum("""NOWA""")||
||NOXO|Int32||XmlEnum("""NOXO""")||
||VALI|Int32||XmlEnum("""VALI""")||

---

## Enum ISO20022.Setr009001.CardType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Setr009001.ChargeBasis2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.ChargeOrCommissionDiscount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bsis|ISO20022.Setr009001.WaivingInstruction2Choice||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|Amt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Bsis),validElement(Amt))|

---

## Value ISO20022.Setr009001.ChargeType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.Cheque9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DrwrId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|DrweeId|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|PyeeId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DrwrId),validElement(DrweeId),validElement(PyeeId))|

---

## Value ISO20022.Setr009001.ClearingSystemMemberIdentificationChoice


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

## Enum ISO20022.Setr009001.ConductClassification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STAN|Int32||XmlEnum("""STAN""")||
||RCLT|Int32||XmlEnum("""RCLT""")||
||NSTA|Int32||XmlEnum("""NSTA""")||

---

## Value ISO20022.Setr009001.CopyInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlRcvr|String||XmlElement()||
|+|CpyInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OrgnlRcvr""",OrgnlRcvr,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Setr009001.CountryAndResidentialStatusType2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ResdtlSts|String||XmlElement()||
|+|Ctry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Setr009001.CreditTransfer8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtrAcct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
|+|Cdtr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|CdtrAgtAcct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
|+|CdtrAgt|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|IntrmyAgt2Acct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
|+|IntrmyAgt2|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|IntrmyAgt1Acct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
|+|IntrmyAgt1|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|DbtrAgtAcct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
|+|DbtrAgt|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|DbtrAcct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
|+|Dbtr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAcct),validElement(Cdtr),validElement(CdtrAgtAcct),validElement(CdtrAgt),validElement(IntrmyAgt2Acct),validElement(IntrmyAgt2),validElement(IntrmyAgt1Acct),validElement(IntrmyAgt1),validElement(DbtrAgtAcct),validElement(DbtrAgt),validElement(DbtrAcct),validElement(Dbtr))|

---

## Value ISO20022.Setr009001.CustomerConductClassification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.DateAndDateTimeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Setr009001.DateFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|YrMnthDay|DateTime||XmlElement()||
|+|YrMnth|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(YrMnthDay,YrMnth))|

---

## Value ISO20022.Setr009001.DeliveringPartiesAndAccount16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DlvrgAgtDtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
|+|DlvrrsIntrmy2Dtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
|+|DlvrrsIntrmy1Dtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
|+|DlvrrsCtdnDtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DlvrgAgtDtls),validElement(DlvrrsIntrmy2Dtls),validElement(DlvrrsIntrmy1Dtls),validElement(DlvrrsCtdnDtls))|

---

## Value ISO20022.Setr009001.DeliveryParameters3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IssdCertNb|String||XmlElement()||
|+|Adr|ISO20022.Setr009001.NameAndAddress4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Setr009001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Value ISO20022.Setr009001.DirectDebitMandate6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MndtId|String||XmlElement()||
|+|RegnId|String||XmlElement()||
|+|CdtrAgtBrnch|ISO20022.Setr009001.BranchData||XmlElement()||
|+|CdtrAgt|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|DbtrAgtBrnch|ISO20022.Setr009001.BranchData||XmlElement()||
|+|DbtrAgt|ISO20022.Setr009001.FinancialInstitutionIdentification10||XmlElement()||
|+|Cdtr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|DbtrNtlRegnNb|String||XmlElement()||
|+|DbtrTaxIdNb|String||XmlElement()||
|+|Dbtr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|DbtrAcct|ISO20022.Setr009001.AccountIdentificationAndName5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAgtBrnch),validElement(CdtrAgt),validElement(DbtrAgtBrnch),validElement(DbtrAgt),validElement(Cdtr),validElement(Dbtr),validElement(DbtrAcct))|

---

## Enum ISO20022.Setr009001.DistributionPolicy1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACCU|Int32||XmlEnum("""ACCU""")||
||DIST|Int32||XmlEnum("""DIST""")||

---

## Type ISO20022.Setr009001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SbcptBlkOrdrConf|ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SbcptBlkOrdrConf))|

---

## Enum ISO20022.Setr009001.EUCapitalGain2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||EUSO|Int32||XmlEnum("""EUSO""")||
||EUSI|Int32||XmlEnum("""EUSI""")||

---

## Value ISO20022.Setr009001.EUCapitalGain3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.EUDividendStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||DIVO|Int32||XmlEnum("""DIVO""")||
||DIVI|Int32||XmlEnum("""DIVI""")||

---

## Value ISO20022.Setr009001.EUDividendStatusType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.Equalisation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Amt|ISO20022.Setr009001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Setr009001.ExemptionReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr009001.Fee2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InftvInd|String||XmlElement()||
|+|RcptId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|NonStdSLARef|String||XmlElement()||
|+|ApldRate|Decimal||XmlElement()||
|+|ApldAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|DscntDtls|ISO20022.Setr009001.ChargeOrCommissionDiscount1||XmlElement()||
|+|StdRate|Decimal||XmlElement()||
|+|StdAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Bsis|ISO20022.Setr009001.ChargeBasis2Choice||XmlElement()||
|+|Tp|ISO20022.Setr009001.ChargeType5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcptId),validElement(ApldAmt),validElement(DscntDtls),validElement(StdAmt),validElement(Bsis),validElement(Tp))|

---

## Enum ISO20022.Setr009001.FinancialAdvice1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||NREC|Int32||XmlEnum("""NREC""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Setr009001.FinancialInstitutionIdentification10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Setr009001.FinancialInstitutionIdentification8Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Setr009001.FinancialInstitutionIdentification8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|String||XmlElement()||
|+|ClrSysMmbId|ISO20022.Setr009001.ClearingSystemMemberIdentificationChoice||XmlElement()||
|+|BICFI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Setr009001.NameAndAddress5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validElement(NmAndAdr),validChoice(PrtryId,ClrSysMmbId,BICFI,NmAndAdr))|

---

## Value ISO20022.Setr009001.FinancialInstrument57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrsId|ISO20022.Setr009001.Series1||XmlElement()||
|+|PdctGrp|String||XmlElement()||
|+|DstrbtnPlcy|String||XmlElement()||
|+|SctiesForm|String||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|SplmtryId|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Setr009001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SrsId),validElement(Id))|

---

## Value ISO20022.Setr009001.ForeignExchangeTerms33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtgInstn|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|QtnDt|DateTime||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
|+|FrAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ToAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtgInstn),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""),validElement(FrAmt),validElement(ToAmt))|

---

## Enum ISO20022.Setr009001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Enum ISO20022.Setr009001.FundCashAccount2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SRSA|Int32||XmlEnum("""SRSA""")||
||CPFS|Int32||XmlEnum("""CPFS""")||
||CPFO|Int32||XmlEnum("""CPFO""")||
||CASH|Int32||XmlEnum("""CASH""")||

---

## Value ISO20022.Setr009001.FundOrderType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.FundOrderType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CWSP|Int32||XmlEnum("""CWSP""")||
||SWSP|Int32||XmlEnum("""SWSP""")||
||NCPN|Int32||XmlEnum("""NCPN""")||
||NSPN|Int32||XmlEnum("""NSPN""")||

---

## Enum ISO20022.Setr009001.FundOrderType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WIDP|Int32||XmlEnum("""WIDP""")||
||STAF|Int32||XmlEnum("""STAF""")||
||RDIV|Int32||XmlEnum("""RDIV""")||
||RGSU|Int32||XmlEnum("""RGSU""")||
||RGSV|Int32||XmlEnum("""RGSV""")||
||PREA|Int32||XmlEnum("""PREA""")||
||INVP|Int32||XmlEnum("""INVP""")||
||BEDB|Int32||XmlEnum("""BEDB""")||

---

## Value ISO20022.Setr009001.FundSettlementParameters12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DlvrgSdDtls|ISO20022.Setr009001.DeliveringPartiesAndAccount16||XmlElement()||
|+|RcvgSdDtls|ISO20022.Setr009001.ReceivingPartiesAndAccount16||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Setr009001.SettlementTransactionCondition30Choice>||XmlElement()||
|+|TradTxCond|global::System.Collections.Generic.List<ISO20022.Setr009001.TradeTransactionCondition8Choice>||XmlElement()||
|+|SctiesSttlmSysId|String||XmlElement()||
|+|SfkpgPlc|ISO20022.Setr009001.SafekeepingPlaceFormat8Choice||XmlElement()||
|+|SttlmPlc|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|SttlmDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DlvrgSdDtls),validElement(RcvgSdDtls),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond),validList("""TradTxCond""",TradTxCond),validElement(TradTxCond),validElement(SfkpgPlc),validElement(SttlmPlc))|

---

## Value ISO20022.Setr009001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Setr009001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Setr009001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr009001.GenericIdentification164


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|IdTp|ISO20022.Setr009001.OtherIdentification3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdTp))|

---

## Value ISO20022.Setr009001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Setr009001.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Setr009001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Setr009001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Setr009001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2}"""),validChoice(Prtry,Dmst))|

---

## Enum ISO20022.Setr009001.IncomePreference1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DRIP|Int32||XmlEnum("""DRIP""")||
||CASH|Int32||XmlEnum("""CASH""")||

---

## Value ISO20022.Setr009001.IndividualPerson31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Setr009001.GenericIdentification164>||XmlElement()||
|+|BnfcryCertfctnCmpltn|String||XmlElement()||
|+|CtryAndResdtlSts|ISO20022.Setr009001.CountryAndResidentialStatusType2||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validElement(CtryAndResdtlSts))|

---

## Value ISO20022.Setr009001.InformativeTax1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndvTax|global::System.Collections.Generic.List<ISO20022.Setr009001.Tax32>||XmlElement()||
|+|PctgOfDebtClm|Decimal||XmlElement()||
|+|EUDvddSts|ISO20022.Setr009001.EUDividendStatusType2Choice||XmlElement()||
|+|EUCptlGn|ISO20022.Setr009001.EUCapitalGain3Choice||XmlElement()||
|+|TaxblIncmPerDvdd|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""IndvTax""",IndvTax),validElement(IndvTax),validElement(EUDvddSts),validElement(EUCptlGn),validElement(TaxblIncmPerDvdd))|

---

## Value ISO20022.Setr009001.Intermediary39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Role|ISO20022.Setr009001.InvestmentFundRole2Choice||XmlElement()||
|+|TradgPtyCpcty|String||XmlElement()||
|+|OrdrOrgtrElgblty|String||XmlElement()||
|+|Acct|ISO20022.Setr009001.Account22||XmlElement()||
|+|Id|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Role),validElement(Acct),validElement(Id))|

---

## Value ISO20022.Setr009001.InvestmentAccount58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubAcctDtls|ISO20022.Setr009001.SubAccount6||XmlElement()||
|+|OrdrOrgtrElgblty|String||XmlElement()||
|+|AcctSvcr|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|OwnrId|global::System.Collections.Generic.List<ISO20022.Setr009001.PartyIdentification113>||XmlElement()||
|+|AcctDsgnt|String||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubAcctDtls),validElement(AcctSvcr),validList("""OwnrId""",OwnrId),validElement(OwnrId))|

---

## Value ISO20022.Setr009001.InvestmentAccount60


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Setr009001.InvestmentAccountType1Choice||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Setr009001.InvestmentAccountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.InvestmentFundFee1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PENA|Int32||XmlEnum("""PENA""")||
||REGF|Int32||XmlEnum("""REGF""")||
||UCIC|Int32||XmlEnum("""UCIC""")||
||SWIT|Int32||XmlEnum("""SWIT""")||
||SHIP|Int32||XmlEnum("""SHIP""")||
||CHAR|Int32||XmlEnum("""CHAR""")||
||PREM|Int32||XmlEnum("""PREM""")||
||POST|Int32||XmlEnum("""POST""")||
||ADDF|Int32||XmlEnum("""ADDF""")||
||INIT|Int32||XmlEnum("""INIT""")||
||FEND|Int32||XmlEnum("""FEND""")||
||DLEV|Int32||XmlEnum("""DLEV""")||
||CBCH|Int32||XmlEnum("""CBCH""")||
||CDSC|Int32||XmlEnum("""CDSC""")||
||CDPL|Int32||XmlEnum("""CDPL""")||
||COMM|Int32||XmlEnum("""COMM""")||
||BRKF|Int32||XmlEnum("""BRKF""")||
||BEND|Int32||XmlEnum("""BEND""")||

---

## Value ISO20022.Setr009001.InvestmentFundRole2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.InvestmentFundRole2Code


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

## Value ISO20022.Setr009001.InvestmentFundsOrderBreakdown2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|OrdrBrkdwnTp|ISO20022.Setr009001.OrderBreakdownType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(OrdrBrkdwnTp))|

---

## Enum ISO20022.Setr009001.LateReport1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LAT2|Int32||XmlEnum("""LAT2""")||
||LAT1|Int32||XmlEnum("""LAT1""")||

---

## Value ISO20022.Setr009001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr009001.NameAndAddress4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr009001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Setr009001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr009001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Setr009001.NegotiatedTrade1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNKW|Int32||XmlEnum("""UNKW""")||
||NNGO|Int32||XmlEnum("""NNGO""")||
||NEGO|Int32||XmlEnum("""NEGO""")||

---

## Value ISO20022.Setr009001.OrderBreakdownType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.OrderOriginatorEligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Setr009001.OrderWaiver1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InfVal|String||XmlElement()||
|+|OrdrWvrRsn|global::System.Collections.Generic.List<ISO20022.Setr009001.OrderWaiverReason3Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OrdrWvrRsn""",OrdrWvrRsn),validElement(OrdrWvrRsn))|

---

## Enum ISO20022.Setr009001.OrderWaiverReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMW|Int32||XmlEnum("""COMW""")||
||CUTO|Int32||XmlEnum("""CUTO""")||
||BMIN|Int32||XmlEnum("""BMIN""")||
||FEND|Int32||XmlEnum("""FEND""")||
||LATE|Int32||XmlEnum("""LATE""")||

---

## Value ISO20022.Setr009001.OrderWaiverReason3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.OtherIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.PartyIdentification113


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Setr009001.PartyIdentification90Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Setr009001.PartyIdentification90Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr009001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Setr009001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Setr009001.PartyIdentificationAndAccount147


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|String||XmlElement()||
|+|PtyId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyId))|

---

## Enum ISO20022.Setr009001.PartyIdentificationType7Code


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

## Value ISO20022.Setr009001.PaymentCard25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SeqNb|String||XmlElement()||
|+|SctyCd|String||XmlElement()||
|+|CardIssrId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|CardIssrNm|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|StartDt|String||XmlElement()||
|+|HldrNm|String||XmlElement()||
|+|Nb|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CardIssrId))|

---

## Value ISO20022.Setr009001.PaymentInstrument20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CshAcctDtls|ISO20022.Setr009001.InvestmentAccount60||XmlElement()||
|+|BkrsDrftDtls|ISO20022.Setr009001.Cheque9||XmlElement()||
|+|ChqDtls|ISO20022.Setr009001.Cheque9||XmlElement()||
|+|DrctDbtDtls|ISO20022.Setr009001.DirectDebitMandate6||XmlElement()||
|+|CdtTrfDtls|ISO20022.Setr009001.CreditTransfer8||XmlElement()||
|+|PmtCardDtls|ISO20022.Setr009001.PaymentCard25||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshAcctDtls),validElement(BkrsDrftDtls),validElement(ChqDtls),validElement(DrctDbtDtls),validElement(CdtTrfDtls),validElement(PmtCardDtls),validChoice(CshAcctDtls,BkrsDrftDtls,ChqDtls,DrctDbtDtls,CdtTrfDtls,PmtCardDtls))|

---

## Value ISO20022.Setr009001.PaymentTransaction70


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PmtInstrm|ISO20022.Setr009001.PaymentInstrument20Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PmtInstrm))|

---

## Value ISO20022.Setr009001.PlaceOfTradeIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OverTheCntr|String||XmlElement()||
|+|Pty|String||XmlElement()||
|+|Xchg|String||XmlElement()||
|+|Ctry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Pty""",Pty,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validPattern("""Xchg""",Xchg,"""[A-Z0-9]{4,4}"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validChoice(OverTheCntr,Pty,Xchg,Ctry))|

---

## Value ISO20022.Setr009001.PostalAddress1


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

## Enum ISO20022.Setr009001.PriceMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HIST|Int32||XmlEnum("""HIST""")||
||FORW|Int32||XmlEnum("""FORW""")||

---

## Value ISO20022.Setr009001.PriceValue1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Setr009001.ProfitAndLoss2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Loss|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Prft|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Loss),validElement(Prft),validChoice(Loss,Prft))|

---

## Value ISO20022.Setr009001.ReceivingPartiesAndAccount16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcvgAgtDtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
|+|RcvrsIntrmy2Dtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
|+|RcvrsIntrmy1Dtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
|+|RcvrsCtdnDtls|ISO20022.Setr009001.PartyIdentificationAndAccount147||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcvgAgtDtls),validElement(RcvrsIntrmy2Dtls),validElement(RcvrsIntrmy1Dtls),validElement(RcvrsCtdnDtls))|

---

## Enum ISO20022.Setr009001.ResidentialStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRES|Int32||XmlEnum("""NRES""")||
||PRES|Int32||XmlEnum("""PRES""")||
||RESI|Int32||XmlEnum("""RESI""")||

---

## Enum ISO20022.Setr009001.RoundingDirection2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RDWN|Int32||XmlEnum("""RDWN""")||
||RDUP|Int32||XmlEnum("""RDUP""")||

---

## Enum ISO20022.Setr009001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Setr009001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Setr009001.SafekeepingPlaceFormat8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Setr009001.SafekeepingPlaceTypeAndAnyBICIdentifier1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Setr009001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Setr009001.SafekeepingPlaceTypeAndAnyBICIdentifier1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Setr009001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr009001.SecurityIdentification25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPrtryId|ISO20022.Setr009001.AlternateSecurityIdentification7||XmlElement()||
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

## Value ISO20022.Setr009001.Series1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrsNm|String||XmlElement()||
|+|SrsDt|ISO20022.Setr009001.DateFormat42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SrsDt))|

---

## Enum ISO20022.Setr009001.SettlementTransactionCondition11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOMC|Int32||XmlEnum("""NOMC""")||

---

## Value ISO20022.Setr009001.SettlementTransactionCondition30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.SignatureType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.SignatureType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ORIG|Int32||XmlEnum("""ORIG""")||
||NONE|Int32||XmlEnum("""NONE""")||
||ELEC|Int32||XmlEnum("""ELEC""")||
||DIGI|Int32||XmlEnum("""DIGI""")||

---

## Value ISO20022.Setr009001.SourceOfCash1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.SourceOfCash1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WINS|Int32||XmlEnum("""WINS""")||
||SELF|Int32||XmlEnum("""SELF""")||
||SVGS|Int32||XmlEnum("""SVGS""")||
||SALE|Int32||XmlEnum("""SALE""")||
||SEAQ|Int32||XmlEnum("""SEAQ""")||
||REPY|Int32||XmlEnum("""REPY""")||
||REDM|Int32||XmlEnum("""REDM""")||
||REST|Int32||XmlEnum("""REST""")||
||INLQ|Int32||XmlEnum("""INLQ""")||
||INHE|Int32||XmlEnum("""INHE""")||
||GIFT|Int32||XmlEnum("""GIFT""")||
||EMIN|Int32||XmlEnum("""EMIN""")||
||COMP|Int32||XmlEnum("""COMP""")||
||CASH|Int32||XmlEnum("""CASH""")||
||ALMY|Int32||XmlEnum("""ALMY""")||

---

## Value ISO20022.Setr009001.SubAccount6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDsgnt|String||XmlElement()||
|+|Chrtc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr009001.SubscriptionBulkExecution4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BlkCshSttlmDtls|ISO20022.Setr009001.PaymentTransaction70||XmlElement()||
|+|TtlSttlmAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ReqdNAVCcy|String||XmlElement()||
|+|ReqdSttlmCcy|String||XmlElement()||
|+|IndvExctnDtls|global::System.Collections.Generic.List<ISO20022.Setr009001.SubscriptionExecution12>||XmlElement()||
|+|FinInstrmDtls|ISO20022.Setr009001.FinancialInstrument57||XmlElement()||
|+|CxlRght|ISO20022.Setr009001.CancellationRight1Choice||XmlElement()||
|+|ReqdFutrTradDt|DateTime||XmlElement()||
|+|RcvdDtTm|DateTime||XmlElement()||
|+|OrdrDtTm|DateTime||XmlElement()||
|+|PlcOfTrad|ISO20022.Setr009001.PlaceOfTradeIdentification1Choice||XmlElement()||
|+|MstrRef|String||XmlElement()||
|+|AmdmntInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlkCshSttlmDtls),validElement(TtlSttlmAmt),validPattern("""ReqdNAVCcy""",ReqdNAVCcy,"""[A-Z]{3,3}"""),validPattern("""ReqdSttlmCcy""",ReqdSttlmCcy,"""[A-Z]{3,3}"""),validRequired("""IndvExctnDtls""",IndvExctnDtls),validList("""IndvExctnDtls""",IndvExctnDtls),validElement(IndvExctnDtls),validElement(FinInstrmDtls),validElement(CxlRght),validElement(PlcOfTrad))|

---

## Entity ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr009001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr009001.Extension1>||XmlElement()||
|+|CpyDtls|ISO20022.Setr009001.CopyInformation4||XmlElement()||
|+|BlkExctnDtls|ISO20022.Setr009001.SubscriptionBulkExecution4||XmlElement()||
|+|RltdRef|ISO20022.Setr009001.AdditionalReference8||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Setr009001.AdditionalReference8>||XmlElement()||
|+|PoolRef|ISO20022.Setr009001.AdditionalReference9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(CpyDtls),validElement(BlkExctnDtls),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

---

## Value ISO20022.Setr009001.SubscriptionExecution12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrdrWvrDtls|ISO20022.Setr009001.OrderWaiver1||XmlElement()||
|+|SgntrTp|ISO20022.Setr009001.SignatureType1Choice||XmlElement()||
|+|TxChanlTp|ISO20022.Setr009001.TransactionChannelType1Choice||XmlElement()||
|+|CstmrCndctClssfctn|ISO20022.Setr009001.CustomerConductClassification1Choice||XmlElement()||
|+|SrcOfCsh|global::System.Collections.Generic.List<ISO20022.Setr009001.SourceOfCash1Choice>||XmlElement()||
|+|Equlstn|ISO20022.Setr009001.Equalisation1||XmlElement()||
|+|RltdPtyDtls|global::System.Collections.Generic.List<ISO20022.Setr009001.Intermediary39>||XmlElement()||
|+|PrtlSttlmOfCsh|Decimal||XmlElement()||
|+|LateRpt|String||XmlElement()||
|+|NgtdTrad|String||XmlElement()||
|+|FinAdvc|String||XmlElement()||
|+|PrtlSttlmOfUnits|Decimal||XmlElement()||
|+|NonStdSttlmInf|String||XmlElement()||
|+|CshSttlmDtls|ISO20022.Setr009001.PaymentTransaction70||XmlElement()||
|+|SbcptIntrst|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Rfnd|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|StffClntBrkdwn|global::System.Collections.Generic.List<ISO20022.Setr009001.InvestmentFundsOrderBreakdown2>||XmlElement()||
|+|PhysDlvryDtls|ISO20022.Setr009001.DeliveryParameters3||XmlElement()||
|+|PhysDlvryInd|String||XmlElement()||
|+|SttlmAndCtdyDtls|ISO20022.Setr009001.FundSettlementParameters12||XmlElement()||
|+|InftvTaxDtls|ISO20022.Setr009001.InformativeTax1||XmlElement()||
|+|TxOvrhd|ISO20022.Setr009001.TotalFeesAndTaxes40||XmlElement()||
|+|AcmltnRghtRef|String||XmlElement()||
|+|LttrInttRef|String||XmlElement()||
|+|IncmPref|String||XmlElement()||
|+|FXDtls|global::System.Collections.Generic.List<ISO20022.Setr009001.ForeignExchangeTerms33>||XmlElement()||
|+|IntrmPrftAmt|ISO20022.Setr009001.ProfitAndLoss2Choice||XmlElement()||
|+|CumDvddInd|String||XmlElement()||
|+|BestExctn|String||XmlElement()||
|+|PrtlyExctdInd|String||XmlElement()||
|+|SttlmMtd|String||XmlElement()||
|+|CshSttlmDt|DateTime||XmlElement()||
|+|SttlmAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|InftvPricDtls|global::System.Collections.Generic.List<ISO20022.Setr009001.UnitPrice22>||XmlElement()||
|+|DealgPricDtls|ISO20022.Setr009001.UnitPrice22||XmlElement()||
|+|TradDtTm|ISO20022.Setr009001.DateAndDateTimeChoice||XmlElement()||
|+|GrssAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|NetAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Rndg|String||XmlElement()||
|+|UnitsNb|Decimal||XmlElement()||
|+|BnfcryDtls|global::System.Collections.Generic.List<ISO20022.Setr009001.IndividualPerson31>||XmlElement()||
|+|InvstmtAcctDtls|ISO20022.Setr009001.InvestmentAccount58||XmlElement()||
|+|OrdrTp|global::System.Collections.Generic.List<ISO20022.Setr009001.FundOrderType4Choice>||XmlElement()||
|+|DealRef|String||XmlElement()||
|+|ClntRef|String||XmlElement()||
|+|OrdrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrdrWvrDtls),validElement(SgntrTp),validElement(TxChanlTp),validElement(CstmrCndctClssfctn),validList("""SrcOfCsh""",SrcOfCsh),validElement(SrcOfCsh),validElement(Equlstn),validList("""RltdPtyDtls""",RltdPtyDtls),validListMax("""RltdPtyDtls""",RltdPtyDtls,10),validElement(RltdPtyDtls),validElement(CshSttlmDtls),validElement(SbcptIntrst),validElement(Rfnd),validList("""StffClntBrkdwn""",StffClntBrkdwn),validListMax("""StffClntBrkdwn""",StffClntBrkdwn,4),validElement(StffClntBrkdwn),validElement(PhysDlvryDtls),validElement(SttlmAndCtdyDtls),validElement(InftvTaxDtls),validElement(TxOvrhd),validList("""FXDtls""",FXDtls),validElement(FXDtls),validElement(IntrmPrftAmt),validElement(SttlmAmt),validList("""InftvPricDtls""",InftvPricDtls),validListMax("""InftvPricDtls""",InftvPricDtls,2),validElement(InftvPricDtls),validElement(DealgPricDtls),validElement(TradDtTm),validElement(GrssAmt),validElement(NetAmt),validList("""BnfcryDtls""",BnfcryDtls),validElement(BnfcryDtls),validElement(InvstmtAcctDtls),validList("""OrdrTp""",OrdrTp),validListMax("""OrdrTp""",OrdrTp,10),validElement(OrdrTp))|

---

## Value ISO20022.Setr009001.Tax31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxClctnDtls|ISO20022.Setr009001.TaxCalculationInformation10||XmlElement()||
|+|RcptId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|ApldRate|Decimal||XmlElement()||
|+|ApldAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Setr009001.TaxType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxClctnDtls),validElement(RcptId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(ApldAmt),validElement(Tp))|

---

## Value ISO20022.Setr009001.Tax32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxClctnDtls|ISO20022.Setr009001.TaxCalculationInformation10||XmlElement()||
|+|RcptId|ISO20022.Setr009001.PartyIdentification113||XmlElement()||
|+|XmptnRsn|ISO20022.Setr009001.ExemptionReason1Choice||XmlElement()||
|+|XmptnInd|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|InftvRate|Decimal||XmlElement()||
|+|InftvAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Setr009001.TaxType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxClctnDtls),validElement(RcptId),validElement(XmptnRsn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(InftvAmt),validElement(Tp))|

---

## Value ISO20022.Setr009001.TaxBasis1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.TaxCalculationInformation10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxblAmt|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|Bsis|ISO20022.Setr009001.TaxBasis1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxblAmt),validElement(Bsis))|

---

## Enum ISO20022.Setr009001.TaxExemptReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Enum ISO20022.Setr009001.TaxType17Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ZWIS|Int32||XmlEnum("""ZWIS""")||
||AKT2|Int32||XmlEnum("""AKT2""")||
||AKT1|Int32||XmlEnum("""AKT1""")||
||EUTR|Int32||XmlEnum("""EUTR""")||
||COAX|Int32||XmlEnum("""COAX""")||
||GIFT|Int32||XmlEnum("""GIFT""")||
||CTAX|Int32||XmlEnum("""CTAX""")||
||SOSU|Int32||XmlEnum("""SOSU""")||
||INHT|Int32||XmlEnum("""INHT""")||
||WTAX|Int32||XmlEnum("""WTAX""")||
||STAM|Int32||XmlEnum("""STAM""")||
||INPO|Int32||XmlEnum("""INPO""")||
||NKAP|Int32||XmlEnum("""NKAP""")||
||KAPA|Int32||XmlEnum("""KAPA""")||
||WITH|Int32||XmlEnum("""WITH""")||
||STAT|Int32||XmlEnum("""STAT""")||
||NATI|Int32||XmlEnum("""NATI""")||
||PROV|Int32||XmlEnum("""PROV""")||

---

## Value ISO20022.Setr009001.TaxType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.TaxableIncomePerShareCalculated2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.TaxableIncomePerShareCalculated2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||TSIN|Int32||XmlEnum("""TSIN""")||
||TSIY|Int32||XmlEnum("""TSIY""")||

---

## Enum ISO20022.Setr009001.TaxationBasis2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERU|Int32||XmlEnum("""PERU""")||
||FLAT|Int32||XmlEnum("""FLAT""")||

---

## Enum ISO20022.Setr009001.TaxationBasis5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERU|Int32||XmlEnum("""PERU""")||
||NAVP|Int32||XmlEnum("""NAVP""")||
||NEAM|Int32||XmlEnum("""NEAM""")||
||GRAM|Int32||XmlEnum("""GRAM""")||
||FLAT|Int32||XmlEnum("""FLAT""")||

---

## Value ISO20022.Setr009001.TotalFeesAndTaxes40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndvTax|global::System.Collections.Generic.List<ISO20022.Setr009001.Tax31>||XmlElement()||
|+|IndvFee|global::System.Collections.Generic.List<ISO20022.Setr009001.Fee2>||XmlElement()||
|+|ComrclAgrmtRef|String||XmlElement()||
|+|TtlTaxs|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TtlFees|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TtlOvrhdApld|ISO20022.Setr009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""IndvTax""",IndvTax),validElement(IndvTax),validList("""IndvFee""",IndvFee),validElement(IndvFee),validElement(TtlTaxs),validElement(TtlFees),validElement(TtlOvrhdApld))|

---

## Enum ISO20022.Setr009001.TradeTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CCPN|Int32||XmlEnum("""CCPN""")||
||XCPN|Int32||XmlEnum("""XCPN""")||

---

## Value ISO20022.Setr009001.TradeTransactionCondition8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.TradingCapacity8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIN|Int32||XmlEnum("""PRIN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Enum ISO20022.Setr009001.TransactionChannel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BRAN|Int32||XmlEnum("""BRAN""")||
||HOBA|Int32||XmlEnum("""HOBA""")||
||FIAD|Int32||XmlEnum("""FIAD""")||

---

## Value ISO20022.Setr009001.TransactionChannelType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr009001.TypeOfPrice10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACTU|Int32||XmlEnum("""ACTU""")||
||DDVR|Int32||XmlEnum("""DDVR""")||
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

## Value ISO20022.Setr009001.TypeOfPrice46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr009001.UnitPrice22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricDiffRsn|String||XmlElement()||
|+|TaxblIncmPerShrClctd|ISO20022.Setr009001.TaxableIncomePerShareCalculated2Choice||XmlElement()||
|+|TaxblIncmPerShr|ISO20022.Setr009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|NbOfDaysAcrd|Decimal||XmlElement()||
|+|PricMtd|String||XmlElement()||
|+|Val|ISO20022.Setr009001.PriceValue1||XmlElement()||
|+|Tp|ISO20022.Setr009001.TypeOfPrice46Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxblIncmPerShrClctd),validElement(TaxblIncmPerShr),validElement(Val),validElement(Tp))|

---

## Enum ISO20022.Setr009001.WaivingInstruction1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WIUN|Int32||XmlEnum("""WIUN""")||
||WICA|Int32||XmlEnum("""WICA""")||

---

## Value ISO20022.Setr009001.WaivingInstruction2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr009001.GenericIdentification47||XmlElement()||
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

