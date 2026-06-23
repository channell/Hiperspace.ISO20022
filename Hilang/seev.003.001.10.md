# seev.003.001.10
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev003001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev003001.DateAndPlaceOfBirth2 {
        + CtryOfBirth  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + BirthDt  : DateTime
    }
    class ISO20022.Seev003001.EligibilityDates1 {
        + EntitlmntFxgDt  : DateTime
    }
    class ISO20022.Seev003001.EligiblePosition19 {
        + RghtsHldr  : global::System.Collections.Generic.List~ISO20022.Seev003001.PartyIdentification270~
        + HldgBal  : global::System.Collections.Generic.List~ISO20022.Seev003001.HoldingBalance14~
        + AcctOwnr  : ISO20022.Seev003001.PartyIdentification241
        + BlckChainAdrOrWllt  : String
        + AcctId  : String
    }
    ISO20022.Seev003001.EligiblePosition19 *-- ISO20022.Seev003001.PartyIdentification270
    ISO20022.Seev003001.EligiblePosition19 *-- ISO20022.Seev003001.HoldingBalance14
    ISO20022.Seev003001.EligiblePosition19 *-- ISO20022.Seev003001.PartyIdentification241
    class ISO20022.Seev003001.FinancialInstrumentQuantity45Choice {
        + DgtlTknUnit  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev003001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev003001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev003001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev003001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev003001.GenericIdentification30
    }
    ISO20022.Seev003001.GenericIdentification78 *-- ISO20022.Seev003001.GenericIdentification30
    class ISO20022.Seev003001.HoldingBalance14 {
        + Dt  : DateTime
        + SfkpgPlc  : ISO20022.Seev003001.SafekeepingPlaceFormat42Choice
        + BalTp  : String
        + Bal  : ISO20022.Seev003001.SignedQuantityFormat14
    }
    ISO20022.Seev003001.HoldingBalance14 *-- ISO20022.Seev003001.SafekeepingPlaceFormat42Choice
    ISO20022.Seev003001.HoldingBalance14 *-- ISO20022.Seev003001.SignedQuantityFormat14
    class ISO20022.Seev003001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev003001.IdentificationType45Choice {
        + Prtry  : ISO20022.Seev003001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev003001.IdentificationType45Choice *-- ISO20022.Seev003001.GenericIdentification30
    class ISO20022.Seev003001.MeetingEntitlementNotificationV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev003001.SupplementaryData1~
        # Prxy  : ISO20022.Seev003001.PartyIdentification232Choice
        # MtgAttndee  : ISO20022.Seev003001.PartyIdentification232Choice
        # Elgblty  : ISO20022.Seev003001.EligibilityDates1
        # Scty  : global::System.Collections.Generic.List~ISO20022.Seev003001.SecurityPosition21~
        # Issr  : ISO20022.Seev003001.PartyIdentification129Choice
        # MtgRef  : ISO20022.Seev003001.MeetingReference10
        # PrvsEntitlmntNtfctnId  : String
        # NtfctnTp  : String
    }
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.SupplementaryData1
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.PartyIdentification232Choice
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.PartyIdentification232Choice
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.EligibilityDates1
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.SecurityPosition21
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.PartyIdentification129Choice
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.MeetingReference10
    class ISO20022.Seev003001.MeetingReference10 {
        + Issr  : ISO20022.Seev003001.PartyIdentification129Choice
        + Lctn  : global::System.Collections.Generic.List~ISO20022.Seev003001.PostalAddress1~
        + Clssfctn  : ISO20022.Seev003001.MeetingTypeClassification2Choice
        + Tp  : String
        + MtgDtAndTm  : DateTime
        + IssrMtgId  : String
        + MtgId  : String
    }
    ISO20022.Seev003001.MeetingReference10 *-- ISO20022.Seev003001.PartyIdentification129Choice
    ISO20022.Seev003001.MeetingReference10 *-- ISO20022.Seev003001.PostalAddress1
    ISO20022.Seev003001.MeetingReference10 *-- ISO20022.Seev003001.MeetingTypeClassification2Choice
    class ISO20022.Seev003001.MeetingType4Code {
        CMET = 
        BMET = 
        SPCL = 
        MIXD = 
        GMET = 
        XMET = 
    }
    class ISO20022.Seev003001.MeetingTypeClassification2Choice {
        + Prtry  : ISO20022.Seev003001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev003001.MeetingTypeClassification2Choice *-- ISO20022.Seev003001.GenericIdentification13
    class ISO20022.Seev003001.MeetingTypeClassification2Code {
        VRHI = 
        OMET = 
        ISSU = 
        CLAS = 
        AMET = 
    }
    class ISO20022.Seev003001.NameAndAddress5 {
        + Adr  : ISO20022.Seev003001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev003001.NameAndAddress5 *-- ISO20022.Seev003001.PostalAddress1
    class ISO20022.Seev003001.NamePrefix2Code {
        MIKS = 
        MIST = 
        MISS = 
        MADM = 
        DOCT = 
    }
    class ISO20022.Seev003001.NaturalPersonIdentification1 {
        + IdTp  : ISO20022.Seev003001.IdentificationType45Choice
        + Id  : String
    }
    ISO20022.Seev003001.NaturalPersonIdentification1 *-- ISO20022.Seev003001.IdentificationType45Choice
    class ISO20022.Seev003001.NotificationType2Code {
        REPL = 
        NEWM = 
    }
    class ISO20022.Seev003001.OrganisationIdentification5 {
        + RegrNm  : String
        + RegnNb  : String
    }
    class ISO20022.Seev003001.OtherIdentification1 {
        + Tp  : ISO20022.Seev003001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev003001.OtherIdentification1 *-- ISO20022.Seev003001.IdentificationSource3Choice
    class ISO20022.Seev003001.PartyAdditionalIdentification2Choice {
        + RegnId  : ISO20022.Seev003001.OrganisationIdentification5
        + BirthDt  : DateTime
    }
    ISO20022.Seev003001.PartyAdditionalIdentification2Choice *-- ISO20022.Seev003001.OrganisationIdentification5
    class ISO20022.Seev003001.PartyIdentification129Choice {
        + LEI  : String
        + NmAndAdr  : ISO20022.Seev003001.NameAndAddress5
        + PrtryId  : ISO20022.Seev003001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev003001.PartyIdentification129Choice *-- ISO20022.Seev003001.NameAndAddress5
    ISO20022.Seev003001.PartyIdentification129Choice *-- ISO20022.Seev003001.GenericIdentification36
    class ISO20022.Seev003001.PartyIdentification198Choice {
        + PrtryId  : ISO20022.Seev003001.GenericIdentification36
        + ClntId  : String
        + AnyBIC  : String
        + LEI  : String
        + NtlRegnNb  : String
    }
    ISO20022.Seev003001.PartyIdentification198Choice *-- ISO20022.Seev003001.GenericIdentification36
    class ISO20022.Seev003001.PartyIdentification221 {
        + Id  : ISO20022.Seev003001.PartyIdentification198Choice
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev003001.PersonName2
    }
    ISO20022.Seev003001.PartyIdentification221 *-- ISO20022.Seev003001.PartyIdentification198Choice
    ISO20022.Seev003001.PartyIdentification221 *-- ISO20022.Seev003001.PersonName2
    class ISO20022.Seev003001.PartyIdentification231Choice {
        + NtrlPrsn  : global::System.Collections.Generic.List~ISO20022.Seev003001.PartyIdentification238~
        + LglPrsn  : ISO20022.Seev003001.PartyIdentification221
    }
    ISO20022.Seev003001.PartyIdentification231Choice *-- ISO20022.Seev003001.PartyIdentification238
    ISO20022.Seev003001.PartyIdentification231Choice *-- ISO20022.Seev003001.PartyIdentification221
    class ISO20022.Seev003001.PartyIdentification232Choice {
        + NtrlPrsn  : ISO20022.Seev003001.PartyIdentification238
        + LglPrsn  : ISO20022.Seev003001.PartyIdentification221
    }
    ISO20022.Seev003001.PartyIdentification232Choice *-- ISO20022.Seev003001.PartyIdentification238
    ISO20022.Seev003001.PartyIdentification232Choice *-- ISO20022.Seev003001.PartyIdentification221
    class ISO20022.Seev003001.PartyIdentification238 {
        + DtAndPlcOfBirth  : ISO20022.Seev003001.DateAndPlaceOfBirth2
        + Ntlty  : String
        + Id  : ISO20022.Seev003001.NaturalPersonIdentification1
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev003001.PersonName3
    }
    ISO20022.Seev003001.PartyIdentification238 *-- ISO20022.Seev003001.DateAndPlaceOfBirth2
    ISO20022.Seev003001.PartyIdentification238 *-- ISO20022.Seev003001.NaturalPersonIdentification1
    ISO20022.Seev003001.PartyIdentification238 *-- ISO20022.Seev003001.PersonName3
    class ISO20022.Seev003001.PartyIdentification241 {
        + AddtlIdInf  : ISO20022.Seev003001.PartyAdditionalIdentification2Choice
        + Id  : ISO20022.Seev003001.PartyIdentification231Choice
    }
    ISO20022.Seev003001.PartyIdentification241 *-- ISO20022.Seev003001.PartyAdditionalIdentification2Choice
    ISO20022.Seev003001.PartyIdentification241 *-- ISO20022.Seev003001.PartyIdentification231Choice
    class ISO20022.Seev003001.PartyIdentification246Choice {
        + NtrlPrsn  : global::System.Collections.Generic.List~ISO20022.Seev003001.PartyIdentification250~
        + LglPrsn  : ISO20022.Seev003001.PartyIdentification269
    }
    ISO20022.Seev003001.PartyIdentification246Choice *-- ISO20022.Seev003001.PartyIdentification250
    ISO20022.Seev003001.PartyIdentification246Choice *-- ISO20022.Seev003001.PartyIdentification269
    class ISO20022.Seev003001.PartyIdentification250 {
        + CpnyRegrShrhldrId  : String
        + DtAndPlcOfBirth  : ISO20022.Seev003001.DateAndPlaceOfBirth2
        + Ntlty  : String
        + Id  : ISO20022.Seev003001.NaturalPersonIdentification1
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev003001.PersonName3
    }
    ISO20022.Seev003001.PartyIdentification250 *-- ISO20022.Seev003001.DateAndPlaceOfBirth2
    ISO20022.Seev003001.PartyIdentification250 *-- ISO20022.Seev003001.NaturalPersonIdentification1
    ISO20022.Seev003001.PartyIdentification250 *-- ISO20022.Seev003001.PersonName3
    class ISO20022.Seev003001.PartyIdentification269 {
        + CtryOfIncorprtn  : String
        + CpnyRegrShrhldrId  : String
        + Id  : ISO20022.Seev003001.PartyIdentification198Choice
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev003001.PersonName2
    }
    ISO20022.Seev003001.PartyIdentification269 *-- ISO20022.Seev003001.PartyIdentification198Choice
    ISO20022.Seev003001.PartyIdentification269 *-- ISO20022.Seev003001.PersonName2
    class ISO20022.Seev003001.PartyIdentification270 {
        + AddtlIdInf  : ISO20022.Seev003001.PartyAdditionalIdentification2Choice
        + Id  : ISO20022.Seev003001.PartyIdentification246Choice
    }
    ISO20022.Seev003001.PartyIdentification270 *-- ISO20022.Seev003001.PartyAdditionalIdentification2Choice
    ISO20022.Seev003001.PartyIdentification270 *-- ISO20022.Seev003001.PartyIdentification246Choice
    class ISO20022.Seev003001.PersonName2 {
        + Adr  : ISO20022.Seev003001.PostalAddress26
        + Nm  : String
    }
    ISO20022.Seev003001.PersonName2 *-- ISO20022.Seev003001.PostalAddress26
    class ISO20022.Seev003001.PersonName3 {
        + Adr  : ISO20022.Seev003001.PostalAddress26
        + Srnm  : String
        + FrstNm  : String
        + NmPrfx  : String
    }
    ISO20022.Seev003001.PersonName3 *-- ISO20022.Seev003001.PostalAddress26
    class ISO20022.Seev003001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev003001.PostalAddress26 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + PstBx  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev003001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev003001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev003001.SafekeepingPlaceFormat42Choice {
        + Prtry  : ISO20022.Seev003001.GenericIdentification78
        + TpAndId  : ISO20022.Seev003001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev003001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Seev003001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev003001.GenericIdentification78
    ISO20022.Seev003001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev003001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev003001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev003001.SafekeepingPlaceTypeAndText6
    class ISO20022.Seev003001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev003001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev003001.SecuritiesEntryType2Code {
        REGO = 
        INBA = 
        UNBA = 
        COLO = 
        COLI = 
        TRAD = 
        SPOS = 
        LOAN = 
        BORR = 
        SETD = 
        NOMI = 
        PENR = 
        PEND = 
        ELIG = 
        BLOK = 
    }
    class ISO20022.Seev003001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev003001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev003001.SecurityIdentification19 *-- ISO20022.Seev003001.OtherIdentification1
    class ISO20022.Seev003001.SecurityPosition21 {
        + Pos  : global::System.Collections.Generic.List~ISO20022.Seev003001.EligiblePosition19~
        + FinInstrmId  : ISO20022.Seev003001.SecurityIdentification19
    }
    ISO20022.Seev003001.SecurityPosition21 *-- ISO20022.Seev003001.EligiblePosition19
    ISO20022.Seev003001.SecurityPosition21 *-- ISO20022.Seev003001.SecurityIdentification19
    class ISO20022.Seev003001.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev003001.SignedQuantityFormat14 {
        + Qty  : ISO20022.Seev003001.FinancialInstrumentQuantity45Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev003001.SignedQuantityFormat14 *-- ISO20022.Seev003001.FinancialInstrumentQuantity45Choice
    class ISO20022.Seev003001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev003001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev003001.SupplementaryData1 *-- ISO20022.Seev003001.SupplementaryDataEnvelope1
    class ISO20022.Seev003001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Seev003001.TypeOfIdentification4Code {
        TXID = 
        SOCS = 
        CCPT = 
        NRIN = 
        IDCD = 
        DRLC = 
        CORP = 
        CUST = 
        ARNU = 
    }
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

## Enum ISO20022.Seev003001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Seev003001.DateAndPlaceOfBirth2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfBirth|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2}"""))|

---

## Type ISO20022.Seev003001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MtgEntitlmntNtfctn|ISO20022.Seev003001.MeetingEntitlementNotificationV10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MtgEntitlmntNtfctn))|

---

## Value ISO20022.Seev003001.EligibilityDates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EntitlmntFxgDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev003001.EligiblePosition19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RghtsHldr|global::System.Collections.Generic.List<ISO20022.Seev003001.PartyIdentification270>||XmlElement()||
|+|HldgBal|global::System.Collections.Generic.List<ISO20022.Seev003001.HoldingBalance14>||XmlElement()||
|+|AcctOwnr|ISO20022.Seev003001.PartyIdentification241||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RghtsHldr""",RghtsHldr),validListMax("""RghtsHldr""",RghtsHldr,250),validElement(RghtsHldr),validList("""HldgBal""",HldgBal),validListMax("""HldgBal""",HldgBal,15),validElement(HldgBal),validElement(AcctOwnr))|

---

## Value ISO20022.Seev003001.FinancialInstrumentQuantity45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,FaceAmt,Unit))|

---

## Value ISO20022.Seev003001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4}"""))|

---

## Value ISO20022.Seev003001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Seev003001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev003001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev003001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev003001.HoldingBalance14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dt|DateTime||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev003001.SafekeepingPlaceFormat42Choice||XmlElement()||
|+|BalTp|String||XmlElement()||
|+|Bal|ISO20022.Seev003001.SignedQuantityFormat14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validElement(Bal))|

---

## Value ISO20022.Seev003001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev003001.IdentificationType45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev003001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Entity ISO20022.Seev003001.MeetingEntitlementNotificationV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev003001.SupplementaryData1>||XmlElement()||
|#|Prxy|ISO20022.Seev003001.PartyIdentification232Choice||XmlElement()||
|#|MtgAttndee|ISO20022.Seev003001.PartyIdentification232Choice||XmlElement()||
|#|Elgblty|ISO20022.Seev003001.EligibilityDates1||XmlElement()||
|#|Scty|global::System.Collections.Generic.List<ISO20022.Seev003001.SecurityPosition21>||XmlElement()||
|#|Issr|ISO20022.Seev003001.PartyIdentification129Choice||XmlElement()||
|#|MtgRef|ISO20022.Seev003001.MeetingReference10||XmlElement()||
|#|PrvsEntitlmntNtfctnId|String||XmlElement()||
|#|NtfctnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Prxy),validElement(MtgAttndee),validElement(Elgblty),validRequired("""Scty""",Scty),validList("""Scty""",Scty),validListMax("""Scty""",Scty,200),validElement(Scty),validElement(Issr),validElement(MtgRef))|

---

## Value ISO20022.Seev003001.MeetingReference10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|ISO20022.Seev003001.PartyIdentification129Choice||XmlElement()||
|+|Lctn|global::System.Collections.Generic.List<ISO20022.Seev003001.PostalAddress1>||XmlElement()||
|+|Clssfctn|ISO20022.Seev003001.MeetingTypeClassification2Choice||XmlElement()||
|+|Tp|String||XmlElement()||
|+|MtgDtAndTm|DateTime||XmlElement()||
|+|IssrMtgId|String||XmlElement()||
|+|MtgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr),validList("""Lctn""",Lctn),validListMax("""Lctn""",Lctn,5),validElement(Lctn),validElement(Clssfctn))|

---

## Enum ISO20022.Seev003001.MeetingType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMET|Int32||XmlEnum("""CMET""")||
||BMET|Int32||XmlEnum("""BMET""")||
||SPCL|Int32||XmlEnum("""SPCL""")||
||MIXD|Int32||XmlEnum("""MIXD""")||
||GMET|Int32||XmlEnum("""GMET""")||
||XMET|Int32||XmlEnum("""XMET""")||

---

## Value ISO20022.Seev003001.MeetingTypeClassification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev003001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev003001.MeetingTypeClassification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VRHI|Int32||XmlEnum("""VRHI""")||
||OMET|Int32||XmlEnum("""OMET""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||CLAS|Int32||XmlEnum("""CLAS""")||
||AMET|Int32||XmlEnum("""AMET""")||

---

## Value ISO20022.Seev003001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev003001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Seev003001.NamePrefix2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MIKS|Int32||XmlEnum("""MIKS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MADM|Int32||XmlEnum("""MADM""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Seev003001.NaturalPersonIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|ISO20022.Seev003001.IdentificationType45Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdTp))|

---

## Enum ISO20022.Seev003001.NotificationType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REPL|Int32||XmlEnum("""REPL""")||
||NEWM|Int32||XmlEnum("""NEWM""")||

---

## Value ISO20022.Seev003001.OrganisationIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegrNm|String||XmlElement()||
|+|RegnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev003001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev003001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev003001.PartyAdditionalIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnId|ISO20022.Seev003001.OrganisationIdentification5||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RegnId),validChoice(RegnId,BirthDt))|

---

## Value ISO20022.Seev003001.PartyIdentification129Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev003001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev003001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(LEI,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Seev003001.PartyIdentification198Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev003001.GenericIdentification36||XmlElement()||
|+|ClntId|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|NtlRegnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validChoice(PrtryId,ClntId,AnyBIC,LEI,NtlRegnNb))|

---

## Value ISO20022.Seev003001.PartyIdentification221


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Seev003001.PartyIdentification198Choice||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev003001.PersonName2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev003001.PartyIdentification231Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtrlPrsn|global::System.Collections.Generic.List<ISO20022.Seev003001.PartyIdentification238>||XmlElement()||
|+|LglPrsn|ISO20022.Seev003001.PartyIdentification221||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NtrlPrsn""",NtrlPrsn),validList("""NtrlPrsn""",NtrlPrsn),validElement(NtrlPrsn),validElement(LglPrsn),validChoice(NtrlPrsn,LglPrsn))|

---

## Value ISO20022.Seev003001.PartyIdentification232Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtrlPrsn|ISO20022.Seev003001.PartyIdentification238||XmlElement()||
|+|LglPrsn|ISO20022.Seev003001.PartyIdentification221||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtrlPrsn),validElement(LglPrsn),validChoice(NtrlPrsn,LglPrsn))|

---

## Value ISO20022.Seev003001.PartyIdentification238


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtAndPlcOfBirth|ISO20022.Seev003001.DateAndPlaceOfBirth2||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|Id|ISO20022.Seev003001.NaturalPersonIdentification1||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev003001.PersonName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtAndPlcOfBirth),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2)"""),validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev003001.PartyIdentification241


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlIdInf|ISO20022.Seev003001.PartyAdditionalIdentification2Choice||XmlElement()||
|+|Id|ISO20022.Seev003001.PartyIdentification231Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlIdInf),validElement(Id))|

---

## Value ISO20022.Seev003001.PartyIdentification246Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtrlPrsn|global::System.Collections.Generic.List<ISO20022.Seev003001.PartyIdentification250>||XmlElement()||
|+|LglPrsn|ISO20022.Seev003001.PartyIdentification269||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NtrlPrsn""",NtrlPrsn),validList("""NtrlPrsn""",NtrlPrsn),validElement(NtrlPrsn),validElement(LglPrsn),validChoice(NtrlPrsn,LglPrsn))|

---

## Value ISO20022.Seev003001.PartyIdentification250


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CpnyRegrShrhldrId|String||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Seev003001.DateAndPlaceOfBirth2||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|Id|ISO20022.Seev003001.NaturalPersonIdentification1||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev003001.PersonName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtAndPlcOfBirth),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2)"""),validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev003001.PartyIdentification269


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfIncorprtn|String||XmlElement()||
|+|CpnyRegrShrhldrId|String||XmlElement()||
|+|Id|ISO20022.Seev003001.PartyIdentification198Choice||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev003001.PersonName2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfIncorprtn""",CtryOfIncorprtn,"""[A-Z]{2,2)"""),validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev003001.PartyIdentification270


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlIdInf|ISO20022.Seev003001.PartyAdditionalIdentification2Choice||XmlElement()||
|+|Id|ISO20022.Seev003001.PartyIdentification246Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlIdInf),validElement(Id))|

---

## Value ISO20022.Seev003001.PersonName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev003001.PostalAddress26||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev003001.PersonName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev003001.PostalAddress26||XmlElement()||
|+|Srnm|String||XmlElement()||
|+|FrstNm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev003001.PostalAddress1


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

## Value ISO20022.Seev003001.PostalAddress26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|PstBx|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Enum ISO20022.Seev003001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev003001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev003001.SafekeepingPlaceFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev003001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev003001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev003001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev003001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev003001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev003001.SecuritiesEntryType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGO|Int32||XmlEnum("""REGO""")||
||INBA|Int32||XmlEnum("""INBA""")||
||UNBA|Int32||XmlEnum("""UNBA""")||
||COLO|Int32||XmlEnum("""COLO""")||
||COLI|Int32||XmlEnum("""COLI""")||
||TRAD|Int32||XmlEnum("""TRAD""")||
||SPOS|Int32||XmlEnum("""SPOS""")||
||LOAN|Int32||XmlEnum("""LOAN""")||
||BORR|Int32||XmlEnum("""BORR""")||
||SETD|Int32||XmlEnum("""SETD""")||
||NOMI|Int32||XmlEnum("""NOMI""")||
||PENR|Int32||XmlEnum("""PENR""")||
||PEND|Int32||XmlEnum("""PEND""")||
||ELIG|Int32||XmlEnum("""ELIG""")||
||BLOK|Int32||XmlEnum("""BLOK""")||

---

## Value ISO20022.Seev003001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev003001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev003001.SecurityPosition21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pos|global::System.Collections.Generic.List<ISO20022.Seev003001.EligiblePosition19>||XmlElement()||
|+|FinInstrmId|ISO20022.Seev003001.SecurityIdentification19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Pos""",Pos),validListMax("""Pos""",Pos,1000),validElement(Pos),validElement(FinInstrmId))|

---

## Enum ISO20022.Seev003001.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev003001.SignedQuantityFormat14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|ISO20022.Seev003001.FinancialInstrumentQuantity45Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty))|

---

## Value ISO20022.Seev003001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev003001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev003001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev003001.TypeOfIdentification4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||SOCS|Int32||XmlEnum("""SOCS""")||
||CCPT|Int32||XmlEnum("""CCPT""")||
||NRIN|Int32||XmlEnum("""NRIN""")||
||IDCD|Int32||XmlEnum("""IDCD""")||
||DRLC|Int32||XmlEnum("""DRLC""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CUST|Int32||XmlEnum("""CUST""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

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

