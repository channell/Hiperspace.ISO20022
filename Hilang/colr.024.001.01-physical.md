# colr.024.001.01-physical
```mermaid
classDiagram
    class ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 {
        # SplmtryData  : ISO20022.Colr024001.SupplementaryData1
        # ReqdExctnDt  : ISO20022.Colr024001.DateAndDateTime2Choice
        # TxAmt  : ISO20022.Colr024001.AmountAndDirection49
        # CollPties  : ISO20022.Colr024001.CollateralParties8
        # ElgbltySetPrfl  : ISO20022.Colr024001.GenericIdentification1
        # CollSd  : String
        # XpsrTp  : ISO20022.Colr024001.ExposureType23Choice
        # CollTxTp  : ISO20022.Colr024001.CollateralTransactionType1Choice
        # TxInstrId  : ISO20022.Colr024001.TransactionIdentifications44
    }
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.SupplementaryData1
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.DateAndDateTime2Choice
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.AmountAndDirection49
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.CollateralParties8
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.GenericIdentification1
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.ExposureType23Choice
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.CollateralTransactionType1Choice
    ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01 *-- ISO20022.Colr024001.TransactionIdentifications44
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|ISO20022.Colr024001.SupplementaryData1||XmlElement()||
|#|ReqdExctnDt|ISO20022.Colr024001.DateAndDateTime2Choice||XmlElement()||
|#|TxAmt|ISO20022.Colr024001.AmountAndDirection49||XmlElement()||
|#|CollPties|ISO20022.Colr024001.CollateralParties8||XmlElement()||
|#|ElgbltySetPrfl|ISO20022.Colr024001.GenericIdentification1||XmlElement()||
|#|CollSd|String||XmlElement()||
|#|XpsrTp|ISO20022.Colr024001.ExposureType23Choice||XmlElement()||
|#|CollTxTp|ISO20022.Colr024001.CollateralTransactionType1Choice||XmlElement()||
|#|TxInstrId|ISO20022.Colr024001.TransactionIdentifications44||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SplmtryData),validElement(ReqdExctnDt),validElement(TxAmt),validElement(CollPties),validElement(ElgbltySetPrfl),validElement(XpsrTp),validElement(CollTxTp),validElement(TxInstrId))|

