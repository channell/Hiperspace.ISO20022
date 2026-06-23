# fxtr.031.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr031001.SupplementaryData1~
        # LastRptReqd  : String
        # TtlNbTrds  : Decimal
        # QryRjctRsn  : String
        # ReqRjctd  : String
        # ReqRspndr  : String
        # Ref  : ISO20022.Fxtr031001.AdditionalReferences2
        # TradDtl  : ISO20022.Fxtr031001.Trade7
        # CtrPtySdId  : ISO20022.Fxtr031001.TradePartyIdentification9
        # TradgSdId  : ISO20022.Fxtr031001.TradePartyIdentification9
        # RptId  : ISO20022.Fxtr031001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr031001.Header23
    }
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.SupplementaryData1
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.AdditionalReferences2
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.Trade7
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.TradePartyIdentification9
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.TradePartyIdentification9
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.MessageIdentification1
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.Header23
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr031001.SupplementaryData1>||XmlElement()||
|#|LastRptReqd|String||XmlElement()||
|#|TtlNbTrds|Decimal||XmlElement()||
|#|QryRjctRsn|String||XmlElement()||
|#|ReqRjctd|String||XmlElement()||
|#|ReqRspndr|String||XmlElement()||
|#|Ref|ISO20022.Fxtr031001.AdditionalReferences2||XmlElement()||
|#|TradDtl|ISO20022.Fxtr031001.Trade7||XmlElement()||
|#|CtrPtySdId|ISO20022.Fxtr031001.TradePartyIdentification9||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr031001.TradePartyIdentification9||XmlElement()||
|#|RptId|ISO20022.Fxtr031001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr031001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Ref),validElement(TradDtl),validElement(CtrPtySdId),validElement(TradgSdId),validElement(RptId),validElement(Hdr))|

