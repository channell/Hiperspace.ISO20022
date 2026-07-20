# Cube-physical
```mermaid
classDiagram
    class ISO20022.Cube.CreditTransferTransaction_Cube {
        # CubeSlice  : String
        # ContextLabel  : String
        # Party_Cdtr  : ISO20022.Static.Party_Cdtr
        # Party_Dbtr  : ISO20022.Static.Party_Dbtr
        # Party_UltmtDbtr  : ISO20022.Static.Party_UltmtDbtr
        # CashAccount_CdtrAcct  : ISO20022.Static.CashAccount_CdtrAcct
        # CashAccount_DbtrAcct  : ISO20022.Static.CashAccount_DbtrAcct
        # CashAccount_ChrgsAcct  : ISO20022.Static.CashAccount_ChrgsAcct
        # CashAccount_CdtrAgtAcct  : ISO20022.Static.CashAccount_CdtrAgtAcct
        # CashAccount_IntrmyAgt1Acct  : ISO20022.Static.CashAccount_IntrmyAgt1Acct
        # CashAccount_IntrmyAgt2Acct  : ISO20022.Static.CashAccount_IntrmyAgt2Acct
        # CashAccount_IntrmyAgt3Acct  : ISO20022.Static.CashAccount_IntrmyAgt3Acct
        # BranchAndFinancialInstitution_CdtrAgt  : ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
        # BranchAndFinancialInstitution_IntrmyAgt1  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
        # BranchAndFinancialInstitution_IntrmyAgt2  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
        # BranchAndFinancialInstitution_IntrmyAgt3  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
        + InstdAmt_Close  : Decimal
        + InstdAmt_Spot  : Decimal
        + EqvtAmt_Close  : Decimal
        + EqvtAmt_Spot  : Decimal
        + Deleted  = false
        + Facts  : Int64
        + CubeName () = cubename(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)
        + CubeDimensions () = cubedimensions(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)
        + DrillDowns() () = drilldownEdges()
    }
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.Party_Cdtr
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.Party_Dbtr
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.Party_UltmtDbtr
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_CdtrAcct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_DbtrAcct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_ChrgsAcct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_CdtrAgtAcct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_IntrmyAgt1Acct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_IntrmyAgt2Acct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.CashAccount_IntrmyAgt3Acct
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
    ISO20022.Cube.CreditTransferTransaction_Cube --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
    class ISO20022.Cube.CreditTransferTransaction_Fact {
        # ContextLabel  : String
        # Party_Cdtr  : ISO20022.Static.Party_Cdtr
        # Party_Dbtr  : ISO20022.Static.Party_Dbtr
        # Party_UltmtDbtr  : ISO20022.Static.Party_UltmtDbtr
        # CashAccount_CdtrAcct  : ISO20022.Static.CashAccount_CdtrAcct
        # CashAccount_DbtrAcct  : ISO20022.Static.CashAccount_DbtrAcct
        # CashAccount_ChrgsAcct  : ISO20022.Static.CashAccount_ChrgsAcct
        # CashAccount_CdtrAgtAcct  : ISO20022.Static.CashAccount_CdtrAgtAcct
        # CashAccount_IntrmyAgt1Acct  : ISO20022.Static.CashAccount_IntrmyAgt1Acct
        # CashAccount_IntrmyAgt2Acct  : ISO20022.Static.CashAccount_IntrmyAgt2Acct
        # CashAccount_IntrmyAgt3Acct  : ISO20022.Static.CashAccount_IntrmyAgt3Acct
        # BranchAndFinancialInstitution_CdtrAgt  : ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
        # BranchAndFinancialInstitution_IntrmyAgt1  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
        # BranchAndFinancialInstitution_IntrmyAgt2  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
        # BranchAndFinancialInstitution_IntrmyAgt3  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
        + InstdAmt_Close  : Decimal
        + InstdAmt_Spot  : Decimal
        + EqvtAmt_Close  : Decimal
        + EqvtAmt_Spot  : Decimal
        + Deleted  = false
        + Facts  : Int64
        + CubeName () = cubename(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)
        + CubeDimensions () = cubedimensions(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)
        + DrillDowns() () = drilldownEdges()
    }
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.Party_Cdtr
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.Party_Dbtr
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.Party_UltmtDbtr
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_CdtrAcct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_DbtrAcct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_ChrgsAcct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_CdtrAgtAcct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_IntrmyAgt1Acct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_IntrmyAgt2Acct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.CashAccount_IntrmyAgt3Acct
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
    ISO20022.Cube.CreditTransferTransaction_Fact --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
    class ISO20022.Cube.FX_Close {
        # Ccy  : String
        + Rate  : Decimal
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cube.CreditTransferTransaction_Cube


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CubeSlice|String||||
|#|ContextLabel|String||||
|#|Party_Cdtr|ISO20022.Static.Party_Cdtr|Party in the role of Cbtr, providing a distinct dimension|CubeDimensionReference()||
|#|Party_Dbtr|ISO20022.Static.Party_Dbtr|Party in the role of Dbtr, providing a distinct dimension|CubeDimensionReference()||
|#|Party_UltmtDbtr|ISO20022.Static.Party_UltmtDbtr|Party in the role of UltmtDbtr, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_CdtrAcct|ISO20022.Static.CashAccount_CdtrAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_DbtrAcct|ISO20022.Static.CashAccount_DbtrAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_ChrgsAcct|ISO20022.Static.CashAccount_ChrgsAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_CdtrAgtAcct|ISO20022.Static.CashAccount_CdtrAgtAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_IntrmyAgt1Acct|ISO20022.Static.CashAccount_IntrmyAgt1Acct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_IntrmyAgt2Acct|ISO20022.Static.CashAccount_IntrmyAgt2Acct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_IntrmyAgt3Acct|ISO20022.Static.CashAccount_IntrmyAgt3Acct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_CdtrAgt|ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt|Financial Institution in trhe role of CdtrAgt, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_IntrmyAgt1|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1|Financial Institution in trhe role of IntrmyAgt1, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_IntrmyAgt2|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2|Financial Institution in trhe role of IntrmyAgt2, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_IntrmyAgt3|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3|Financial Institution in trhe role of IntrmyAgt3, providing a distinct dimension|CubeDimensionReference()||
|+|InstdAmt_Close|Decimal||CubeMeasure(Aggregate?.Sum)||
|+|InstdAmt_Spot|Decimal||CubeMeasure(Aggregate?.Sum)||
|+|EqvtAmt_Close|Decimal||CubeMeasure(Aggregate?.Sum)||
|+|EqvtAmt_Spot|Decimal||CubeMeasure(Aggregate?.Sum)||
||Deleted|Some(Boolean)|The cube fact has been deleted||false|
|+|Facts|Int64|Number of Facts this Cube/Fact is calculated from|||
||CubeName|Some(String)|||cubename(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)|
||CubeDimensions|Some(Int32)|||cubedimensions(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)|
||DrillDowns()|Some(global::System.Collections.Generic.HashSet<Hiperspace.Edge>)|Drilldown to Edges||drilldownEdges()|

---

## EntityImpl ISO20022.Cube.CreditTransferTransaction_Fact


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ContextLabel|String||||
|#|Party_Cdtr|ISO20022.Static.Party_Cdtr|Party in the role of Cbtr, providing a distinct dimension|CubeDimensionReference()||
|#|Party_Dbtr|ISO20022.Static.Party_Dbtr|Party in the role of Dbtr, providing a distinct dimension|CubeDimensionReference()||
|#|Party_UltmtDbtr|ISO20022.Static.Party_UltmtDbtr|Party in the role of UltmtDbtr, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_CdtrAcct|ISO20022.Static.CashAccount_CdtrAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_DbtrAcct|ISO20022.Static.CashAccount_DbtrAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_ChrgsAcct|ISO20022.Static.CashAccount_ChrgsAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_CdtrAgtAcct|ISO20022.Static.CashAccount_CdtrAgtAcct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_IntrmyAgt1Acct|ISO20022.Static.CashAccount_IntrmyAgt1Acct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_IntrmyAgt2Acct|ISO20022.Static.CashAccount_IntrmyAgt2Acct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|CashAccount_IntrmyAgt3Acct|ISO20022.Static.CashAccount_IntrmyAgt3Acct|CashAccount in the role of ChrgsAcct, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_CdtrAgt|ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt|Financial Institution in trhe role of CdtrAgt, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_IntrmyAgt1|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1|Financial Institution in trhe role of IntrmyAgt1, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_IntrmyAgt2|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2|Financial Institution in trhe role of IntrmyAgt2, providing a distinct dimension|CubeDimensionReference()||
|#|BranchAndFinancialInstitution_IntrmyAgt3|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3|Financial Institution in trhe role of IntrmyAgt3, providing a distinct dimension|CubeDimensionReference()||
|+|InstdAmt_Close|Decimal||CubeMeasure(Aggregate?.Sum)||
|+|InstdAmt_Spot|Decimal||CubeMeasure(Aggregate?.Sum)||
|+|EqvtAmt_Close|Decimal||CubeMeasure(Aggregate?.Sum)||
|+|EqvtAmt_Spot|Decimal||CubeMeasure(Aggregate?.Sum)||
||Deleted|Some(Boolean)|The cube fact has been deleted||false|
|+|Facts|Int64|Number of Facts this Cube/Fact is calculated from|||
||CubeName|Some(String)|||cubename(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)|
||CubeDimensions|Some(Int32)|||cubedimensions(Party_Cdtr,Party_Dbtr,Party_UltmtDbtr,CashAccount_CdtrAcct,CashAccount_DbtrAcct,CashAccount_ChrgsAcct,CashAccount_CdtrAgtAcct,CashAccount_IntrmyAgt1Acct,CashAccount_IntrmyAgt2Acct,CashAccount_IntrmyAgt3Acct,BranchAndFinancialInstitution_CdtrAgt,BranchAndFinancialInstitution_IntrmyAgt1,BranchAndFinancialInstitution_IntrmyAgt2,BranchAndFinancialInstitution_IntrmyAgt3)|
||DrillDowns()|Some(global::System.Collections.Generic.HashSet<Hiperspace.Edge>)|Drilldown to Edges||drilldownEdges()|

---

## EntityImpl ISO20022.Cube.FX_Close
Closing prices used form Cube aggregation. NB should include home currency with a rate 1.0m

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Ccy|String||||
|+|Rate|Decimal||||

