# seev.006.001.11
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev006001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev006001.CancellationProcessingStatus2 {
        + AddtlInf  : String
        + Sts  : String
    }
    class ISO20022.Seev006001.CancellationStatus31Choice {
        + DtldCxlSts  : global::System.Collections.Generic.List~ISO20022.Seev006001.DetailedInstructionCancellationStatus15~
        + GblCxlSts  : ISO20022.Seev006001.CancellationStatus32Choice
    }
    ISO20022.Seev006001.CancellationStatus31Choice *-- ISO20022.Seev006001.DetailedInstructionCancellationStatus15
    ISO20022.Seev006001.CancellationStatus31Choice *-- ISO20022.Seev006001.CancellationStatus32Choice
    class ISO20022.Seev006001.CancellationStatus32Choice {
        + PdgCxl  : ISO20022.Seev006001.PendingCancellationStatus12Choice
        + Rjctd  : ISO20022.Seev006001.RejectedStatus31Choice
        + PrcgSts  : ISO20022.Seev006001.CancellationProcessingStatus2
    }
    ISO20022.Seev006001.CancellationStatus32Choice *-- ISO20022.Seev006001.PendingCancellationStatus12Choice
    ISO20022.Seev006001.CancellationStatus32Choice *-- ISO20022.Seev006001.RejectedStatus31Choice
    ISO20022.Seev006001.CancellationStatus32Choice *-- ISO20022.Seev006001.CancellationProcessingStatus2
    class ISO20022.Seev006001.CancellationStatus6Code {
        RCIS = 
        CAND = 
        PACK = 
    }
    class ISO20022.Seev006001.DateAndPlaceOfBirth2 {
        + CtryOfBirth  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + BirthDt  : DateTime
    }
    class ISO20022.Seev006001.DetailedInstructionCancellationStatus15 {
        + InstrCxlSts  : ISO20022.Seev006001.CancellationStatus32Choice
        + SubAcctId  : String
        + AcctId  : String
        + SnglInstrCxlId  : String
    }
    ISO20022.Seev006001.DetailedInstructionCancellationStatus15 *-- ISO20022.Seev006001.CancellationStatus32Choice
    class ISO20022.Seev006001.DetailedInstructionStatus21 {
        + InstrSts  : ISO20022.Seev006001.InstructionStatus13Choice
        + SubAcctId  : String
        + AcctId  : String
        + SnglInstrId  : String
    }
    ISO20022.Seev006001.DetailedInstructionStatus21 *-- ISO20022.Seev006001.InstructionStatus13Choice
    class ISO20022.Seev006001.EligiblePosition17 {
        + HldgBal  : global::System.Collections.Generic.List~ISO20022.Seev006001.HoldingBalance13~
        + AcctOwnr  : ISO20022.Seev006001.PartyIdentification231Choice
        + BlckChainAdrOrWllt  : String
        + AcctId  : String
    }
    ISO20022.Seev006001.EligiblePosition17 *-- ISO20022.Seev006001.HoldingBalance13
    ISO20022.Seev006001.EligiblePosition17 *-- ISO20022.Seev006001.PartyIdentification231Choice
    class ISO20022.Seev006001.FinancialInstrumentQuantity45Choice {
        + DgtlTknUnit  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev006001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev006001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev006001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev006001.HoldingBalance13 {
        + BalTp  : String
        + Bal  : ISO20022.Seev006001.SignedQuantityFormat14
    }
    ISO20022.Seev006001.HoldingBalance13 *-- ISO20022.Seev006001.SignedQuantityFormat14
    class ISO20022.Seev006001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev006001.IdentificationType45Choice {
        + Prtry  : ISO20022.Seev006001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev006001.IdentificationType45Choice *-- ISO20022.Seev006001.GenericIdentification30
    class ISO20022.Seev006001.InstructionProcessingStatus6 {
        + AddtlInf  : String
        + AttndncCardNb  : String
        + Sts  : String
    }
    class ISO20022.Seev006001.InstructionStatus13Choice {
        + Pdg  : ISO20022.Seev006001.PendingStatus70Choice
        + Rjctd  : ISO20022.Seev006001.RejectedStatus55Choice
        + PrcgSts  : ISO20022.Seev006001.InstructionProcessingStatus6
    }
    ISO20022.Seev006001.InstructionStatus13Choice *-- ISO20022.Seev006001.PendingStatus70Choice
    ISO20022.Seev006001.InstructionStatus13Choice *-- ISO20022.Seev006001.RejectedStatus55Choice
    ISO20022.Seev006001.InstructionStatus13Choice *-- ISO20022.Seev006001.InstructionProcessingStatus6
    class ISO20022.Seev006001.InstructionType2Choice {
        + InstrCxlId  : String
        + InstrId  : String
    }
    class ISO20022.Seev006001.InstructionTypeStatus7Choice {
        + CxlSts  : ISO20022.Seev006001.CancellationStatus31Choice
        + InstrSts  : global::System.Collections.Generic.List~ISO20022.Seev006001.DetailedInstructionStatus21~
    }
    ISO20022.Seev006001.InstructionTypeStatus7Choice *-- ISO20022.Seev006001.CancellationStatus31Choice
    ISO20022.Seev006001.InstructionTypeStatus7Choice *-- ISO20022.Seev006001.DetailedInstructionStatus21
    class ISO20022.Seev006001.MeetingInstructionStatusV11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev006001.SupplementaryData1~
        # RghtsHldr  : global::System.Collections.Generic.List~ISO20022.Seev006001.PartyIdentification246Choice~
        # VoteCstgPty  : ISO20022.Seev006001.PartyIdentification226Choice
        # CnfrmgPty  : ISO20022.Seev006001.PartyIdentification226Choice
        # Pos  : ISO20022.Seev006001.EligiblePosition17
        # InstrTpSts  : ISO20022.Seev006001.InstructionTypeStatus7Choice
        # FinInstrmId  : ISO20022.Seev006001.SecurityIdentification19
        # MtgRef  : ISO20022.Seev006001.MeetingReference10
        # InstrTp  : ISO20022.Seev006001.InstructionType2Choice
    }
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.SupplementaryData1
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.PartyIdentification246Choice
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.PartyIdentification226Choice
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.PartyIdentification226Choice
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.EligiblePosition17
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.InstructionTypeStatus7Choice
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.SecurityIdentification19
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.MeetingReference10
    ISO20022.Seev006001.MeetingInstructionStatusV11 *-- ISO20022.Seev006001.InstructionType2Choice
    class ISO20022.Seev006001.MeetingReference10 {
        + Issr  : ISO20022.Seev006001.PartyIdentification129Choice
        + Lctn  : global::System.Collections.Generic.List~ISO20022.Seev006001.PostalAddress1~
        + Clssfctn  : ISO20022.Seev006001.MeetingTypeClassification2Choice
        + Tp  : String
        + MtgDtAndTm  : DateTime
        + IssrMtgId  : String
        + MtgId  : String
    }
    ISO20022.Seev006001.MeetingReference10 *-- ISO20022.Seev006001.PartyIdentification129Choice
    ISO20022.Seev006001.MeetingReference10 *-- ISO20022.Seev006001.PostalAddress1
    ISO20022.Seev006001.MeetingReference10 *-- ISO20022.Seev006001.MeetingTypeClassification2Choice
    class ISO20022.Seev006001.MeetingType4Code {
        CMET = 
        BMET = 
        SPCL = 
        MIXD = 
        GMET = 
        XMET = 
    }
    class ISO20022.Seev006001.MeetingTypeClassification2Choice {
        + Prtry  : ISO20022.Seev006001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev006001.MeetingTypeClassification2Choice *-- ISO20022.Seev006001.GenericIdentification13
    class ISO20022.Seev006001.MeetingTypeClassification2Code {
        VRHI = 
        OMET = 
        ISSU = 
        CLAS = 
        AMET = 
    }
    class ISO20022.Seev006001.NameAndAddress5 {
        + Adr  : ISO20022.Seev006001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev006001.NameAndAddress5 *-- ISO20022.Seev006001.PostalAddress1
    class ISO20022.Seev006001.NamePrefix2Code {
        MIKS = 
        MIST = 
        MISS = 
        MADM = 
        DOCT = 
    }
    class ISO20022.Seev006001.NaturalPersonIdentification1 {
        + IdTp  : ISO20022.Seev006001.IdentificationType45Choice
        + Id  : String
    }
    ISO20022.Seev006001.NaturalPersonIdentification1 *-- ISO20022.Seev006001.IdentificationType45Choice
    class ISO20022.Seev006001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev006001.OtherIdentification1 {
        + Tp  : ISO20022.Seev006001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev006001.OtherIdentification1 *-- ISO20022.Seev006001.IdentificationSource3Choice
    class ISO20022.Seev006001.PartyIdentification129Choice {
        + LEI  : String
        + NmAndAdr  : ISO20022.Seev006001.NameAndAddress5
        + PrtryId  : ISO20022.Seev006001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev006001.PartyIdentification129Choice *-- ISO20022.Seev006001.NameAndAddress5
    ISO20022.Seev006001.PartyIdentification129Choice *-- ISO20022.Seev006001.GenericIdentification36
    class ISO20022.Seev006001.PartyIdentification198Choice {
        + PrtryId  : ISO20022.Seev006001.GenericIdentification36
        + ClntId  : String
        + AnyBIC  : String
        + LEI  : String
        + NtlRegnNb  : String
    }
    ISO20022.Seev006001.PartyIdentification198Choice *-- ISO20022.Seev006001.GenericIdentification36
    class ISO20022.Seev006001.PartyIdentification221 {
        + Id  : ISO20022.Seev006001.PartyIdentification198Choice
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev006001.PersonName2
    }
    ISO20022.Seev006001.PartyIdentification221 *-- ISO20022.Seev006001.PartyIdentification198Choice
    ISO20022.Seev006001.PartyIdentification221 *-- ISO20022.Seev006001.PersonName2
    class ISO20022.Seev006001.PartyIdentification222 {
        + Id  : ISO20022.Seev006001.NaturalPersonIdentification1
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev006001.PersonName1
    }
    ISO20022.Seev006001.PartyIdentification222 *-- ISO20022.Seev006001.NaturalPersonIdentification1
    ISO20022.Seev006001.PartyIdentification222 *-- ISO20022.Seev006001.PersonName1
    class ISO20022.Seev006001.PartyIdentification224 {
        + Id  : ISO20022.Seev006001.PartyIdentification198Choice
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev006001.PersonName2
    }
    ISO20022.Seev006001.PartyIdentification224 *-- ISO20022.Seev006001.PartyIdentification198Choice
    ISO20022.Seev006001.PartyIdentification224 *-- ISO20022.Seev006001.PersonName2
    class ISO20022.Seev006001.PartyIdentification226Choice {
        + NtrlPrsn  : ISO20022.Seev006001.PartyIdentification222
        + LglPrsn  : ISO20022.Seev006001.PartyIdentification224
    }
    ISO20022.Seev006001.PartyIdentification226Choice *-- ISO20022.Seev006001.PartyIdentification222
    ISO20022.Seev006001.PartyIdentification226Choice *-- ISO20022.Seev006001.PartyIdentification224
    class ISO20022.Seev006001.PartyIdentification231Choice {
        + NtrlPrsn  : global::System.Collections.Generic.List~ISO20022.Seev006001.PartyIdentification238~
        + LglPrsn  : ISO20022.Seev006001.PartyIdentification221
    }
    ISO20022.Seev006001.PartyIdentification231Choice *-- ISO20022.Seev006001.PartyIdentification238
    ISO20022.Seev006001.PartyIdentification231Choice *-- ISO20022.Seev006001.PartyIdentification221
    class ISO20022.Seev006001.PartyIdentification238 {
        + DtAndPlcOfBirth  : ISO20022.Seev006001.DateAndPlaceOfBirth2
        + Ntlty  : String
        + Id  : ISO20022.Seev006001.NaturalPersonIdentification1
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev006001.PersonName3
    }
    ISO20022.Seev006001.PartyIdentification238 *-- ISO20022.Seev006001.DateAndPlaceOfBirth2
    ISO20022.Seev006001.PartyIdentification238 *-- ISO20022.Seev006001.NaturalPersonIdentification1
    ISO20022.Seev006001.PartyIdentification238 *-- ISO20022.Seev006001.PersonName3
    class ISO20022.Seev006001.PartyIdentification246Choice {
        + NtrlPrsn  : global::System.Collections.Generic.List~ISO20022.Seev006001.PartyIdentification250~
        + LglPrsn  : ISO20022.Seev006001.PartyIdentification269
    }
    ISO20022.Seev006001.PartyIdentification246Choice *-- ISO20022.Seev006001.PartyIdentification250
    ISO20022.Seev006001.PartyIdentification246Choice *-- ISO20022.Seev006001.PartyIdentification269
    class ISO20022.Seev006001.PartyIdentification250 {
        + CpnyRegrShrhldrId  : String
        + DtAndPlcOfBirth  : ISO20022.Seev006001.DateAndPlaceOfBirth2
        + Ntlty  : String
        + Id  : ISO20022.Seev006001.NaturalPersonIdentification1
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev006001.PersonName3
    }
    ISO20022.Seev006001.PartyIdentification250 *-- ISO20022.Seev006001.DateAndPlaceOfBirth2
    ISO20022.Seev006001.PartyIdentification250 *-- ISO20022.Seev006001.NaturalPersonIdentification1
    ISO20022.Seev006001.PartyIdentification250 *-- ISO20022.Seev006001.PersonName3
    class ISO20022.Seev006001.PartyIdentification269 {
        + CtryOfIncorprtn  : String
        + CpnyRegrShrhldrId  : String
        + Id  : ISO20022.Seev006001.PartyIdentification198Choice
        + EmailAdr  : String
        + NmAndAdr  : ISO20022.Seev006001.PersonName2
    }
    ISO20022.Seev006001.PartyIdentification269 *-- ISO20022.Seev006001.PartyIdentification198Choice
    ISO20022.Seev006001.PartyIdentification269 *-- ISO20022.Seev006001.PersonName2
    class ISO20022.Seev006001.PendingCancellationReason6Code {
        ADEA = 
        OTHR = 
        LATE = 
        DQUA = 
    }
    class ISO20022.Seev006001.PendingCancellationReason7Choice {
        + Prtry  : ISO20022.Seev006001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev006001.PendingCancellationReason7Choice *-- ISO20022.Seev006001.GenericIdentification30
    class ISO20022.Seev006001.PendingCancellationStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev006001.PendingCancellationStatusReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev006001.PendingCancellationStatus12Choice *-- ISO20022.Seev006001.PendingCancellationStatusReason10
    class ISO20022.Seev006001.PendingCancellationStatusReason10 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev006001.PendingCancellationReason7Choice
    }
    ISO20022.Seev006001.PendingCancellationStatusReason10 *-- ISO20022.Seev006001.PendingCancellationReason7Choice
    class ISO20022.Seev006001.PendingReason25Code {
        IPED = 
        PENR = 
        PRXY = 
        OTHR = 
        IREG = 
        NPOS = 
        LATE = 
        LACK = 
        IPOS = 
        IPOA = 
        FULL = 
        DREM = 
        DQUA = 
        ADDM = 
        ADEA = 
    }
    class ISO20022.Seev006001.PendingReason67Choice {
        + Prtry  : ISO20022.Seev006001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev006001.PendingReason67Choice *-- ISO20022.Seev006001.GenericIdentification30
    class ISO20022.Seev006001.PendingStatus70Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev006001.PendingStatusReason26~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev006001.PendingStatus70Choice *-- ISO20022.Seev006001.PendingStatusReason26
    class ISO20022.Seev006001.PendingStatusReason26 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev006001.PendingReason67Choice
    }
    ISO20022.Seev006001.PendingStatusReason26 *-- ISO20022.Seev006001.PendingReason67Choice
    class ISO20022.Seev006001.PersonName1 {
        + Adr  : ISO20022.Seev006001.PostalAddress26
        + Srnm  : String
        + FrstNm  : String
    }
    ISO20022.Seev006001.PersonName1 *-- ISO20022.Seev006001.PostalAddress26
    class ISO20022.Seev006001.PersonName2 {
        + Adr  : ISO20022.Seev006001.PostalAddress26
        + Nm  : String
    }
    ISO20022.Seev006001.PersonName2 *-- ISO20022.Seev006001.PostalAddress26
    class ISO20022.Seev006001.PersonName3 {
        + Adr  : ISO20022.Seev006001.PostalAddress26
        + Srnm  : String
        + FrstNm  : String
        + NmPrfx  : String
    }
    ISO20022.Seev006001.PersonName3 *-- ISO20022.Seev006001.PostalAddress26
    class ISO20022.Seev006001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev006001.PostalAddress26 {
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
    class ISO20022.Seev006001.RejectedReason29Choice {
        + Prtry  : ISO20022.Seev006001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev006001.RejectedReason29Choice *-- ISO20022.Seev006001.GenericIdentification30
    class ISO20022.Seev006001.RejectedReason57Choice {
        + Prtry  : ISO20022.Seev006001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev006001.RejectedReason57Choice *-- ISO20022.Seev006001.GenericIdentification30
    class ISO20022.Seev006001.RejectedStatus31Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev006001.RejectedStatusReason28~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev006001.RejectedStatus31Choice *-- ISO20022.Seev006001.RejectedStatusReason28
    class ISO20022.Seev006001.RejectedStatus55Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev006001.RejectedStatusReason54~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev006001.RejectedStatus55Choice *-- ISO20022.Seev006001.RejectedStatusReason54
    class ISO20022.Seev006001.RejectedStatusReason28 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev006001.RejectedReason29Choice
    }
    ISO20022.Seev006001.RejectedStatusReason28 *-- ISO20022.Seev006001.RejectedReason29Choice
    class ISO20022.Seev006001.RejectedStatusReason54 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev006001.RejectedReason57Choice
    }
    ISO20022.Seev006001.RejectedStatusReason54 *-- ISO20022.Seev006001.RejectedReason57Choice
    class ISO20022.Seev006001.RejectionReason51Code {
        ULNK = 
        SAFE = 
        RBIS = 
        OTHR = 
        LATE = 
        INIR = 
        EVNM = 
        DSEC = 
        DPRG = 
        DCAN = 
        DQUA = 
        ADEA = 
    }
    class ISO20022.Seev006001.RejectionReason82Code {
        DUPL = 
        IPED = 
        PMNS = 
        NOSL = 
        LIST = 
        LACK = 
        OPTY = 
        ULNK = 
        SPLT = 
        SAFE = 
        RESN = 
        RBIS = 
        PRXY = 
        PART = 
        OTHR = 
        NPOS = 
        LATE = 
        IREG = 
        IPOS = 
        IPOA = 
        FULL = 
        EVNM = 
        DSEC = 
        DREM = 
        DQUA = 
        MCAN = 
        ADDM = 
        ADEA = 
    }
    class ISO20022.Seev006001.SecuritiesEntryType3Code {
        INBA = 
        UNBA = 
        ELIG = 
    }
    class ISO20022.Seev006001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev006001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev006001.SecurityIdentification19 *-- ISO20022.Seev006001.OtherIdentification1
    class ISO20022.Seev006001.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev006001.SignedQuantityFormat14 {
        + Qty  : ISO20022.Seev006001.FinancialInstrumentQuantity45Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev006001.SignedQuantityFormat14 *-- ISO20022.Seev006001.FinancialInstrumentQuantity45Choice
    class ISO20022.Seev006001.Status11Code {
        DREG = 
        STIN = 
        REGM = 
        RCIS = 
        FRWD = 
        CSUB = 
        CAND = 
        ATTC = 
        PACK = 
    }
    class ISO20022.Seev006001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev006001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev006001.SupplementaryData1 *-- ISO20022.Seev006001.SupplementaryDataEnvelope1
    class ISO20022.Seev006001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Seev006001.TypeOfIdentification4Code {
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

## Enum ISO20022.Seev006001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Seev006001.CancellationProcessingStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev006001.CancellationStatus31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldCxlSts|global::System.Collections.Generic.List<ISO20022.Seev006001.DetailedInstructionCancellationStatus15>||XmlElement()||
|+|GblCxlSts|ISO20022.Seev006001.CancellationStatus32Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""DtldCxlSts""",DtldCxlSts),validList("""DtldCxlSts""",DtldCxlSts),validElement(DtldCxlSts),validElement(GblCxlSts),validChoice(DtldCxlSts,GblCxlSts))|

---

## Value ISO20022.Seev006001.CancellationStatus32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgCxl|ISO20022.Seev006001.PendingCancellationStatus12Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev006001.RejectedStatus31Choice||XmlElement()||
|+|PrcgSts|ISO20022.Seev006001.CancellationProcessingStatus2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PdgCxl),validElement(Rjctd),validElement(PrcgSts),validChoice(PdgCxl,Rjctd,PrcgSts))|

---

## Enum ISO20022.Seev006001.CancellationStatus6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RCIS|Int32||XmlEnum("""RCIS""")||
||CAND|Int32||XmlEnum("""CAND""")||
||PACK|Int32||XmlEnum("""PACK""")||

---

## Value ISO20022.Seev006001.DateAndPlaceOfBirth2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfBirth|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Seev006001.DetailedInstructionCancellationStatus15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstrCxlSts|ISO20022.Seev006001.CancellationStatus32Choice||XmlElement()||
|+|SubAcctId|String||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|SnglInstrCxlId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstrCxlSts))|

---

## Value ISO20022.Seev006001.DetailedInstructionStatus21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstrSts|ISO20022.Seev006001.InstructionStatus13Choice||XmlElement()||
|+|SubAcctId|String||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|SnglInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstrSts))|

---

## Type ISO20022.Seev006001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MtgInstrSts|ISO20022.Seev006001.MeetingInstructionStatusV11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MtgInstrSts))|

---

## Value ISO20022.Seev006001.EligiblePosition17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HldgBal|global::System.Collections.Generic.List<ISO20022.Seev006001.HoldingBalance13>||XmlElement()||
|+|AcctOwnr|ISO20022.Seev006001.PartyIdentification231Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""HldgBal""",HldgBal),validList("""HldgBal""",HldgBal),validListMax("""HldgBal""",HldgBal,3),validElement(HldgBal),validElement(AcctOwnr))|

---

## Value ISO20022.Seev006001.FinancialInstrumentQuantity45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,FaceAmt,Unit))|

---

## Value ISO20022.Seev006001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4}"""))|

---

## Value ISO20022.Seev006001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Seev006001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev006001.HoldingBalance13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BalTp|String||XmlElement()||
|+|Bal|ISO20022.Seev006001.SignedQuantityFormat14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Bal))|

---

## Value ISO20022.Seev006001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev006001.IdentificationType45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev006001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev006001.InstructionProcessingStatus6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|AttndncCardNb|String||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev006001.InstructionStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pdg|ISO20022.Seev006001.PendingStatus70Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev006001.RejectedStatus55Choice||XmlElement()||
|+|PrcgSts|ISO20022.Seev006001.InstructionProcessingStatus6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pdg),validElement(Rjctd),validElement(PrcgSts),validChoice(Pdg,Rjctd,PrcgSts))|

---

## Value ISO20022.Seev006001.InstructionType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstrCxlId|String||XmlElement()||
|+|InstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(InstrCxlId,InstrId))|

---

## Value ISO20022.Seev006001.InstructionTypeStatus7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlSts|ISO20022.Seev006001.CancellationStatus31Choice||XmlElement()||
|+|InstrSts|global::System.Collections.Generic.List<ISO20022.Seev006001.DetailedInstructionStatus21>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlSts),validRequired("""InstrSts""",InstrSts),validList("""InstrSts""",InstrSts),validElement(InstrSts),validChoice(CxlSts,InstrSts))|

---

## Entity ISO20022.Seev006001.MeetingInstructionStatusV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev006001.SupplementaryData1>||XmlElement()||
|#|RghtsHldr|global::System.Collections.Generic.List<ISO20022.Seev006001.PartyIdentification246Choice>||XmlElement()||
|#|VoteCstgPty|ISO20022.Seev006001.PartyIdentification226Choice||XmlElement()||
|#|CnfrmgPty|ISO20022.Seev006001.PartyIdentification226Choice||XmlElement()||
|#|Pos|ISO20022.Seev006001.EligiblePosition17||XmlElement()||
|#|InstrTpSts|ISO20022.Seev006001.InstructionTypeStatus7Choice||XmlElement()||
|#|FinInstrmId|ISO20022.Seev006001.SecurityIdentification19||XmlElement()||
|#|MtgRef|ISO20022.Seev006001.MeetingReference10||XmlElement()||
|#|InstrTp|ISO20022.Seev006001.InstructionType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""RghtsHldr""",RghtsHldr),validListMax("""RghtsHldr""",RghtsHldr,250),validElement(RghtsHldr),validElement(VoteCstgPty),validElement(CnfrmgPty),validElement(Pos),validElement(InstrTpSts),validElement(FinInstrmId),validElement(MtgRef),validElement(InstrTp))|

---

## Value ISO20022.Seev006001.MeetingReference10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|ISO20022.Seev006001.PartyIdentification129Choice||XmlElement()||
|+|Lctn|global::System.Collections.Generic.List<ISO20022.Seev006001.PostalAddress1>||XmlElement()||
|+|Clssfctn|ISO20022.Seev006001.MeetingTypeClassification2Choice||XmlElement()||
|+|Tp|String||XmlElement()||
|+|MtgDtAndTm|DateTime||XmlElement()||
|+|IssrMtgId|String||XmlElement()||
|+|MtgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr),validList("""Lctn""",Lctn),validListMax("""Lctn""",Lctn,5),validElement(Lctn),validElement(Clssfctn))|

---

## Enum ISO20022.Seev006001.MeetingType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMET|Int32||XmlEnum("""CMET""")||
||BMET|Int32||XmlEnum("""BMET""")||
||SPCL|Int32||XmlEnum("""SPCL""")||
||MIXD|Int32||XmlEnum("""MIXD""")||
||GMET|Int32||XmlEnum("""GMET""")||
||XMET|Int32||XmlEnum("""XMET""")||

---

## Value ISO20022.Seev006001.MeetingTypeClassification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev006001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev006001.MeetingTypeClassification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VRHI|Int32||XmlEnum("""VRHI""")||
||OMET|Int32||XmlEnum("""OMET""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||CLAS|Int32||XmlEnum("""CLAS""")||
||AMET|Int32||XmlEnum("""AMET""")||

---

## Value ISO20022.Seev006001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev006001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Seev006001.NamePrefix2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MIKS|Int32||XmlEnum("""MIKS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MADM|Int32||XmlEnum("""MADM""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Seev006001.NaturalPersonIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|ISO20022.Seev006001.IdentificationType45Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdTp))|

---

## Enum ISO20022.Seev006001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev006001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev006001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev006001.PartyIdentification129Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev006001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(LEI,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Seev006001.PartyIdentification198Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev006001.GenericIdentification36||XmlElement()||
|+|ClntId|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|NtlRegnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validChoice(PrtryId,ClntId,AnyBIC,LEI,NtlRegnNb))|

---

## Value ISO20022.Seev006001.PartyIdentification221


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Seev006001.PartyIdentification198Choice||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.PersonName2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev006001.PartyIdentification222


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Seev006001.NaturalPersonIdentification1||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.PersonName1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev006001.PartyIdentification224


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Seev006001.PartyIdentification198Choice||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.PersonName2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev006001.PartyIdentification226Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtrlPrsn|ISO20022.Seev006001.PartyIdentification222||XmlElement()||
|+|LglPrsn|ISO20022.Seev006001.PartyIdentification224||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtrlPrsn),validElement(LglPrsn),validChoice(NtrlPrsn,LglPrsn))|

---

## Value ISO20022.Seev006001.PartyIdentification231Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtrlPrsn|global::System.Collections.Generic.List<ISO20022.Seev006001.PartyIdentification238>||XmlElement()||
|+|LglPrsn|ISO20022.Seev006001.PartyIdentification221||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NtrlPrsn""",NtrlPrsn),validList("""NtrlPrsn""",NtrlPrsn),validElement(NtrlPrsn),validElement(LglPrsn),validChoice(NtrlPrsn,LglPrsn))|

---

## Value ISO20022.Seev006001.PartyIdentification238


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtAndPlcOfBirth|ISO20022.Seev006001.DateAndPlaceOfBirth2||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|Id|ISO20022.Seev006001.NaturalPersonIdentification1||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.PersonName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtAndPlcOfBirth),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2)"""),validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev006001.PartyIdentification246Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtrlPrsn|global::System.Collections.Generic.List<ISO20022.Seev006001.PartyIdentification250>||XmlElement()||
|+|LglPrsn|ISO20022.Seev006001.PartyIdentification269||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NtrlPrsn""",NtrlPrsn),validList("""NtrlPrsn""",NtrlPrsn),validElement(NtrlPrsn),validElement(LglPrsn),validChoice(NtrlPrsn,LglPrsn))|

---

## Value ISO20022.Seev006001.PartyIdentification250


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CpnyRegrShrhldrId|String||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Seev006001.DateAndPlaceOfBirth2||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|Id|ISO20022.Seev006001.NaturalPersonIdentification1||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.PersonName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtAndPlcOfBirth),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2)"""),validElement(Id),validElement(NmAndAdr))|

---

## Value ISO20022.Seev006001.PartyIdentification269


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfIncorprtn|String||XmlElement()||
|+|CpnyRegrShrhldrId|String||XmlElement()||
|+|Id|ISO20022.Seev006001.PartyIdentification198Choice||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev006001.PersonName2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfIncorprtn""",CtryOfIncorprtn,"""[A-Z]{2,2)"""),validElement(Id),validElement(NmAndAdr))|

---

## Enum ISO20022.Seev006001.PendingCancellationReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADEA|Int32||XmlEnum("""ADEA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DQUA|Int32||XmlEnum("""DQUA""")||

---

## Value ISO20022.Seev006001.PendingCancellationReason7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev006001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev006001.PendingCancellationStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev006001.PendingCancellationStatusReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev006001.PendingCancellationStatusReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev006001.PendingCancellationReason7Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev006001.PendingReason25Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IPED|Int32||XmlEnum("""IPED""")||
||PENR|Int32||XmlEnum("""PENR""")||
||PRXY|Int32||XmlEnum("""PRXY""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IREG|Int32||XmlEnum("""IREG""")||
||NPOS|Int32||XmlEnum("""NPOS""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LACK|Int32||XmlEnum("""LACK""")||
||IPOS|Int32||XmlEnum("""IPOS""")||
||IPOA|Int32||XmlEnum("""IPOA""")||
||FULL|Int32||XmlEnum("""FULL""")||
||DREM|Int32||XmlEnum("""DREM""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||ADDM|Int32||XmlEnum("""ADDM""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev006001.PendingReason67Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev006001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev006001.PendingStatus70Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev006001.PendingStatusReason26>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev006001.PendingStatusReason26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev006001.PendingReason67Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Value ISO20022.Seev006001.PersonName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev006001.PostalAddress26||XmlElement()||
|+|Srnm|String||XmlElement()||
|+|FrstNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev006001.PersonName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev006001.PostalAddress26||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev006001.PersonName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev006001.PostalAddress26||XmlElement()||
|+|Srnm|String||XmlElement()||
|+|FrstNm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev006001.PostalAddress1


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

## Value ISO20022.Seev006001.PostalAddress26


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

## Value ISO20022.Seev006001.RejectedReason29Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev006001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev006001.RejectedReason57Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev006001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev006001.RejectedStatus31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev006001.RejectedStatusReason28>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev006001.RejectedStatus55Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev006001.RejectedStatusReason54>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev006001.RejectedStatusReason28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev006001.RejectedReason29Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Value ISO20022.Seev006001.RejectedStatusReason54


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev006001.RejectedReason57Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev006001.RejectionReason51Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ULNK|Int32||XmlEnum("""ULNK""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RBIS|Int32||XmlEnum("""RBIS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||INIR|Int32||XmlEnum("""INIR""")||
||EVNM|Int32||XmlEnum("""EVNM""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Seev006001.RejectionReason82Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DUPL|Int32||XmlEnum("""DUPL""")||
||IPED|Int32||XmlEnum("""IPED""")||
||PMNS|Int32||XmlEnum("""PMNS""")||
||NOSL|Int32||XmlEnum("""NOSL""")||
||LIST|Int32||XmlEnum("""LIST""")||
||LACK|Int32||XmlEnum("""LACK""")||
||OPTY|Int32||XmlEnum("""OPTY""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||SPLT|Int32||XmlEnum("""SPLT""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RESN|Int32||XmlEnum("""RESN""")||
||RBIS|Int32||XmlEnum("""RBIS""")||
||PRXY|Int32||XmlEnum("""PRXY""")||
||PART|Int32||XmlEnum("""PART""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NPOS|Int32||XmlEnum("""NPOS""")||
||LATE|Int32||XmlEnum("""LATE""")||
||IREG|Int32||XmlEnum("""IREG""")||
||IPOS|Int32||XmlEnum("""IPOS""")||
||IPOA|Int32||XmlEnum("""IPOA""")||
||FULL|Int32||XmlEnum("""FULL""")||
||EVNM|Int32||XmlEnum("""EVNM""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DREM|Int32||XmlEnum("""DREM""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||MCAN|Int32||XmlEnum("""MCAN""")||
||ADDM|Int32||XmlEnum("""ADDM""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Seev006001.SecuritiesEntryType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBA|Int32||XmlEnum("""INBA""")||
||UNBA|Int32||XmlEnum("""UNBA""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Seev006001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev006001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Seev006001.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev006001.SignedQuantityFormat14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|ISO20022.Seev006001.FinancialInstrumentQuantity45Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty))|

---

## Enum ISO20022.Seev006001.Status11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DREG|Int32||XmlEnum("""DREG""")||
||STIN|Int32||XmlEnum("""STIN""")||
||REGM|Int32||XmlEnum("""REGM""")||
||RCIS|Int32||XmlEnum("""RCIS""")||
||FRWD|Int32||XmlEnum("""FRWD""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CAND|Int32||XmlEnum("""CAND""")||
||ATTC|Int32||XmlEnum("""ATTC""")||
||PACK|Int32||XmlEnum("""PACK""")||

---

## Value ISO20022.Seev006001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev006001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev006001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev006001.TypeOfIdentification4Code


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

