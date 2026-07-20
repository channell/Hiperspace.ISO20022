# Cube
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cube.CreditTransferTransaction {
        # Dbtr  : ISO20022.Static.Party_Dbtr
        # UltmtDbtr  : ISO20022.Static.Party_UltmtDbtr
        # Cdtr  : ISO20022.Static.Party_Cdtr
        # ChrgsAcct  : ISO20022.Static.CashAccount_ChrgsAcct
        # CdtrAcct  : ISO20022.Static.CashAccount_CdtrAcct
        # DbtrAcct  : ISO20022.Static.CashAccount_DbtrAcct
        # CdtrAgtAcct  : ISO20022.Static.CashAccount_CdtrAgtAcct
        # IntrmyAgt3Acct  : ISO20022.Static.CashAccount_IntrmyAgt3Acct
        # IntrmyAgt2Acct  : ISO20022.Static.CashAccount_IntrmyAgt2Acct
        # IntrmyAgt1Acct  : ISO20022.Static.CashAccount_IntrmyAgt1Acct
        # CdtrAgt  : ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
        # IntrmyAgt3  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
        # IntrmyAgt2  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
        # IntrmyAgt1  : ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
        + XchgRate  : Decimal
        + EqvtAmt_Ccy  : String
        + EqvtAmt  : Decimal
        + InstdAmt_Ccy  : String
        + InstdAmt  : Decimal
        + Close (Ccy = InstdAmt_Ccy) : ISO20022.Cube.FX_Close
        + InstdAmt_Close () = (InstdAmt * Close?.Rate)
        + InstdAmt_Spot () = ((XchgRate == null) ? (InstdAmt * Close?.Rate) : (InstdAmt * XchgRate))
        + EqvtAmt_Close () = (EqvtAmt * Close?.Rate)
        + EqvtAmt_Spot () = ((XchgRate == null) ? (EqvtAmt * Close?.Rate) : (EqvtAmt * XchgRate))
    }
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.Party_Dbtr
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.Party_UltmtDbtr
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.Party_Cdtr
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_ChrgsAcct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_CdtrAcct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_DbtrAcct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_CdtrAgtAcct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_IntrmyAgt3Acct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_IntrmyAgt2Acct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.CashAccount_IntrmyAgt1Acct
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
    ISO20022.Cube.CreditTransferTransaction --> ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
    class ISO20022.Cube.FX_Close {
        # Ccy  : String
        + Rate  : Decimal
    }
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = ) : Hiperspace.Edge
        + Tos (To = ) : Hiperspace.Edge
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

## View ISO20022.Cube.CreditTransferTransaction


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Dbtr|ISO20022.Static.Party_Dbtr|Document.CstmrCdtTrfInitn.Dbtr|||
|#|UltmtDbtr|ISO20022.Static.Party_UltmtDbtr||||
|#|Cdtr|ISO20022.Static.Party_Cdtr||||
|#|ChrgsAcct|ISO20022.Static.CashAccount_ChrgsAcct||||
|#|CdtrAcct|ISO20022.Static.CashAccount_CdtrAcct||||
|#|DbtrAcct|ISO20022.Static.CashAccount_DbtrAcct||||
|#|CdtrAgtAcct|ISO20022.Static.CashAccount_CdtrAgtAcct||||
|#|IntrmyAgt3Acct|ISO20022.Static.CashAccount_IntrmyAgt3Acct||||
|#|IntrmyAgt2Acct|ISO20022.Static.CashAccount_IntrmyAgt2Acct||||
|#|IntrmyAgt1Acct|ISO20022.Static.CashAccount_IntrmyAgt1Acct||||
|#|CdtrAgt|ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt||||
|#|IntrmyAgt3|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3||||
|#|IntrmyAgt2|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2||||
|#|IntrmyAgt1|ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1||||
|+|XchgRate|Decimal|XchgRateInf.XchgRate|||
|+|EqvtAmt_Ccy|String|Amt.EqvtAmt.CcyOfTrf|||
|+|EqvtAmt|Decimal|Amt.EqvtAmt.Amt|||
|+|InstdAmt_Ccy|String|Amt.InstdAmt.Ccy|||
|+|InstdAmt|Decimal|Amt.InstdAmt.Value|||
||Close|ISO20022.Cube.FX_Close|||Ccy = InstdAmt_Ccy|
||InstdAmt_Close|Some(Decimal)||CubeMeasure(Aggregate?.Sum)|(InstdAmt * Close?.Rate)|
||InstdAmt_Spot|Some(Decimal)||CubeMeasure(Aggregate?.Sum)|((XchgRate == null) ? (InstdAmt * Close?.Rate) : (InstdAmt * XchgRate))|
||EqvtAmt_Close|Some(Decimal)||CubeMeasure(Aggregate?.Sum)|(EqvtAmt * Close?.Rate)|
||EqvtAmt_Spot|Some(Decimal)||CubeMeasure(Aggregate?.Sum)|((XchgRate == null) ? (EqvtAmt * Close?.Rate) : (EqvtAmt * XchgRate))|

---

## Entity ISO20022.Cube.FX_Close
Closing prices used form Cube aggregation. NB should include home currency with a rate 1.0m

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Ccy|String||||
|+|Rate|Decimal||||

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = |
||Tos|Hiperspace.Edge|||To = |

