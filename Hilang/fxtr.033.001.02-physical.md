# fxtr.033.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr033001.SupplementaryData1~
        # Ref  : ISO20022.Fxtr033001.AdditionalReferences2
        # Sts  : String
        # DealTcktId  : String
        # TradId  : String
        # AckId  : ISO20022.Fxtr033001.MessageIdentification1
    }
    ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02 *-- ISO20022.Fxtr033001.SupplementaryData1
    ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02 *-- ISO20022.Fxtr033001.AdditionalReferences2
    ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02 *-- ISO20022.Fxtr033001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr033001.SupplementaryData1>||XmlElement()||
|#|Ref|ISO20022.Fxtr033001.AdditionalReferences2||XmlElement()||
|#|Sts|String||XmlElement()||
|#|DealTcktId|String||XmlElement()||
|#|TradId|String||XmlElement()||
|#|AckId|ISO20022.Fxtr033001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Ref),validElement(AckId))|

