# catp.002.001.03-physical
```mermaid
classDiagram
    class ISO20022.Catp002001.ATMWithdrawalResponseV03 {
        # SctyTrlr  : ISO20022.Catp002001.ContentInformationType15
        # ATMWdrwlRspn  : ISO20022.Catp002001.ATMWithdrawalResponse3
        # PrtctdATMWdrwlRspn  : ISO20022.Catp002001.ContentInformationType10
        # Hdr  : ISO20022.Catp002001.Header31
    }
    ISO20022.Catp002001.ATMWithdrawalResponseV03 *-- ISO20022.Catp002001.ContentInformationType15
    ISO20022.Catp002001.ATMWithdrawalResponseV03 *-- ISO20022.Catp002001.ATMWithdrawalResponse3
    ISO20022.Catp002001.ATMWithdrawalResponseV03 *-- ISO20022.Catp002001.ContentInformationType10
    ISO20022.Catp002001.ATMWithdrawalResponseV03 *-- ISO20022.Catp002001.Header31
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catp002001.ATMWithdrawalResponseV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catp002001.ContentInformationType15||XmlElement()||
|#|ATMWdrwlRspn|ISO20022.Catp002001.ATMWithdrawalResponse3||XmlElement()||
|#|PrtctdATMWdrwlRspn|ISO20022.Catp002001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Catp002001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMWdrwlRspn),validElement(PrtctdATMWdrwlRspn),validElement(Hdr))|

