# catm.001.001.14-physical
```mermaid
classDiagram
    class ISO20022.Catm001001.StatusReportV14 {
        # SctyTrlr  : ISO20022.Catm001001.ContentInformationType38
        # StsRpt  : ISO20022.Catm001001.StatusReport14
        # Hdr  : ISO20022.Catm001001.TMSHeader1
    }
    ISO20022.Catm001001.StatusReportV14 *-- ISO20022.Catm001001.ContentInformationType38
    ISO20022.Catm001001.StatusReportV14 *-- ISO20022.Catm001001.StatusReport14
    ISO20022.Catm001001.StatusReportV14 *-- ISO20022.Catm001001.TMSHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catm001001.StatusReportV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catm001001.ContentInformationType38||XmlElement()||
|#|StsRpt|ISO20022.Catm001001.StatusReport14||XmlElement()||
|#|Hdr|ISO20022.Catm001001.TMSHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(StsRpt),validElement(Hdr))|

