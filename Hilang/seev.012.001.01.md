# seev.012.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev012001.AccountIdentification2Choice {
        + SctiesAcctId  : String
        + CshAcctId  : String
    }
    class ISO20022.Seev012001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev012001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev012001.AgentCAElectionAdviceV01 {
        # CtctDtls  : ISO20022.Seev012001.ContactPerson1
        # AddtlInf  : ISO20022.Seev012001.CorporateActionAdditionalInformation1
        # ElctnDtls  : ISO20022.Seev012001.CorporateActionElection3
        # CorpActnGnlInf  : ISO20022.Seev012001.CorporateActionInformation1
        # ElctnAdvcTpAndLkg  : ISO20022.Seev012001.ElectionAdviceFunction1
        # Id  : ISO20022.Seev012001.DocumentIdentification8
    }
    ISO20022.Seev012001.AgentCAElectionAdviceV01 *-- ISO20022.Seev012001.ContactPerson1
    ISO20022.Seev012001.AgentCAElectionAdviceV01 *-- ISO20022.Seev012001.CorporateActionAdditionalInformation1
    ISO20022.Seev012001.AgentCAElectionAdviceV01 *-- ISO20022.Seev012001.CorporateActionElection3
    ISO20022.Seev012001.AgentCAElectionAdviceV01 *-- ISO20022.Seev012001.CorporateActionInformation1
    ISO20022.Seev012001.AgentCAElectionAdviceV01 *-- ISO20022.Seev012001.ElectionAdviceFunction1
    ISO20022.Seev012001.AgentCAElectionAdviceV01 *-- ISO20022.Seev012001.DocumentIdentification8
    class ISO20022.Seev012001.AlternateSecurityIdentification3 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Seev012001.BeneficialOwner1 {
        + ElctdSctiesQty  : ISO20022.Seev012001.UnitOrFaceAmount1Choice
        + SctyId  : ISO20022.Seev012001.SecurityIdentification7
        + DclrtnDtls  : String
        + CertfctnTp  : ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice
        + CertfctnInd  : String
        + NonDmclCtry  : String
        + DmclCtry  : String
        + Ntlty  : String
        + AddtlId  : ISO20022.Seev012001.GenericIdentification16
        + BnfclOwnrId  : ISO20022.Seev012001.PartyIdentification2Choice
    }
    ISO20022.Seev012001.BeneficialOwner1 *-- ISO20022.Seev012001.UnitOrFaceAmount1Choice
    ISO20022.Seev012001.BeneficialOwner1 *-- ISO20022.Seev012001.SecurityIdentification7
    ISO20022.Seev012001.BeneficialOwner1 *-- ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice
    ISO20022.Seev012001.BeneficialOwner1 *-- ISO20022.Seev012001.GenericIdentification16
    ISO20022.Seev012001.BeneficialOwner1 *-- ISO20022.Seev012001.PartyIdentification2Choice
    class ISO20022.Seev012001.BeneficiaryCertificationType1Code {
        NCOM = 
        TRBD = 
        QIBB = 
        FULL = 
        DOMI = 
        ACCI = 
    }
    class ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.CashAccount19 {
        + AcctId  : ISO20022.Seev012001.AccountIdentification2Choice
        + AcctOwnrId  : ISO20022.Seev012001.PartyIdentification2Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev012001.CashAccount19 *-- ISO20022.Seev012001.AccountIdentification2Choice
    ISO20022.Seev012001.CashAccount19 *-- ISO20022.Seev012001.PartyIdentification2Choice
    class ISO20022.Seev012001.CashAccountIdentification1Choice {
        + DmstAcct  : ISO20022.Seev012001.SimpleIdentificationInformation
        + UPIC  : String
        + BBAN  : String
        + IBAN  : String
    }
    ISO20022.Seev012001.CashAccountIdentification1Choice *-- ISO20022.Seev012001.SimpleIdentificationInformation
    class ISO20022.Seev012001.ContactIdentification4 {
        + EmailAdr  : String
        + FaxNb  : String
        + PhneNb  : String
        + Role  : String
        + GvnNm  : String
        + NmPrfx  : String
        + Nm  : String
    }
    class ISO20022.Seev012001.ContactPerson1 {
        + InstnId  : ISO20022.Seev012001.PartyIdentification2Choice
        + CtctPrsn  : ISO20022.Seev012001.ContactIdentification4
    }
    ISO20022.Seev012001.ContactPerson1 *-- ISO20022.Seev012001.PartyIdentification2Choice
    ISO20022.Seev012001.ContactPerson1 *-- ISO20022.Seev012001.ContactIdentification4
    class ISO20022.Seev012001.CorporateActionAdditionalInformation1 {
        + AddtlInstr  : String
        + DlvryDtls  : global::System.Collections.Generic.List~ISO20022.Seev012001.ProceedsDelivery1~
        + CertfctnTp  : ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice
        + CertfctnInd  : String
        + RcvrId  : ISO20022.Seev012001.PartyIdentification2Choice
        + RegnDtls  : String
        + BnfclOwnrDtls  : global::System.Collections.Generic.List~ISO20022.Seev012001.BeneficialOwner1~
    }
    ISO20022.Seev012001.CorporateActionAdditionalInformation1 *-- ISO20022.Seev012001.ProceedsDelivery1
    ISO20022.Seev012001.CorporateActionAdditionalInformation1 *-- ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice
    ISO20022.Seev012001.CorporateActionAdditionalInformation1 *-- ISO20022.Seev012001.PartyIdentification2Choice
    ISO20022.Seev012001.CorporateActionAdditionalInformation1 *-- ISO20022.Seev012001.BeneficialOwner1
    class ISO20022.Seev012001.CorporateActionCashMovements2 {
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev012001.CashAccount19~
        + PstngAmt  : ISO20022.Seev012001.ActiveCurrencyAndAmount
        + PstngDtTm  : ISO20022.Seev012001.DateAndDateTimeChoice
        + PstngId  : String
    }
    ISO20022.Seev012001.CorporateActionCashMovements2 *-- ISO20022.Seev012001.CashAccount19
    ISO20022.Seev012001.CorporateActionCashMovements2 *-- ISO20022.Seev012001.ActiveCurrencyAndAmount
    ISO20022.Seev012001.CorporateActionCashMovements2 *-- ISO20022.Seev012001.DateAndDateTimeChoice
    class ISO20022.Seev012001.CorporateActionElection3 {
        + SctiesMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev012001.CorporateActionSecuritiesMovement2~
        + CshMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev012001.CorporateActionCashMovements2~
        + PropsdRate  : Decimal
        + InstdSctiesQtyToRcv  : ISO20022.Seev012001.UnitOrFaceAmount1Choice
        + InstdUndrlygSctiesQty  : ISO20022.Seev012001.UnitOrFaceAmount1Choice
        + OptnNb  : String
        + OptnTp  : ISO20022.Seev012001.CorporateActionOption1FormatChoice
        + AcctDtls  : ISO20022.Seev012001.SecuritiesAccount7
    }
    ISO20022.Seev012001.CorporateActionElection3 *-- ISO20022.Seev012001.CorporateActionSecuritiesMovement2
    ISO20022.Seev012001.CorporateActionElection3 *-- ISO20022.Seev012001.CorporateActionCashMovements2
    ISO20022.Seev012001.CorporateActionElection3 *-- ISO20022.Seev012001.UnitOrFaceAmount1Choice
    ISO20022.Seev012001.CorporateActionElection3 *-- ISO20022.Seev012001.UnitOrFaceAmount1Choice
    ISO20022.Seev012001.CorporateActionElection3 *-- ISO20022.Seev012001.CorporateActionOption1FormatChoice
    ISO20022.Seev012001.CorporateActionElection3 *-- ISO20022.Seev012001.SecuritiesAccount7
    class ISO20022.Seev012001.CorporateActionEventProcessingType1Code {
        REOR = 
        DISN = 
        GENL = 
    }
    class ISO20022.Seev012001.CorporateActionEventProcessingType1FormatChoice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.CorporateActionEventProcessingType1FormatChoice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.CorporateActionEventType2Code {
        OTHR = 
        WTRC = 
        WRTH = 
        TREC = 
        TEND = 
        SUSP = 
        SPLR = 
        SPLF = 
        SOFF = 
        SMAL = 
        SHPR = 
        RHTS = 
        RHDI = 
        REMK = 
        REDO = 
        REDM = 
        PRIO = 
        PRII = 
        PRED = 
        PPMT = 
        PLAC = 
        PINK = 
        PDEF = 
        PCAL = 
        PARI = 
        ODLT = 
        MRGR = 
        MCAL = 
        LIQU = 
        INTR = 
        INCR = 
        EXWA = 
        EXTM = 
        EXRI = 
        EXOF = 
        DVSE = 
        DVSC = 
        DVOP = 
        DVCA = 
        DTCH = 
        DSCL = 
        DRIP = 
        DRAW = 
        DLST = 
        DFLT = 
        DETI = 
        DECR = 
        COOP = 
        CONV = 
        CONS = 
        CLSA = 
        CHAN = 
        CERT = 
        CAPI = 
        CAPG = 
        BRUP = 
        BPUT = 
        BONU = 
        BIDS = 
        ATTI = 
        ACTV = 
    }
    class ISO20022.Seev012001.CorporateActionEventType2FormatChoice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.CorporateActionEventType2FormatChoice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.CorporateActionInformation1 {
        + UndrlygScty  : ISO20022.Seev012001.FinancialInstrumentDescription3
        + EvtPrcgTp  : ISO20022.Seev012001.CorporateActionEventProcessingType1FormatChoice
        + MndtryVlntryEvtTp  : ISO20022.Seev012001.CorporateActionMandatoryVoluntary1FormatChoice
        + EvtTp  : ISO20022.Seev012001.CorporateActionEventType2FormatChoice
        + CorpActnPrcgId  : String
        + IssrCorpActnId  : String
        + AgtId  : ISO20022.Seev012001.PartyIdentification2Choice
    }
    ISO20022.Seev012001.CorporateActionInformation1 *-- ISO20022.Seev012001.FinancialInstrumentDescription3
    ISO20022.Seev012001.CorporateActionInformation1 *-- ISO20022.Seev012001.CorporateActionEventProcessingType1FormatChoice
    ISO20022.Seev012001.CorporateActionInformation1 *-- ISO20022.Seev012001.CorporateActionMandatoryVoluntary1FormatChoice
    ISO20022.Seev012001.CorporateActionInformation1 *-- ISO20022.Seev012001.CorporateActionEventType2FormatChoice
    ISO20022.Seev012001.CorporateActionInformation1 *-- ISO20022.Seev012001.PartyIdentification2Choice
    class ISO20022.Seev012001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev012001.CorporateActionMandatoryVoluntary1FormatChoice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.CorporateActionMandatoryVoluntary1FormatChoice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.CorporateActionOption1FormatChoice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.CorporateActionOption1FormatChoice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.CorporateActionOptionType1Code {
        QINV = 
        OTHR = 
        NOQU = 
        SPLI = 
        SLLE = 
        SECU = 
        OVER = 
        OFFR = 
        NOAC = 
        MPUT = 
        LAPS = 
        EXER = 
        CONY = 
        CONN = 
        CTEN = 
        CEXC = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
    }
    class ISO20022.Seev012001.CorporateActionSecuritiesMovement2 {
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev012001.SecuritiesAccount9~
        + PstngQty  : ISO20022.Seev012001.UnitOrFaceAmount1Choice
        + PstngId  : String
        + PstngDtTm  : ISO20022.Seev012001.DateAndDateTimeChoice
        + SctyId  : ISO20022.Seev012001.SecurityIdentification7
    }
    ISO20022.Seev012001.CorporateActionSecuritiesMovement2 *-- ISO20022.Seev012001.SecuritiesAccount9
    ISO20022.Seev012001.CorporateActionSecuritiesMovement2 *-- ISO20022.Seev012001.UnitOrFaceAmount1Choice
    ISO20022.Seev012001.CorporateActionSecuritiesMovement2 *-- ISO20022.Seev012001.DateAndDateTimeChoice
    ISO20022.Seev012001.CorporateActionSecuritiesMovement2 *-- ISO20022.Seev012001.SecurityIdentification7
    class ISO20022.Seev012001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Seev012001.DateAndDateTimeChoice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Seev012001.DocumentIdentification8 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Seev012001.ElectionAdviceFunction1 {
        + AgtCAElctnAmdmntReqId  : ISO20022.Seev012001.DocumentIdentification8
        + AgtCAElctnStsAdvcId  : ISO20022.Seev012001.DocumentIdentification8
        + PrvsAgtCAElctnAdvcId  : ISO20022.Seev012001.DocumentIdentification8
        + ElctnTp  : String
    }
    ISO20022.Seev012001.ElectionAdviceFunction1 *-- ISO20022.Seev012001.DocumentIdentification8
    ISO20022.Seev012001.ElectionAdviceFunction1 *-- ISO20022.Seev012001.DocumentIdentification8
    ISO20022.Seev012001.ElectionAdviceFunction1 *-- ISO20022.Seev012001.DocumentIdentification8
    class ISO20022.Seev012001.ElectionType1Code {
        CHAN = 
        NEWM = 
    }
    class ISO20022.Seev012001.FinancialInstrumentDescription3 {
        + SfkpgPlc  : ISO20022.Seev012001.PartyIdentification2Choice
        + PlcOfListg  : String
        + SctyId  : ISO20022.Seev012001.SecurityIdentification7
    }
    ISO20022.Seev012001.FinancialInstrumentDescription3 *-- ISO20022.Seev012001.PartyIdentification2Choice
    ISO20022.Seev012001.FinancialInstrumentDescription3 *-- ISO20022.Seev012001.SecurityIdentification7
    class ISO20022.Seev012001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Seev012001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev012001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev012001.GenericIdentification16 {
        + Issr  : String
        + IdTp  : ISO20022.Seev012001.PersonIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Seev012001.GenericIdentification16 *-- ISO20022.Seev012001.PersonIdentificationType3Choice
    class ISO20022.Seev012001.NameAndAddress5 {
        + Adr  : ISO20022.Seev012001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev012001.NameAndAddress5 *-- ISO20022.Seev012001.PostalAddress1
    class ISO20022.Seev012001.NamePrefix1Code {
        MADM = 
        MISS = 
        MIST = 
        DOCT = 
    }
    class ISO20022.Seev012001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Seev012001.NameAndAddress5
        + PrtryId  : ISO20022.Seev012001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Seev012001.PartyIdentification2Choice *-- ISO20022.Seev012001.NameAndAddress5
    ISO20022.Seev012001.PartyIdentification2Choice *-- ISO20022.Seev012001.GenericIdentification1
    class ISO20022.Seev012001.PersonIdentificationType3Choice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.PersonIdentificationType3Choice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.PersonIdentificationType3Code {
        TXID = 
        FINN = 
        DRLC = 
        EMID = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Seev012001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev012001.ProceedsDelivery1 {
        + AcctSvcrId  : ISO20022.Seev012001.PartyIdentification2Choice
        + AcctOwnrId  : ISO20022.Seev012001.PartyIdentification2Choice
        + CshAcctId  : ISO20022.Seev012001.CashAccountIdentification1Choice
        + SctiesAcctId  : String
    }
    ISO20022.Seev012001.ProceedsDelivery1 *-- ISO20022.Seev012001.PartyIdentification2Choice
    ISO20022.Seev012001.ProceedsDelivery1 *-- ISO20022.Seev012001.PartyIdentification2Choice
    ISO20022.Seev012001.ProceedsDelivery1 *-- ISO20022.Seev012001.CashAccountIdentification1Choice
    class ISO20022.Seev012001.SecuritiesAccount7 {
        + AcctId  : String
        + AcctOwnrId  : ISO20022.Seev012001.PartyIdentification2Choice
    }
    ISO20022.Seev012001.SecuritiesAccount7 *-- ISO20022.Seev012001.PartyIdentification2Choice
    class ISO20022.Seev012001.SecuritiesAccount9 {
        + SctyHldgForm  : String
        + OptnNb  : String
        + OptnTp  : ISO20022.Seev012001.CorporateActionOption1FormatChoice
        + BalTp  : ISO20022.Seev012001.SecuritiesBalanceType10FormatChoice
        + AcctId  : String
        + AcctOwnrId  : ISO20022.Seev012001.PartyIdentification2Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev012001.SecuritiesAccount9 *-- ISO20022.Seev012001.CorporateActionOption1FormatChoice
    ISO20022.Seev012001.SecuritiesAccount9 *-- ISO20022.Seev012001.SecuritiesBalanceType10FormatChoice
    ISO20022.Seev012001.SecuritiesAccount9 *-- ISO20022.Seev012001.PartyIdentification2Choice
    class ISO20022.Seev012001.SecuritiesBalanceType10Code {
        RREM = 
        RDIS = 
        REST = 
        AVLB = 
    }
    class ISO20022.Seev012001.SecuritiesBalanceType10FormatChoice {
        + Prtry  : ISO20022.Seev012001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev012001.SecuritiesBalanceType10FormatChoice *-- ISO20022.Seev012001.GenericIdentification13
    class ISO20022.Seev012001.SecurityIdentification7 {
        + Desc  : String
        + OthrId  : ISO20022.Seev012001.AlternateSecurityIdentification3
        + ISIN  : String
    }
    ISO20022.Seev012001.SecurityIdentification7 *-- ISO20022.Seev012001.AlternateSecurityIdentification3
    class ISO20022.Seev012001.SimpleIdentificationInformation {
        + Id  : String
    }
    class ISO20022.Seev012001.UnitOrFaceAmount1Choice {
        + FaceAmt  : ISO20022.Seev012001.ActiveCurrencyAndAmount
        + Unit  : Decimal
    }
    ISO20022.Seev012001.UnitOrFaceAmount1Choice *-- ISO20022.Seev012001.ActiveCurrencyAndAmount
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

## Value ISO20022.Seev012001.AccountIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesAcctId|String||XmlElement()||
|+|CshAcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(SctiesAcctId,CshAcctId))|

---

## Value ISO20022.Seev012001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Seev012001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev012001.AgentCAElectionAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CtctDtls|ISO20022.Seev012001.ContactPerson1||XmlElement()||
|#|AddtlInf|ISO20022.Seev012001.CorporateActionAdditionalInformation1||XmlElement()||
|#|ElctnDtls|ISO20022.Seev012001.CorporateActionElection3||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev012001.CorporateActionInformation1||XmlElement()||
|#|ElctnAdvcTpAndLkg|ISO20022.Seev012001.ElectionAdviceFunction1||XmlElement()||
|#|Id|ISO20022.Seev012001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validElement(AddtlInf),validElement(ElctnDtls),validElement(CorpActnGnlInf),validElement(ElctnAdvcTpAndLkg),validElement(Id))|

---

## Value ISO20022.Seev012001.AlternateSecurityIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2)"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Value ISO20022.Seev012001.BeneficialOwner1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElctdSctiesQty|ISO20022.Seev012001.UnitOrFaceAmount1Choice||XmlElement()||
|+|SctyId|ISO20022.Seev012001.SecurityIdentification7||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
|+|CertfctnTp|ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice||XmlElement()||
|+|CertfctnInd|String||XmlElement()||
|+|NonDmclCtry|String||XmlElement()||
|+|DmclCtry|String||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|AddtlId|ISO20022.Seev012001.GenericIdentification16||XmlElement()||
|+|BnfclOwnrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ElctdSctiesQty),validElement(SctyId),validElement(CertfctnTp),validPattern("""NonDmclCtry""",NonDmclCtry,"""[A-Z]{2,2)"""),validPattern("""DmclCtry""",DmclCtry,"""[A-Z]{2,2)"""),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2)"""),validElement(AddtlId),validElement(BnfclOwnrId))|

---

## Enum ISO20022.Seev012001.BeneficiaryCertificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NCOM|Int32||XmlEnum("""NCOM""")||
||TRBD|Int32||XmlEnum("""TRBD""")||
||QIBB|Int32||XmlEnum("""QIBB""")||
||FULL|Int32||XmlEnum("""FULL""")||
||DOMI|Int32||XmlEnum("""DOMI""")||
||ACCI|Int32||XmlEnum("""ACCI""")||

---

## Value ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev012001.CashAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|ISO20022.Seev012001.AccountIdentification2Choice||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctId),validElement(AcctOwnrId))|

---

## Value ISO20022.Seev012001.CashAccountIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstAcct|ISO20022.Seev012001.SimpleIdentificationInformation||XmlElement()||
|+|UPIC|String||XmlElement()||
|+|BBAN|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DmstAcct),validPattern("""UPIC""",UPIC,"""[0-9]{8,17)"""),validPattern("""BBAN""",BBAN,"""[a-zA-Z0-9]{1,30)"""),validPattern("""IBAN""",IBAN,"""[a-zA-Z]{2,2)[0-9]{2,2)[a-zA-Z0-9]{1,30)"""),validChoice(DmstAcct,UPIC,BBAN,IBAN))|

---

## Value ISO20022.Seev012001.ContactIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EmailAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Role|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Seev012001.ContactPerson1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstnId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|CtctPrsn|ISO20022.Seev012001.ContactIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstnId),validElement(CtctPrsn))|

---

## Value ISO20022.Seev012001.CorporateActionAdditionalInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInstr|String||XmlElement()||
|+|DlvryDtls|global::System.Collections.Generic.List<ISO20022.Seev012001.ProceedsDelivery1>||XmlElement()||
|+|CertfctnTp|ISO20022.Seev012001.BeneficiaryCertificationType1FormatChoice||XmlElement()||
|+|CertfctnInd|String||XmlElement()||
|+|RcvrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|RegnDtls|String||XmlElement()||
|+|BnfclOwnrDtls|global::System.Collections.Generic.List<ISO20022.Seev012001.BeneficialOwner1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DlvryDtls""",DlvryDtls),validElement(DlvryDtls),validElement(CertfctnTp),validElement(RcvrId),validList("""BnfclOwnrDtls""",BnfclOwnrDtls),validElement(BnfclOwnrDtls))|

---

## Value ISO20022.Seev012001.CorporateActionCashMovements2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev012001.CashAccount19>||XmlElement()||
|+|PstngAmt|ISO20022.Seev012001.ActiveCurrencyAndAmount||XmlElement()||
|+|PstngDtTm|ISO20022.Seev012001.DateAndDateTimeChoice||XmlElement()||
|+|PstngId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctDtls""",AcctDtls),validList("""AcctDtls""",AcctDtls),validListMax("""AcctDtls""",AcctDtls,2),validElement(AcctDtls),validElement(PstngAmt),validElement(PstngDtTm))|

---

## Value ISO20022.Seev012001.CorporateActionElection3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev012001.CorporateActionSecuritiesMovement2>||XmlElement()||
|+|CshMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev012001.CorporateActionCashMovements2>||XmlElement()||
|+|PropsdRate|Decimal||XmlElement()||
|+|InstdSctiesQtyToRcv|ISO20022.Seev012001.UnitOrFaceAmount1Choice||XmlElement()||
|+|InstdUndrlygSctiesQty|ISO20022.Seev012001.UnitOrFaceAmount1Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|OptnTp|ISO20022.Seev012001.CorporateActionOption1FormatChoice||XmlElement()||
|+|AcctDtls|ISO20022.Seev012001.SecuritiesAccount7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SctiesMvmntDtls""",SctiesMvmntDtls),validElement(SctiesMvmntDtls),validList("""CshMvmntDtls""",CshMvmntDtls),validElement(CshMvmntDtls),validElement(InstdSctiesQtyToRcv),validElement(InstdUndrlygSctiesQty),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""),validElement(OptnTp),validElement(AcctDtls))|

---

## Enum ISO20022.Seev012001.CorporateActionEventProcessingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||DISN|Int32||XmlEnum("""DISN""")||
||GENL|Int32||XmlEnum("""GENL""")||

---

## Value ISO20022.Seev012001.CorporateActionEventProcessingType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev012001.CorporateActionEventType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||WTRC|Int32||XmlEnum("""WTRC""")||
||WRTH|Int32||XmlEnum("""WRTH""")||
||TREC|Int32||XmlEnum("""TREC""")||
||TEND|Int32||XmlEnum("""TEND""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||SPLR|Int32||XmlEnum("""SPLR""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||SMAL|Int32||XmlEnum("""SMAL""")||
||SHPR|Int32||XmlEnum("""SHPR""")||
||RHTS|Int32||XmlEnum("""RHTS""")||
||RHDI|Int32||XmlEnum("""RHDI""")||
||REMK|Int32||XmlEnum("""REMK""")||
||REDO|Int32||XmlEnum("""REDO""")||
||REDM|Int32||XmlEnum("""REDM""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||PRII|Int32||XmlEnum("""PRII""")||
||PRED|Int32||XmlEnum("""PRED""")||
||PPMT|Int32||XmlEnum("""PPMT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PINK|Int32||XmlEnum("""PINK""")||
||PDEF|Int32||XmlEnum("""PDEF""")||
||PCAL|Int32||XmlEnum("""PCAL""")||
||PARI|Int32||XmlEnum("""PARI""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||MRGR|Int32||XmlEnum("""MRGR""")||
||MCAL|Int32||XmlEnum("""MCAL""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCR|Int32||XmlEnum("""INCR""")||
||EXWA|Int32||XmlEnum("""EXWA""")||
||EXTM|Int32||XmlEnum("""EXTM""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||DSCL|Int32||XmlEnum("""DSCL""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DLST|Int32||XmlEnum("""DLST""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||DETI|Int32||XmlEnum("""DETI""")||
||DECR|Int32||XmlEnum("""DECR""")||
||COOP|Int32||XmlEnum("""COOP""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CONS|Int32||XmlEnum("""CONS""")||
||CLSA|Int32||XmlEnum("""CLSA""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||CERT|Int32||XmlEnum("""CERT""")||
||CAPI|Int32||XmlEnum("""CAPI""")||
||CAPG|Int32||XmlEnum("""CAPG""")||
||BRUP|Int32||XmlEnum("""BRUP""")||
||BPUT|Int32||XmlEnum("""BPUT""")||
||BONU|Int32||XmlEnum("""BONU""")||
||BIDS|Int32||XmlEnum("""BIDS""")||
||ATTI|Int32||XmlEnum("""ATTI""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Value ISO20022.Seev012001.CorporateActionEventType2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev012001.CorporateActionInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev012001.FinancialInstrumentDescription3||XmlElement()||
|+|EvtPrcgTp|ISO20022.Seev012001.CorporateActionEventProcessingType1FormatChoice||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev012001.CorporateActionMandatoryVoluntary1FormatChoice||XmlElement()||
|+|EvtTp|ISO20022.Seev012001.CorporateActionEventType2FormatChoice||XmlElement()||
|+|CorpActnPrcgId|String||XmlElement()||
|+|IssrCorpActnId|String||XmlElement()||
|+|AgtId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validElement(EvtPrcgTp),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validElement(AgtId))|

---

## Enum ISO20022.Seev012001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev012001.CorporateActionMandatoryVoluntary1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev012001.CorporateActionOption1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev012001.CorporateActionOptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||QINV|Int32||XmlEnum("""QINV""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||SPLI|Int32||XmlEnum("""SPLI""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||

---

## Value ISO20022.Seev012001.CorporateActionSecuritiesMovement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev012001.SecuritiesAccount9>||XmlElement()||
|+|PstngQty|ISO20022.Seev012001.UnitOrFaceAmount1Choice||XmlElement()||
|+|PstngId|String||XmlElement()||
|+|PstngDtTm|ISO20022.Seev012001.DateAndDateTimeChoice||XmlElement()||
|+|SctyId|ISO20022.Seev012001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctDtls""",AcctDtls),validList("""AcctDtls""",AcctDtls),validListMax("""AcctDtls""",AcctDtls,2),validElement(AcctDtls),validElement(PstngQty),validElement(PstngDtTm),validElement(SctyId))|

---

## Enum ISO20022.Seev012001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Seev012001.DateAndDateTimeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Seev012001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCAElctnAdvc|ISO20022.Seev012001.AgentCAElectionAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCAElctnAdvc))|

---

## Value ISO20022.Seev012001.DocumentIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev012001.ElectionAdviceFunction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCAElctnAmdmntReqId|ISO20022.Seev012001.DocumentIdentification8||XmlElement()||
|+|AgtCAElctnStsAdvcId|ISO20022.Seev012001.DocumentIdentification8||XmlElement()||
|+|PrvsAgtCAElctnAdvcId|ISO20022.Seev012001.DocumentIdentification8||XmlElement()||
|+|ElctnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCAElctnAmdmntReqId),validElement(AgtCAElctnStsAdvcId),validElement(PrvsAgtCAElctnAdvcId))|

---

## Enum ISO20022.Seev012001.ElectionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CHAN|Int32||XmlEnum("""CHAN""")||
||NEWM|Int32||XmlEnum("""NEWM""")||

---

## Value ISO20022.Seev012001.FinancialInstrumentDescription3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|PlcOfListg|String||XmlElement()||
|+|SctyId|ISO20022.Seev012001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4)"""),validElement(SctyId))|

---

## Enum ISO20022.Seev012001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Seev012001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev012001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Seev012001.GenericIdentification16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|IdTp|ISO20022.Seev012001.PersonIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdTp))|

---

## Value ISO20022.Seev012001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev012001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Seev012001.NamePrefix1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MADM|Int32||XmlEnum("""MADM""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Seev012001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev012001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev012001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Seev012001.PersonIdentificationType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev012001.PersonIdentificationType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FINN|Int32||XmlEnum("""FINN""")||
||DRLC|Int32||XmlEnum("""DRLC""")||
||EMID|Int32||XmlEnum("""EMID""")||
||CCPT|Int32||XmlEnum("""CCPT""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## Value ISO20022.Seev012001.PostalAddress1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Seev012001.ProceedsDelivery1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSvcrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|CshAcctId|ISO20022.Seev012001.CashAccountIdentification1Choice||XmlElement()||
|+|SctiesAcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSvcrId),validElement(AcctOwnrId),validElement(CshAcctId),validChoice(AcctSvcrId,AcctOwnrId,CshAcctId,SctiesAcctId))|

---

## Value ISO20022.Seev012001.SecuritiesAccount7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|String||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctOwnrId))|

---

## Value ISO20022.Seev012001.SecuritiesAccount9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyHldgForm|String||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|OptnTp|ISO20022.Seev012001.CorporateActionOption1FormatChoice||XmlElement()||
|+|BalTp|ISO20022.Seev012001.SecuritiesBalanceType10FormatChoice||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev012001.PartyIdentification2Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""),validElement(OptnTp),validElement(BalTp),validElement(AcctOwnrId))|

---

## Enum ISO20022.Seev012001.SecuritiesBalanceType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RREM|Int32||XmlEnum("""RREM""")||
||RDIS|Int32||XmlEnum("""RDIS""")||
||REST|Int32||XmlEnum("""REST""")||
||AVLB|Int32||XmlEnum("""AVLB""")||

---

## Value ISO20022.Seev012001.SecuritiesBalanceType10FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev012001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev012001.SecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|ISO20022.Seev012001.AlternateSecurityIdentification3||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12)"""),validChoice(Desc,OthrId,ISIN))|

---

## Value ISO20022.Seev012001.SimpleIdentificationInformation


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev012001.UnitOrFaceAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|ISO20022.Seev012001.ActiveCurrencyAndAmount||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FaceAmt),validChoice(FaceAmt,Unit))|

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

