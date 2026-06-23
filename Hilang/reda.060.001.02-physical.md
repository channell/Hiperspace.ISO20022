# reda.060.001.02-physical
```mermaid
classDiagram
    class ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda060001.SupplementaryData1~
        # NetgCutOffReq  : global::System.Collections.Generic.List~ISO20022.Reda060001.NettingCutOff2~
        # ReqData  : ISO20022.Reda060001.RequestData2
    }
    ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02 *-- ISO20022.Reda060001.SupplementaryData1
    ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02 *-- ISO20022.Reda060001.NettingCutOff2
    ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02 *-- ISO20022.Reda060001.RequestData2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda060001.SupplementaryData1>||XmlElement()||
|#|NetgCutOffReq|global::System.Collections.Generic.List<ISO20022.Reda060001.NettingCutOff2>||XmlElement()||
|#|ReqData|ISO20022.Reda060001.RequestData2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NetgCutOffReq""",NetgCutOffReq),validList("""NetgCutOffReq""",NetgCutOffReq),validElement(NetgCutOffReq),validElement(ReqData))|

