# setr.049.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr049001.AdditionalReference8 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Setr049001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr049001.AdditionalReference8 *-- ISO20022.Setr049001.PartyIdentification113
    class ISO20022.Setr049001.AdditionalReference9 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Setr049001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr049001.AdditionalReference9 *-- ISO20022.Setr049001.PartyIdentification113
    class ISO20022.Setr049001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Setr049001.CancellationReason31Choice {
        + Prtry  : ISO20022.Setr049001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr049001.CancellationReason31Choice *-- ISO20022.Setr049001.GenericIdentification47
    class ISO20022.Setr049001.ConfirmationCancellationReason1Code {
        REFE = 
        DDEA = 
        SETS = 
        DDAT = 
        NCRR = 
        DMON = 
        MINI = 
        OPER = 
        NETC = 
        NETA = 
        GROC = 
        GROA = 
        FENA = 
        DQUA = 
        FEEE = 
        EXCH = 
        DISC = 
        DISA = 
        CSHW = 
        BENA = 
        REPL = 
        CSHN = 
    }
    class ISO20022.Setr049001.CopyInformation4 {
        + OrgnlRcvr  : String
        + CpyInd  : String
    }
    class ISO20022.Setr049001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Setr049001.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr049001.InvestmentFundOrder11 {
        + CxlRsn  : ISO20022.Setr049001.CancellationReason31Choice
        + CxlRef  : String
        + DealRef  : String
        + ClntRef  : String
        + OrdrRef  : String
    }
    ISO20022.Setr049001.InvestmentFundOrder11 *-- ISO20022.Setr049001.CancellationReason31Choice
    class ISO20022.Setr049001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Setr049001.NameAndAddress5 {
        + Adr  : ISO20022.Setr049001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Setr049001.NameAndAddress5 *-- ISO20022.Setr049001.PostalAddress1
    class ISO20022.Setr049001.PartyIdentification113 {
        + LEI  : String
        + Pty  : ISO20022.Setr049001.PartyIdentification90Choice
    }
    ISO20022.Setr049001.PartyIdentification113 *-- ISO20022.Setr049001.PartyIdentification90Choice
    class ISO20022.Setr049001.PartyIdentification90Choice {
        + NmAndAdr  : ISO20022.Setr049001.NameAndAddress5
        + PrtryId  : ISO20022.Setr049001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Setr049001.PartyIdentification90Choice *-- ISO20022.Setr049001.NameAndAddress5
    ISO20022.Setr049001.PartyIdentification90Choice *-- ISO20022.Setr049001.GenericIdentification1
    class ISO20022.Setr049001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 {
        # MsgId  : ISO20022.Setr049001.MessageIdentification1
        + CpyDtls  : ISO20022.Setr049001.CopyInformation4
        + OrdrRefs  : global::System.Collections.Generic.List~ISO20022.Setr049001.InvestmentFundOrder11~
        + MstrRef  : String
        + AmdmntInd  : String
        + RltdRef  : ISO20022.Setr049001.AdditionalReference8
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Setr049001.AdditionalReference8~
        + PoolRef  : ISO20022.Setr049001.AdditionalReference9
    }
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.MessageIdentification1
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.CopyInformation4
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.InvestmentFundOrder11
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.AdditionalReference8
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.AdditionalReference8
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.AdditionalReference9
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

## Value ISO20022.Setr049001.AdditionalReference8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Setr049001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Value ISO20022.Setr049001.AdditionalReference9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Setr049001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Setr049001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Setr049001.CancellationReason31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr049001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr049001.ConfirmationCancellationReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REFE|Int32||XmlEnum("""REFE""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||SETS|Int32||XmlEnum("""SETS""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||DMON|Int32||XmlEnum("""DMON""")||
||MINI|Int32||XmlEnum("""MINI""")||
||OPER|Int32||XmlEnum("""OPER""")||
||NETC|Int32||XmlEnum("""NETC""")||
||NETA|Int32||XmlEnum("""NETA""")||
||GROC|Int32||XmlEnum("""GROC""")||
||GROA|Int32||XmlEnum("""GROA""")||
||FENA|Int32||XmlEnum("""FENA""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||FEEE|Int32||XmlEnum("""FEEE""")||
||EXCH|Int32||XmlEnum("""EXCH""")||
||DISC|Int32||XmlEnum("""DISC""")||
||DISA|Int32||XmlEnum("""DISA""")||
||CSHW|Int32||XmlEnum("""CSHW""")||
||BENA|Int32||XmlEnum("""BENA""")||
||REPL|Int32||XmlEnum("""REPL""")||
||CSHN|Int32||XmlEnum("""CSHN""")||

---

## Value ISO20022.Setr049001.CopyInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlRcvr|String||XmlElement()||
|+|CpyInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OrgnlRcvr""",OrgnlRcvr,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""))|

---

## Type ISO20022.Setr049001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SbcptBlkOrdrConfCxlInstr|ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SbcptBlkOrdrConfCxlInstr))|

---

## Value ISO20022.Setr049001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr049001.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Setr049001.InvestmentFundOrder11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlRsn|ISO20022.Setr049001.CancellationReason31Choice||XmlElement()||
|+|CxlRef|String||XmlElement()||
|+|DealRef|String||XmlElement()||
|+|ClntRef|String||XmlElement()||
|+|OrdrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlRsn))|

---

## Value ISO20022.Setr049001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr049001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr049001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Setr049001.PartyIdentification113


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Setr049001.PartyIdentification90Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Setr049001.PartyIdentification90Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr049001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Setr049001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Setr049001.PostalAddress1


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

## Entity ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr049001.MessageIdentification1||XmlElement()||
|+|CpyDtls|ISO20022.Setr049001.CopyInformation4||XmlElement()||
|+|OrdrRefs|global::System.Collections.Generic.List<ISO20022.Setr049001.InvestmentFundOrder11>||XmlElement()||
|+|MstrRef|String||XmlElement()||
|+|AmdmntInd|String||XmlElement()||
|+|RltdRef|ISO20022.Setr049001.AdditionalReference8||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Setr049001.AdditionalReference8>||XmlElement()||
|+|PoolRef|ISO20022.Setr049001.AdditionalReference9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CpyDtls),validRequired("""OrdrRefs""",OrdrRefs),validList("""OrdrRefs""",OrdrRefs),validElement(OrdrRefs),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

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

