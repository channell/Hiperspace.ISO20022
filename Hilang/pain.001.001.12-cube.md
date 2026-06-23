 pain.001.001.12-cube
```mermaid
classDiagram
    class ISO20022.Pain001001.PaymentInstruction44 {
         owner  : ISO20022.Pain001001.CustomerCreditTransferInitiationV12
         PmtInfId  : String
        + CdtTrfTxInf  : List~ISO20022.Pain001001.CreditTransferTransaction61~
        + ChrgsAcctAgt  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + ChrgsAcct  : ISO20022.Pain001001.CashAccount40
        + ChrgBr  : String
        + UltmtDbtr  : ISO20022.Pain001001.PartyIdentification272
        + InstrForDbtrAgt  : String
        + DbtrAgtAcct  : ISO20022.Pain001001.CashAccount40
        + DbtrAgt  : ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8
        + DbtrAcct  : ISO20022.Pain001001.CashAccount40
        + Dbtr  : ISO20022.Pain001001.PartyIdentification272
        + PoolgAdjstmntDt  : DateTime
        + ReqdExctnDt  : ISO20022.Pain001001.DateAndDateTime2Choice
        + PmtTpInf  : ISO20022.Pain001001.PaymentTypeInformation26
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + BtchBookg  : String
        + ReqdAdvcTp  : ISO20022.Pain001001.AdviceType1
        + PmtMtd  : String
    }
    ISO20022.Pain001001.PaymentInstruction44 o-- ISO20022.Pain001001.CustomerCreditTransferInitiationV12
    class ISO20022.Pain001001.PaymentInstruction44_Cube {
         CubeSlice  : String
         ContextLabel  : String
        + CtrlSum  : Decimal
        + Deleted  = false
        + Facts  : Int64
        + CubeName () = cubename()
        + CubeDimensions () = cubedimensions()
        + DrillDowns() () = drilldownEdges()
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

SegmentImpl ISO20022.Pain001001.PaymentInstruction44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||owner|ISO20022.Pain001001.CustomerCreditTransferInitiationV12||||
||PmtInfId|String||XmlElement()||
|+|CdtTrfTxInf|List<ISO20022.Pain001001.CreditTransferTransaction61>||XmlElement()||
|+|ChrgsAcctAgt|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|ChrgsAcct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|ChrgBr|String||XmlElement()||
|+|UltmtDbtr|ISO20022.Pain001001.PartyIdentification272||XmlElement()||
|+|InstrForDbtrAgt|String||XmlElement()||
|+|DbtrAgtAcct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|DbtrAgt|ISO20022.Pain001001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DbtrAcct|ISO20022.Pain001001.CashAccount40||XmlElement()||
|+|Dbtr|ISO20022.Pain001001.PartyIdentification272||XmlElement()||
|+|PoolgAdjstmntDt|DateTime||XmlElement()||
|+|ReqdExctnDt|ISO20022.Pain001001.DateAndDateTime2Choice||XmlElement()||
|+|PmtTpInf|ISO20022.Pain001001.PaymentTypeInformation26||XmlElement()||
|+|CtrlSum|Decimal||XmlElement(), CubeMeasure(Aggregate?.Sum)||
|+|NbOfTxs|String||XmlElement()||
|+|BtchBookg|String||XmlElement()||
|+|ReqdAdvcTp|ISO20022.Pain001001.AdviceType1||XmlElement()||
|+|PmtMtd|String||XmlElement()||
||Dbtr_LEI|ISO20022.Dimension.Dbtr_LEI||XmlIgnore(), JsonIgnore()|LEI = Dbtr?.Id?.OrgId?.LEI|
||Dbtr_BIC|ISO20022.Dimension.Dbtr_BIC||XmlIgnore(), JsonIgnore()|AnyBIC = Dbtr?.Id?.OrgId?.AnyBIC|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""CdtTrfTxInf""",CdtTrfTxInf),validList("""CdtTrfTxInf""",CdtTrfTxInf),validElement(CdtTrfTxInf),validElement(ChrgsAcctAgt),validElement(ChrgsAcct),validElement(UltmtDbtr),validElement(DbtrAgtAcct),validElement(DbtrAgt),validElement(DbtrAcct),validElement(Dbtr),validElement(ReqdExctnDt),validElement(PmtTpInf),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15}"""),validElement(ReqdAdvcTp))|

---

EntityImpl ISO20022.Pain001001.PaymentInstruction44_Cube


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CubeSlice|String||||
||ContextLabel|String||||
|+|CtrlSum|Decimal||XmlElement(), CubeMeasure(Aggregate?.Sum)||
||Deleted|Some(Boolean)|The cube fact has been deleted||false|
|+|Facts|Int64|Number of Facts this Cube/Fact is calculated from|||
||CubeName|Some(String)|||cubename()|
||CubeDimensions|Some(Int32)|||cubedimensions()|
||DrillDowns()|Some(HashSet<Edge>)|Drilldown to Edges||drilldownEdges()|

