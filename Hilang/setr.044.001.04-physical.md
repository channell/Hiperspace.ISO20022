# setr.044.001.04-physical
```mermaid
classDiagram
    class ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Setr044001.SupplementaryData1~
        # RcvgSttlmPties  : ISO20022.Setr044001.SettlementParties121
        # DlvrgSttlmPties  : ISO20022.Setr044001.SettlementParties121
        # ConfPties  : global::System.Collections.Generic.List~ISO20022.Setr044001.ConfirmationParties9~
        # CtrPtyTradgDtls  : ISO20022.Setr044001.Order23
        # PtyTradgDtls  : ISO20022.Setr044001.Order23
        # CxlPrcgSts  : ISO20022.Setr044001.CancellationProcessingStatus10Choice
        # RplcmntPrcgSts  : ISO20022.Setr044001.ReplacementProcessingStatus10Choice
        # MtchgSts  : ISO20022.Setr044001.MatchingStatus35Choice
        # PrcgSts  : ISO20022.Setr044001.ProcessingStatus98Choice
        # AffirmSts  : ISO20022.Setr044001.AffirmationStatus11Choice
        # Refs  : global::System.Collections.Generic.List~ISO20022.Setr044001.Linkages77~
        # Id  : ISO20022.Setr044001.TransactiontIdentification4
    }
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.SupplementaryData1
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.SettlementParties121
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.SettlementParties121
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.ConfirmationParties9
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.Order23
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.Order23
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.CancellationProcessingStatus10Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.ReplacementProcessingStatus10Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.MatchingStatus35Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.ProcessingStatus98Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.AffirmationStatus11Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.Linkages77
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.TransactiontIdentification4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Setr044001.SupplementaryData1>||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Setr044001.SettlementParties121||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Setr044001.SettlementParties121||XmlElement()||
|#|ConfPties|global::System.Collections.Generic.List<ISO20022.Setr044001.ConfirmationParties9>||XmlElement()||
|#|CtrPtyTradgDtls|ISO20022.Setr044001.Order23||XmlElement()||
|#|PtyTradgDtls|ISO20022.Setr044001.Order23||XmlElement()||
|#|CxlPrcgSts|ISO20022.Setr044001.CancellationProcessingStatus10Choice||XmlElement()||
|#|RplcmntPrcgSts|ISO20022.Setr044001.ReplacementProcessingStatus10Choice||XmlElement()||
|#|MtchgSts|ISO20022.Setr044001.MatchingStatus35Choice||XmlElement()||
|#|PrcgSts|ISO20022.Setr044001.ProcessingStatus98Choice||XmlElement()||
|#|AffirmSts|ISO20022.Setr044001.AffirmationStatus11Choice||XmlElement()||
|#|Refs|global::System.Collections.Generic.List<ISO20022.Setr044001.Linkages77>||XmlElement()||
|#|Id|ISO20022.Setr044001.TransactiontIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validList("""ConfPties""",ConfPties),validElement(ConfPties),validElement(CtrPtyTradgDtls),validElement(PtyTradgDtls),validElement(CxlPrcgSts),validElement(RplcmntPrcgSts),validElement(MtchgSts),validElement(PrcgSts),validElement(AffirmSts),validRequired("""Refs""",Refs),validList("""Refs""",Refs),validElement(Refs),validElement(Id))|

