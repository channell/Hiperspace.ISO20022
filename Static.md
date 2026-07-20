# Static
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Static.Account {
        # IBAN  : String
        + Name  : String
        + External_Reference  : String
    }
    ISO20022.Static.Account ..|> Hiperspace.Node
    class ISO20022.Static.AccountIdentification {
        + Othr  : ISO20022.Static.GenericAccountIdentification
        + IBAN  : String
    }
    ISO20022.Static.AccountIdentification *-- ISO20022.Static.GenericAccountIdentification
    class ISO20022.Static.AccountSchemeName {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Static.AddressType {
        + Prtry  : ISO20022.Static.GenericIdentification
        + Cd  : String
    }
    ISO20022.Static.AddressType *-- ISO20022.Static.GenericIdentification
    class ISO20022.Static.Bank {
        # AnyBIC  : String
        + Name  : String
        + External_Reference  : String
        + Parent  : ISO20022.Static.Bank
    }
    ISO20022.Static.Bank ..|> Hiperspace.Node
    class ISO20022.Static.BranchAndFinancialInstitution {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution *-- ISO20022.Static.FinancialInstitution
    ISO20022.Static.BranchAndFinancialInstitution ..|> Hiperspace.Node
    class ISO20022.Static.BranchData {
        + PstlAdr  : ISO20022.Static.PostalAddress
        + Nm  : String
        + LEI  : String
        + Id  : String
    }
    ISO20022.Static.BranchData *-- ISO20022.Static.PostalAddress
    class ISO20022.Static.CashAccount {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount *-- ISO20022.Static.AccountIdentification
    ISO20022.Static.CashAccount ..> ISO20022.Static.Account
    ISO20022.Static.CashAccount ..|> Hiperspace.Node
    class ISO20022.Static.CashAccountType {
        # Prtry  : String
        # Cd  : String
    }
    class ISO20022.Static.ClearingSystemIdentification {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Static.ClearingSystemMemberIdentification {
        + MmbId  : String
        + ClrSysId  : ISO20022.Static.ClearingSystemIdentification
    }
    ISO20022.Static.ClearingSystemMemberIdentification *-- ISO20022.Static.ClearingSystemIdentification
    class ISO20022.Static.Contact {
        + PrefrdMtd  : String
        + Othr  : global::System.Collections.Generic.List~ISO20022.Static.OtherContact~
        + Dept  : String
        + Rspnsblty  : String
        + JobTitl  : String
        + EmailPurp  : String
        + EmailAdr  : String
        + URLAdr  : String
        + FaxNb  : String
        + MobNb  : String
        + PhneNb  : String
        + Nm  : String
        + NmPrfx  : String
    }
    ISO20022.Static.Contact *-- ISO20022.Static.OtherContact
    class ISO20022.Static.DateAndPlaceOfBirth {
        + CtryOfBirth  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + BirthDt  : DateTime
    }
    class ISO20022.Static.FinancialIdentificationSchemeName {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Static.FinancialInstitution {
        # LEI  : String
        # ClrSysMmbId  : ISO20022.Static.ClearingSystemMemberIdentification
        # BICFI  : String
        + Othr  : ISO20022.Static.GenericFinancialIdentification
        + PstlAdr  : ISO20022.Static.PostalAddress
        + Nm  : String
    }
    ISO20022.Static.FinancialInstitution *-- ISO20022.Static.ClearingSystemMemberIdentification
    ISO20022.Static.FinancialInstitution *-- ISO20022.Static.GenericFinancialIdentification
    ISO20022.Static.FinancialInstitution *-- ISO20022.Static.PostalAddress
    class ISO20022.Static.GenericAccountIdentification {
        + Issr  : String
        + SchmeNm  : ISO20022.Static.AccountSchemeName
        + Id  : String
    }
    ISO20022.Static.GenericAccountIdentification *-- ISO20022.Static.AccountSchemeName
    class ISO20022.Static.GenericFinancialIdentification {
        + Issr  : String
        + SchmeNm  : ISO20022.Static.FinancialIdentificationSchemeName
        + Id  : String
    }
    ISO20022.Static.GenericFinancialIdentification *-- ISO20022.Static.FinancialIdentificationSchemeName
    class ISO20022.Static.GenericIdentification {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Static.GenericOrganisationIdentification {
        + Issr  : String
        + SchmeNm  : ISO20022.Static.OrganisationIdentificationSchemeName
        + Id  : String
    }
    ISO20022.Static.GenericOrganisationIdentification *-- ISO20022.Static.OrganisationIdentificationSchemeName
    class ISO20022.Static.GenericPersonIdentification {
        + Issr  : String
        + SchmeNm  : ISO20022.Static.PersonIdentificationSchemeName
        + Id  : String
    }
    ISO20022.Static.GenericPersonIdentification *-- ISO20022.Static.PersonIdentificationSchemeName
    class ISO20022.Static.LegalEntity {
        # LEI  : String
        + Name  : String
        + External_Reference  : String
        + Parent  : ISO20022.Static.LegalEntity
    }
    ISO20022.Static.LegalEntity ..|> Hiperspace.Node
    class ISO20022.Static.OrganisationIdentification {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Static.GenericOrganisationIdentification~
        + LEI  : String
        + AnyBIC  : String
    }
    ISO20022.Static.OrganisationIdentification *-- ISO20022.Static.GenericOrganisationIdentification
    class ISO20022.Static.OrganisationIdentificationSchemeName {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Static.OtherContact {
        + Id  : String
        + ChanlTp  : String
    }
    class ISO20022.Static.Party {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
    }
    ISO20022.Static.Party *-- ISO20022.Static.PersonIdentification
    ISO20022.Static.Party *-- ISO20022.Static.OrganisationIdentification
    ISO20022.Static.Party ..|> Hiperspace.Node
    class ISO20022.Static.PartyIdentification {
        # Id  : ISO20022.Static.Party
        # CtctDtls  : ISO20022.Static.Contact
        # CtryOfRes  : String
        # PstlAdr  : ISO20022.Static.PostalAddress
        # Nm  : String
    }
    ISO20022.Static.PartyIdentification --> ISO20022.Static.Party
    ISO20022.Static.PartyIdentification *-- ISO20022.Static.Contact
    ISO20022.Static.PartyIdentification *-- ISO20022.Static.PostalAddress
    class ISO20022.Static.PartyIdentificationRole~TRole~ {
        # Id  : TRole
        # CtctDtls  : ISO20022.Static.Contact
        # CtryOfRes  : String
        # PstlAdr  : ISO20022.Static.PostalAddress
        # Nm  : String
    }
    ISO20022.Static.PartyIdentificationRole~TRole~ *-- ISO20022.Static.Contact
    ISO20022.Static.PartyIdentificationRole~TRole~ *-- ISO20022.Static.PostalAddress
    class ISO20022.Static.PersonIdentification {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Static.GenericPersonIdentification~
        + DtAndPlcOfBirth  : ISO20022.Static.DateAndPlaceOfBirth
    }
    ISO20022.Static.PersonIdentification *-- ISO20022.Static.GenericPersonIdentification
    ISO20022.Static.PersonIdentification *-- ISO20022.Static.DateAndPlaceOfBirth
    class ISO20022.Static.PersonIdentificationSchemeName {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Static.PostalAddress {
        + AdrLine  : global::System.Collections.Generic.List~String~
        + Ctry  : String
        + CtrySubDvsn  : String
        + DstrctNm  : String
        + TwnLctnNm  : String
        + TwnNm  : String
        + PstCd  : String
        + Room  : String
        + PstBx  : String
        + UnitNb  : String
        + Flr  : String
        + BldgNm  : String
        + BldgNb  : String
        + StrtNm  : String
        + SubDept  : String
        + Dept  : String
        + CareOf  : String
        + AdrTp  : ISO20022.Static.AddressType
    }
    ISO20022.Static.PostalAddress *-- ISO20022.Static.AddressType
    class ISO20022.Static.ProxyAccountIdentification {
        + Id  : String
        + Tp  : ISO20022.Static.ProxyAccountType
    }
    ISO20022.Static.ProxyAccountIdentification *-- ISO20022.Static.ProxyAccountType
    class ISO20022.Static.ProxyAccountType {
        + Prtry  : String
        + Cd  : String
    }
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = ) : Hiperspace.Edge
        + Tos (To = ) : Hiperspace.Edge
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

## Entity ISO20022.Static.Account


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|IBAN|String||||
|+|Name|String||||
|+|External_Reference|String|Reference to a Node in Data-Warehouse Space|XmlIgnore(), JsonIgnore()||
||External_Node|Some(Hiperspace.Node)||XmlIgnore(), JsonIgnore()|externalnode(External_Reference)|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""))|

---

## Value ISO20022.Static.AccountIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Static.GenericAccountIdentification||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Static.AccountSchemeName


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Static.AddressType


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Static.GenericIdentification||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Entity ISO20022.Static.Bank


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AnyBIC|String||||
|+|Name|String||||
|+|External_Reference|String|Reference to a Node in Data-Warehouse Space|||
|+|Parent|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()||
||External_Node|Some(Hiperspace.Node)||XmlIgnore(), JsonIgnore()|externalnode(External_Reference)|
||Branches|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|Parent = |
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Entity ISO20022.Static.BranchAndFinancialInstitution


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## Value ISO20022.Static.BranchData


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Static.PostalAddress||XmlElement()||
|+|Nm|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""))|

---

## Value ISO20022.Static.CashAccount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Static.CashAccountType


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prtry|String||XmlElement()||
|#|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Static.ClearingSystemIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Static.ClearingSystemMemberIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MmbId|String||XmlElement()||
|+|ClrSysId|ISO20022.Static.ClearingSystemIdentification||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrSysId))|

---

## Value ISO20022.Static.Contact


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdMtd|String||XmlElement()||
|+|Othr|global::System.Collections.Generic.List<ISO20022.Static.OtherContact>||XmlElement()||
|+|Dept|String||XmlElement()||
|+|Rspnsblty|String||XmlElement()||
|+|JobTitl|String||XmlElement()||
|+|EmailPurp|String||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|MobNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""MobNb""",MobNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""))|

---

## Value ISO20022.Static.DateAndPlaceOfBirth


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfBirth|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Static.FinancialIdentificationSchemeName


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Static.FinancialInstitution


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|LEI|String||XmlElement()||
|#|ClrSysMmbId|ISO20022.Static.ClearingSystemMemberIdentification||XmlElement()||
|#|BICFI|String||XmlElement()||
|+|Othr|ISO20022.Static.GenericFinancialIdentification||XmlElement()||
|+|PstlAdr|ISO20022.Static.PostalAddress||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(PstlAdr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(ClrSysMmbId),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Static.GenericAccountIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Static.AccountSchemeName||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Static.GenericFinancialIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Static.FinancialIdentificationSchemeName||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Static.GenericIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Static.GenericOrganisationIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Static.OrganisationIdentificationSchemeName||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Static.GenericPersonIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Static.PersonIdentificationSchemeName||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Entity ISO20022.Static.LegalEntity


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|LEI|String||||
|+|Name|String||||
|+|External_Reference|String|Reference to a Node in Data-Warehouse Space|||
|+|Parent|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()||
||External_Node|Some(Hiperspace.Node)||XmlIgnore(), JsonIgnore()|externalnode(External_Reference)|
||Parts|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|Parent = |
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""))|

---

## Value ISO20022.Static.OrganisationIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Static.GenericOrganisationIdentification>||XmlElement()||
|+|LEI|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Static.OrganisationIdentificationSchemeName


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Static.OtherContact


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|ChanlTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Static.Party
Common static definition of a Party in the ISO20022 model

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||XmlElement()||
|#|OrgId|ISO20022.Static.OrganisationIdentification||XmlElement()||
||LEI|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.LEI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = LEI|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||AnyBIC|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.AnyBIC|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = AnyBIC|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## Value ISO20022.Static.PartyIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Id|ISO20022.Static.Party||XmlElement()||
|#|CtctDtls|ISO20022.Static.Contact||XmlElement()||
|#|CtryOfRes|String||XmlElement()||
|#|PstlAdr|ISO20022.Static.PostalAddress||XmlElement()||
|#|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validPattern("""CtryOfRes""",CtryOfRes,"""[A-Z]{2,2}"""),validElement(Id),validElement(PstlAdr))|

---

## Value ISO20022.Static.PartyIdentificationRole<TRole>


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Id|TRole||XmlElement()||
|#|CtctDtls|ISO20022.Static.Contact||XmlElement()||
|#|CtryOfRes|String||XmlElement()||
|#|PstlAdr|ISO20022.Static.PostalAddress||XmlElement()||
|#|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validPattern("""CtryOfRes""",CtryOfRes,"""[A-Z]{2,2}"""),validElement(Id),validElement(PstlAdr))|

---

## Value ISO20022.Static.PersonIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Static.GenericPersonIdentification>||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Static.DateAndPlaceOfBirth||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validElement(DtAndPlcOfBirth))|

---

## Value ISO20022.Static.PersonIdentificationSchemeName


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Static.PostalAddress


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|DstrctNm|String||XmlElement()||
|+|TwnLctnNm|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|Room|String||XmlElement()||
|+|PstBx|String||XmlElement()||
|+|UnitNb|String||XmlElement()||
|+|Flr|String||XmlElement()||
|+|BldgNm|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|SubDept|String||XmlElement()||
|+|Dept|String||XmlElement()||
|+|CareOf|String||XmlElement()||
|+|AdrTp|ISO20022.Static.AddressType||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AdrLine""",AdrLine,7),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(AdrTp))|

---

## Value ISO20022.Static.ProxyAccountIdentification


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Static.ProxyAccountType||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Static.ProxyAccountType


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = |
||Tos|Hiperspace.Edge|||To = |

