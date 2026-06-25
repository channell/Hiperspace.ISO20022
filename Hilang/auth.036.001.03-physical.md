# auth.036.001.03-physical
```mermaid
classDiagram
    class ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth036001.SupplementaryData1~
        # FinInstrm  : global::System.Collections.Generic.List~ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice~
        # RptHdr  : ISO20022.Auth036001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 *-- ISO20022.Auth036001.SupplementaryData1
    ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 *-- ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice
    ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 *-- ISO20022.Auth036001.SecuritiesMarketReportHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth036001.SupplementaryData1>||XmlElement()||
|#|FinInstrm|global::System.Collections.Generic.List<ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice>||XmlElement()||
|#|RptHdr|ISO20022.Auth036001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""FinInstrm""",FinInstrm),validElement(FinInstrm),validElement(RptHdr))|

