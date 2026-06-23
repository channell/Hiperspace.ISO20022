# caam.014.001.01-physical
```mermaid
classDiagram
    class ISO20022.Caam014001.ATMConfigurationControlV01 {
        # SctyTrlr  : ISO20022.Caam014001.ContentInformationType15
        # ATMCfgtnCtrl  : ISO20022.Caam014001.ATMConfigurationControlComponent1
        # PrtctdATMCfgtnCtrl  : ISO20022.Caam014001.ContentInformationType10
        # Hdr  : ISO20022.Caam014001.Header31
    }
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.ContentInformationType15
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.ATMConfigurationControlComponent1
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.ContentInformationType10
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.Header31
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caam014001.ATMConfigurationControlV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caam014001.ContentInformationType15||XmlElement()||
|#|ATMCfgtnCtrl|ISO20022.Caam014001.ATMConfigurationControlComponent1||XmlElement()||
|#|PrtctdATMCfgtnCtrl|ISO20022.Caam014001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Caam014001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMCfgtnCtrl),validElement(PrtctdATMCfgtnCtrl),validElement(Hdr))|

