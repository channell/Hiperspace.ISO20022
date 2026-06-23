# fxtr.032.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr032001.SupplementaryData1~
        # QryParamVal  : String
        # QryPgSz  : String
        # QryEndId  : String
        # QryTradId  : String
        # QryPrd  : ISO20022.Fxtr032001.Period12
        # QryByPrd  : String
        # QryStartNb  : String
        # QryTp  : String
        # QryOrdrSts  : String
        # QryReqId  : ISO20022.Fxtr032001.MessageIdentification1
    }
    ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02 *-- ISO20022.Fxtr032001.SupplementaryData1
    ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02 *-- ISO20022.Fxtr032001.Period12
    ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02 *-- ISO20022.Fxtr032001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr032001.SupplementaryData1>||XmlElement()||
|#|QryParamVal|String||XmlElement()||
|#|QryPgSz|String||XmlElement()||
|#|QryEndId|String||XmlElement()||
|#|QryTradId|String||XmlElement()||
|#|QryPrd|ISO20022.Fxtr032001.Period12||XmlElement()||
|#|QryByPrd|String||XmlElement()||
|#|QryStartNb|String||XmlElement()||
|#|QryTp|String||XmlElement()||
|#|QryOrdrSts|String||XmlElement()||
|#|QryReqId|ISO20022.Fxtr032001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validPattern("""QryPgSz""",QryPgSz,"""[0-9]{1,35)"""),validElement(QryPrd),validPattern("""QryStartNb""",QryStartNb,"""[0-9]{1,35)"""),validElement(QryReqId))|

