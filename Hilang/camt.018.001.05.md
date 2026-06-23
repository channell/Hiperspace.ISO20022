# camt.018.001.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Camt018001.BusinessDayCriteria2 {
        + RtrCrit  : ISO20022.Camt018001.BusinessDayReturnCriteria2
        + SchCrit  : global::System.Collections.Generic.List~ISO20022.Camt018001.BusinessDaySearchCriteria2~
        + NewQryNm  : String
    }
    ISO20022.Camt018001.BusinessDayCriteria2 *-- ISO20022.Camt018001.BusinessDayReturnCriteria2
    ISO20022.Camt018001.BusinessDayCriteria2 *-- ISO20022.Camt018001.BusinessDaySearchCriteria2
    class ISO20022.Camt018001.BusinessDayCriteria3Choice {
        + NewCrit  : ISO20022.Camt018001.BusinessDayCriteria2
        + QryNm  : String
    }
    ISO20022.Camt018001.BusinessDayCriteria3Choice *-- ISO20022.Camt018001.BusinessDayCriteria2
    class ISO20022.Camt018001.BusinessDayQuery2 {
        + Crit  : ISO20022.Camt018001.BusinessDayCriteria3Choice
        + QryTp  : String
    }
    ISO20022.Camt018001.BusinessDayQuery2 *-- ISO20022.Camt018001.BusinessDayCriteria3Choice
    class ISO20022.Camt018001.BusinessDayReturnCriteria2 {
        + EvtTpInd  : String
        + SsnPrdInd  : String
        + EvtInd  : String
        + ClsrPrdInd  : String
        + SysCcyInd  : String
        + SysStsInd  : String
        + SysDtInd  : String
    }
    class ISO20022.Camt018001.BusinessDaySearchCriteria2 {
        + ClsrPrd  : ISO20022.Camt018001.DateTimePeriod1Choice
        + EvtTp  : ISO20022.Camt018001.SystemEventType2Choice
        + SysCcy  : global::System.Collections.Generic.List~String~
        + SysId  : global::System.Collections.Generic.List~ISO20022.Camt018001.SystemIdentification2Choice~
        + SysDt  : DateTime
    }
    ISO20022.Camt018001.BusinessDaySearchCriteria2 *-- ISO20022.Camt018001.DateTimePeriod1Choice
    ISO20022.Camt018001.BusinessDaySearchCriteria2 *-- ISO20022.Camt018001.SystemEventType2Choice
    ISO20022.Camt018001.BusinessDaySearchCriteria2 *-- ISO20022.Camt018001.SystemIdentification2Choice
    class ISO20022.Camt018001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Camt018001.DateTimePeriod1Choice {
        + DtTmRg  : ISO20022.Camt018001.DateTimePeriod1
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    ISO20022.Camt018001.DateTimePeriod1Choice *-- ISO20022.Camt018001.DateTimePeriod1
    class ISO20022.Camt018001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Camt018001.GetBusinessDayInformationV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt018001.SupplementaryData1~
        # BizDayInfQryDef  : ISO20022.Camt018001.BusinessDayQuery2
        # MsgHdr  : ISO20022.Camt018001.MessageHeader9
    }
    ISO20022.Camt018001.GetBusinessDayInformationV05 *-- ISO20022.Camt018001.SupplementaryData1
    ISO20022.Camt018001.GetBusinessDayInformationV05 *-- ISO20022.Camt018001.BusinessDayQuery2
    ISO20022.Camt018001.GetBusinessDayInformationV05 *-- ISO20022.Camt018001.MessageHeader9
    class ISO20022.Camt018001.MarketInfrastructureIdentification1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Camt018001.MessageHeader9 {
        + ReqTp  : ISO20022.Camt018001.RequestType4Choice
        + CreDtTm  : DateTime
        + MsgId  : String
    }
    ISO20022.Camt018001.MessageHeader9 *-- ISO20022.Camt018001.RequestType4Choice
    class ISO20022.Camt018001.QueryType2Code {
        DELD = 
        MODF = 
        CHNG = 
        ALLL = 
    }
    class ISO20022.Camt018001.RequestType4Choice {
        + Prtry  : ISO20022.Camt018001.GenericIdentification1
        + Enqry  : String
        + PmtCtrl  : String
    }
    ISO20022.Camt018001.RequestType4Choice *-- ISO20022.Camt018001.GenericIdentification1
    class ISO20022.Camt018001.SupplementaryData1 {
        + Envlp  : ISO20022.Camt018001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Camt018001.SupplementaryData1 *-- ISO20022.Camt018001.SupplementaryDataEnvelope1
    class ISO20022.Camt018001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Camt018001.SystemEventType2Choice {
        + Prtry  : ISO20022.Camt018001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Camt018001.SystemEventType2Choice *-- ISO20022.Camt018001.GenericIdentification1
    class ISO20022.Camt018001.SystemEventType2Code {
        ESTF = 
        NPCT = 
        PCOT = 
        REOP = 
        SSSC = 
        SYSC = 
        IBKC = 
        CUSC = 
        LTDC = 
        LTGC = 
        RECC = 
        CRCO = 
        LTNC = 
        STDY = 
        FIRE = 
        EUCO = 
        LWSU = 
        STSU = 
        EUSU = 
        LVRT = 
        LVCC = 
        LVCO = 
    }
    class ISO20022.Camt018001.SystemIdentification2Choice {
        + Ctry  : String
        + MktInfrstrctrId  : ISO20022.Camt018001.MarketInfrastructureIdentification1Choice
    }
    ISO20022.Camt018001.SystemIdentification2Choice *-- ISO20022.Camt018001.MarketInfrastructureIdentification1Choice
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

## Value ISO20022.Camt018001.BusinessDayCriteria2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RtrCrit|ISO20022.Camt018001.BusinessDayReturnCriteria2||XmlElement()||
|+|SchCrit|global::System.Collections.Generic.List<ISO20022.Camt018001.BusinessDaySearchCriteria2>||XmlElement()||
|+|NewQryNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RtrCrit),validList("""SchCrit""",SchCrit),validElement(SchCrit))|

---

## Value ISO20022.Camt018001.BusinessDayCriteria3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NewCrit|ISO20022.Camt018001.BusinessDayCriteria2||XmlElement()||
|+|QryNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NewCrit),validChoice(NewCrit,QryNm))|

---

## Value ISO20022.Camt018001.BusinessDayQuery2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Crit|ISO20022.Camt018001.BusinessDayCriteria3Choice||XmlElement()||
|+|QryTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Crit))|

---

## Value ISO20022.Camt018001.BusinessDayReturnCriteria2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTpInd|String||XmlElement()||
|+|SsnPrdInd|String||XmlElement()||
|+|EvtInd|String||XmlElement()||
|+|ClsrPrdInd|String||XmlElement()||
|+|SysCcyInd|String||XmlElement()||
|+|SysStsInd|String||XmlElement()||
|+|SysDtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt018001.BusinessDaySearchCriteria2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClsrPrd|ISO20022.Camt018001.DateTimePeriod1Choice||XmlElement()||
|+|EvtTp|ISO20022.Camt018001.SystemEventType2Choice||XmlElement()||
|+|SysCcy|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SysId|global::System.Collections.Generic.List<ISO20022.Camt018001.SystemIdentification2Choice>||XmlElement()||
|+|SysDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClsrPrd),validElement(EvtTp),validPattern("""SysCcy""",SysCcy,"""[A-Z]{3,3}"""),validList("""SysId""",SysId),validElement(SysId))|

---

## Value ISO20022.Camt018001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt018001.DateTimePeriod1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTmRg|ISO20022.Camt018001.DateTimePeriod1||XmlElement()||
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtTmRg),validChoice(DtTmRg,ToDtTm,FrDtTm))|

---

## Type ISO20022.Camt018001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GetBizDayInf|ISO20022.Camt018001.GetBusinessDayInformationV05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GetBizDayInf))|

---

## Value ISO20022.Camt018001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Camt018001.GetBusinessDayInformationV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt018001.SupplementaryData1>||XmlElement()||
|#|BizDayInfQryDef|ISO20022.Camt018001.BusinessDayQuery2||XmlElement()||
|#|MsgHdr|ISO20022.Camt018001.MessageHeader9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(BizDayInfQryDef),validElement(MsgHdr))|

---

## Value ISO20022.Camt018001.MarketInfrastructureIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Camt018001.MessageHeader9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqTp|ISO20022.Camt018001.RequestType4Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|MsgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqTp))|

---

## Enum ISO20022.Camt018001.QueryType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELD|Int32||XmlEnum("""DELD""")||
||MODF|Int32||XmlEnum("""MODF""")||
||CHNG|Int32||XmlEnum("""CHNG""")||
||ALLL|Int32||XmlEnum("""ALLL""")||

---

## Value ISO20022.Camt018001.RequestType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt018001.GenericIdentification1||XmlElement()||
|+|Enqry|String||XmlElement()||
|+|PmtCtrl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Enqry,PmtCtrl))|

---

## Value ISO20022.Camt018001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Camt018001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Camt018001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Camt018001.SystemEventType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Camt018001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Camt018001.SystemEventType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ESTF|Int32||XmlEnum("""ESTF""")||
||NPCT|Int32||XmlEnum("""NPCT""")||
||PCOT|Int32||XmlEnum("""PCOT""")||
||REOP|Int32||XmlEnum("""REOP""")||
||SSSC|Int32||XmlEnum("""SSSC""")||
||SYSC|Int32||XmlEnum("""SYSC""")||
||IBKC|Int32||XmlEnum("""IBKC""")||
||CUSC|Int32||XmlEnum("""CUSC""")||
||LTDC|Int32||XmlEnum("""LTDC""")||
||LTGC|Int32||XmlEnum("""LTGC""")||
||RECC|Int32||XmlEnum("""RECC""")||
||CRCO|Int32||XmlEnum("""CRCO""")||
||LTNC|Int32||XmlEnum("""LTNC""")||
||STDY|Int32||XmlEnum("""STDY""")||
||FIRE|Int32||XmlEnum("""FIRE""")||
||EUCO|Int32||XmlEnum("""EUCO""")||
||LWSU|Int32||XmlEnum("""LWSU""")||
||STSU|Int32||XmlEnum("""STSU""")||
||EUSU|Int32||XmlEnum("""EUSU""")||
||LVRT|Int32||XmlEnum("""LVRT""")||
||LVCC|Int32||XmlEnum("""LVCC""")||
||LVCO|Int32||XmlEnum("""LVCO""")||

---

## Value ISO20022.Camt018001.SystemIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|MktInfrstrctrId|ISO20022.Camt018001.MarketInfrastructureIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(MktInfrstrctrId),validChoice(Ctry,MktInfrstrctrId))|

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

