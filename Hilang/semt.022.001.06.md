# semt.022.001.06
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt022001.AcknowledgedAcceptedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.AcknowledgementReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.AcknowledgedAcceptedStatus21Choice *-- ISO20022.Semt022001.AcknowledgementReason9
    class ISO20022.Semt022001.AcknowledgedAcceptedStatus23Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.AcknowledgementReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.AcknowledgedAcceptedStatus23Choice *-- ISO20022.Semt022001.AcknowledgementReason11
    class ISO20022.Semt022001.AcknowledgedAcceptedStatus24Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.AcknowledgementReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.AcknowledgedAcceptedStatus24Choice *-- ISO20022.Semt022001.AcknowledgementReason12
    class ISO20022.Semt022001.AcknowledgementReason11 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.AcknowledgementReason14Choice
    }
    ISO20022.Semt022001.AcknowledgementReason11 *-- ISO20022.Semt022001.AcknowledgementReason14Choice
    class ISO20022.Semt022001.AcknowledgementReason12 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.AcknowledgementReason15Choice
    }
    ISO20022.Semt022001.AcknowledgementReason12 *-- ISO20022.Semt022001.AcknowledgementReason15Choice
    class ISO20022.Semt022001.AcknowledgementReason12Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.AcknowledgementReason12Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.AcknowledgementReason14Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.AcknowledgementReason14Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.AcknowledgementReason15Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.AcknowledgementReason15Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.AcknowledgementReason3Code {
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Semt022001.AcknowledgementReason5Code {
        LATE = 
        RQWV = 
        NSTP = 
        CDRE = 
        CDRG = 
        CDCY = 
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Semt022001.AcknowledgementReason6Code {
        LATE = 
        NSTP = 
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Semt022001.AcknowledgementReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.AcknowledgementReason12Choice
    }
    ISO20022.Semt022001.AcknowledgementReason9 *-- ISO20022.Semt022001.AcknowledgementReason12Choice
    class ISO20022.Semt022001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Semt022001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt022001.BlockChainAddressWallet3 *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.CancellationReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.CancellationReason21Choice
    }
    ISO20022.Semt022001.CancellationReason10 *-- ISO20022.Semt022001.CancellationReason21Choice
    class ISO20022.Semt022001.CancellationReason21Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.CancellationReason21Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.CancellationReason22 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.CancellationReason36Choice
    }
    ISO20022.Semt022001.CancellationReason22 *-- ISO20022.Semt022001.CancellationReason36Choice
    class ISO20022.Semt022001.CancellationReason36Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.CancellationReason36Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.CancellationStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.CancellationReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.CancellationStatus15Choice *-- ISO20022.Semt022001.CancellationReason10
    class ISO20022.Semt022001.CancellationStatus24Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.CancellationReason22~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.CancellationStatus24Choice *-- ISO20022.Semt022001.CancellationReason22
    class ISO20022.Semt022001.CancelledStatusReason16Code {
        CORP = 
        CANI = 
        CANS = 
        CSUB = 
        CANT = 
        CANZ = 
        CTHP = 
        BYIY = 
        CXLR = 
        OTHR = 
        SCEX = 
    }
    class ISO20022.Semt022001.CancelledStatusReason5Code {
        OTHR = 
        CANI = 
    }
    class ISO20022.Semt022001.DeniedReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.DeniedReason15Choice
    }
    ISO20022.Semt022001.DeniedReason10 *-- ISO20022.Semt022001.DeniedReason15Choice
    class ISO20022.Semt022001.DeniedReason11 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.DeniedReason16Choice
    }
    ISO20022.Semt022001.DeniedReason11 *-- ISO20022.Semt022001.DeniedReason16Choice
    class ISO20022.Semt022001.DeniedReason15Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.DeniedReason15Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.DeniedReason16Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.DeniedReason16Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.DeniedReason4Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        LATE = 
        DSET = 
        DREP = 
        DPRG = 
        DCAN = 
        ADEA = 
    }
    class ISO20022.Semt022001.DeniedReason6Code {
        CDRG = 
        OTHR = 
        LATE = 
        DREP = 
        DPRG = 
        DSET = 
        DCAN = 
        CDRE = 
        CDCY = 
        ADEA = 
    }
    class ISO20022.Semt022001.DeniedStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.DeniedReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.DeniedStatus15Choice *-- ISO20022.Semt022001.DeniedReason10
    class ISO20022.Semt022001.DeniedStatus16Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.DeniedReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.DeniedStatus16Choice *-- ISO20022.Semt022001.DeniedReason11
    class ISO20022.Semt022001.FailingReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.FailingReason18Choice
    }
    ISO20022.Semt022001.FailingReason13 *-- ISO20022.Semt022001.FailingReason18Choice
    class ISO20022.Semt022001.FailingReason18Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.FailingReason18Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.FailingReason5Code {
        PREL = 
        PATD = 
        INBC = 
        CVAL = 
        CSDH = 
        CDLR = 
        PRSY = 
        CERT = 
        SETS = 
        REGT = 
        PRCY = 
        LIQU = 
        LATE = 
        LAAW = 
        FROZ = 
        DKNY = 
        DISA = 
        DENO = 
        CLHT = 
        BOTH = 
        BENO = 
        PHCK = 
        OTHR = 
        IAAD = 
        MINO = 
        CPEC = 
        SBLO = 
        CYCL = 
        BATC = 
        SDUT = 
        REFS = 
        NCON = 
        MONY = 
        LALO = 
        LACK = 
        LINK = 
        INCA = 
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NOFX = 
        PART = 
        PREA = 
        GLOB = 
        MUNO = 
        CLAC = 
        NEWI = 
        CHAS = 
        BLOC = 
        DOCC = 
        MLAT = 
        DOCY = 
        STCD = 
        PHSE = 
        AWSH = 
        OBJT = 
        CAIS = 
        CANR = 
        ADEA = 
        CLAT = 
        BYIY = 
        AWMO = 
    }
    class ISO20022.Semt022001.FailingStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.FailingReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.FailingStatus15Choice *-- ISO20022.Semt022001.FailingReason13
    class ISO20022.Semt022001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt022001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt022001.GenericOrganisationIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Semt022001.OrganisationIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Semt022001.GenericOrganisationIdentification1 *-- ISO20022.Semt022001.OrganisationIdentificationSchemeName1Choice
    class ISO20022.Semt022001.MatchingStatus25Choice {
        + Prtry  : ISO20022.Semt022001.ProprietaryStatusAndReason6
        + Umtchd  : ISO20022.Semt022001.UnmatchedStatus17Choice
        + Mtchd  : ISO20022.Semt022001.ProprietaryReason4
    }
    ISO20022.Semt022001.MatchingStatus25Choice *-- ISO20022.Semt022001.ProprietaryStatusAndReason6
    ISO20022.Semt022001.MatchingStatus25Choice *-- ISO20022.Semt022001.UnmatchedStatus17Choice
    ISO20022.Semt022001.MatchingStatus25Choice *-- ISO20022.Semt022001.ProprietaryReason4
    class ISO20022.Semt022001.ModificationProcessingStatus10Choice {
        + Prtry  : ISO20022.Semt022001.ProprietaryStatusAndReason6
        + Modfd  : ISO20022.Semt022001.ModificationStatus4Choice
        + Rprd  : ISO20022.Semt022001.RepairStatus13Choice
        + Rjctd  : ISO20022.Semt022001.RejectionStatus37Choice
        + Dnd  : ISO20022.Semt022001.DeniedStatus15Choice
        + PdgPrcg  : ISO20022.Semt022001.PendingProcessingStatus13Choice
        + AckdAccptd  : ISO20022.Semt022001.AcknowledgedAcceptedStatus23Choice
    }
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.ProprietaryStatusAndReason6
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.ModificationStatus4Choice
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.RepairStatus13Choice
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.RejectionStatus37Choice
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.DeniedStatus15Choice
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.PendingProcessingStatus13Choice
    ISO20022.Semt022001.ModificationProcessingStatus10Choice *-- ISO20022.Semt022001.AcknowledgedAcceptedStatus23Choice
    class ISO20022.Semt022001.ModificationReason4 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.ModificationReason4Choice
    }
    ISO20022.Semt022001.ModificationReason4 *-- ISO20022.Semt022001.ModificationReason4Choice
    class ISO20022.Semt022001.ModificationReason4Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.ModificationReason4Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.ModificationStatus4Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.ModificationReason4~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.ModificationStatus4Choice *-- ISO20022.Semt022001.ModificationReason4
    class ISO20022.Semt022001.ModifiedStatusReason1Code {
        OTHR = 
        MDBY = 
    }
    class ISO20022.Semt022001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Semt022001.OrganisationIdentification31 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Semt022001.GenericOrganisationIdentification1~
        + AnyBIC  : String
    }
    ISO20022.Semt022001.OrganisationIdentification31 *-- ISO20022.Semt022001.GenericOrganisationIdentification1
    class ISO20022.Semt022001.OrganisationIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt022001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt022001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Semt022001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Semt022001.PartyIdentification127Choice *-- ISO20022.Semt022001.GenericIdentification36
    class ISO20022.Semt022001.PartyIdentification144 {
        + LEI  : String
        + Id  : ISO20022.Semt022001.PartyIdentification127Choice
    }
    ISO20022.Semt022001.PartyIdentification144 *-- ISO20022.Semt022001.PartyIdentification127Choice
    class ISO20022.Semt022001.PendingProcessingReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.PendingProcessingReason12Choice
    }
    ISO20022.Semt022001.PendingProcessingReason10 *-- ISO20022.Semt022001.PendingProcessingReason12Choice
    class ISO20022.Semt022001.PendingProcessingReason10Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.PendingProcessingReason10Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.PendingProcessingReason12Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.PendingProcessingReason12Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.PendingProcessingReason2Code {
        INBC = 
        CDAC = 
        CDLR = 
        CDEL = 
        CVAL = 
        CSDH = 
        CERT = 
        LIQU = 
        DENO = 
        OTHR = 
        MINO = 
        MONY = 
        LALO = 
        LACK = 
        NEXT = 
        FLIM = 
        COLL = 
        YCOL = 
        GLOB = 
        MUNO = 
        BLOC = 
        NOFX = 
        DOCY = 
        CAIS = 
        ADEA = 
    }
    class ISO20022.Semt022001.PendingProcessingReason3Code {
        CERT = 
        DENO = 
        OTHR = 
        MINO = 
        NEXT = 
        MUNO = 
        BLOC = 
        ADEA = 
    }
    class ISO20022.Semt022001.PendingProcessingReason8 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.PendingProcessingReason10Choice
    }
    ISO20022.Semt022001.PendingProcessingReason8 *-- ISO20022.Semt022001.PendingProcessingReason10Choice
    class ISO20022.Semt022001.PendingProcessingStatus11Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.PendingProcessingReason8~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.PendingProcessingStatus11Choice *-- ISO20022.Semt022001.PendingProcessingReason8
    class ISO20022.Semt022001.PendingProcessingStatus13Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.PendingProcessingReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.PendingProcessingStatus13Choice *-- ISO20022.Semt022001.PendingProcessingReason10
    class ISO20022.Semt022001.PendingReason16 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.PendingReason28Choice
    }
    ISO20022.Semt022001.PendingReason16 *-- ISO20022.Semt022001.PendingReason28Choice
    class ISO20022.Semt022001.PendingReason17 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.PendingReason30Choice
    }
    ISO20022.Semt022001.PendingReason17 *-- ISO20022.Semt022001.PendingReason30Choice
    class ISO20022.Semt022001.PendingReason28Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.PendingReason28Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.PendingReason28Code {
        PREL = 
        PATD = 
        INBC = 
        CDLR = 
        CVAL = 
        CSDH = 
        PRSY = 
        CERT = 
        SETS = 
        REGT = 
        PRCY = 
        LIQU = 
        LATE = 
        LAAW = 
        FROZ = 
        DKNY = 
        DISA = 
        DENO = 
        CLHT = 
        BOTH = 
        BENO = 
        PHCK = 
        OTHR = 
        IAAD = 
        MINO = 
        CPEC = 
        SBLO = 
        CYCL = 
        BATC = 
        SDUT = 
        REFS = 
        NCON = 
        MONY = 
        LALO = 
        LACK = 
        FUTU = 
        LINK = 
        INCA = 
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NOFX = 
        NMAS = 
        PART = 
        PREA = 
        GLOB = 
        MUNO = 
        CLAC = 
        NEWI = 
        CHAS = 
        BLOC = 
        DOCC = 
        DOCY = 
        TAMM = 
        PHSE = 
        AWSH = 
        REFU = 
        CAIS = 
        ADEA = 
        AWMO = 
    }
    class ISO20022.Semt022001.PendingReason30Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.PendingReason30Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.PendingReason32 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.PendingReason69Choice
    }
    ISO20022.Semt022001.PendingReason32 *-- ISO20022.Semt022001.PendingReason69Choice
    class ISO20022.Semt022001.PendingReason69Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.PendingReason69Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt022001.PendingReason9Code {
        INBC = 
        CDAC = 
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt022001.PendingStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.PendingReason16~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.PendingStatus38Choice *-- ISO20022.Semt022001.PendingReason16
    class ISO20022.Semt022001.PendingStatus39Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.PendingReason17~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.PendingStatus39Choice *-- ISO20022.Semt022001.PendingReason17
    class ISO20022.Semt022001.PendingStatus73Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.PendingReason32~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.PendingStatus73Choice *-- ISO20022.Semt022001.PendingReason32
    class ISO20022.Semt022001.ProcessingStatus86Choice {
        + Canc  : ISO20022.Semt022001.CancellationStatus15Choice
        + Dnd  : ISO20022.Semt022001.DeniedStatus16Choice
        + Prtry  : ISO20022.Semt022001.ProprietaryStatusAndReason6
        + AckdAccptd  : ISO20022.Semt022001.AcknowledgedAcceptedStatus24Choice
        + Rpr  : ISO20022.Semt022001.RejectionOrRepairStatus42Choice
        + Rjctd  : ISO20022.Semt022001.RejectionOrRepairStatus43Choice
        + PdgCxl  : ISO20022.Semt022001.PendingStatus39Choice
    }
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.CancellationStatus15Choice
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.DeniedStatus16Choice
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.ProprietaryStatusAndReason6
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.AcknowledgedAcceptedStatus24Choice
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.RejectionOrRepairStatus42Choice
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.RejectionOrRepairStatus43Choice
    ISO20022.Semt022001.ProcessingStatus86Choice *-- ISO20022.Semt022001.PendingStatus39Choice
    class ISO20022.Semt022001.ProcessingStatus87Choice {
        + ModReqd  : ISO20022.Semt022001.ProprietaryReason4
        + CxlReqd  : ISO20022.Semt022001.ProprietaryReason4
        + Prtry  : ISO20022.Semt022001.ProprietaryStatusAndReason6
        + PdgCxl  : ISO20022.Semt022001.PendingStatus38Choice
        + Canc  : ISO20022.Semt022001.CancellationStatus24Choice
        + Rpr  : ISO20022.Semt022001.RepairStatus12Choice
        + Rjctd  : ISO20022.Semt022001.RejectionStatus38Choice
        + PdgPrcg  : ISO20022.Semt022001.PendingProcessingStatus11Choice
        + AckdAccptd  : ISO20022.Semt022001.AcknowledgedAcceptedStatus21Choice
    }
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.ProprietaryReason4
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.ProprietaryReason4
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.ProprietaryStatusAndReason6
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.PendingStatus38Choice
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.CancellationStatus24Choice
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.RepairStatus12Choice
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.RejectionStatus38Choice
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.PendingProcessingStatus11Choice
    ISO20022.Semt022001.ProcessingStatus87Choice *-- ISO20022.Semt022001.AcknowledgedAcceptedStatus21Choice
    class ISO20022.Semt022001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Semt022001.GenericIdentification30
    }
    ISO20022.Semt022001.ProprietaryReason4 *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Semt022001.GenericIdentification30
    }
    ISO20022.Semt022001.ProprietaryStatusAndReason6 *-- ISO20022.Semt022001.ProprietaryReason4
    ISO20022.Semt022001.ProprietaryStatusAndReason6 *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.RejectionAndRepairReason37Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.RejectionAndRepairReason37Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.RejectionAndRepairReason38Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.RejectionAndRepairReason38Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.RejectionOrRepairReason37 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.RejectionAndRepairReason37Choice
    }
    ISO20022.Semt022001.RejectionOrRepairReason37 *-- ISO20022.Semt022001.RejectionAndRepairReason37Choice
    class ISO20022.Semt022001.RejectionOrRepairReason38 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.RejectionAndRepairReason38Choice
    }
    ISO20022.Semt022001.RejectionOrRepairReason38 *-- ISO20022.Semt022001.RejectionAndRepairReason38Choice
    class ISO20022.Semt022001.RejectionOrRepairStatus42Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.RejectionOrRepairReason37~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.RejectionOrRepairStatus42Choice *-- ISO20022.Semt022001.RejectionOrRepairReason37
    class ISO20022.Semt022001.RejectionOrRepairStatus43Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.RejectionOrRepairReason38~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.RejectionOrRepairStatus43Choice *-- ISO20022.Semt022001.RejectionOrRepairReason38
    class ISO20022.Semt022001.RejectionReason42Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.RejectionReason42Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.RejectionReason43Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.RejectionReason43Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.RejectionReason57 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.RejectionReason42Choice
    }
    ISO20022.Semt022001.RejectionReason57 *-- ISO20022.Semt022001.RejectionReason42Choice
    class ISO20022.Semt022001.RejectionReason58 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.RejectionReason43Choice
    }
    ISO20022.Semt022001.RejectionReason58 *-- ISO20022.Semt022001.RejectionReason43Choice
    class ISO20022.Semt022001.RejectionReason71Code {
        INVL = 
        INVM = 
        REFE = 
        OTHR = 
        NRGN = 
        NRGM = 
        SAFE = 
        LATE = 
        ADEA = 
    }
    class ISO20022.Semt022001.RejectionReason72Code {
        VALR = 
        INVN = 
        INVB = 
        INVL = 
        IEXE = 
        DEPT = 
        ICAG = 
        ICUS = 
        OTHR = 
        INPS = 
        SDUT = 
        SETR = 
        DDAT = 
        CASY = 
        CAEV = 
        IIND = 
        SETS = 
        TXST = 
        MUNO = 
        BATC = 
        MINO = 
        DMON = 
        REFE = 
        PHYS = 
        NCRR = 
        RTGS = 
        PLCE = 
        DTRD = 
        DDEA = 
        CASH = 
        LATE = 
        DSEC = 
        ADEA = 
        DQUA = 
        SAFE = 
    }
    class ISO20022.Semt022001.RejectionReason73Code {
        VALR = 
        INVN = 
        INVL = 
        INVB = 
        IEXE = 
        DEPT = 
        ICAG = 
        ICUS = 
        OTHR = 
        INPS = 
        SDUT = 
        SETR = 
        DDAT = 
        CASY = 
        CAEV = 
        IIND = 
        SETS = 
        TXST = 
        MUNO = 
        BATC = 
        MINO = 
        DMON = 
        REFE = 
        PHYS = 
        NCRR = 
        RTGS = 
        PLCE = 
        DTRD = 
        DDEA = 
        CASH = 
        LATE = 
        DSEC = 
        ADEA = 
        DQUA = 
        SAFE = 
    }
    class ISO20022.Semt022001.RejectionReason74Code {
        OTHR = 
        NRGM = 
        REFE = 
        NRGN = 
        LATE = 
        ADEA = 
        SAFE = 
    }
    class ISO20022.Semt022001.RejectionStatus37Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.RejectionReason57~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.RejectionStatus37Choice *-- ISO20022.Semt022001.RejectionReason57
    class ISO20022.Semt022001.RejectionStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.RejectionReason58~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.RejectionStatus38Choice *-- ISO20022.Semt022001.RejectionReason58
    class ISO20022.Semt022001.RepairReason10Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.RepairReason10Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.RepairReason4Code {
        ICUS = 
        DEPT = 
        ICAG = 
        IEXE = 
        OTHR = 
        SDUT = 
        INPS = 
        TXST = 
        SETS = 
        SETR = 
        SAFE = 
        RTGS = 
        REFE = 
        PLCE = 
        PHYS = 
        NCRR = 
        MUNO = 
        MINO = 
        IIND = 
        DTRD = 
        DSEC = 
        DQUA = 
        DMON = 
        DDEA = 
        DDAT = 
        CASY = 
        CASH = 
        CAEV = 
        BATC = 
    }
    class ISO20022.Semt022001.RepairReason8 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.RepairReason10Choice
    }
    ISO20022.Semt022001.RepairReason8 *-- ISO20022.Semt022001.RepairReason10Choice
    class ISO20022.Semt022001.RepairReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.RepairReason10Choice
    }
    ISO20022.Semt022001.RepairReason9 *-- ISO20022.Semt022001.RepairReason10Choice
    class ISO20022.Semt022001.RepairStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.RepairReason8~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.RepairStatus12Choice *-- ISO20022.Semt022001.RepairReason8
    class ISO20022.Semt022001.RepairStatus13Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.RepairReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.RepairStatus13Choice *-- ISO20022.Semt022001.RepairReason9
    class ISO20022.Semt022001.SecuritiesAccount22 {
        + Nm  : String
        + Tp  : ISO20022.Semt022001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt022001.SecuritiesAccount22 *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 {
        # StsTrl  : global::System.Collections.Generic.List~ISO20022.Semt022001.StatusTrail12~
        # AcctOwnr  : ISO20022.Semt022001.PartyIdentification144
        # BlckChainAdrOrWllt  : ISO20022.Semt022001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt022001.SecuritiesAccount22
        # TxId  : ISO20022.Semt022001.TransactionIdentifications54
        # QryRef  : String
        # Pgntn  : ISO20022.Semt022001.Pagination1
    }
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.StatusTrail12
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.PartyIdentification144
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.BlockChainAddressWallet3
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.SecuritiesAccount22
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.TransactionIdentifications54
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.Pagination1
    class ISO20022.Semt022001.SettlementStatus32Choice {
        + Prtry  : ISO20022.Semt022001.ProprietaryStatusAndReason6
        + Flng  : ISO20022.Semt022001.FailingStatus15Choice
        + Pdg  : ISO20022.Semt022001.PendingStatus73Choice
    }
    ISO20022.Semt022001.SettlementStatus32Choice *-- ISO20022.Semt022001.ProprietaryStatusAndReason6
    ISO20022.Semt022001.SettlementStatus32Choice *-- ISO20022.Semt022001.FailingStatus15Choice
    ISO20022.Semt022001.SettlementStatus32Choice *-- ISO20022.Semt022001.PendingStatus73Choice
    class ISO20022.Semt022001.StatusTrail12 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt022001.SupplementaryData1~
        + Sttld  : ISO20022.Semt022001.ProprietaryReason4
        + CxlSts  : ISO20022.Semt022001.ProcessingStatus86Choice
        + ModPrcgSts  : ISO20022.Semt022001.ModificationProcessingStatus10Choice
        + SttlmSts  : ISO20022.Semt022001.SettlementStatus32Choice
        + MtchgSts  : ISO20022.Semt022001.MatchingStatus25Choice
        + IfrrdMtchgSts  : ISO20022.Semt022001.MatchingStatus25Choice
        + PrcgSts  : ISO20022.Semt022001.ProcessingStatus87Choice
        + UsrId  : String
        + SndgOrgId  : ISO20022.Semt022001.OrganisationIdentification31
        + StsDt  : DateTime
    }
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.SupplementaryData1
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.ProprietaryReason4
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.ProcessingStatus86Choice
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.ModificationProcessingStatus10Choice
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.SettlementStatus32Choice
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.MatchingStatus25Choice
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.MatchingStatus25Choice
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.ProcessingStatus87Choice
    ISO20022.Semt022001.StatusTrail12 *-- ISO20022.Semt022001.OrganisationIdentification31
    class ISO20022.Semt022001.SupplementaryData1 {
        + Envlp  : ISO20022.Semt022001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt022001.SupplementaryData1 *-- ISO20022.Semt022001.SupplementaryDataEnvelope1
    class ISO20022.Semt022001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt022001.TransactionIdentifications54 {
        + PrcrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
        + UnqTxIdr  : String
        + TradId  : String
    }
    class ISO20022.Semt022001.UnmatchedReason12Code {
        DCMX = 
        DMCT = 
        DDAT = 
        UNBR = 
        DELN = 
        DTRD = 
        TXST = 
        SETR = 
        SETS = 
        DMON = 
        SAFE = 
        RTGS = 
        REGD = 
        IEXE = 
        ICUS = 
        ICAG = 
        DEPT = 
        PODU = 
        PLCE = 
        INPS = 
        PHYS = 
        FRAP = 
        OTHR = 
        DTRA = 
        NMAS = 
        CMIS = 
        MIME = 
        LATE = 
        LEOG = 
        DQUA = 
        DSEC = 
        DDEA = 
        NCRR = 
        CLAT = 
        CPCA = 
        IIND = 
        ACRU = 
        ADEA = 
    }
    class ISO20022.Semt022001.UnmatchedReason16 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022001.UnmatchedReason23Choice
    }
    ISO20022.Semt022001.UnmatchedReason16 *-- ISO20022.Semt022001.UnmatchedReason23Choice
    class ISO20022.Semt022001.UnmatchedReason23Choice {
        + Prtry  : ISO20022.Semt022001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt022001.UnmatchedReason23Choice *-- ISO20022.Semt022001.GenericIdentification30
    class ISO20022.Semt022001.UnmatchedStatus17Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022001.UnmatchedReason16~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022001.UnmatchedStatus17Choice *-- ISO20022.Semt022001.UnmatchedReason16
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

## Value ISO20022.Semt022001.AcknowledgedAcceptedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.AcknowledgementReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.AcknowledgedAcceptedStatus23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.AcknowledgementReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.AcknowledgedAcceptedStatus24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.AcknowledgementReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.AcknowledgementReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.AcknowledgementReason14Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.AcknowledgementReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.AcknowledgementReason15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.AcknowledgementReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.AcknowledgementReason14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.AcknowledgementReason15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.AcknowledgementReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022001.AcknowledgementReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LATE|Int32||XmlEnum("""LATE""")||
||RQWV|Int32||XmlEnum("""RQWV""")||
||NSTP|Int32||XmlEnum("""NSTP""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022001.AcknowledgementReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LATE|Int32||XmlEnum("""LATE""")||
||NSTP|Int32||XmlEnum("""NSTP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt022001.AcknowledgementReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.AcknowledgementReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt022001.CancellationReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.CancellationReason21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.CancellationReason21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.CancellationReason22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.CancellationReason36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.CancellationReason36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.CancellationStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.CancellationReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.CancellationStatus24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.CancellationReason22>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt022001.CancelledStatusReason16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CORP|Int32||XmlEnum("""CORP""")||
||CANI|Int32||XmlEnum("""CANI""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANT|Int32||XmlEnum("""CANT""")||
||CANZ|Int32||XmlEnum("""CANZ""")||
||CTHP|Int32||XmlEnum("""CTHP""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||CXLR|Int32||XmlEnum("""CXLR""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SCEX|Int32||XmlEnum("""SCEX""")||

---

## Enum ISO20022.Semt022001.CancelledStatusReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Semt022001.DeniedReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.DeniedReason15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.DeniedReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.DeniedReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.DeniedReason15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.DeniedReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.DeniedReason4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DSET|Int32||XmlEnum("""DSET""")||
||DREP|Int32||XmlEnum("""DREP""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022001.DeniedReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DREP|Int32||XmlEnum("""DREP""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DSET|Int32||XmlEnum("""DSET""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt022001.DeniedStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.DeniedReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.DeniedStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.DeniedReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Type ISO20022.Semt022001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmTxAudtTrlRpt|ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesSttlmTxAudtTrlRpt))|

---

## Value ISO20022.Semt022001.FailingReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.FailingReason18Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.FailingReason18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.FailingReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREL|Int32||XmlEnum("""PREL""")||
||PATD|Int32||XmlEnum("""PATD""")||
||INBC|Int32||XmlEnum("""INBC""")||
||CVAL|Int32||XmlEnum("""CVAL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||CDLR|Int32||XmlEnum("""CDLR""")||
||PRSY|Int32||XmlEnum("""PRSY""")||
||CERT|Int32||XmlEnum("""CERT""")||
||SETS|Int32||XmlEnum("""SETS""")||
||REGT|Int32||XmlEnum("""REGT""")||
||PRCY|Int32||XmlEnum("""PRCY""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LAAW|Int32||XmlEnum("""LAAW""")||
||FROZ|Int32||XmlEnum("""FROZ""")||
||DKNY|Int32||XmlEnum("""DKNY""")||
||DISA|Int32||XmlEnum("""DISA""")||
||DENO|Int32||XmlEnum("""DENO""")||
||CLHT|Int32||XmlEnum("""CLHT""")||
||BOTH|Int32||XmlEnum("""BOTH""")||
||BENO|Int32||XmlEnum("""BENO""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||MINO|Int32||XmlEnum("""MINO""")||
||CPEC|Int32||XmlEnum("""CPEC""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||BATC|Int32||XmlEnum("""BATC""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||REFS|Int32||XmlEnum("""REFS""")||
||NCON|Int32||XmlEnum("""NCON""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||LINK|Int32||XmlEnum("""LINK""")||
||INCA|Int32||XmlEnum("""INCA""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||PART|Int32||XmlEnum("""PART""")||
||PREA|Int32||XmlEnum("""PREA""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||NEWI|Int32||XmlEnum("""NEWI""")||
||CHAS|Int32||XmlEnum("""CHAS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||MLAT|Int32||XmlEnum("""MLAT""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||STCD|Int32||XmlEnum("""STCD""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||AWSH|Int32||XmlEnum("""AWSH""")||
||OBJT|Int32||XmlEnum("""OBJT""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||CANR|Int32||XmlEnum("""CANR""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Semt022001.FailingStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.FailingReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt022001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt022001.GenericOrganisationIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Semt022001.OrganisationIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Semt022001.MatchingStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.ProprietaryStatusAndReason6||XmlElement()||
|+|Umtchd|ISO20022.Semt022001.UnmatchedStatus17Choice||XmlElement()||
|+|Mtchd|ISO20022.Semt022001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Umtchd),validElement(Mtchd),validChoice(Prtry,Umtchd,Mtchd))|

---

## Value ISO20022.Semt022001.ModificationProcessingStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.ProprietaryStatusAndReason6||XmlElement()||
|+|Modfd|ISO20022.Semt022001.ModificationStatus4Choice||XmlElement()||
|+|Rprd|ISO20022.Semt022001.RepairStatus13Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt022001.RejectionStatus37Choice||XmlElement()||
|+|Dnd|ISO20022.Semt022001.DeniedStatus15Choice||XmlElement()||
|+|PdgPrcg|ISO20022.Semt022001.PendingProcessingStatus13Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Semt022001.AcknowledgedAcceptedStatus23Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Modfd),validElement(Rprd),validElement(Rjctd),validElement(Dnd),validElement(PdgPrcg),validElement(AckdAccptd),validChoice(Prtry,Modfd,Rprd,Rjctd,Dnd,PdgPrcg,AckdAccptd))|

---

## Value ISO20022.Semt022001.ModificationReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.ModificationReason4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.ModificationReason4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.ModificationStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.ModificationReason4>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt022001.ModifiedStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MDBY|Int32||XmlEnum("""MDBY""")||

---

## Enum ISO20022.Semt022001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Semt022001.OrganisationIdentification31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Semt022001.GenericOrganisationIdentification1>||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Semt022001.OrganisationIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt022001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt022001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Semt022001.PartyIdentification144


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt022001.PartyIdentification127Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt022001.PendingProcessingReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.PendingProcessingReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.PendingProcessingReason10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.PendingProcessingReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.PendingProcessingReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBC|Int32||XmlEnum("""INBC""")||
||CDAC|Int32||XmlEnum("""CDAC""")||
||CDLR|Int32||XmlEnum("""CDLR""")||
||CDEL|Int32||XmlEnum("""CDEL""")||
||CVAL|Int32||XmlEnum("""CVAL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||CERT|Int32||XmlEnum("""CERT""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||DENO|Int32||XmlEnum("""DENO""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MINO|Int32||XmlEnum("""MINO""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||NEXT|Int32||XmlEnum("""NEXT""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022001.PendingProcessingReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CERT|Int32||XmlEnum("""CERT""")||
||DENO|Int32||XmlEnum("""DENO""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MINO|Int32||XmlEnum("""MINO""")||
||NEXT|Int32||XmlEnum("""NEXT""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt022001.PendingProcessingReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.PendingProcessingReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.PendingProcessingStatus11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.PendingProcessingReason8>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.PendingProcessingStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.PendingProcessingReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.PendingReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.PendingReason28Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.PendingReason17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.PendingReason30Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.PendingReason28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.PendingReason28Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREL|Int32||XmlEnum("""PREL""")||
||PATD|Int32||XmlEnum("""PATD""")||
||INBC|Int32||XmlEnum("""INBC""")||
||CDLR|Int32||XmlEnum("""CDLR""")||
||CVAL|Int32||XmlEnum("""CVAL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||PRSY|Int32||XmlEnum("""PRSY""")||
||CERT|Int32||XmlEnum("""CERT""")||
||SETS|Int32||XmlEnum("""SETS""")||
||REGT|Int32||XmlEnum("""REGT""")||
||PRCY|Int32||XmlEnum("""PRCY""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LAAW|Int32||XmlEnum("""LAAW""")||
||FROZ|Int32||XmlEnum("""FROZ""")||
||DKNY|Int32||XmlEnum("""DKNY""")||
||DISA|Int32||XmlEnum("""DISA""")||
||DENO|Int32||XmlEnum("""DENO""")||
||CLHT|Int32||XmlEnum("""CLHT""")||
||BOTH|Int32||XmlEnum("""BOTH""")||
||BENO|Int32||XmlEnum("""BENO""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||MINO|Int32||XmlEnum("""MINO""")||
||CPEC|Int32||XmlEnum("""CPEC""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||BATC|Int32||XmlEnum("""BATC""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||REFS|Int32||XmlEnum("""REFS""")||
||NCON|Int32||XmlEnum("""NCON""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||LINK|Int32||XmlEnum("""LINK""")||
||INCA|Int32||XmlEnum("""INCA""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||NMAS|Int32||XmlEnum("""NMAS""")||
||PART|Int32||XmlEnum("""PART""")||
||PREA|Int32||XmlEnum("""PREA""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||NEWI|Int32||XmlEnum("""NEWI""")||
||CHAS|Int32||XmlEnum("""CHAS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||TAMM|Int32||XmlEnum("""TAMM""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||AWSH|Int32||XmlEnum("""AWSH""")||
||REFU|Int32||XmlEnum("""REFU""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Semt022001.PendingReason30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.PendingReason32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.PendingReason69Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.PendingReason69Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022001.PendingReason9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBC|Int32||XmlEnum("""INBC""")||
||CDAC|Int32||XmlEnum("""CDAC""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt022001.PendingStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.PendingReason16>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.PendingStatus39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.PendingReason17>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.PendingStatus73Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.PendingReason32>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.ProcessingStatus86Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Canc|ISO20022.Semt022001.CancellationStatus15Choice||XmlElement()||
|+|Dnd|ISO20022.Semt022001.DeniedStatus16Choice||XmlElement()||
|+|Prtry|ISO20022.Semt022001.ProprietaryStatusAndReason6||XmlElement()||
|+|AckdAccptd|ISO20022.Semt022001.AcknowledgedAcceptedStatus24Choice||XmlElement()||
|+|Rpr|ISO20022.Semt022001.RejectionOrRepairStatus42Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt022001.RejectionOrRepairStatus43Choice||XmlElement()||
|+|PdgCxl|ISO20022.Semt022001.PendingStatus39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Canc),validElement(Dnd),validElement(Prtry),validElement(AckdAccptd),validElement(Rpr),validElement(Rjctd),validElement(PdgCxl),validChoice(Canc,Dnd,Prtry,AckdAccptd,Rpr,Rjctd,PdgCxl))|

---

## Value ISO20022.Semt022001.ProcessingStatus87Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ModReqd|ISO20022.Semt022001.ProprietaryReason4||XmlElement()||
|+|CxlReqd|ISO20022.Semt022001.ProprietaryReason4||XmlElement()||
|+|Prtry|ISO20022.Semt022001.ProprietaryStatusAndReason6||XmlElement()||
|+|PdgCxl|ISO20022.Semt022001.PendingStatus38Choice||XmlElement()||
|+|Canc|ISO20022.Semt022001.CancellationStatus24Choice||XmlElement()||
|+|Rpr|ISO20022.Semt022001.RepairStatus12Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt022001.RejectionStatus38Choice||XmlElement()||
|+|PdgPrcg|ISO20022.Semt022001.PendingProcessingStatus11Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Semt022001.AcknowledgedAcceptedStatus21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ModReqd),validElement(CxlReqd),validElement(Prtry),validElement(PdgCxl),validElement(Canc),validElement(Rpr),validElement(Rjctd),validElement(PdgPrcg),validElement(AckdAccptd),validChoice(ModReqd,CxlReqd,Prtry,PdgCxl,Canc,Rpr,Rjctd,PdgPrcg,AckdAccptd))|

---

## Value ISO20022.Semt022001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Semt022001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Semt022001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Semt022001.RejectionAndRepairReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.RejectionAndRepairReason38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.RejectionOrRepairReason37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.RejectionAndRepairReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.RejectionOrRepairReason38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.RejectionAndRepairReason38Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.RejectionOrRepairStatus42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.RejectionOrRepairReason37>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.RejectionOrRepairStatus43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.RejectionOrRepairReason38>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.RejectionReason42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.RejectionReason43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.RejectionReason57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.RejectionReason42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.RejectionReason58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.RejectionReason43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Semt022001.RejectionReason71Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INVL|Int32||XmlEnum("""INVL""")||
||INVM|Int32||XmlEnum("""INVM""")||
||REFE|Int32||XmlEnum("""REFE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022001.RejectionReason72Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VALR|Int32||XmlEnum("""VALR""")||
||INVN|Int32||XmlEnum("""INVN""")||
||INVB|Int32||XmlEnum("""INVB""")||
||INVL|Int32||XmlEnum("""INVL""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||INPS|Int32||XmlEnum("""INPS""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||SETR|Int32||XmlEnum("""SETR""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CASY|Int32||XmlEnum("""CASY""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||IIND|Int32||XmlEnum("""IIND""")||
||SETS|Int32||XmlEnum("""SETS""")||
||TXST|Int32||XmlEnum("""TXST""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||BATC|Int32||XmlEnum("""BATC""")||
||MINO|Int32||XmlEnum("""MINO""")||
||DMON|Int32||XmlEnum("""DMON""")||
||REFE|Int32||XmlEnum("""REFE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||CASH|Int32||XmlEnum("""CASH""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||SAFE|Int32||XmlEnum("""SAFE""")||

---

## Enum ISO20022.Semt022001.RejectionReason73Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VALR|Int32||XmlEnum("""VALR""")||
||INVN|Int32||XmlEnum("""INVN""")||
||INVL|Int32||XmlEnum("""INVL""")||
||INVB|Int32||XmlEnum("""INVB""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||INPS|Int32||XmlEnum("""INPS""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||SETR|Int32||XmlEnum("""SETR""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CASY|Int32||XmlEnum("""CASY""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||IIND|Int32||XmlEnum("""IIND""")||
||SETS|Int32||XmlEnum("""SETS""")||
||TXST|Int32||XmlEnum("""TXST""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||BATC|Int32||XmlEnum("""BATC""")||
||MINO|Int32||XmlEnum("""MINO""")||
||DMON|Int32||XmlEnum("""DMON""")||
||REFE|Int32||XmlEnum("""REFE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||CASH|Int32||XmlEnum("""CASH""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||SAFE|Int32||XmlEnum("""SAFE""")||

---

## Enum ISO20022.Semt022001.RejectionReason74Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||REFE|Int32||XmlEnum("""REFE""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||SAFE|Int32||XmlEnum("""SAFE""")||

---

## Value ISO20022.Semt022001.RejectionStatus37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.RejectionReason57>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.RejectionStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.RejectionReason58>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.RepairReason10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022001.RepairReason4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICUS|Int32||XmlEnum("""ICUS""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||INPS|Int32||XmlEnum("""INPS""")||
||TXST|Int32||XmlEnum("""TXST""")||
||SETS|Int32||XmlEnum("""SETS""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||REFE|Int32||XmlEnum("""REFE""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||MINO|Int32||XmlEnum("""MINO""")||
||IIND|Int32||XmlEnum("""IIND""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DMON|Int32||XmlEnum("""DMON""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CASY|Int32||XmlEnum("""CASY""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||BATC|Int32||XmlEnum("""BATC""")||

---

## Value ISO20022.Semt022001.RepairReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.RepairReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.RepairReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.RepairReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.RepairStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.RepairReason8>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.RepairStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.RepairReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022001.SecuritiesAccount22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Entity ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StsTrl|global::System.Collections.Generic.List<ISO20022.Semt022001.StatusTrail12>||XmlElement()||
|#|AcctOwnr|ISO20022.Semt022001.PartyIdentification144||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt022001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt022001.SecuritiesAccount22||XmlElement()||
|#|TxId|ISO20022.Semt022001.TransactionIdentifications54||XmlElement()||
|#|QryRef|String||XmlElement()||
|#|Pgntn|ISO20022.Semt022001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""StsTrl""",StsTrl),validElement(StsTrl),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(TxId),validElement(Pgntn))|

---

## Value ISO20022.Semt022001.SettlementStatus32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.ProprietaryStatusAndReason6||XmlElement()||
|+|Flng|ISO20022.Semt022001.FailingStatus15Choice||XmlElement()||
|+|Pdg|ISO20022.Semt022001.PendingStatus73Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Value ISO20022.Semt022001.StatusTrail12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt022001.SupplementaryData1>||XmlElement()||
|+|Sttld|ISO20022.Semt022001.ProprietaryReason4||XmlElement()||
|+|CxlSts|ISO20022.Semt022001.ProcessingStatus86Choice||XmlElement()||
|+|ModPrcgSts|ISO20022.Semt022001.ModificationProcessingStatus10Choice||XmlElement()||
|+|SttlmSts|ISO20022.Semt022001.SettlementStatus32Choice||XmlElement()||
|+|MtchgSts|ISO20022.Semt022001.MatchingStatus25Choice||XmlElement()||
|+|IfrrdMtchgSts|ISO20022.Semt022001.MatchingStatus25Choice||XmlElement()||
|+|PrcgSts|ISO20022.Semt022001.ProcessingStatus87Choice||XmlElement()||
|+|UsrId|String||XmlElement()||
|+|SndgOrgId|ISO20022.Semt022001.OrganisationIdentification31||XmlElement()||
|+|StsDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Sttld),validElement(CxlSts),validElement(ModPrcgSts),validElement(SttlmSts),validElement(MtchgSts),validElement(IfrrdMtchgSts),validElement(PrcgSts),validElement(SndgOrgId))|

---

## Value ISO20022.Semt022001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt022001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt022001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt022001.TransactionIdentifications54


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
|+|UnqTxIdr|String||XmlElement()||
|+|TradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""))|

---

## Enum ISO20022.Semt022001.UnmatchedReason12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DCMX|Int32||XmlEnum("""DCMX""")||
||DMCT|Int32||XmlEnum("""DMCT""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||UNBR|Int32||XmlEnum("""UNBR""")||
||DELN|Int32||XmlEnum("""DELN""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||TXST|Int32||XmlEnum("""TXST""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SETS|Int32||XmlEnum("""SETS""")||
||DMON|Int32||XmlEnum("""DMON""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||REGD|Int32||XmlEnum("""REGD""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||PODU|Int32||XmlEnum("""PODU""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||INPS|Int32||XmlEnum("""INPS""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||FRAP|Int32||XmlEnum("""FRAP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||DTRA|Int32||XmlEnum("""DTRA""")||
||NMAS|Int32||XmlEnum("""NMAS""")||
||CMIS|Int32||XmlEnum("""CMIS""")||
||MIME|Int32||XmlEnum("""MIME""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LEOG|Int32||XmlEnum("""LEOG""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||CPCA|Int32||XmlEnum("""CPCA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt022001.UnmatchedReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022001.UnmatchedReason23Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt022001.UnmatchedReason23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022001.UnmatchedStatus17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022001.UnmatchedReason16>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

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

