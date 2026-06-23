# seev.045.001.04-physical
```mermaid
classDiagram
    class ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev045001.SupplementaryData1~
        # Issr  : ISO20022.Seev045001.PartyIdentification129Choice
        # DsclsrRspnDdln  : ISO20022.Seev045001.DateFormat46Choice
        # IssrDsclsrDdln  : ISO20022.Seev045001.DateFormat46Choice
        # DsclsrRspnRcpt  : ISO20022.Seev045001.PartyIdentification214
        # ReqShrHeldDt  : ISO20022.Seev045001.RequestShareHeldDate1Choice
        # ShrsQtyThrshld  : Decimal
        # ShrhldrsDsclsrRcrdDt  : ISO20022.Seev045001.DateFormat46Choice
        # FinInstrmId  : ISO20022.Seev045001.SecurityIdentification19
        # AplblLaw  : String
        # PlcOfJursdctn  : String
        # ShrhldrRghtsDrctvInd  : String
        # RspnThrghChainInd  : String
        # FwdReqInd  : String
        # PrvsDsclsrReqId  : String
        # DsclsrReqTp  : String
        # IssrDsclsrReqId  : String
    }
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.SupplementaryData1
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.PartyIdentification129Choice
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.DateFormat46Choice
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.DateFormat46Choice
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.PartyIdentification214
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.RequestShareHeldDate1Choice
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.DateFormat46Choice
    ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04 *-- ISO20022.Seev045001.SecurityIdentification19
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev045001.SupplementaryData1>||XmlElement()||
|#|Issr|ISO20022.Seev045001.PartyIdentification129Choice||XmlElement()||
|#|DsclsrRspnDdln|ISO20022.Seev045001.DateFormat46Choice||XmlElement()||
|#|IssrDsclsrDdln|ISO20022.Seev045001.DateFormat46Choice||XmlElement()||
|#|DsclsrRspnRcpt|ISO20022.Seev045001.PartyIdentification214||XmlElement()||
|#|ReqShrHeldDt|ISO20022.Seev045001.RequestShareHeldDate1Choice||XmlElement()||
|#|ShrsQtyThrshld|Decimal||XmlElement()||
|#|ShrhldrsDsclsrRcrdDt|ISO20022.Seev045001.DateFormat46Choice||XmlElement()||
|#|FinInstrmId|ISO20022.Seev045001.SecurityIdentification19||XmlElement()||
|#|AplblLaw|String||XmlElement()||
|#|PlcOfJursdctn|String||XmlElement()||
|#|ShrhldrRghtsDrctvInd|String||XmlElement()||
|#|RspnThrghChainInd|String||XmlElement()||
|#|FwdReqInd|String||XmlElement()||
|#|PrvsDsclsrReqId|String||XmlElement()||
|#|DsclsrReqTp|String||XmlElement()||
|#|IssrDsclsrReqId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Issr),validElement(DsclsrRspnDdln),validElement(IssrDsclsrDdln),validElement(DsclsrRspnRcpt),validElement(ReqShrHeldDt),validElement(ShrhldrsDsclsrRcrdDt),validElement(FinInstrmId),validPattern("""PlcOfJursdctn""",PlcOfJursdctn,"""[A-Z]{2,2)"""))|

