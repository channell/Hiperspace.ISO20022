# auth.057.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth057001.SupplementaryData1~
        # ScnroDef  : global::System.Collections.Generic.List~ISO20022.Auth057001.ScenarioDefinition2~
    }
    ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02 *-- ISO20022.Auth057001.SupplementaryData1
    ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02 *-- ISO20022.Auth057001.ScenarioDefinition2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth057001.SupplementaryData1>||XmlElement()||
|#|ScnroDef|global::System.Collections.Generic.List<ISO20022.Auth057001.ScenarioDefinition2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""ScnroDef""",ScnroDef),validList("""ScnroDef""",ScnroDef),validElement(ScnroDef))|

