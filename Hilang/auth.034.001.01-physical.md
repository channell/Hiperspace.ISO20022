# auth.034.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth034001.GroupHeader69 {
        # LangCd  : String
        # BuyrTaxRprtv  : ISO20022.Auth034001.PartyIdentification116
        # SellrTaxRprtv  : ISO20022.Auth034001.PartyIdentification116
        # OrgnlId  : String
        # TaxRptPurp  : String
        # RptCtgy  : String
        # IssdDt  : DateTime
        # Id  : String
    }
    ISO20022.Auth034001.GroupHeader69 *-- ISO20022.Auth034001.PartyIdentification116
    ISO20022.Auth034001.GroupHeader69 *-- ISO20022.Auth034001.PartyIdentification116
    class ISO20022.Auth034001.InvoiceTaxReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth034001.SupplementaryData1~
        # TaxRpt  : global::System.Collections.Generic.List~ISO20022.Auth034001.TaxReport1~
        # InvcTaxRptHdr  : ISO20022.Auth034001.TaxReportHeader1
    }
    ISO20022.Auth034001.InvoiceTaxReportV01 *-- ISO20022.Auth034001.SupplementaryData1
    ISO20022.Auth034001.InvoiceTaxReportV01 *-- ISO20022.Auth034001.TaxReport1
    ISO20022.Auth034001.InvoiceTaxReportV01 *-- ISO20022.Auth034001.TaxReportHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth034001.GroupHeader69


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|LangCd|String||XmlElement()||
|#|BuyrTaxRprtv|ISO20022.Auth034001.PartyIdentification116||XmlElement()||
|#|SellrTaxRprtv|ISO20022.Auth034001.PartyIdentification116||XmlElement()||
|#|OrgnlId|String||XmlElement()||
|#|TaxRptPurp|String||XmlElement()||
|#|RptCtgy|String||XmlElement()||
|#|IssdDt|DateTime||XmlElement()||
|#|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BuyrTaxRprtv),validElement(SellrTaxRprtv))|

---

## EntityImpl ISO20022.Auth034001.InvoiceTaxReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth034001.SupplementaryData1>||XmlElement()||
|#|TaxRpt|global::System.Collections.Generic.List<ISO20022.Auth034001.TaxReport1>||XmlElement()||
|#|InvcTaxRptHdr|ISO20022.Auth034001.TaxReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""TaxRpt""",TaxRpt),validList("""TaxRpt""",TaxRpt),validElement(TaxRpt),validElement(InvcTaxRptHdr))|

