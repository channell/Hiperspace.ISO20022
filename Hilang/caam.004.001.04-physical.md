# caam.004.001.04-physical
```mermaid
classDiagram
    class ISO20022.Caam004001.ATMKeyDownloadResponseV04 {
        # SctyTrlr  : ISO20022.Caam004001.ContentInformationType13
        # ATMKeyDwnldRspn  : ISO20022.Caam004001.ATMKeyDownloadResponse5
        # PrtctdATMKeyDwnldRspn  : ISO20022.Caam004001.ContentInformationType10
        # Hdr  : ISO20022.Caam004001.Header31
    }
    ISO20022.Caam004001.ATMKeyDownloadResponseV04 *-- ISO20022.Caam004001.ContentInformationType13
    ISO20022.Caam004001.ATMKeyDownloadResponseV04 *-- ISO20022.Caam004001.ATMKeyDownloadResponse5
    ISO20022.Caam004001.ATMKeyDownloadResponseV04 *-- ISO20022.Caam004001.ContentInformationType10
    ISO20022.Caam004001.ATMKeyDownloadResponseV04 *-- ISO20022.Caam004001.Header31
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caam004001.ATMKeyDownloadResponseV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caam004001.ContentInformationType13||XmlElement()||
|#|ATMKeyDwnldRspn|ISO20022.Caam004001.ATMKeyDownloadResponse5||XmlElement()||
|#|PrtctdATMKeyDwnldRspn|ISO20022.Caam004001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Caam004001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMKeyDwnldRspn),validElement(PrtctdATMKeyDwnldRspn),validElement(Hdr))|

