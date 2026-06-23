# casp.013.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Casp013001.AcceptorRejection2 {
        + MsgInErr  : String
        + AddtlInf  : String
        + RjctRsn  : String
    }
    class ISO20022.Casp013001.GenericIdentification177 {
        + Glctn  : ISO20022.Casp013001.Geolocation1
        + RmotAccs  : ISO20022.Casp013001.NetworkParameters7
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    ISO20022.Casp013001.GenericIdentification177 *-- ISO20022.Casp013001.Geolocation1
    ISO20022.Casp013001.GenericIdentification177 *-- ISO20022.Casp013001.NetworkParameters7
    class ISO20022.Casp013001.Geolocation1 {
        + UTMCordints  : ISO20022.Casp013001.GeolocationUTMCoordinates1
        + GeogcCordints  : ISO20022.Casp013001.GeolocationGeographicCoordinates1
    }
    ISO20022.Casp013001.Geolocation1 *-- ISO20022.Casp013001.GeolocationUTMCoordinates1
    ISO20022.Casp013001.Geolocation1 *-- ISO20022.Casp013001.GeolocationGeographicCoordinates1
    class ISO20022.Casp013001.GeolocationGeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Casp013001.GeolocationUTMCoordinates1 {
        + UTMNrthwrd  : String
        + UTMEstwrd  : String
        + UTMZone  : String
    }
    class ISO20022.Casp013001.Header41 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Casp013001.Traceability8~
        + RcptPty  : ISO20022.Casp013001.GenericIdentification177
        + InitgPty  : ISO20022.Casp013001.GenericIdentification177
        + CreDtTm  : DateTime
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Casp013001.Header41 *-- ISO20022.Casp013001.Traceability8
    ISO20022.Casp013001.Header41 *-- ISO20022.Casp013001.GenericIdentification177
    ISO20022.Casp013001.Header41 *-- ISO20022.Casp013001.GenericIdentification177
    class ISO20022.Casp013001.NetworkParameters7 {
        + SctyPrfl  : String
        + ClntCert  : global::System.Collections.Generic.List~String~
        + SvrCertIdr  : global::System.Collections.Generic.List~String~
        + SvrCert  : global::System.Collections.Generic.List~String~
        + AccsCd  : String
        + UsrNm  : String
        + Adr  : global::System.Collections.Generic.List~ISO20022.Casp013001.NetworkParameters9~
    }
    ISO20022.Casp013001.NetworkParameters7 *-- ISO20022.Casp013001.NetworkParameters9
    class ISO20022.Casp013001.NetworkParameters9 {
        + AdrVal  : String
        + NtwkTp  : String
    }
    class ISO20022.Casp013001.NetworkType1Code {
        PSTN = 
        IPNW = 
    }
    class ISO20022.Casp013001.PartyType33Code {
        TMGT = 
        TAXH = 
        MTMG = 
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Casp013001.RejectReason1Code {
        MSGT = 
        VERS = 
        DPMG = 
        RCPP = 
        INTP = 
        SECU = 
        PARS = 
        IMSG = 
        UNPR = 
    }
    class ISO20022.Casp013001.RetailerMessage1Code {
        SASP = 
        SASQ = 
        SFSP = 
        SFSQ = 
        SFRQ = 
        SFRP = 
        SARP = 
        SARQ = 
        SSRJ = 
        SSMR = 
        SSMQ = 
        SSEN = 
        SDDP = 
        SDDR = 
        SAAP = 
        SAAQ = 
        SSAB = 
    }
    class ISO20022.Casp013001.SaleToPOIMessageRejectionV02 {
        # Rjct  : ISO20022.Casp013001.AcceptorRejection2
        # Hdr  : ISO20022.Casp013001.Header41
    }
    ISO20022.Casp013001.SaleToPOIMessageRejectionV02 *-- ISO20022.Casp013001.AcceptorRejection2
    ISO20022.Casp013001.SaleToPOIMessageRejectionV02 *-- ISO20022.Casp013001.Header41
    class ISO20022.Casp013001.Traceability8 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + PrtcolVrsn  : String
        + PrtcolNm  : String
        + RlayId  : ISO20022.Casp013001.GenericIdentification177
    }
    ISO20022.Casp013001.Traceability8 *-- ISO20022.Casp013001.GenericIdentification177
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Hiperspace.Edge
        + Tos (To = this) : Hiperspace.Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Hiperspace.Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Value ISO20022.Casp013001.AcceptorRejection2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgInErr|String||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|RjctRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Casp013001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SaleToPOIMsgRjctn|ISO20022.Casp013001.SaleToPOIMessageRejectionV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SaleToPOIMsgRjctn))|

---

## Value ISO20022.Casp013001.GenericIdentification177


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Glctn|ISO20022.Casp013001.Geolocation1||XmlElement()||
|+|RmotAccs|ISO20022.Casp013001.NetworkParameters7||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Glctn),validElement(RmotAccs),validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3}"""))|

---

## Value ISO20022.Casp013001.Geolocation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Casp013001.GeolocationUTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Casp013001.GeolocationGeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints))|

---

## Value ISO20022.Casp013001.GeolocationGeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casp013001.GeolocationUTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|String||XmlElement()||
|+|UTMEstwrd|String||XmlElement()||
|+|UTMZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casp013001.Header41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Casp013001.Traceability8>||XmlElement()||
|+|RcptPty|ISO20022.Casp013001.GenericIdentification177||XmlElement()||
|+|InitgPty|ISO20022.Casp013001.GenericIdentification177||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validElement(RcptPty),validElement(InitgPty))|

---

## Value ISO20022.Casp013001.NetworkParameters7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyPrfl|String||XmlElement()||
|+|ClntCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvrCertIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvrCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AccsCd|String||XmlElement()||
|+|UsrNm|String||XmlElement()||
|+|Adr|global::System.Collections.Generic.List<ISO20022.Casp013001.NetworkParameters9>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Adr""",Adr),validList("""Adr""",Adr),validElement(Adr))|

---

## Value ISO20022.Casp013001.NetworkParameters9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrVal|String||XmlElement()||
|+|NtwkTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Casp013001.NetworkType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PSTN|Int32||XmlEnum("""PSTN""")||
||IPNW|Int32||XmlEnum("""IPNW""")||

---

## Enum ISO20022.Casp013001.PartyType33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TMGT|Int32||XmlEnum("""TMGT""")||
||TAXH|Int32||XmlEnum("""TAXH""")||
||MTMG|Int32||XmlEnum("""MTMG""")||
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OPOI|Int32||XmlEnum("""OPOI""")||

---

## Enum ISO20022.Casp013001.RejectReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MSGT|Int32||XmlEnum("""MSGT""")||
||VERS|Int32||XmlEnum("""VERS""")||
||DPMG|Int32||XmlEnum("""DPMG""")||
||RCPP|Int32||XmlEnum("""RCPP""")||
||INTP|Int32||XmlEnum("""INTP""")||
||SECU|Int32||XmlEnum("""SECU""")||
||PARS|Int32||XmlEnum("""PARS""")||
||IMSG|Int32||XmlEnum("""IMSG""")||
||UNPR|Int32||XmlEnum("""UNPR""")||

---

## Enum ISO20022.Casp013001.RetailerMessage1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SASP|Int32||XmlEnum("""SASP""")||
||SASQ|Int32||XmlEnum("""SASQ""")||
||SFSP|Int32||XmlEnum("""SFSP""")||
||SFSQ|Int32||XmlEnum("""SFSQ""")||
||SFRQ|Int32||XmlEnum("""SFRQ""")||
||SFRP|Int32||XmlEnum("""SFRP""")||
||SARP|Int32||XmlEnum("""SARP""")||
||SARQ|Int32||XmlEnum("""SARQ""")||
||SSRJ|Int32||XmlEnum("""SSRJ""")||
||SSMR|Int32||XmlEnum("""SSMR""")||
||SSMQ|Int32||XmlEnum("""SSMQ""")||
||SSEN|Int32||XmlEnum("""SSEN""")||
||SDDP|Int32||XmlEnum("""SDDP""")||
||SDDR|Int32||XmlEnum("""SDDR""")||
||SAAP|Int32||XmlEnum("""SAAP""")||
||SAAQ|Int32||XmlEnum("""SAAQ""")||
||SSAB|Int32||XmlEnum("""SSAB""")||

---

## Entity ISO20022.Casp013001.SaleToPOIMessageRejectionV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Rjct|ISO20022.Casp013001.AcceptorRejection2||XmlElement()||
|#|Hdr|ISO20022.Casp013001.Header41||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rjct),validElement(Hdr))|

---

## Value ISO20022.Casp013001.Traceability8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|PrtcolNm|String||XmlElement()||
|+|RlayId|ISO20022.Casp013001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = this|
||Tos|Hiperspace.Edge|||To = this|

