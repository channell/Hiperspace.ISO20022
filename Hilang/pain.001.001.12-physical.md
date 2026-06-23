# pain.001.001.12-physical
```mermaid
classDiagram
    class ISO20022.Pain001001.CreditTransferTransaction61 {
        # owner  : ISO20022.Pain001001.PaymentInstruction44
        # PmtId  : ISO20022.Pain001001.PaymentIdentification6
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain001001.SupplementaryData1~
        + RmtInf  : ISO20022.Pain001001.RemittanceInformation22
        + RltdRmtInf  : global::System.Collections.Generic.List~ISO20022.Pain001001.RemittanceLocation8~
        + Tax  : ISO20022.Pain001001.TaxData1
        + RgltryRptg  : global::System.Collections.Generic.List~ISO20022.Pain001001.RegulatoryReporting3~
        + Purp  : ISO20022.Pain001001.Purpose2Choice
        + InstrForDbtrAgt  : ISO20022.Pain001001.InstructionForDebtorAgent1
        + InstrForCdtrAgt  : global::System.Collections.Generic.List~ISO20022.Pain001001.InstructionForCreditorAgent3~
        + UltmtCdtr  : ISO20022.Static.PartyIdentification_UltmtCdtr
        + CdtrAcct  : ISO20022.Static.CashAccount_CdtrAcct
        + Cdtr  : ISO20022.Static.PartyIdentification_Cdtr
        + CdtrAgtAcct  : ISO20022.Pain001001.CashAccount40
        + CdtrAgt  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + IntrmyAgt3Acct  : ISO20022.Pain001001.CashAccount40
        + IntrmyAgt3  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + IntrmyAgt2Acct  : ISO20022.Pain001001.CashAccount40
        + IntrmyAgt2  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + IntrmyAgt1Acct  : ISO20022.Pain001001.CashAccount40
        + IntrmyAgt1  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + UltmtDbtr  : ISO20022.Static.PartyIdentification_UltmtDbtr
        + ChqInstr  : ISO20022.Pain001001.Cheque19
        + MndtRltdInf  : ISO20022.Pain001001.CreditTransferMandateData1
        + ChrgBr  : String
        + XchgRateInf  : ISO20022.Pain001001.ExchangeRate1
        + Amt  : ISO20022.Pain001001.AmountType4Choice
        + PmtTpInf  : ISO20022.Pain001001.PaymentTypeInformation26
    }
    ISO20022.Pain001001.CreditTransferTransaction61 *-- ISO20022.Pain001001.PaymentIdentification6
    class ISO20022.Pain001001.CustomerCreditTransferInitiationV12 {
        # GrpHdr  : ISO20022.Pain001001.GroupHeader114
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain001001.SupplementaryData1~
    }
    ISO20022.Pain001001.CustomerCreditTransferInitiationV12 --> ISO20022.Pain001001.GroupHeader114
    ISO20022.Pain001001.CustomerCreditTransferInitiationV12 o-- ISO20022.Pain001001.PaymentInstruction44
    class ISO20022.Pain001001.GroupHeader114 {
        # MsgId  : String
        + InitnSrc  : ISO20022.Pain001001.PaymentInitiationSource1
        + FwdgAgt  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Static.PartyIdentification
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pain001001.Authorisation1Choice~
        + CreDtTm  : DateTime
    }
    class ISO20022.Pain001001.PaymentInstruction44 {
        # owner  : ISO20022.Pain001001.CustomerCreditTransferInitiationV12
        # PmtInfId  : String
        + ChrgsAcctAgt  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + ChrgsAcct  : ISO20022.Static.CashAccount_ChrgsAcct
        + ChrgBr  : String
        + UltmtDbtr  : ISO20022.Static.PartyIdentification_UltmtDbtr
        + InstrForDbtrAgt  : String
        + DbtrAgtAcct  : ISO20022.Pain001001.CashAccount40
        + DbtrAgt  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + DbtrAcct  : ISO20022.Static.CashAccount_DbtrAcct
        + Dbtr  : ISO20022.Static.PartyIdentification_Dbtr
        + PoolgAdjstmntDt  : DateTime
        + ReqdExctnDt  : ISO20022.Pain001001.DateAndDateTime2Choice
        + PmtTpInf  : ISO20022.Pain001001.PaymentTypeInformation26
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + BtchBookg  : String
        + ReqdAdvcTp  : ISO20022.Pain001001.AdviceType1
        + PmtMtd  : String
    }
    ISO20022.Pain001001.PaymentInstruction44 o-- ISO20022.Pain001001.CreditTransferTransaction61
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## SegmentImpl ISO20022.Pain001001.CreditTransferTransaction61


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|owner|ISO20022.Pain001001.PaymentInstruction44||||
|#|PmtId|ISO20022.Pain001001.PaymentIdentification6|PmtId, including index access without message key|AlternateIndex(), AlternateIndex("""ISO20022.Pain001001.CustomerCreditTransferInitiationV12PmtInfCdtTrfTxInf""", 35176), XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain001001.SupplementaryData1>||XmlElement()||
|+|RmtInf|ISO20022.Pain001001.RemittanceInformation22||XmlElement()||
|+|RltdRmtInf|global::System.Collections.Generic.List<ISO20022.Pain001001.RemittanceLocation8>||XmlElement()||
|+|Tax|ISO20022.Pain001001.TaxData1||XmlElement()||
|+|RgltryRptg|global::System.Collections.Generic.List<ISO20022.Pain001001.RegulatoryReporting3>||XmlElement()||
|+|Purp|ISO20022.Pain001001.Purpose2Choice||XmlElement()||
|+|InstrForDbtrAgt|ISO20022.Pain001001.InstructionForDebtorAgent1||XmlElement()||
|+|InstrForCdtrAgt|global::System.Collections.Generic.List<ISO20022.Pain001001.InstructionForCreditorAgent3>||XmlElement()||
|+|UltmtCdtr|ISO20022.Static.PartyIdentification_UltmtCdtr||XmlElement()||
|+|CdtrAcct|ISO20022.Static.CashAccount_CdtrAcct||XmlElement()||
|+|Cdtr|ISO20022.Static.PartyIdentification_Cdtr||XmlElement()||
|+|CdtrAgtAcct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|CdtrAgt|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IntrmyAgt3Acct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|IntrmyAgt3|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IntrmyAgt2Acct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|IntrmyAgt2|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|IntrmyAgt1Acct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|IntrmyAgt1|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|UltmtDbtr|ISO20022.Static.PartyIdentification_UltmtDbtr||XmlElement()||
|+|ChqInstr|ISO20022.Pain001001.Cheque19||XmlElement()||
|+|MndtRltdInf|ISO20022.Pain001001.CreditTransferMandateData1||XmlElement()||
|+|ChrgBr|String||XmlElement()||
|+|XchgRateInf|ISO20022.Pain001001.ExchangeRate1||XmlElement()||
|+|Amt|ISO20022.Pain001001.AmountType4Choice||XmlElement()||
|+|PmtTpInf|ISO20022.Pain001001.PaymentTypeInformation26||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RmtInf),validList("""RltdRmtInf""",RltdRmtInf),validListMax("""RltdRmtInf""",RltdRmtInf,10),validElement(RltdRmtInf),validElement(Tax),validList("""RgltryRptg""",RgltryRptg),validListMax("""RgltryRptg""",RgltryRptg,10),validElement(RgltryRptg),validElement(Purp),validElement(InstrForDbtrAgt),validList("""InstrForCdtrAgt""",InstrForCdtrAgt),validElement(InstrForCdtrAgt),validElement(UltmtCdtr),validElement(CdtrAcct),validElement(Cdtr),validElement(CdtrAgtAcct),validElement(CdtrAgt),validElement(IntrmyAgt3Acct),validElement(IntrmyAgt3),validElement(IntrmyAgt2Acct),validElement(IntrmyAgt2),validElement(IntrmyAgt1Acct),validElement(IntrmyAgt1),validElement(UltmtDbtr),validElement(ChqInstr),validElement(MndtRltdInf),validElement(XchgRateInf),validElement(Amt),validElement(PmtTpInf),validElement(PmtId))|

---

## EntityImpl ISO20022.Pain001001.CustomerCreditTransferInitiationV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain001001.GroupHeader114||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain001001.SupplementaryData1>||XmlElement()||
|+|PmtInf|ISO20022.Pain001001.PaymentInstruction44||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""PmtInf""",PmtInf),validList("""PmtInf""",PmtInf),validElement(PmtInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pain001001.GroupHeader114


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InitnSrc|ISO20022.Pain001001.PaymentInitiationSource1||XmlElement()||
|+|FwdgAgt|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Static.PartyIdentification||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pain001001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InitnSrc),validElement(FwdgAgt),validElement(InitgPty),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15}"""),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

---

## SegmentImpl ISO20022.Pain001001.PaymentInstruction44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|owner|ISO20022.Pain001001.CustomerCreditTransferInitiationV12||||
|#|PmtInfId|String|PmtInfId, including index access without message key|AlternateIndex(), AlternateIndex("""ISO20022.Pain001001.CustomerCreditTransferInitiationV12PmtInf""", 35173), XmlElement()||
|+|ChrgsAcctAgt|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|ChrgsAcct|ISO20022.Static.CashAccount_ChrgsAcct||XmlElement()||
|+|ChrgBr|String||XmlElement()||
|+|UltmtDbtr|ISO20022.Static.PartyIdentification_UltmtDbtr||XmlElement()||
|+|InstrForDbtrAgt|String||XmlElement()||
|+|DbtrAgtAcct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|DbtrAgt|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DbtrAcct|ISO20022.Static.CashAccount_DbtrAcct||XmlElement()||
|+|Dbtr|ISO20022.Static.PartyIdentification_Dbtr||XmlElement()||
|+|PoolgAdjstmntDt|DateTime||XmlElement()||
|+|ReqdExctnDt|ISO20022.Pain001001.DateAndDateTime2Choice||XmlElement()||
|+|PmtTpInf|ISO20022.Pain001001.PaymentTypeInformation26||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|BtchBookg|String||XmlElement()||
|+|ReqdAdvcTp|ISO20022.Pain001001.AdviceType1||XmlElement()||
|+|PmtMtd|String||XmlElement()||
|+|CdtTrfTxInf|ISO20022.Pain001001.CreditTransferTransaction61||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""CdtTrfTxInf""",CdtTrfTxInf),validList("""CdtTrfTxInf""",CdtTrfTxInf),validElement(CdtTrfTxInf),validElement(ChrgsAcctAgt),validElement(ChrgsAcct),validElement(UltmtDbtr),validElement(DbtrAgtAcct),validElement(DbtrAgt),validElement(DbtrAcct),validElement(Dbtr),validElement(ReqdExctnDt),validElement(PmtTpInf),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15}"""),validElement(ReqdAdvcTp))|

