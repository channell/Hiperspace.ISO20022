# auth.042.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth042001.SupplementaryData1~
        # FinInstrms  : global::System.Collections.Generic.List~ISO20022.Auth042001.SecuritiesInvalidReferenceDataReport4~
        # NbOfRcrds  : Decimal
        # DtPrd  : ISO20022.Auth042001.Period4Choice
    }
    ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02 *-- ISO20022.Auth042001.SupplementaryData1
    ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02 *-- ISO20022.Auth042001.SecuritiesInvalidReferenceDataReport4
    ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02 *-- ISO20022.Auth042001.Period4Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth042001.SupplementaryData1>||XmlElement()||
|#|FinInstrms|global::System.Collections.Generic.List<ISO20022.Auth042001.SecuritiesInvalidReferenceDataReport4>||XmlElement()||
|#|NbOfRcrds|Decimal||XmlElement()||
|#|DtPrd|ISO20022.Auth042001.Period4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""FinInstrms""",FinInstrms),validList("""FinInstrms""",FinInstrms),validElement(FinInstrms),validElement(DtPrd))|

