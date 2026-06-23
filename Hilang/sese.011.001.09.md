# sese.011.001.09
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese011001.Account33 {
        + SubAcctDtls  : ISO20022.Sese011001.SubAccount5
        + Svcr  : ISO20022.Sese011001.PartyIdentification132
        + Tp  : ISO20022.Sese011001.GenericIdentification30
        + AcctNm  : String
        + AcctDsgnt  : String
        + AcctId  : String
        + OwnrId  : ISO20022.Sese011001.PartyIdentification132
    }
    ISO20022.Sese011001.Account33 *-- ISO20022.Sese011001.SubAccount5
    ISO20022.Sese011001.Account33 *-- ISO20022.Sese011001.PartyIdentification132
    ISO20022.Sese011001.Account33 *-- ISO20022.Sese011001.GenericIdentification30
    ISO20022.Sese011001.Account33 *-- ISO20022.Sese011001.PartyIdentification132
    class ISO20022.Sese011001.Account34 {
        + RegnAdr  : ISO20022.Sese011001.PostalAddress1
        + AcctSvcr  : ISO20022.Sese011001.PartyIdentification132
        + AcctNm  : String
        + AcctDsgnt  : String
        + AcctId  : String
    }
    ISO20022.Sese011001.Account34 *-- ISO20022.Sese011001.PostalAddress1
    ISO20022.Sese011001.Account34 *-- ISO20022.Sese011001.PartyIdentification132
    class ISO20022.Sese011001.AccountIdentificationAndName6 {
        + Othr  : ISO20022.Sese011001.GenericAccountIdentification1
        + IBAN  : String
        + Nm  : String
    }
    ISO20022.Sese011001.AccountIdentificationAndName6 *-- ISO20022.Sese011001.GenericAccountIdentification1
    class ISO20022.Sese011001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese011001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese011001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese011001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese011001.AdditionalInformation15 {
        + InfVal  : String
        + InfTp  : ISO20022.Sese011001.GenericIdentification36
    }
    ISO20022.Sese011001.AdditionalInformation15 *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.AdditionalReference10 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Sese011001.PartyIdentification139
        + Ref  : String
    }
    ISO20022.Sese011001.AdditionalReference10 *-- ISO20022.Sese011001.PartyIdentification139
    class ISO20022.Sese011001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Sese011001.AlternateSecurityIdentification7 {
        + IdSrc  : ISO20022.Sese011001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Sese011001.AlternateSecurityIdentification7 *-- ISO20022.Sese011001.IdentificationSource1Choice
    class ISO20022.Sese011001.ApplicableRules1Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.ApplicableRules1Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.ApplicableRules1Code {
        YPRE = 
        NPRE = 
    }
    class ISO20022.Sese011001.BeneficiaryDrawdown1 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + DthUdrLmt  : String
        + BnfcryTp  : ISO20022.Sese011001.BeneficiaryType1Choice
    }
    ISO20022.Sese011001.BeneficiaryDrawdown1 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.BeneficiaryDrawdown1 *-- ISO20022.Sese011001.BeneficiaryType1Choice
    class ISO20022.Sese011001.BeneficiaryType1Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.BeneficiaryType1Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.BeneficiaryType1Code {
        SUCC = 
        NOMI = 
        DEPE = 
    }
    class ISO20022.Sese011001.BenefitCrystallisationEvent2 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + LftmAllwncPrtcn  : String
        + PctgOfAllwnc  : Decimal
        + CrstllstnAmt  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + EvtDt  : DateTime
        + EvtTpNm  : String
        + EvtTpNb  : String
    }
    ISO20022.Sese011001.BenefitCrystallisationEvent2 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.BenefitCrystallisationEvent2 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Sese011001.BranchData2 {
        + PstlAdr  : ISO20022.Sese011001.PostalAddress6
        + Nm  : String
        + Id  : String
    }
    ISO20022.Sese011001.BranchData2 *-- ISO20022.Sese011001.PostalAddress6
    class ISO20022.Sese011001.CancellationPendingStatus7Choice {
        + NoSpcfdRsn  : String
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + Rsn  : String
    }
    ISO20022.Sese011001.CancellationPendingStatus7Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.CancelledStatus13Choice {
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + XtndedRsn  : String
        + Rsn  : String
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese011001.CancelledStatus13Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.CancelledStatusReason3Code {
        CNIN = 
        CNCL = 
        CNTA = 
    }
    class ISO20022.Sese011001.Capped1 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + IncmLmtNxtPrd  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + IncmCurPrd  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + IncmLmtCurPrd  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + StartDt  : DateTime
    }
    ISO20022.Sese011001.Capped1 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.Capped1 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.Capped1 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.Capped1 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Sese011001.CashAsset3 {
        + AddtlInf  : ISO20022.Sese011001.AdditionalInformation15
        + TrfCcy  : String
        + HldgCcy  : String
        + CshAsstTp  : ISO20022.Sese011001.CashAssetType1Choice
    }
    ISO20022.Sese011001.CashAsset3 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.CashAsset3 *-- ISO20022.Sese011001.CashAssetType1Choice
    class ISO20022.Sese011001.CashAssetType1Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.CashAssetType1Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.CashAssetType1Code {
        CSH1 = 
        CSH2 = 
    }
    class ISO20022.Sese011001.ChargeBasis2Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.ChargeBasis2Choice *-- ISO20022.Sese011001.GenericIdentification47
    class ISO20022.Sese011001.ChargeOrCommissionDiscount1 {
        + Bsis  : ISO20022.Sese011001.WaivingInstruction2Choice
        + Rate  : Decimal
        + Amt  : ISO20022.Sese011001.ActiveCurrencyAndAmount
    }
    ISO20022.Sese011001.ChargeOrCommissionDiscount1 *-- ISO20022.Sese011001.WaivingInstruction2Choice
    ISO20022.Sese011001.ChargeOrCommissionDiscount1 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    class ISO20022.Sese011001.ChargeType5Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.ChargeType5Choice *-- ISO20022.Sese011001.GenericIdentification47
    class ISO20022.Sese011001.Cheque12 {
        + DrwrId  : ISO20022.Sese011001.PartyIdentification139
        + DrweeId  : ISO20022.Sese011001.FinancialInstitutionIdentification17
        + PyeeId  : ISO20022.Sese011001.PartyIdentification139
        + Nb  : String
    }
    ISO20022.Sese011001.Cheque12 *-- ISO20022.Sese011001.PartyIdentification139
    ISO20022.Sese011001.Cheque12 *-- ISO20022.Sese011001.FinancialInstitutionIdentification17
    ISO20022.Sese011001.Cheque12 *-- ISO20022.Sese011001.PartyIdentification139
    class ISO20022.Sese011001.ClassificationType32Choice {
        + AltrnClssfctn  : ISO20022.Sese011001.GenericIdentification36
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Sese011001.ClassificationType32Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice {
        + OthrClrCdId  : String
        + PLKNR  : String
        + GRHEBIC  : String
        + INIFSC  : String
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
    class ISO20022.Sese011001.ClearingSystemMemberIdentification4Choice {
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
    class ISO20022.Sese011001.ContactIdentification2 {
        + EmailAdr  : String
        + FaxNb  : String
        + MobNb  : String
        + PhneNb  : String
        + Nm  : String
        + GvnNm  : String
        + NmPrfx  : String
    }
    class ISO20022.Sese011001.Conversion2 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + UnitsDtls  : global::System.Collections.Generic.List~ISO20022.Sese011001.Unit13~
        + TtlUnitsNb  : Decimal
        + SrcScty  : ISO20022.Sese011001.FinancialInstrumentIdentification1
    }
    ISO20022.Sese011001.Conversion2 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.Conversion2 *-- ISO20022.Sese011001.Unit13
    ISO20022.Sese011001.Conversion2 *-- ISO20022.Sese011001.FinancialInstrumentIdentification1
    class ISO20022.Sese011001.CreditTransfer9 {
        + CdtrAcct  : ISO20022.Sese011001.AccountIdentificationAndName6
        + Cdtr  : ISO20022.Sese011001.PartyIdentification132
        + CdtrAgtAcct  : ISO20022.Sese011001.AccountIdentificationAndName6
        + CdtrAgt  : ISO20022.Sese011001.FinancialInstitutionIdentification16
        + IntrmyAgt2Acct  : ISO20022.Sese011001.AccountIdentificationAndName6
        + IntrmyAgt2  : ISO20022.Sese011001.FinancialInstitutionIdentification16
        + IntrmyAgt1Acct  : ISO20022.Sese011001.AccountIdentificationAndName6
        + IntrmyAgt1  : ISO20022.Sese011001.FinancialInstitutionIdentification16
        + DbtrAgtAcct  : ISO20022.Sese011001.AccountIdentificationAndName6
        + DbtrAgt  : ISO20022.Sese011001.FinancialInstitutionIdentification16
        + DbtrAcct  : ISO20022.Sese011001.AccountIdentificationAndName6
        + Dbtr  : ISO20022.Sese011001.PartyIdentification132
    }
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.AccountIdentificationAndName6
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.PartyIdentification132
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.AccountIdentificationAndName6
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.FinancialInstitutionIdentification16
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.AccountIdentificationAndName6
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.FinancialInstitutionIdentification16
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.AccountIdentificationAndName6
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.FinancialInstitutionIdentification16
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.AccountIdentificationAndName6
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.FinancialInstitutionIdentification16
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.AccountIdentificationAndName6
    ISO20022.Sese011001.CreditTransfer9 *-- ISO20022.Sese011001.PartyIdentification132
    class ISO20022.Sese011001.DateFormat42Choice {
        + YrMnthDay  : DateTime
        + YrMnth  : String
    }
    class ISO20022.Sese011001.Drawdown2 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + FlxblDrwdwnTrggrdDt  : DateTime
        + CapdLmts  : ISO20022.Sese011001.Capped1
        + BnfcryDtls  : ISO20022.Sese011001.BeneficiaryDrawdown1
        + RcptOfDrwdwnInd  : String
        + LftmAllwnc  : Decimal
        + MltplPnsnCmcmntLumpSums  : String
        + PnsnCmcmntLumpSumDt  : DateTime
        + PnsnCmcmntLumpSumRmng  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + AddtlFndsDsgntd  : String
        + TtlAmtNetDrwdwn  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + PctgOfTtlTrfVal  : Decimal
        + InvstrTaxRef  : ISO20022.Sese011001.TaxReference2
        + AplblRules  : ISO20022.Sese011001.ApplicableRules1Choice
        + TrchTp  : ISO20022.Sese011001.DrawdownType2Choice
        + Id  : String
    }
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.Capped1
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.BeneficiaryDrawdown1
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.TaxReference2
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.ApplicableRules1Choice
    ISO20022.Sese011001.Drawdown2 *-- ISO20022.Sese011001.DrawdownType2Choice
    class ISO20022.Sese011001.Drawdown3 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + MplymntDtls  : ISO20022.Sese011001.EmploymentDetails1
    }
    ISO20022.Sese011001.Drawdown3 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.Drawdown3 *-- ISO20022.Sese011001.EmploymentDetails1
    class ISO20022.Sese011001.DrawdownType2Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.DrawdownType2Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.DrawdownType2Code {
        FLEX = 
        CAPP = 
        BOTH = 
    }
    class ISO20022.Sese011001.EmploymentDetails1 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + EndDt  : ISO20022.Sese011001.DateFormat42Choice
        + StartDt  : ISO20022.Sese011001.DateFormat42Choice
        + PrvsTax  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + PrvsPay  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + CmltvTaxInd  : String
        + OthrTaxCdInd  : String
        + TaxCd  : ISO20022.Sese011001.GenericIdentification36
    }
    ISO20022.Sese011001.EmploymentDetails1 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.EmploymentDetails1 *-- ISO20022.Sese011001.DateFormat42Choice
    ISO20022.Sese011001.EmploymentDetails1 *-- ISO20022.Sese011001.DateFormat42Choice
    ISO20022.Sese011001.EmploymentDetails1 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.EmploymentDetails1 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.EmploymentDetails1 *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Sese011001.FailedSettlementStatus2Choice {
        + NoSpcfdRsn  : String
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + Rsn  : String
    }
    ISO20022.Sese011001.FailedSettlementStatus2Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.Fee5 {
        + InftvInd  : String
        + RcptId  : ISO20022.Sese011001.PartyIdentification139
        + NonStdSLARef  : String
        + ApldRate  : Decimal
        + ApldAmt  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + DscntDtls  : ISO20022.Sese011001.ChargeOrCommissionDiscount1
        + StdRate  : Decimal
        + StdAmt  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + Bsis  : ISO20022.Sese011001.ChargeBasis2Choice
        + Tp  : ISO20022.Sese011001.ChargeType5Choice
    }
    ISO20022.Sese011001.Fee5 *-- ISO20022.Sese011001.PartyIdentification139
    ISO20022.Sese011001.Fee5 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.Fee5 *-- ISO20022.Sese011001.ChargeOrCommissionDiscount1
    ISO20022.Sese011001.Fee5 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.Fee5 *-- ISO20022.Sese011001.ChargeBasis2Choice
    ISO20022.Sese011001.Fee5 *-- ISO20022.Sese011001.ChargeType5Choice
    class ISO20022.Sese011001.FinancialInstitutionIdentification10Choice {
        + PrtryId  : String
        + ClrSysMmbId  : ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice
        + BICFI  : String
        + NmAndAdr  : ISO20022.Sese011001.NameAndAddress5
    }
    ISO20022.Sese011001.FinancialInstitutionIdentification10Choice *-- ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice
    ISO20022.Sese011001.FinancialInstitutionIdentification10Choice *-- ISO20022.Sese011001.NameAndAddress5
    class ISO20022.Sese011001.FinancialInstitutionIdentification16 {
        + BrnchId  : ISO20022.Sese011001.BranchData2
        + PrtryId  : String
        + LEI  : String
        + NmAndAdr  : ISO20022.Sese011001.NameAndAddress5
        + ClrSysMmbId  : ISO20022.Sese011001.ClearingSystemMemberIdentification4Choice
        + BICFI  : String
    }
    ISO20022.Sese011001.FinancialInstitutionIdentification16 *-- ISO20022.Sese011001.BranchData2
    ISO20022.Sese011001.FinancialInstitutionIdentification16 *-- ISO20022.Sese011001.NameAndAddress5
    ISO20022.Sese011001.FinancialInstitutionIdentification16 *-- ISO20022.Sese011001.ClearingSystemMemberIdentification4Choice
    class ISO20022.Sese011001.FinancialInstitutionIdentification17 {
        + LEI  : String
        + Pty  : ISO20022.Sese011001.FinancialInstitutionIdentification10Choice
    }
    ISO20022.Sese011001.FinancialInstitutionIdentification17 *-- ISO20022.Sese011001.FinancialInstitutionIdentification10Choice
    class ISO20022.Sese011001.FinancialInstrument63Choice {
        + OthrAsst  : ISO20022.Sese011001.OtherAsset2
        + CshAsst  : ISO20022.Sese011001.CashAsset3
        + Scty  : ISO20022.Sese011001.FinancialInstrumentIdentification2
    }
    ISO20022.Sese011001.FinancialInstrument63Choice *-- ISO20022.Sese011001.OtherAsset2
    ISO20022.Sese011001.FinancialInstrument63Choice *-- ISO20022.Sese011001.CashAsset3
    ISO20022.Sese011001.FinancialInstrument63Choice *-- ISO20022.Sese011001.FinancialInstrumentIdentification2
    class ISO20022.Sese011001.FinancialInstrumentIdentification1 {
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Sese011001.SecurityIdentification25Choice
    }
    ISO20022.Sese011001.FinancialInstrumentIdentification1 *-- ISO20022.Sese011001.SecurityIdentification25Choice
    class ISO20022.Sese011001.FinancialInstrumentIdentification2 {
        + ClssfctnTp  : ISO20022.Sese011001.ClassificationType32Choice
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Sese011001.SecurityIdentification25Choice
    }
    ISO20022.Sese011001.FinancialInstrumentIdentification2 *-- ISO20022.Sese011001.ClassificationType32Choice
    ISO20022.Sese011001.FinancialInstrumentIdentification2 *-- ISO20022.Sese011001.SecurityIdentification25Choice
    class ISO20022.Sese011001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Sese011001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Sese011001.GenericAccountIdentification1 *-- ISO20022.Sese011001.AccountSchemeName1Choice
    class ISO20022.Sese011001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Sese011001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese011001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese011001.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese011001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Sese011001.InRepairStatus4Choice {
        + NoSpcfdRsn  : String
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + Rsn  : String
    }
    ISO20022.Sese011001.InRepairStatus4Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.Intermediary48 {
        + CtctPrsn  : ISO20022.Sese011001.ContactIdentification2
        + Role  : ISO20022.Sese011001.Role8Choice
        + Acct  : ISO20022.Sese011001.Account34
        + Id  : ISO20022.Sese011001.PartyIdentification132
    }
    ISO20022.Sese011001.Intermediary48 *-- ISO20022.Sese011001.ContactIdentification2
    ISO20022.Sese011001.Intermediary48 *-- ISO20022.Sese011001.Role8Choice
    ISO20022.Sese011001.Intermediary48 *-- ISO20022.Sese011001.Account34
    ISO20022.Sese011001.Intermediary48 *-- ISO20022.Sese011001.PartyIdentification132
    class ISO20022.Sese011001.InvestmentFundFee1Code {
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
    class ISO20022.Sese011001.InvestmentFundRole8Code {
        DATP = 
        CONC = 
        CACO = 
        REGI = 
        UCL2 = 
        UCL1 = 
        TRAN = 
        TRAG = 
        INVS = 
        INVE = 
        INTR = 
        FMCO = 
        DIST = 
        CUST = 
    }
    class ISO20022.Sese011001.MarketPracticeVersion1 {
        + Nb  : String
        + Dt  : String
        + Nm  : String
    }
    class ISO20022.Sese011001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Sese011001.NameAndAddress5 {
        + Adr  : ISO20022.Sese011001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Sese011001.NameAndAddress5 *-- ISO20022.Sese011001.PostalAddress1
    class ISO20022.Sese011001.NamePrefix1Code {
        MADM = 
        MISS = 
        MIST = 
        DOCT = 
    }
    class ISO20022.Sese011001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Sese011001.OtherAmount1 {
        + Amt  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + Tp  : ISO20022.Sese011001.OtherAmountType1Choice
    }
    ISO20022.Sese011001.OtherAmount1 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.OtherAmount1 *-- ISO20022.Sese011001.OtherAmountType1Choice
    class ISO20022.Sese011001.OtherAmountType1Choice {
        + PrtryCd  : ISO20022.Sese011001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Sese011001.OtherAmountType1Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.OtherAmountType1Code {
        SINT = 
        PINT = 
    }
    class ISO20022.Sese011001.OtherAsset2 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + OthrId  : global::System.Collections.Generic.List~String~
        + Desc  : String
        + Nm  : String
        + Id  : String
        + OthrAsstTp  : ISO20022.Sese011001.OtherAsset2Choice
    }
    ISO20022.Sese011001.OtherAsset2 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.OtherAsset2 *-- ISO20022.Sese011001.OtherAsset2Choice
    class ISO20022.Sese011001.OtherAsset2Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.OtherAsset2Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.OtherAsset2Code {
        TIPP = 
        PROP = 
        MOVE = 
        EXIA = 
        DIMA = 
    }
    class ISO20022.Sese011001.PartyIdentification125Choice {
        + NmAndAdr  : ISO20022.Sese011001.NameAndAddress5
        + PrtryId  : ISO20022.Sese011001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Sese011001.PartyIdentification125Choice *-- ISO20022.Sese011001.NameAndAddress5
    ISO20022.Sese011001.PartyIdentification125Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.PartyIdentification132 {
        + LEI  : String
        + PrtryId  : ISO20022.Sese011001.GenericIdentification1
        + NmAndAdr  : ISO20022.Sese011001.NameAndAddress5
        + ClrSysMmbId  : ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice
        + AnyBIC  : String
    }
    ISO20022.Sese011001.PartyIdentification132 *-- ISO20022.Sese011001.GenericIdentification1
    ISO20022.Sese011001.PartyIdentification132 *-- ISO20022.Sese011001.NameAndAddress5
    ISO20022.Sese011001.PartyIdentification132 *-- ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice
    class ISO20022.Sese011001.PartyIdentification139 {
        + LEI  : String
        + Pty  : ISO20022.Sese011001.PartyIdentification125Choice
    }
    ISO20022.Sese011001.PartyIdentification139 *-- ISO20022.Sese011001.PartyIdentification125Choice
    class ISO20022.Sese011001.PaymentInstrument18 {
        + CshSttlmDtls  : ISO20022.Sese011001.PaymentInstrument25Choice
        + PmtDt  : DateTime
        + Amt  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + Ref  : String
    }
    ISO20022.Sese011001.PaymentInstrument18 *-- ISO20022.Sese011001.PaymentInstrument25Choice
    ISO20022.Sese011001.PaymentInstrument18 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Sese011001.PaymentInstrument25Choice {
        + ChqDtls  : ISO20022.Sese011001.Cheque12
        + CdtTrfDtls  : ISO20022.Sese011001.CreditTransfer9
    }
    ISO20022.Sese011001.PaymentInstrument25Choice *-- ISO20022.Sese011001.Cheque12
    ISO20022.Sese011001.PaymentInstrument25Choice *-- ISO20022.Sese011001.CreditTransfer9
    class ISO20022.Sese011001.PendingSettlementStatus3Choice {
        + NoSpcfdRsn  : String
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + XtndedRsn  : String
        + Rsn  : String
    }
    ISO20022.Sese011001.PendingSettlementStatus3Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.PendingSettlementStatusReason2Code {
        FVER = 
        NRCP = 
        ESCA = 
        XCNF = 
        TAPR = 
        SDUT = 
        WCPA = 
        OVER = 
        CYDV = 
        CYIN = 
        DRJC = 
        ADS2 = 
        ADS1 = 
        ADRQ = 
        LPRO = 
        STST = 
        AFST = 
        ASTA = 
        USUA = 
        WTRF = 
        AINV = 
        CINV = 
        IINV = 
        ACOP = 
        MINF = 
        SBLO = 
        PHSE = 
        PHCK = 
        LINK = 
        LACK = 
        IAAD = 
        DOCY = 
        DOCC = 
        CLAC = 
        CAIS = 
        BLOC = 
        AWSH = 
    }
    class ISO20022.Sese011001.PersonIdentificationType7Code {
        ITIN = 
        GTIN = 
        ATIN = 
    }
    class ISO20022.Sese011001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Sese011001.PostalAddress6 {
        + AdrLine  : global::System.Collections.Generic.List~String~
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + SubDept  : String
        + Dept  : String
        + AdrTp  : String
    }
    class ISO20022.Sese011001.PriceMethod1Code {
        HIST = 
        FORW = 
    }
    class ISO20022.Sese011001.PriceValue1 {
        + Amt  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Sese011001.PriceValue1 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Sese011001.References64Choice {
        + OthrRef  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalReference10~
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalReference10~
    }
    ISO20022.Sese011001.References64Choice *-- ISO20022.Sese011001.AdditionalReference10
    ISO20022.Sese011001.References64Choice *-- ISO20022.Sese011001.AdditionalReference10
    class ISO20022.Sese011001.RejectedReason45Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.RejectedReason45Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.RejectedStatusReason13Code {
        NCMP = 
        URSC = 
        UPAY = 
        DTRD = 
        NCRR = 
        IVAG = 
        PRCT = 
        DMON = 
        INTE = 
        IPAC = 
        ICAG = 
        DINV = 
        BMRV = 
        ILLI = 
        COSE = 
        BLTR = 
        NQTY = 
        NASS = 
        ACLO = 
        NCON = 
        OTHR = 
        ISAT = 
        DEPT = 
        ISTP = 
        DDAT = 
        DLVY = 
        PTNS = 
        SECU = 
        NSLA = 
        LEGL = 
        INUK = 
        SAFE = 
        INNA = 
        INPM = 
        CASH = 
        INAC = 
        INID = 
        FTAX = 
        DQUA = 
        IDNA = 
        DSEC = 
        TREF = 
        CYPA = 
        ICTN = 
        IAQD = 
        DOCC = 
        BLCA = 
    }
    class ISO20022.Sese011001.RejectionReason56 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Sese011001.RejectedReason45Choice
    }
    ISO20022.Sese011001.RejectionReason56 *-- ISO20022.Sese011001.RejectedReason45Choice
    class ISO20022.Sese011001.ReversedStatus2Choice {
        + NoSpcfdRsn  : String
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + Rsn  : String
    }
    ISO20022.Sese011001.ReversedStatus2Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.Role8Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.Role8Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.SecurityIdentification25Choice {
        + OthrPrtryId  : ISO20022.Sese011001.AlternateSecurityIdentification7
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
    ISO20022.Sese011001.SecurityIdentification25Choice *-- ISO20022.Sese011001.AlternateSecurityIdentification7
    class ISO20022.Sese011001.SubAccount5 {
        + Chrtc  : String
        + Nm  : String
        + Id  : String
    }
    class ISO20022.Sese011001.Tax35 {
        + TaxClctnDtls  : ISO20022.Sese011001.TaxCalculationInformation10
        + RcptId  : ISO20022.Sese011001.PartyIdentification139
        + Ctry  : String
        + ApldRate  : Decimal
        + ApldAmt  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + Tp  : ISO20022.Sese011001.TaxType3Choice
    }
    ISO20022.Sese011001.Tax35 *-- ISO20022.Sese011001.TaxCalculationInformation10
    ISO20022.Sese011001.Tax35 *-- ISO20022.Sese011001.PartyIdentification139
    ISO20022.Sese011001.Tax35 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.Tax35 *-- ISO20022.Sese011001.TaxType3Choice
    class ISO20022.Sese011001.TaxBasis1Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.TaxBasis1Choice *-- ISO20022.Sese011001.GenericIdentification47
    class ISO20022.Sese011001.TaxCalculationInformation10 {
        + TaxblAmt  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + Bsis  : ISO20022.Sese011001.TaxBasis1Choice
    }
    ISO20022.Sese011001.TaxCalculationInformation10 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.TaxCalculationInformation10 *-- ISO20022.Sese011001.TaxBasis1Choice
    class ISO20022.Sese011001.TaxReference2 {
        + Ref  : String
        + Tp  : ISO20022.Sese011001.TaxReferenceType1Choice
    }
    ISO20022.Sese011001.TaxReference2 *-- ISO20022.Sese011001.TaxReferenceType1Choice
    class ISO20022.Sese011001.TaxReferenceType1Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Sese011001.TaxReferenceType1Choice *-- ISO20022.Sese011001.GenericIdentification36
    class ISO20022.Sese011001.TaxType17Code {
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
    class ISO20022.Sese011001.TaxType3Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.TaxType3Choice *-- ISO20022.Sese011001.GenericIdentification47
    class ISO20022.Sese011001.TaxableIncomePerShareCalculated2Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.TaxableIncomePerShareCalculated2Choice *-- ISO20022.Sese011001.GenericIdentification47
    class ISO20022.Sese011001.TaxableIncomePerShareCalculated2Code {
        UKWN = 
        TSIN = 
        TSIY = 
    }
    class ISO20022.Sese011001.TaxationBasis2Code {
        PERU = 
        FLAT = 
    }
    class ISO20022.Sese011001.TaxationBasis5Code {
        PERU = 
        NAVP = 
        NEAM = 
        GRAM = 
        FLAT = 
    }
    class ISO20022.Sese011001.TotalFeesAndTaxes41 {
        + IndvTax  : global::System.Collections.Generic.List~ISO20022.Sese011001.Tax35~
        + IndvFee  : global::System.Collections.Generic.List~ISO20022.Sese011001.Fee5~
        + ComrclAgrmtRef  : String
        + TtlTaxs  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + TtlFees  : ISO20022.Sese011001.ActiveCurrencyAndAmount
        + TtlOvrhdApld  : ISO20022.Sese011001.ActiveCurrencyAndAmount
    }
    ISO20022.Sese011001.TotalFeesAndTaxes41 *-- ISO20022.Sese011001.Tax35
    ISO20022.Sese011001.TotalFeesAndTaxes41 *-- ISO20022.Sese011001.Fee5
    ISO20022.Sese011001.TotalFeesAndTaxes41 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.TotalFeesAndTaxes41 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    ISO20022.Sese011001.TotalFeesAndTaxes41 *-- ISO20022.Sese011001.ActiveCurrencyAndAmount
    class ISO20022.Sese011001.TransferInstructionStatus5 {
        + Rsn  : String
        + Sts  : String
    }
    class ISO20022.Sese011001.TransferInstructionStatusReportV09 {
        # MsgId  : ISO20022.Sese011001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Sese011001.Extension1~
        + MktPrctcVrsn  : ISO20022.Sese011001.MarketPracticeVersion1
        + StsRpt  : ISO20022.Sese011001.TransferStatusAndReason8
        + Ref  : ISO20022.Sese011001.References64Choice
        + CtrPtyRef  : ISO20022.Sese011001.AdditionalReference10
    }
    ISO20022.Sese011001.TransferInstructionStatusReportV09 *-- ISO20022.Sese011001.MessageIdentification1
    ISO20022.Sese011001.TransferInstructionStatusReportV09 *-- ISO20022.Sese011001.Extension1
    ISO20022.Sese011001.TransferInstructionStatusReportV09 *-- ISO20022.Sese011001.MarketPracticeVersion1
    ISO20022.Sese011001.TransferInstructionStatusReportV09 *-- ISO20022.Sese011001.TransferStatusAndReason8
    ISO20022.Sese011001.TransferInstructionStatusReportV09 *-- ISO20022.Sese011001.References64Choice
    ISO20022.Sese011001.TransferInstructionStatusReportV09 *-- ISO20022.Sese011001.AdditionalReference10
    class ISO20022.Sese011001.TransferStatus5Choice {
        + CxlPdg  : ISO20022.Sese011001.CancellationPendingStatus7Choice
        + Rvsd  : ISO20022.Sese011001.ReversedStatus2Choice
        + Canc  : ISO20022.Sese011001.CancelledStatus13Choice
        + FaildSttlm  : ISO20022.Sese011001.FailedSettlementStatus2Choice
        + Rjctd  : global::System.Collections.Generic.List~ISO20022.Sese011001.RejectionReason56~
        + InRpr  : ISO20022.Sese011001.InRepairStatus4Choice
        + Umtchd  : ISO20022.Sese011001.TransferUnmatchedStatus4Choice
        + PdgSttlm  : ISO20022.Sese011001.PendingSettlementStatus3Choice
        + Sts  : ISO20022.Sese011001.TransferInstructionStatus5
    }
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.CancellationPendingStatus7Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.ReversedStatus2Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.CancelledStatus13Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.FailedSettlementStatus2Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.RejectionReason56
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.InRepairStatus4Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.TransferUnmatchedStatus4Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.PendingSettlementStatus3Choice
    ISO20022.Sese011001.TransferStatus5Choice *-- ISO20022.Sese011001.TransferInstructionStatus5
    class ISO20022.Sese011001.TransferStatus6Code {
        SETT = 
        STNP = 
        RECE = 
        MACH = 
        DELY = 
        COMP = 
        COSE = 
        PACK = 
    }
    class ISO20022.Sese011001.TransferStatusAndReason8 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.AdditionalInformation15~
        + StsRcpt  : ISO20022.Sese011001.PartyIdentification139
        + StsIssr  : ISO20022.Sese011001.PartyIdentification139
        + StsInitr  : ISO20022.Sese011001.PartyIdentification139
        + QryRspn  : global::System.Collections.Generic.List~String~
        + OthrDrwdwnInf  : ISO20022.Sese011001.Drawdown3
        + DrwdwnTrch  : global::System.Collections.Generic.List~ISO20022.Sese011001.Drawdown2~
        + BnftCrstllstnEvt  : global::System.Collections.Generic.List~ISO20022.Sese011001.BenefitCrystallisationEvent2~
        + PmtDtls  : global::System.Collections.Generic.List~ISO20022.Sese011001.PaymentInstrument18~
        + TtlTrfVal  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + Convs  : ISO20022.Sese011001.Conversion2
        + UnitsDtls  : global::System.Collections.Generic.List~ISO20022.Sese011001.Unit11~
        + AvrgPric  : ISO20022.Sese011001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + TtlUnitsNb  : Decimal
        + CshSttlmDt  : DateTime
        + SndOutDt  : DateTime
        + SttlmDt  : DateTime
        + TradDt  : DateTime
        + IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Sese011001.Intermediary48~
        + InvstmtAcctDtls  : ISO20022.Sese011001.Account33
        + Instrm  : ISO20022.Sese011001.FinancialInstrument63Choice
        + TrfSts  : ISO20022.Sese011001.TransferStatus5Choice
        + TrfEvtTp  : global::System.Collections.Generic.List~ISO20022.Sese011001.TransferStatusType3Choice~
        + CxlRef  : String
        + ClntRef  : ISO20022.Sese011001.AdditionalReference10
        + TrfRef  : String
        + MstrRef  : String
    }
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.AdditionalInformation15
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.PartyIdentification139
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.PartyIdentification139
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.PartyIdentification139
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.Drawdown3
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.Drawdown2
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.BenefitCrystallisationEvent2
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.PaymentInstrument18
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.Conversion2
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.Unit11
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.Intermediary48
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.Account33
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.FinancialInstrument63Choice
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.TransferStatus5Choice
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.TransferStatusType3Choice
    ISO20022.Sese011001.TransferStatusAndReason8 *-- ISO20022.Sese011001.AdditionalReference10
    class ISO20022.Sese011001.TransferStatusType2Code {
        CONV = 
        S001 = 
        S005 = 
        STAT = 
        INFO = 
        S012 = 
        PAYA = 
        DRAW = 
        SETT = 
        BCEV = 
        S019 = 
    }
    class ISO20022.Sese011001.TransferStatusType3Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Sese011001.TransferStatusType3Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.TransferUnmatchedReason3Code {
        SAFE = 
        ICUS = 
        DQUA = 
        DDAT = 
        DEPT = 
        PODU = 
        PHYS = 
        DSEC = 
        DELN = 
        CPCA = 
        CMIS = 
    }
    class ISO20022.Sese011001.TransferUnmatchedStatus4Choice {
        + DataSrcSchme  : ISO20022.Sese011001.GenericIdentification1
        + XtndedRsn  : String
        + Rsn  : String
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese011001.TransferUnmatchedStatus4Choice *-- ISO20022.Sese011001.GenericIdentification1
    class ISO20022.Sese011001.TypeOfPrice10Code {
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
    class ISO20022.Sese011001.TypeOfPrice46Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.TypeOfPrice46Choice *-- ISO20022.Sese011001.GenericIdentification47
    class ISO20022.Sese011001.UKTaxGroupUnit1Code {
        GRP2 = 
        GRP1 = 
    }
    class ISO20022.Sese011001.Unit11 {
        + OthrAmt  : global::System.Collections.Generic.List~ISO20022.Sese011001.OtherAmount1~
        + TxOvrhd  : ISO20022.Sese011001.TotalFeesAndTaxes41
        + PricDtls  : ISO20022.Sese011001.UnitPrice23
        + Ref  : String
        + Grp1Or2Units  : String
        + CertNb  : global::System.Collections.Generic.List~String~
        + AcqstnDt  : DateTime
        + OrdrDt  : DateTime
        + UnitsNb  : Decimal
    }
    ISO20022.Sese011001.Unit11 *-- ISO20022.Sese011001.OtherAmount1
    ISO20022.Sese011001.Unit11 *-- ISO20022.Sese011001.TotalFeesAndTaxes41
    ISO20022.Sese011001.Unit11 *-- ISO20022.Sese011001.UnitPrice23
    class ISO20022.Sese011001.Unit13 {
        + Ref  : String
        + Grp1Or2Units  : String
        + CertNb  : global::System.Collections.Generic.List~String~
        + AcqstnDt  : DateTime
        + OrdrDt  : DateTime
        + UnitsNb  : Decimal
    }
    class ISO20022.Sese011001.UnitPrice23 {
        + TaxblIncmPerShrClctd  : ISO20022.Sese011001.TaxableIncomePerShareCalculated2Choice
        + TaxblIncmPerShr  : ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
        + NbOfDaysAcrd  : Decimal
        + AcrdIntrstNAV  : ISO20022.Sese011001.ActiveOrHistoricCurrencyAndAmount
        + PricMtd  : String
        + Val  : ISO20022.Sese011001.PriceValue1
        + Tp  : ISO20022.Sese011001.TypeOfPrice46Choice
    }
    ISO20022.Sese011001.UnitPrice23 *-- ISO20022.Sese011001.TaxableIncomePerShareCalculated2Choice
    ISO20022.Sese011001.UnitPrice23 *-- ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Sese011001.UnitPrice23 *-- ISO20022.Sese011001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese011001.UnitPrice23 *-- ISO20022.Sese011001.PriceValue1
    ISO20022.Sese011001.UnitPrice23 *-- ISO20022.Sese011001.TypeOfPrice46Choice
    class ISO20022.Sese011001.WaivingInstruction1Code {
        WIUN = 
        WICA = 
    }
    class ISO20022.Sese011001.WaivingInstruction2Choice {
        + Prtry  : ISO20022.Sese011001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese011001.WaivingInstruction2Choice *-- ISO20022.Sese011001.GenericIdentification47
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

## Value ISO20022.Sese011001.Account33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubAcctDtls|ISO20022.Sese011001.SubAccount5||XmlElement()||
|+|Svcr|ISO20022.Sese011001.PartyIdentification132||XmlElement()||
|+|Tp|ISO20022.Sese011001.GenericIdentification30||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|AcctDsgnt|String||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|OwnrId|ISO20022.Sese011001.PartyIdentification132||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubAcctDtls),validElement(Svcr),validElement(Tp),validElement(OwnrId))|

---

## Value ISO20022.Sese011001.Account34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnAdr|ISO20022.Sese011001.PostalAddress1||XmlElement()||
|+|AcctSvcr|ISO20022.Sese011001.PartyIdentification132||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|AcctDsgnt|String||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RegnAdr),validElement(AcctSvcr))|

---

## Value ISO20022.Sese011001.AccountIdentificationAndName6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Sese011001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""))|

---

## Value ISO20022.Sese011001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese011001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese011001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese011001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese011001.AdditionalInformation15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InfVal|String||XmlElement()||
|+|InfTp|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InfTp))|

---

## Value ISO20022.Sese011001.AdditionalReference10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Sese011001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Sese011001.AlternateSecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Sese011001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Value ISO20022.Sese011001.ApplicableRules1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.ApplicableRules1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YPRE|Int32||XmlEnum("""YPRE""")||
||NPRE|Int32||XmlEnum("""NPRE""")||

---

## Value ISO20022.Sese011001.BeneficiaryDrawdown1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|DthUdrLmt|String||XmlElement()||
|+|BnfcryTp|ISO20022.Sese011001.BeneficiaryType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(BnfcryTp))|

---

## Value ISO20022.Sese011001.BeneficiaryType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.BeneficiaryType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUCC|Int32||XmlEnum("""SUCC""")||
||NOMI|Int32||XmlEnum("""NOMI""")||
||DEPE|Int32||XmlEnum("""DEPE""")||

---

## Value ISO20022.Sese011001.BenefitCrystallisationEvent2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|LftmAllwncPrtcn|String||XmlElement()||
|+|PctgOfAllwnc|Decimal||XmlElement()||
|+|CrstllstnAmt|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|EvtDt|DateTime||XmlElement()||
|+|EvtTpNm|String||XmlElement()||
|+|EvtTpNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(CrstllstnAmt))|

---

## Value ISO20022.Sese011001.BranchData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Sese011001.PostalAddress6||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr))|

---

## Value ISO20022.Sese011001.CancellationPendingStatus7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|Rsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(NoSpcfdRsn,DataSrcSchme,Rsn))|

---

## Value ISO20022.Sese011001.CancelledStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|XtndedRsn|String||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(DataSrcSchme,XtndedRsn,Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese011001.CancelledStatusReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CNIN|Int32||XmlEnum("""CNIN""")||
||CNCL|Int32||XmlEnum("""CNCL""")||
||CNTA|Int32||XmlEnum("""CNTA""")||

---

## Value ISO20022.Sese011001.Capped1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|IncmLmtNxtPrd|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|IncmCurPrd|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|IncmLmtCurPrd|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|StartDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(IncmLmtNxtPrd),validElement(IncmCurPrd),validElement(IncmLmtCurPrd))|

---

## Value ISO20022.Sese011001.CashAsset3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese011001.AdditionalInformation15||XmlElement()||
|+|TrfCcy|String||XmlElement()||
|+|HldgCcy|String||XmlElement()||
|+|CshAsstTp|ISO20022.Sese011001.CashAssetType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""TrfCcy""",TrfCcy,"""[A-Z]{3,3}"""),validPattern("""HldgCcy""",HldgCcy,"""[A-Z]{3,3}"""),validElement(CshAsstTp))|

---

## Value ISO20022.Sese011001.CashAssetType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.CashAssetType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CSH1|Int32||XmlEnum("""CSH1""")||
||CSH2|Int32||XmlEnum("""CSH2""")||

---

## Value ISO20022.Sese011001.ChargeBasis2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese011001.ChargeOrCommissionDiscount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bsis|ISO20022.Sese011001.WaivingInstruction2Choice||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|Amt|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Bsis),validElement(Amt))|

---

## Value ISO20022.Sese011001.ChargeType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese011001.Cheque12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DrwrId|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|DrweeId|ISO20022.Sese011001.FinancialInstitutionIdentification17||XmlElement()||
|+|PyeeId|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DrwrId),validElement(DrweeId),validElement(PyeeId))|

---

## Value ISO20022.Sese011001.ClassificationType32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6}"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Value ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClrCdId|String||XmlElement()||
|+|PLKNR|String||XmlElement()||
|+|GRHEBIC|String||XmlElement()||
|+|INIFSC|String||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PLKNR""",PLKNR,"""PL[0-9]{8,8}"""),validPattern("""GRHEBIC""",GRHEBIC,"""GR[0-9]{7,7}"""),validPattern("""INIFSC""",INIFSC,"""IN[a-zA-Z0-9]{11,11}"""),validPattern("""AUBSBs""",AUBSBs,"""AU[0-9]{6,6}"""),validPattern("""AUBSBx""",AUBSBx,"""AU[0-9]{6,6}"""),validPattern("""HKNCC""",HKNCC,"""HK[0-9]{3,3}"""),validPattern("""ZANCC""",ZANCC,"""ZA[0-9]{6,6}"""),validPattern("""ESNCC""",ESNCC,"""ES[0-9]{8,9}"""),validPattern("""DEBLZ""",DEBLZ,"""BL[0-9]{8,8}"""),validPattern("""CHSIC""",CHSIC,"""SW[0-9]{6,6}"""),validPattern("""CACPA""",CACPA,"""CA[0-9]{9,9}"""),validPattern("""ATBLZ""",ATBLZ,"""AT[0-9]{5,5}"""),validPattern("""ITNCC""",ITNCC,"""IT[0-9]{10,10}"""),validPattern("""RUCB""",RUCB,"""RU[0-9]{9,9}"""),validPattern("""PTNCC""",PTNCC,"""PT[0-9]{8,8}"""),validPattern("""USFW""",USFW,"""FW[0-9]{9,9}"""),validPattern("""CHBC""",CHBC,"""SW[0-9]{3,5}"""),validPattern("""USCH""",USCH,"""CP[0-9]{4,4}"""),validPattern("""GBSC""",GBSC,"""SC[0-9]{6,6}"""),validPattern("""IENSC""",IENSC,"""IE[0-9]{6,6}"""),validPattern("""NZNCC""",NZNCC,"""NZ[0-9]{6,6}"""),validPattern("""USCHU""",USCHU,"""CH[0-9]{6,6}"""),validChoice(OthrClrCdId,PLKNR,GRHEBIC,INIFSC,AUBSBs,AUBSBx,HKNCC,ZANCC,ESNCC,DEBLZ,CHSIC,CACPA,ATBLZ,ITNCC,RUCB,PTNCC,USFW,CHBC,USCH,GBSC,IENSC,NZNCC,USCHU))|

---

## Value ISO20022.Sese011001.ClearingSystemMemberIdentification4Choice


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

## Value ISO20022.Sese011001.ContactIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EmailAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|MobNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""MobNb""",MobNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""))|

---

## Value ISO20022.Sese011001.Conversion2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|UnitsDtls|global::System.Collections.Generic.List<ISO20022.Sese011001.Unit13>||XmlElement()||
|+|TtlUnitsNb|Decimal||XmlElement()||
|+|SrcScty|ISO20022.Sese011001.FinancialInstrumentIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""UnitsDtls""",UnitsDtls),validElement(UnitsDtls),validElement(SrcScty))|

---

## Value ISO20022.Sese011001.CreditTransfer9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtrAcct|ISO20022.Sese011001.AccountIdentificationAndName6||XmlElement()||
|+|Cdtr|ISO20022.Sese011001.PartyIdentification132||XmlElement()||
|+|CdtrAgtAcct|ISO20022.Sese011001.AccountIdentificationAndName6||XmlElement()||
|+|CdtrAgt|ISO20022.Sese011001.FinancialInstitutionIdentification16||XmlElement()||
|+|IntrmyAgt2Acct|ISO20022.Sese011001.AccountIdentificationAndName6||XmlElement()||
|+|IntrmyAgt2|ISO20022.Sese011001.FinancialInstitutionIdentification16||XmlElement()||
|+|IntrmyAgt1Acct|ISO20022.Sese011001.AccountIdentificationAndName6||XmlElement()||
|+|IntrmyAgt1|ISO20022.Sese011001.FinancialInstitutionIdentification16||XmlElement()||
|+|DbtrAgtAcct|ISO20022.Sese011001.AccountIdentificationAndName6||XmlElement()||
|+|DbtrAgt|ISO20022.Sese011001.FinancialInstitutionIdentification16||XmlElement()||
|+|DbtrAcct|ISO20022.Sese011001.AccountIdentificationAndName6||XmlElement()||
|+|Dbtr|ISO20022.Sese011001.PartyIdentification132||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAcct),validElement(Cdtr),validElement(CdtrAgtAcct),validElement(CdtrAgt),validElement(IntrmyAgt2Acct),validElement(IntrmyAgt2),validElement(IntrmyAgt1Acct),validElement(IntrmyAgt1),validElement(DbtrAgtAcct),validElement(DbtrAgt),validElement(DbtrAcct),validElement(Dbtr))|

---

## Value ISO20022.Sese011001.DateFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|YrMnthDay|DateTime||XmlElement()||
|+|YrMnth|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(YrMnthDay,YrMnth))|

---

## Type ISO20022.Sese011001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrfInstrStsRpt|ISO20022.Sese011001.TransferInstructionStatusReportV09||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrfInstrStsRpt))|

---

## Value ISO20022.Sese011001.Drawdown2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|FlxblDrwdwnTrggrdDt|DateTime||XmlElement()||
|+|CapdLmts|ISO20022.Sese011001.Capped1||XmlElement()||
|+|BnfcryDtls|ISO20022.Sese011001.BeneficiaryDrawdown1||XmlElement()||
|+|RcptOfDrwdwnInd|String||XmlElement()||
|+|LftmAllwnc|Decimal||XmlElement()||
|+|MltplPnsnCmcmntLumpSums|String||XmlElement()||
|+|PnsnCmcmntLumpSumDt|DateTime||XmlElement()||
|+|PnsnCmcmntLumpSumRmng|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AddtlFndsDsgntd|String||XmlElement()||
|+|TtlAmtNetDrwdwn|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|PctgOfTtlTrfVal|Decimal||XmlElement()||
|+|InvstrTaxRef|ISO20022.Sese011001.TaxReference2||XmlElement()||
|+|AplblRules|ISO20022.Sese011001.ApplicableRules1Choice||XmlElement()||
|+|TrchTp|ISO20022.Sese011001.DrawdownType2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(CapdLmts),validElement(BnfcryDtls),validElement(PnsnCmcmntLumpSumRmng),validElement(TtlAmtNetDrwdwn),validElement(InvstrTaxRef),validElement(AplblRules),validElement(TrchTp))|

---

## Value ISO20022.Sese011001.Drawdown3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|MplymntDtls|ISO20022.Sese011001.EmploymentDetails1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(MplymntDtls))|

---

## Value ISO20022.Sese011001.DrawdownType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.DrawdownType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLEX|Int32||XmlEnum("""FLEX""")||
||CAPP|Int32||XmlEnum("""CAPP""")||
||BOTH|Int32||XmlEnum("""BOTH""")||

---

## Value ISO20022.Sese011001.EmploymentDetails1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|EndDt|ISO20022.Sese011001.DateFormat42Choice||XmlElement()||
|+|StartDt|ISO20022.Sese011001.DateFormat42Choice||XmlElement()||
|+|PrvsTax|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|PrvsPay|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|CmltvTaxInd|String||XmlElement()||
|+|OthrTaxCdInd|String||XmlElement()||
|+|TaxCd|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(EndDt),validElement(StartDt),validElement(PrvsTax),validElement(PrvsPay),validElement(TaxCd))|

---

## Value ISO20022.Sese011001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.FailedSettlementStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|Rsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(NoSpcfdRsn,DataSrcSchme,Rsn))|

---

## Value ISO20022.Sese011001.Fee5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InftvInd|String||XmlElement()||
|+|RcptId|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|NonStdSLARef|String||XmlElement()||
|+|ApldRate|Decimal||XmlElement()||
|+|ApldAmt|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|DscntDtls|ISO20022.Sese011001.ChargeOrCommissionDiscount1||XmlElement()||
|+|StdRate|Decimal||XmlElement()||
|+|StdAmt|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|Bsis|ISO20022.Sese011001.ChargeBasis2Choice||XmlElement()||
|+|Tp|ISO20022.Sese011001.ChargeType5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcptId),validElement(ApldAmt),validElement(DscntDtls),validElement(StdAmt),validElement(Bsis),validElement(Tp))|

---

## Value ISO20022.Sese011001.FinancialInstitutionIdentification10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|String||XmlElement()||
|+|ClrSysMmbId|ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice||XmlElement()||
|+|BICFI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese011001.NameAndAddress5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validElement(NmAndAdr),validChoice(PrtryId,ClrSysMmbId,BICFI,NmAndAdr))|

---

## Value ISO20022.Sese011001.FinancialInstitutionIdentification16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BrnchId|ISO20022.Sese011001.BranchData2||XmlElement()||
|+|PrtryId|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese011001.NameAndAddress5||XmlElement()||
|+|ClrSysMmbId|ISO20022.Sese011001.ClearingSystemMemberIdentification4Choice||XmlElement()||
|+|BICFI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(NmAndAdr),validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese011001.FinancialInstitutionIdentification17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Sese011001.FinancialInstitutionIdentification10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Sese011001.FinancialInstrument63Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrAsst|ISO20022.Sese011001.OtherAsset2||XmlElement()||
|+|CshAsst|ISO20022.Sese011001.CashAsset3||XmlElement()||
|+|Scty|ISO20022.Sese011001.FinancialInstrumentIdentification2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrAsst),validElement(CshAsst),validElement(Scty),validChoice(OthrAsst,CshAsst,Scty))|

---

## Value ISO20022.Sese011001.FinancialInstrumentIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Sese011001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Sese011001.FinancialInstrumentIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClssfctnTp|ISO20022.Sese011001.ClassificationType32Choice||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Sese011001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClssfctnTp),validElement(Id))|

---

## Value ISO20022.Sese011001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Sese011001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Sese011001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese011001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese011001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2}"""),validChoice(Prtry,Dmst))|

---

## Value ISO20022.Sese011001.InRepairStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|Rsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(NoSpcfdRsn,DataSrcSchme,Rsn))|

---

## Value ISO20022.Sese011001.Intermediary48


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtctPrsn|ISO20022.Sese011001.ContactIdentification2||XmlElement()||
|+|Role|ISO20022.Sese011001.Role8Choice||XmlElement()||
|+|Acct|ISO20022.Sese011001.Account34||XmlElement()||
|+|Id|ISO20022.Sese011001.PartyIdentification132||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctPrsn),validElement(Role),validElement(Acct),validElement(Id))|

---

## Enum ISO20022.Sese011001.InvestmentFundFee1Code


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

## Enum ISO20022.Sese011001.InvestmentFundRole8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DATP|Int32||XmlEnum("""DATP""")||
||CONC|Int32||XmlEnum("""CONC""")||
||CACO|Int32||XmlEnum("""CACO""")||
||REGI|Int32||XmlEnum("""REGI""")||
||UCL2|Int32||XmlEnum("""UCL2""")||
||UCL1|Int32||XmlEnum("""UCL1""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||TRAG|Int32||XmlEnum("""TRAG""")||
||INVS|Int32||XmlEnum("""INVS""")||
||INVE|Int32||XmlEnum("""INVE""")||
||INTR|Int32||XmlEnum("""INTR""")||
||FMCO|Int32||XmlEnum("""FMCO""")||
||DIST|Int32||XmlEnum("""DIST""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Value ISO20022.Sese011001.MarketPracticeVersion1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|String||XmlElement()||
|+|Dt|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Sese011001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Sese011001.NamePrefix1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MADM|Int32||XmlEnum("""MADM""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Enum ISO20022.Sese011001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Sese011001.OtherAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Sese011001.OtherAmountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Tp))|

---

## Value ISO20022.Sese011001.OtherAmountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryCd|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryCd),validChoice(PrtryCd,Cd))|

---

## Enum ISO20022.Sese011001.OtherAmountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SINT|Int32||XmlEnum("""SINT""")||
||PINT|Int32||XmlEnum("""PINT""")||

---

## Value ISO20022.Sese011001.OtherAsset2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|OthrAsstTp|ISO20022.Sese011001.OtherAsset2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validListMax("""OthrId""",OthrId,5),validElement(OthrAsstTp))|

---

## Value ISO20022.Sese011001.OtherAsset2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.OtherAsset2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TIPP|Int32||XmlEnum("""TIPP""")||
||PROP|Int32||XmlEnum("""PROP""")||
||MOVE|Int32||XmlEnum("""MOVE""")||
||EXIA|Int32||XmlEnum("""EXIA""")||
||DIMA|Int32||XmlEnum("""DIMA""")||

---

## Value ISO20022.Sese011001.PartyIdentification125Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Sese011001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese011001.PartyIdentification132


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|PrtryId|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|NmAndAdr|ISO20022.Sese011001.NameAndAddress5||XmlElement()||
|+|ClrSysMmbId|ISO20022.Sese011001.ClearingSystemMemberIdentification2Choice||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(PrtryId),validElement(NmAndAdr),validElement(ClrSysMmbId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese011001.PartyIdentification139


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Sese011001.PartyIdentification125Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Sese011001.PaymentInstrument18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CshSttlmDtls|ISO20022.Sese011001.PaymentInstrument25Choice||XmlElement()||
|+|PmtDt|DateTime||XmlElement()||
|+|Amt|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshSttlmDtls),validElement(Amt))|

---

## Value ISO20022.Sese011001.PaymentInstrument25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChqDtls|ISO20022.Sese011001.Cheque12||XmlElement()||
|+|CdtTrfDtls|ISO20022.Sese011001.CreditTransfer9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ChqDtls),validElement(CdtTrfDtls),validChoice(ChqDtls,CdtTrfDtls))|

---

## Value ISO20022.Sese011001.PendingSettlementStatus3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|XtndedRsn|String||XmlElement()||
|+|Rsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(NoSpcfdRsn,DataSrcSchme,XtndedRsn,Rsn))|

---

## Enum ISO20022.Sese011001.PendingSettlementStatusReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FVER|Int32||XmlEnum("""FVER""")||
||NRCP|Int32||XmlEnum("""NRCP""")||
||ESCA|Int32||XmlEnum("""ESCA""")||
||XCNF|Int32||XmlEnum("""XCNF""")||
||TAPR|Int32||XmlEnum("""TAPR""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||WCPA|Int32||XmlEnum("""WCPA""")||
||OVER|Int32||XmlEnum("""OVER""")||
||CYDV|Int32||XmlEnum("""CYDV""")||
||CYIN|Int32||XmlEnum("""CYIN""")||
||DRJC|Int32||XmlEnum("""DRJC""")||
||ADS2|Int32||XmlEnum("""ADS2""")||
||ADS1|Int32||XmlEnum("""ADS1""")||
||ADRQ|Int32||XmlEnum("""ADRQ""")||
||LPRO|Int32||XmlEnum("""LPRO""")||
||STST|Int32||XmlEnum("""STST""")||
||AFST|Int32||XmlEnum("""AFST""")||
||ASTA|Int32||XmlEnum("""ASTA""")||
||USUA|Int32||XmlEnum("""USUA""")||
||WTRF|Int32||XmlEnum("""WTRF""")||
||AINV|Int32||XmlEnum("""AINV""")||
||CINV|Int32||XmlEnum("""CINV""")||
||IINV|Int32||XmlEnum("""IINV""")||
||ACOP|Int32||XmlEnum("""ACOP""")||
||MINF|Int32||XmlEnum("""MINF""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||LINK|Int32||XmlEnum("""LINK""")||
||LACK|Int32||XmlEnum("""LACK""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||AWSH|Int32||XmlEnum("""AWSH""")||

---

## Enum ISO20022.Sese011001.PersonIdentificationType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ITIN|Int32||XmlEnum("""ITIN""")||
||GTIN|Int32||XmlEnum("""GTIN""")||
||ATIN|Int32||XmlEnum("""ATIN""")||

---

## Value ISO20022.Sese011001.PostalAddress1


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

## Value ISO20022.Sese011001.PostalAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|SubDept|String||XmlElement()||
|+|Dept|String||XmlElement()||
|+|AdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AdrLine""",AdrLine,7),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""))|

---

## Enum ISO20022.Sese011001.PriceMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HIST|Int32||XmlEnum("""HIST""")||
||FORW|Int32||XmlEnum("""FORW""")||

---

## Value ISO20022.Sese011001.PriceValue1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Sese011001.References64Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrRef|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalReference10>||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalReference10>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""OthrRef""",OthrRef),validList("""OthrRef""",OthrRef),validListMax("""OthrRef""",OthrRef,2),validElement(OthrRef),validRequired("""RltdRef""",RltdRef),validList("""RltdRef""",RltdRef),validListMax("""RltdRef""",RltdRef,2),validElement(RltdRef),validChoice(OthrRef,RltdRef))|

---

## Value ISO20022.Sese011001.RejectedReason45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.RejectedStatusReason13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NCMP|Int32||XmlEnum("""NCMP""")||
||URSC|Int32||XmlEnum("""URSC""")||
||UPAY|Int32||XmlEnum("""UPAY""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||IVAG|Int32||XmlEnum("""IVAG""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||DMON|Int32||XmlEnum("""DMON""")||
||INTE|Int32||XmlEnum("""INTE""")||
||IPAC|Int32||XmlEnum("""IPAC""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||DINV|Int32||XmlEnum("""DINV""")||
||BMRV|Int32||XmlEnum("""BMRV""")||
||ILLI|Int32||XmlEnum("""ILLI""")||
||COSE|Int32||XmlEnum("""COSE""")||
||BLTR|Int32||XmlEnum("""BLTR""")||
||NQTY|Int32||XmlEnum("""NQTY""")||
||NASS|Int32||XmlEnum("""NASS""")||
||ACLO|Int32||XmlEnum("""ACLO""")||
||NCON|Int32||XmlEnum("""NCON""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ISAT|Int32||XmlEnum("""ISAT""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ISTP|Int32||XmlEnum("""ISTP""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DLVY|Int32||XmlEnum("""DLVY""")||
||PTNS|Int32||XmlEnum("""PTNS""")||
||SECU|Int32||XmlEnum("""SECU""")||
||NSLA|Int32||XmlEnum("""NSLA""")||
||LEGL|Int32||XmlEnum("""LEGL""")||
||INUK|Int32||XmlEnum("""INUK""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||INNA|Int32||XmlEnum("""INNA""")||
||INPM|Int32||XmlEnum("""INPM""")||
||CASH|Int32||XmlEnum("""CASH""")||
||INAC|Int32||XmlEnum("""INAC""")||
||INID|Int32||XmlEnum("""INID""")||
||FTAX|Int32||XmlEnum("""FTAX""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||IDNA|Int32||XmlEnum("""IDNA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||TREF|Int32||XmlEnum("""TREF""")||
||CYPA|Int32||XmlEnum("""CYPA""")||
||ICTN|Int32||XmlEnum("""ICTN""")||
||IAQD|Int32||XmlEnum("""IAQD""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||BLCA|Int32||XmlEnum("""BLCA""")||

---

## Value ISO20022.Sese011001.RejectionReason56


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Sese011001.RejectedReason45Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Sese011001.ReversedStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|Rsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(NoSpcfdRsn,DataSrcSchme,Rsn))|

---

## Value ISO20022.Sese011001.Role8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese011001.SecurityIdentification25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPrtryId|ISO20022.Sese011001.AlternateSecurityIdentification7||XmlElement()||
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

## Value ISO20022.Sese011001.SubAccount5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Chrtc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.Tax35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxClctnDtls|ISO20022.Sese011001.TaxCalculationInformation10||XmlElement()||
|+|RcptId|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|ApldRate|Decimal||XmlElement()||
|+|ApldAmt|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Sese011001.TaxType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxClctnDtls),validElement(RcptId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(ApldAmt),validElement(Tp))|

---

## Value ISO20022.Sese011001.TaxBasis1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese011001.TaxCalculationInformation10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxblAmt|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|Bsis|ISO20022.Sese011001.TaxBasis1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxblAmt),validElement(Bsis))|

---

## Value ISO20022.Sese011001.TaxReference2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|Tp|ISO20022.Sese011001.TaxReferenceType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Sese011001.TaxReferenceType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.TaxType17Code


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

## Value ISO20022.Sese011001.TaxType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese011001.TaxableIncomePerShareCalculated2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.TaxableIncomePerShareCalculated2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||TSIN|Int32||XmlEnum("""TSIN""")||
||TSIY|Int32||XmlEnum("""TSIY""")||

---

## Enum ISO20022.Sese011001.TaxationBasis2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERU|Int32||XmlEnum("""PERU""")||
||FLAT|Int32||XmlEnum("""FLAT""")||

---

## Enum ISO20022.Sese011001.TaxationBasis5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERU|Int32||XmlEnum("""PERU""")||
||NAVP|Int32||XmlEnum("""NAVP""")||
||NEAM|Int32||XmlEnum("""NEAM""")||
||GRAM|Int32||XmlEnum("""GRAM""")||
||FLAT|Int32||XmlEnum("""FLAT""")||

---

## Value ISO20022.Sese011001.TotalFeesAndTaxes41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndvTax|global::System.Collections.Generic.List<ISO20022.Sese011001.Tax35>||XmlElement()||
|+|IndvFee|global::System.Collections.Generic.List<ISO20022.Sese011001.Fee5>||XmlElement()||
|+|ComrclAgrmtRef|String||XmlElement()||
|+|TtlTaxs|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|TtlFees|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
|+|TtlOvrhdApld|ISO20022.Sese011001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""IndvTax""",IndvTax),validElement(IndvTax),validList("""IndvFee""",IndvFee),validElement(IndvFee),validElement(TtlTaxs),validElement(TtlFees),validElement(TtlOvrhdApld))|

---

## Value ISO20022.Sese011001.TransferInstructionStatus5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|String||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Sese011001.TransferInstructionStatusReportV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Sese011001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Sese011001.Extension1>||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Sese011001.MarketPracticeVersion1||XmlElement()||
|+|StsRpt|ISO20022.Sese011001.TransferStatusAndReason8||XmlElement()||
|+|Ref|ISO20022.Sese011001.References64Choice||XmlElement()||
|+|CtrPtyRef|ISO20022.Sese011001.AdditionalReference10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validElement(StsRpt),validElement(Ref),validElement(CtrPtyRef),validElement(MsgId))|

---

## Value ISO20022.Sese011001.TransferStatus5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlPdg|ISO20022.Sese011001.CancellationPendingStatus7Choice||XmlElement()||
|+|Rvsd|ISO20022.Sese011001.ReversedStatus2Choice||XmlElement()||
|+|Canc|ISO20022.Sese011001.CancelledStatus13Choice||XmlElement()||
|+|FaildSttlm|ISO20022.Sese011001.FailedSettlementStatus2Choice||XmlElement()||
|+|Rjctd|global::System.Collections.Generic.List<ISO20022.Sese011001.RejectionReason56>||XmlElement()||
|+|InRpr|ISO20022.Sese011001.InRepairStatus4Choice||XmlElement()||
|+|Umtchd|ISO20022.Sese011001.TransferUnmatchedStatus4Choice||XmlElement()||
|+|PdgSttlm|ISO20022.Sese011001.PendingSettlementStatus3Choice||XmlElement()||
|+|Sts|ISO20022.Sese011001.TransferInstructionStatus5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlPdg),validElement(Rvsd),validElement(Canc),validElement(FaildSttlm),validRequired("""Rjctd""",Rjctd),validList("""Rjctd""",Rjctd),validListMax("""Rjctd""",Rjctd,10),validElement(Rjctd),validElement(InRpr),validElement(Umtchd),validElement(PdgSttlm),validElement(Sts),validChoice(CxlPdg,Rvsd,Canc,FaildSttlm,Rjctd,InRpr,Umtchd,PdgSttlm,Sts))|

---

## Enum ISO20022.Sese011001.TransferStatus6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SETT|Int32||XmlEnum("""SETT""")||
||STNP|Int32||XmlEnum("""STNP""")||
||RECE|Int32||XmlEnum("""RECE""")||
||MACH|Int32||XmlEnum("""MACH""")||
||DELY|Int32||XmlEnum("""DELY""")||
||COMP|Int32||XmlEnum("""COMP""")||
||COSE|Int32||XmlEnum("""COSE""")||
||PACK|Int32||XmlEnum("""PACK""")||

---

## Value ISO20022.Sese011001.TransferStatusAndReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese011001.AdditionalInformation15>||XmlElement()||
|+|StsRcpt|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|StsIssr|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|StsInitr|ISO20022.Sese011001.PartyIdentification139||XmlElement()||
|+|QryRspn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OthrDrwdwnInf|ISO20022.Sese011001.Drawdown3||XmlElement()||
|+|DrwdwnTrch|global::System.Collections.Generic.List<ISO20022.Sese011001.Drawdown2>||XmlElement()||
|+|BnftCrstllstnEvt|global::System.Collections.Generic.List<ISO20022.Sese011001.BenefitCrystallisationEvent2>||XmlElement()||
|+|PmtDtls|global::System.Collections.Generic.List<ISO20022.Sese011001.PaymentInstrument18>||XmlElement()||
|+|TtlTrfVal|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Convs|ISO20022.Sese011001.Conversion2||XmlElement()||
|+|UnitsDtls|global::System.Collections.Generic.List<ISO20022.Sese011001.Unit11>||XmlElement()||
|+|AvrgPric|ISO20022.Sese011001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|TtlUnitsNb|Decimal||XmlElement()||
|+|CshSttlmDt|DateTime||XmlElement()||
|+|SndOutDt|DateTime||XmlElement()||
|+|SttlmDt|DateTime||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
|+|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Sese011001.Intermediary48>||XmlElement()||
|+|InvstmtAcctDtls|ISO20022.Sese011001.Account33||XmlElement()||
|+|Instrm|ISO20022.Sese011001.FinancialInstrument63Choice||XmlElement()||
|+|TrfSts|ISO20022.Sese011001.TransferStatus5Choice||XmlElement()||
|+|TrfEvtTp|global::System.Collections.Generic.List<ISO20022.Sese011001.TransferStatusType3Choice>||XmlElement()||
|+|CxlRef|String||XmlElement()||
|+|ClntRef|ISO20022.Sese011001.AdditionalReference10||XmlElement()||
|+|TrfRef|String||XmlElement()||
|+|MstrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(StsRcpt),validElement(StsIssr),validElement(StsInitr),validElement(OthrDrwdwnInf),validList("""DrwdwnTrch""",DrwdwnTrch),validElement(DrwdwnTrch),validList("""BnftCrstllstnEvt""",BnftCrstllstnEvt),validElement(BnftCrstllstnEvt),validList("""PmtDtls""",PmtDtls),validElement(PmtDtls),validElement(TtlTrfVal),validElement(Convs),validList("""UnitsDtls""",UnitsDtls),validElement(UnitsDtls),validElement(AvrgPric),validList("""IntrmyInf""",IntrmyInf),validElement(IntrmyInf),validElement(InvstmtAcctDtls),validElement(Instrm),validElement(TrfSts),validList("""TrfEvtTp""",TrfEvtTp),validElement(TrfEvtTp),validElement(ClntRef))|

---

## Enum ISO20022.Sese011001.TransferStatusType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CONV|Int32||XmlEnum("""CONV""")||
||S001|Int32||XmlEnum("""S001""")||
||S005|Int32||XmlEnum("""S005""")||
||STAT|Int32||XmlEnum("""STAT""")||
||INFO|Int32||XmlEnum("""INFO""")||
||S012|Int32||XmlEnum("""S012""")||
||PAYA|Int32||XmlEnum("""PAYA""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||SETT|Int32||XmlEnum("""SETT""")||
||BCEV|Int32||XmlEnum("""BCEV""")||
||S019|Int32||XmlEnum("""S019""")||

---

## Value ISO20022.Sese011001.TransferStatusType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.TransferUnmatchedReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SAFE|Int32||XmlEnum("""SAFE""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||PODU|Int32||XmlEnum("""PODU""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DELN|Int32||XmlEnum("""DELN""")||
||CPCA|Int32||XmlEnum("""CPCA""")||
||CMIS|Int32||XmlEnum("""CMIS""")||

---

## Value ISO20022.Sese011001.TransferUnmatchedStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DataSrcSchme|ISO20022.Sese011001.GenericIdentification1||XmlElement()||
|+|XtndedRsn|String||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DataSrcSchme),validChoice(DataSrcSchme,XtndedRsn,Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese011001.TypeOfPrice10Code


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

## Value ISO20022.Sese011001.TypeOfPrice46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese011001.UKTaxGroupUnit1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GRP2|Int32||XmlEnum("""GRP2""")||
||GRP1|Int32||XmlEnum("""GRP1""")||

---

## Value ISO20022.Sese011001.Unit11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrAmt|global::System.Collections.Generic.List<ISO20022.Sese011001.OtherAmount1>||XmlElement()||
|+|TxOvrhd|ISO20022.Sese011001.TotalFeesAndTaxes41||XmlElement()||
|+|PricDtls|ISO20022.Sese011001.UnitPrice23||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Grp1Or2Units|String||XmlElement()||
|+|CertNb|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AcqstnDt|DateTime||XmlElement()||
|+|OrdrDt|DateTime||XmlElement()||
|+|UnitsNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrAmt""",OthrAmt),validElement(OthrAmt),validElement(TxOvrhd),validElement(PricDtls))|

---

## Value ISO20022.Sese011001.Unit13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|Grp1Or2Units|String||XmlElement()||
|+|CertNb|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AcqstnDt|DateTime||XmlElement()||
|+|OrdrDt|DateTime||XmlElement()||
|+|UnitsNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese011001.UnitPrice23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxblIncmPerShrClctd|ISO20022.Sese011001.TaxableIncomePerShareCalculated2Choice||XmlElement()||
|+|TaxblIncmPerShr|ISO20022.Sese011001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|NbOfDaysAcrd|Decimal||XmlElement()||
|+|AcrdIntrstNAV|ISO20022.Sese011001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|PricMtd|String||XmlElement()||
|+|Val|ISO20022.Sese011001.PriceValue1||XmlElement()||
|+|Tp|ISO20022.Sese011001.TypeOfPrice46Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TaxblIncmPerShrClctd),validElement(TaxblIncmPerShr),validElement(AcrdIntrstNAV),validElement(Val),validElement(Tp))|

---

## Enum ISO20022.Sese011001.WaivingInstruction1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WIUN|Int32||XmlEnum("""WIUN""")||
||WICA|Int32||XmlEnum("""WICA""")||

---

## Value ISO20022.Sese011001.WaivingInstruction2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese011001.GenericIdentification47||XmlElement()||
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

