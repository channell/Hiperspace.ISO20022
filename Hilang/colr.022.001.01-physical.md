# colr.022.001.01-physical
```mermaid
classDiagram
    class ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr022001.SupplementaryData1~
        # AcctBaseCcyTtlAmts  : ISO20022.Colr022001.TotalValueInPageAndStatement5
        # Txs  : global::System.Collections.Generic.List~ISO20022.Colr022001.Transaction124~
        # CtrPtyAggtn  : global::System.Collections.Generic.List~ISO20022.Colr022001.CounterpartyAggregation3~
        # XpsrTpAggtn  : global::System.Collections.Generic.List~ISO20022.Colr022001.ExposureTypeAggregation3~
        # OvrllCollAggtn  : ISO20022.Colr022001.OverallCollateralDetails2
        # CollPties  : ISO20022.Colr022001.CollateralParties9
        # StmtGnlDtls  : ISO20022.Colr022001.Statement78
        # Pgntn  : ISO20022.Colr022001.Pagination1
    }
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.SupplementaryData1
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.TotalValueInPageAndStatement5
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.Transaction124
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.CounterpartyAggregation3
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.ExposureTypeAggregation3
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.OverallCollateralDetails2
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.CollateralParties9
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.Statement78
    ISO20022.Colr022001.TripartyCollateralAndExposureReportV01 *-- ISO20022.Colr022001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr022001.TripartyCollateralAndExposureReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr022001.SupplementaryData1>||XmlElement()||
|#|AcctBaseCcyTtlAmts|ISO20022.Colr022001.TotalValueInPageAndStatement5||XmlElement()||
|#|Txs|global::System.Collections.Generic.List<ISO20022.Colr022001.Transaction124>||XmlElement()||
|#|CtrPtyAggtn|global::System.Collections.Generic.List<ISO20022.Colr022001.CounterpartyAggregation3>||XmlElement()||
|#|XpsrTpAggtn|global::System.Collections.Generic.List<ISO20022.Colr022001.ExposureTypeAggregation3>||XmlElement()||
|#|OvrllCollAggtn|ISO20022.Colr022001.OverallCollateralDetails2||XmlElement()||
|#|CollPties|ISO20022.Colr022001.CollateralParties9||XmlElement()||
|#|StmtGnlDtls|ISO20022.Colr022001.Statement78||XmlElement()||
|#|Pgntn|ISO20022.Colr022001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AcctBaseCcyTtlAmts),validList("""Txs""",Txs),validElement(Txs),validList("""CtrPtyAggtn""",CtrPtyAggtn),validElement(CtrPtyAggtn),validList("""XpsrTpAggtn""",XpsrTpAggtn),validElement(XpsrTpAggtn),validElement(OvrllCollAggtn),validElement(CollPties),validElement(StmtGnlDtls),validElement(Pgntn))|

