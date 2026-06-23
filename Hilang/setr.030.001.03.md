# setr.030.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr030001.AccountIdentification55Choice {
        + PrtryAcct  : ISO20022.Setr030001.SimpleIdentificationInformation2
        + UPIC  : String
        + BBAN  : String
        + IBAN  : String
    }
    ISO20022.Setr030001.AccountIdentification55Choice *-- ISO20022.Setr030001.SimpleIdentificationInformation2
    class ISO20022.Setr030001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Setr030001.AffirmationStatus10Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr030001.AffirmationStatus10Choice *-- ISO20022.Setr030001.GenericIdentification30
    class ISO20022.Setr030001.AffirmationStatus1Code {
        NAFI = 
        AFFI = 
    }
    class ISO20022.Setr030001.AlternatePartyIdentification8 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Setr030001.IdentificationType43Choice
    }
    ISO20022.Setr030001.AlternatePartyIdentification8 *-- ISO20022.Setr030001.IdentificationType43Choice
    class ISO20022.Setr030001.Clearing6 {
        + ClrSgmt  : ISO20022.Setr030001.PartyIdentification243Choice
        + ClrMmb  : global::System.Collections.Generic.List~ISO20022.Setr030001.PartyIdentificationAndAccount219~
    }
    ISO20022.Setr030001.Clearing6 *-- ISO20022.Setr030001.PartyIdentification243Choice
    ISO20022.Setr030001.Clearing6 *-- ISO20022.Setr030001.PartyIdentificationAndAccount219
    class ISO20022.Setr030001.ClearingAccountType1Code {
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Setr030001.ClearingSide1Code {
        BORW = 
        LEND = 
        SELL = 
        BUYI = 
    }
    class ISO20022.Setr030001.ConfirmationParties8 {
        + TradBnfcryPty  : ISO20022.Setr030001.ConfirmationPartyDetails14
        + Lndr  : ISO20022.Setr030001.ConfirmationPartyDetails12
        + Sellr  : ISO20022.Setr030001.ConfirmationPartyDetails12
        + Brrwr  : ISO20022.Setr030001.ConfirmationPartyDetails12
        + Buyr  : ISO20022.Setr030001.ConfirmationPartyDetails12
        + AffrmgPty  : ISO20022.Setr030001.ConfirmationPartyDetails15
    }
    ISO20022.Setr030001.ConfirmationParties8 *-- ISO20022.Setr030001.ConfirmationPartyDetails14
    ISO20022.Setr030001.ConfirmationParties8 *-- ISO20022.Setr030001.ConfirmationPartyDetails12
    ISO20022.Setr030001.ConfirmationParties8 *-- ISO20022.Setr030001.ConfirmationPartyDetails12
    ISO20022.Setr030001.ConfirmationParties8 *-- ISO20022.Setr030001.ConfirmationPartyDetails12
    ISO20022.Setr030001.ConfirmationParties8 *-- ISO20022.Setr030001.ConfirmationPartyDetails12
    ISO20022.Setr030001.ConfirmationParties8 *-- ISO20022.Setr030001.ConfirmationPartyDetails15
    class ISO20022.Setr030001.ConfirmationPartyDetails12 {
        + TradgPtyCpcty  : ISO20022.Setr030001.TradingPartyCapacity4Choice
        + InvstrCpcty  : ISO20022.Setr030001.InvestorCapacity4Choice
        + AddtlInf  : ISO20022.Setr030001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr030001.AlternatePartyIdentification8
        + Id  : ISO20022.Setr030001.PartyIdentification240Choice
    }
    ISO20022.Setr030001.ConfirmationPartyDetails12 *-- ISO20022.Setr030001.TradingPartyCapacity4Choice
    ISO20022.Setr030001.ConfirmationPartyDetails12 *-- ISO20022.Setr030001.InvestorCapacity4Choice
    ISO20022.Setr030001.ConfirmationPartyDetails12 *-- ISO20022.Setr030001.PartyTextInformation5
    ISO20022.Setr030001.ConfirmationPartyDetails12 *-- ISO20022.Setr030001.AlternatePartyIdentification8
    ISO20022.Setr030001.ConfirmationPartyDetails12 *-- ISO20022.Setr030001.PartyIdentification240Choice
    class ISO20022.Setr030001.ConfirmationPartyDetails14 {
        + PtyCpcty  : ISO20022.Setr030001.TradingPartyCapacity3Choice
        + AddtlInf  : ISO20022.Setr030001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr030001.AlternatePartyIdentification8
        + CshDtls  : ISO20022.Setr030001.AccountIdentification55Choice
        + SfkpgAcct  : ISO20022.Setr030001.SecuritiesAccount35
        + Id  : ISO20022.Setr030001.PartyIdentification240Choice
    }
    ISO20022.Setr030001.ConfirmationPartyDetails14 *-- ISO20022.Setr030001.TradingPartyCapacity3Choice
    ISO20022.Setr030001.ConfirmationPartyDetails14 *-- ISO20022.Setr030001.PartyTextInformation5
    ISO20022.Setr030001.ConfirmationPartyDetails14 *-- ISO20022.Setr030001.AlternatePartyIdentification8
    ISO20022.Setr030001.ConfirmationPartyDetails14 *-- ISO20022.Setr030001.AccountIdentification55Choice
    ISO20022.Setr030001.ConfirmationPartyDetails14 *-- ISO20022.Setr030001.SecuritiesAccount35
    ISO20022.Setr030001.ConfirmationPartyDetails14 *-- ISO20022.Setr030001.PartyIdentification240Choice
    class ISO20022.Setr030001.ConfirmationPartyDetails15 {
        + AddtlInf  : ISO20022.Setr030001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr030001.AlternatePartyIdentification8
        + CshDtls  : ISO20022.Setr030001.AccountIdentification55Choice
        + SfkpgAcct  : ISO20022.Setr030001.SecuritiesAccount35
        + Id  : ISO20022.Setr030001.PartyIdentification240Choice
    }
    ISO20022.Setr030001.ConfirmationPartyDetails15 *-- ISO20022.Setr030001.PartyTextInformation5
    ISO20022.Setr030001.ConfirmationPartyDetails15 *-- ISO20022.Setr030001.AlternatePartyIdentification8
    ISO20022.Setr030001.ConfirmationPartyDetails15 *-- ISO20022.Setr030001.AccountIdentification55Choice
    ISO20022.Setr030001.ConfirmationPartyDetails15 *-- ISO20022.Setr030001.SecuritiesAccount35
    ISO20022.Setr030001.ConfirmationPartyDetails15 *-- ISO20022.Setr030001.PartyIdentification240Choice
    class ISO20022.Setr030001.DocumentNumber17Choice {
        + PrtryNb  : ISO20022.Setr030001.GenericIdentification30
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Setr030001.DocumentNumber17Choice *-- ISO20022.Setr030001.GenericIdentification30
    class ISO20022.Setr030001.Eligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Setr030001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr030001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr030001.IdentificationReference15Choice {
        + UnqTxIdr  : String
        + CollTxId  : String
        + CmplcId  : String
        + CmonId  : String
        + IndxId  : String
        + ScndryAllcnId  : String
        + IndvAllcnId  : String
        + AllcnId  : String
        + BlckId  : String
        + PoolId  : String
        + ClntOrdrLkId  : String
        + MktInfrstrctrTxId  : String
        + ExctgPtyTxId  : String
        + InstgPtyTxId  : String
    }
    class ISO20022.Setr030001.IdentificationType43Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Setr030001.IdentificationType43Choice *-- ISO20022.Setr030001.GenericIdentification36
    class ISO20022.Setr030001.InvestorCapacity4Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr030001.InvestorCapacity4Choice *-- ISO20022.Setr030001.GenericIdentification30
    class ISO20022.Setr030001.Linkages76 {
        + Ref  : ISO20022.Setr030001.IdentificationReference15Choice
        + MsgNb  : ISO20022.Setr030001.DocumentNumber17Choice
    }
    ISO20022.Setr030001.Linkages76 *-- ISO20022.Setr030001.IdentificationReference15Choice
    ISO20022.Setr030001.Linkages76 *-- ISO20022.Setr030001.DocumentNumber17Choice
    class ISO20022.Setr030001.NameAndAddress13 {
        + Adr  : ISO20022.Setr030001.PostalAddress8
        + Nm  : String
    }
    ISO20022.Setr030001.NameAndAddress13 *-- ISO20022.Setr030001.PostalAddress8
    class ISO20022.Setr030001.PartyIdentification240Choice {
        + NmAndAdr  : ISO20022.Setr030001.NameAndAddress13
        + PrtryId  : ISO20022.Setr030001.GenericIdentification36
        + BIC  : String
    }
    ISO20022.Setr030001.PartyIdentification240Choice *-- ISO20022.Setr030001.NameAndAddress13
    ISO20022.Setr030001.PartyIdentification240Choice *-- ISO20022.Setr030001.GenericIdentification36
    class ISO20022.Setr030001.PartyIdentification243Choice {
        + PrtryId  : ISO20022.Setr030001.GenericIdentification30
        + BIC  : String
    }
    ISO20022.Setr030001.PartyIdentification243Choice *-- ISO20022.Setr030001.GenericIdentification30
    class ISO20022.Setr030001.PartyIdentificationAndAccount219 {
        + AddtlInf  : ISO20022.Setr030001.PartyTextInformation1
        + PrcgId  : String
        + ClrAcct  : ISO20022.Setr030001.SecuritiesAccount20
        + Sd  : String
        + AltrnId  : ISO20022.Setr030001.AlternatePartyIdentification8
        + Id  : ISO20022.Setr030001.PartyIdentification240Choice
    }
    ISO20022.Setr030001.PartyIdentificationAndAccount219 *-- ISO20022.Setr030001.PartyTextInformation1
    ISO20022.Setr030001.PartyIdentificationAndAccount219 *-- ISO20022.Setr030001.SecuritiesAccount20
    ISO20022.Setr030001.PartyIdentificationAndAccount219 *-- ISO20022.Setr030001.AlternatePartyIdentification8
    ISO20022.Setr030001.PartyIdentificationAndAccount219 *-- ISO20022.Setr030001.PartyIdentification240Choice
    class ISO20022.Setr030001.PartyTextInformation1 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Setr030001.PartyTextInformation5 {
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Setr030001.PostalAddress8 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Setr030001.PurposeCode9Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr030001.PurposeCode9Choice *-- ISO20022.Setr030001.GenericIdentification30
    class ISO20022.Setr030001.SecuritiesAccount20 {
        + Nm  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Setr030001.SecuritiesAccount35 {
        + Nm  : String
        + Tp  : ISO20022.Setr030001.PurposeCode9Choice
        + Id  : String
    }
    ISO20022.Setr030001.SecuritiesAccount35 *-- ISO20022.Setr030001.PurposeCode9Choice
    class ISO20022.Setr030001.SecuritiesAccountPurposeType1Code {
        PHYS = 
        DVPA = 
        CEND = 
        ABRD = 
        SHOR = 
        MARG = 
    }
    class ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Setr030001.SupplementaryData1~
        # ConfPties  : global::System.Collections.Generic.List~ISO20022.Setr030001.ConfirmationParties8~
        # ClrDtls  : ISO20022.Setr030001.Clearing6
        # Sts  : ISO20022.Setr030001.StatusAndReason46
        # Refs  : global::System.Collections.Generic.List~ISO20022.Setr030001.Linkages76~
        # Id  : ISO20022.Setr030001.TransactiontIdentification4
    }
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.SupplementaryData1
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.ConfirmationParties8
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.Clearing6
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.StatusAndReason46
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.Linkages76
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.TransactiontIdentification4
    class ISO20022.Setr030001.SimpleIdentificationInformation2 {
        + Id  : String
    }
    class ISO20022.Setr030001.StatusAndReason46 {
        + AddtlRsnInf  : String
        + UaffrmdRsn  : ISO20022.Setr030001.UnaffirmedReason3Choice
        + AffirmSts  : ISO20022.Setr030001.AffirmationStatus10Choice
    }
    ISO20022.Setr030001.StatusAndReason46 *-- ISO20022.Setr030001.UnaffirmedReason3Choice
    ISO20022.Setr030001.StatusAndReason46 *-- ISO20022.Setr030001.AffirmationStatus10Choice
    class ISO20022.Setr030001.SupplementaryData1 {
        + Envlp  : ISO20022.Setr030001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Setr030001.SupplementaryData1 *-- ISO20022.Setr030001.SupplementaryDataEnvelope1
    class ISO20022.Setr030001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Setr030001.TradingCapacity4Code {
        TAGT = 
        SINT = 
        RMKT = 
        MLTF = 
        MKTM = 
        INFI = 
        BAGN = 
        PRAG = 
        OAGN = 
        CAGN = 
        AGEN = 
        PROP = 
        RISP = 
        CPRN = 
        PRIN = 
    }
    class ISO20022.Setr030001.TradingCapacity6Code {
        PRIN = 
        PRAG = 
        OAGN = 
        CPRN = 
        CAGN = 
        BAGN = 
        AGEN = 
    }
    class ISO20022.Setr030001.TradingPartyCapacity3Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Setr030001.TradingPartyCapacity3Choice *-- ISO20022.Setr030001.GenericIdentification36
    class ISO20022.Setr030001.TradingPartyCapacity4Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr030001.TradingPartyCapacity4Choice *-- ISO20022.Setr030001.GenericIdentification30
    class ISO20022.Setr030001.TransactiontIdentification4 {
        + TxId  : String
    }
    class ISO20022.Setr030001.TypeOfIdentification2Code {
        TXID = 
        FIIN = 
        CORP = 
        CHTY = 
        ARNU = 
    }
    class ISO20022.Setr030001.UnaffirmedReason1Code {
        NAFF = 
    }
    class ISO20022.Setr030001.UnaffirmedReason3Choice {
        + Prtry  : ISO20022.Setr030001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr030001.UnaffirmedReason3Choice *-- ISO20022.Setr030001.GenericIdentification30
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

## Value ISO20022.Setr030001.AccountIdentification55Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryAcct|ISO20022.Setr030001.SimpleIdentificationInformation2||XmlElement()||
|+|UPIC|String||XmlElement()||
|+|BBAN|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryAcct),validPattern("""UPIC""",UPIC,"""[0-9]{8,17}"""),validPattern("""BBAN""",BBAN,"""[a-zA-Z0-9]{1,30}"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(PrtryAcct,UPIC,BBAN,IBAN))|

---

## Enum ISO20022.Setr030001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Setr030001.AffirmationStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr030001.AffirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NAFI|Int32||XmlEnum("""NAFI""")||
||AFFI|Int32||XmlEnum("""AFFI""")||

---

## Value ISO20022.Setr030001.AlternatePartyIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Setr030001.IdentificationType43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Setr030001.Clearing6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClrSgmt|ISO20022.Setr030001.PartyIdentification243Choice||XmlElement()||
|+|ClrMmb|global::System.Collections.Generic.List<ISO20022.Setr030001.PartyIdentificationAndAccount219>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrSgmt),validRequired("""ClrMmb""",ClrMmb),validList("""ClrMmb""",ClrMmb),validElement(ClrMmb))|

---

## Enum ISO20022.Setr030001.ClearingAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Enum ISO20022.Setr030001.ClearingSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BORW|Int32||XmlEnum("""BORW""")||
||LEND|Int32||XmlEnum("""LEND""")||
||SELL|Int32||XmlEnum("""SELL""")||
||BUYI|Int32||XmlEnum("""BUYI""")||

---

## Value ISO20022.Setr030001.ConfirmationParties8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradBnfcryPty|ISO20022.Setr030001.ConfirmationPartyDetails14||XmlElement()||
|+|Lndr|ISO20022.Setr030001.ConfirmationPartyDetails12||XmlElement()||
|+|Sellr|ISO20022.Setr030001.ConfirmationPartyDetails12||XmlElement()||
|+|Brrwr|ISO20022.Setr030001.ConfirmationPartyDetails12||XmlElement()||
|+|Buyr|ISO20022.Setr030001.ConfirmationPartyDetails12||XmlElement()||
|+|AffrmgPty|ISO20022.Setr030001.ConfirmationPartyDetails15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TradBnfcryPty),validElement(Lndr),validElement(Sellr),validElement(Brrwr),validElement(Buyr),validElement(AffrmgPty))|

---

## Value ISO20022.Setr030001.ConfirmationPartyDetails12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradgPtyCpcty|ISO20022.Setr030001.TradingPartyCapacity4Choice||XmlElement()||
|+|InvstrCpcty|ISO20022.Setr030001.InvestorCapacity4Choice||XmlElement()||
|+|AddtlInf|ISO20022.Setr030001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr030001.AlternatePartyIdentification8||XmlElement()||
|+|Id|ISO20022.Setr030001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TradgPtyCpcty),validElement(InvstrCpcty),validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Setr030001.ConfirmationPartyDetails14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Setr030001.TradingPartyCapacity3Choice||XmlElement()||
|+|AddtlInf|ISO20022.Setr030001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr030001.AlternatePartyIdentification8||XmlElement()||
|+|CshDtls|ISO20022.Setr030001.AccountIdentification55Choice||XmlElement()||
|+|SfkpgAcct|ISO20022.Setr030001.SecuritiesAccount35||XmlElement()||
|+|Id|ISO20022.Setr030001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(AddtlInf),validElement(AltrnId),validElement(CshDtls),validElement(SfkpgAcct),validElement(Id))|

---

## Value ISO20022.Setr030001.ConfirmationPartyDetails15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Setr030001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr030001.AlternatePartyIdentification8||XmlElement()||
|+|CshDtls|ISO20022.Setr030001.AccountIdentification55Choice||XmlElement()||
|+|SfkpgAcct|ISO20022.Setr030001.SecuritiesAccount35||XmlElement()||
|+|Id|ISO20022.Setr030001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(AltrnId),validElement(CshDtls),validElement(SfkpgAcct),validElement(Id))|

---

## Type ISO20022.Setr030001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesTradConfRspn|ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesTradConfRspn))|

---

## Value ISO20022.Setr030001.DocumentNumber17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Enum ISO20022.Setr030001.Eligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Setr030001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Setr030001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr030001.IdentificationReference15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnqTxIdr|String||XmlElement()||
|+|CollTxId|String||XmlElement()||
|+|CmplcId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|IndxId|String||XmlElement()||
|+|ScndryAllcnId|String||XmlElement()||
|+|IndvAllcnId|String||XmlElement()||
|+|AllcnId|String||XmlElement()||
|+|BlckId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|ClntOrdrLkId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|ExctgPtyTxId|String||XmlElement()||
|+|InstgPtyTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18}[0-9]{2}[A-Z0-9]{0,32}"""),validChoice(UnqTxIdr,CollTxId,CmplcId,CmonId,IndxId,ScndryAllcnId,IndvAllcnId,AllcnId,BlckId,PoolId,ClntOrdrLkId,MktInfrstrctrTxId,ExctgPtyTxId,InstgPtyTxId))|

---

## Value ISO20022.Setr030001.IdentificationType43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr030001.InvestorCapacity4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr030001.Linkages76


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|ISO20022.Setr030001.IdentificationReference15Choice||XmlElement()||
|+|MsgNb|ISO20022.Setr030001.DocumentNumber17Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ref),validElement(MsgNb))|

---

## Value ISO20022.Setr030001.NameAndAddress13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr030001.PostalAddress8||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Setr030001.PartyIdentification240Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr030001.NameAndAddress13||XmlElement()||
|+|PrtryId|ISO20022.Setr030001.GenericIdentification36||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,BIC))|

---

## Value ISO20022.Setr030001.PartyIdentification243Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,BIC))|

---

## Value ISO20022.Setr030001.PartyIdentificationAndAccount219


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Setr030001.PartyTextInformation1||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|ClrAcct|ISO20022.Setr030001.SecuritiesAccount20||XmlElement()||
|+|Sd|String||XmlElement()||
|+|AltrnId|ISO20022.Setr030001.AlternatePartyIdentification8||XmlElement()||
|+|Id|ISO20022.Setr030001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(ClrAcct),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Setr030001.PartyTextInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr030001.PartyTextInformation5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr030001.PostalAddress8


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Setr030001.PurposeCode9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr030001.SecuritiesAccount20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr030001.SecuritiesAccount35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Setr030001.PurposeCode9Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Setr030001.SecuritiesAccountPurposeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHYS|Int32||XmlEnum("""PHYS""")||
||DVPA|Int32||XmlEnum("""DVPA""")||
||CEND|Int32||XmlEnum("""CEND""")||
||ABRD|Int32||XmlEnum("""ABRD""")||
||SHOR|Int32||XmlEnum("""SHOR""")||
||MARG|Int32||XmlEnum("""MARG""")||

---

## Entity ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Setr030001.SupplementaryData1>||XmlElement()||
|#|ConfPties|global::System.Collections.Generic.List<ISO20022.Setr030001.ConfirmationParties8>||XmlElement()||
|#|ClrDtls|ISO20022.Setr030001.Clearing6||XmlElement()||
|#|Sts|ISO20022.Setr030001.StatusAndReason46||XmlElement()||
|#|Refs|global::System.Collections.Generic.List<ISO20022.Setr030001.Linkages76>||XmlElement()||
|#|Id|ISO20022.Setr030001.TransactiontIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""ConfPties""",ConfPties),validElement(ConfPties),validElement(ClrDtls),validElement(Sts),validRequired("""Refs""",Refs),validList("""Refs""",Refs),validElement(Refs),validElement(Id))|

---

## Value ISO20022.Setr030001.SimpleIdentificationInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr030001.StatusAndReason46


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|UaffrmdRsn|ISO20022.Setr030001.UnaffirmedReason3Choice||XmlElement()||
|+|AffirmSts|ISO20022.Setr030001.AffirmationStatus10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UaffrmdRsn),validElement(AffirmSts))|

---

## Value ISO20022.Setr030001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Setr030001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Setr030001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Setr030001.TradingCapacity4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAGT|Int32||XmlEnum("""TAGT""")||
||SINT|Int32||XmlEnum("""SINT""")||
||RMKT|Int32||XmlEnum("""RMKT""")||
||MLTF|Int32||XmlEnum("""MLTF""")||
||MKTM|Int32||XmlEnum("""MKTM""")||
||INFI|Int32||XmlEnum("""INFI""")||
||BAGN|Int32||XmlEnum("""BAGN""")||
||PRAG|Int32||XmlEnum("""PRAG""")||
||OAGN|Int32||XmlEnum("""OAGN""")||
||CAGN|Int32||XmlEnum("""CAGN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||
||PROP|Int32||XmlEnum("""PROP""")||
||RISP|Int32||XmlEnum("""RISP""")||
||CPRN|Int32||XmlEnum("""CPRN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Enum ISO20022.Setr030001.TradingCapacity6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIN|Int32||XmlEnum("""PRIN""")||
||PRAG|Int32||XmlEnum("""PRAG""")||
||OAGN|Int32||XmlEnum("""OAGN""")||
||CPRN|Int32||XmlEnum("""CPRN""")||
||CAGN|Int32||XmlEnum("""CAGN""")||
||BAGN|Int32||XmlEnum("""BAGN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Value ISO20022.Setr030001.TradingPartyCapacity3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr030001.TradingPartyCapacity4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr030001.TransactiontIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Setr030001.TypeOfIdentification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CHTY|Int32||XmlEnum("""CHTY""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## Enum ISO20022.Setr030001.UnaffirmedReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NAFF|Int32||XmlEnum("""NAFF""")||

---

## Value ISO20022.Setr030001.UnaffirmedReason3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr030001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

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

