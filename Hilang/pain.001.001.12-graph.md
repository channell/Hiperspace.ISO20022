# pain.001.001.12-graph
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

