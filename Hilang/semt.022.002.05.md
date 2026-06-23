# semt.022.002.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt022002.AcknowledgedAcceptedStatus25Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.AcknowledgementReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.AcknowledgedAcceptedStatus25Choice *-- ISO20022.Semt022002.AcknowledgementReason13
    class ISO20022.Semt022002.AcknowledgedAcceptedStatus30Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.AcknowledgementReason18~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.AcknowledgedAcceptedStatus30Choice *-- ISO20022.Semt022002.AcknowledgementReason18
    class ISO20022.Semt022002.AcknowledgedAcceptedStatus31Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.AcknowledgementReason19~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.AcknowledgedAcceptedStatus31Choice *-- ISO20022.Semt022002.AcknowledgementReason19
    class ISO20022.Semt022002.AcknowledgementReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.AcknowledgementReason16Choice
    }
    ISO20022.Semt022002.AcknowledgementReason13 *-- ISO20022.Semt022002.AcknowledgementReason16Choice
    class ISO20022.Semt022002.AcknowledgementReason16Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.AcknowledgementReason16Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.AcknowledgementReason18 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.AcknowledgementReason21Choice
    }
    ISO20022.Semt022002.AcknowledgementReason18 *-- ISO20022.Semt022002.AcknowledgementReason21Choice
    class ISO20022.Semt022002.AcknowledgementReason19 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.AcknowledgementReason22Choice
    }
    ISO20022.Semt022002.AcknowledgementReason19 *-- ISO20022.Semt022002.AcknowledgementReason22Choice
    class ISO20022.Semt022002.AcknowledgementReason21Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.AcknowledgementReason21Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.AcknowledgementReason22Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.AcknowledgementReason22Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.AcknowledgementReason3Code {
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Semt022002.AcknowledgementReason5Code {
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
    class ISO20022.Semt022002.AcknowledgementReason6Code {
        LATE = 
        NSTP = 
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Semt022002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Semt022002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt022002.BlockChainAddressWallet7 *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.CancellationReason18 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.CancellationReason28Choice
    }
    ISO20022.Semt022002.CancellationReason18 *-- ISO20022.Semt022002.CancellationReason28Choice
    class ISO20022.Semt022002.CancellationReason24 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.CancellationReason37Choice
    }
    ISO20022.Semt022002.CancellationReason24 *-- ISO20022.Semt022002.CancellationReason37Choice
    class ISO20022.Semt022002.CancellationReason28Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.CancellationReason28Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.CancellationReason37Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.CancellationReason37Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.CancellationStatus20Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.CancellationReason18~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.CancellationStatus20Choice *-- ISO20022.Semt022002.CancellationReason18
    class ISO20022.Semt022002.CancellationStatus25Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.CancellationReason24~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.CancellationStatus25Choice *-- ISO20022.Semt022002.CancellationReason24
    class ISO20022.Semt022002.CancelledStatusReason16Code {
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
    class ISO20022.Semt022002.CancelledStatusReason5Code {
        OTHR = 
        CANI = 
    }
    class ISO20022.Semt022002.DeniedReason16 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.DeniedReason21Choice
    }
    ISO20022.Semt022002.DeniedReason16 *-- ISO20022.Semt022002.DeniedReason21Choice
    class ISO20022.Semt022002.DeniedReason17 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.DeniedReason24Choice
    }
    ISO20022.Semt022002.DeniedReason17 *-- ISO20022.Semt022002.DeniedReason24Choice
    class ISO20022.Semt022002.DeniedReason21Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.DeniedReason21Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.DeniedReason24Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.DeniedReason24Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.DeniedReason4Code {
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
    class ISO20022.Semt022002.DeniedReason6Code {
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
    class ISO20022.Semt022002.DeniedStatus19Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.DeniedReason17~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.DeniedStatus19Choice *-- ISO20022.Semt022002.DeniedReason17
    class ISO20022.Semt022002.DeniedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.DeniedReason16~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.DeniedStatus21Choice *-- ISO20022.Semt022002.DeniedReason16
    class ISO20022.Semt022002.FailingReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.FailingReason11Choice
    }
    ISO20022.Semt022002.FailingReason10 *-- ISO20022.Semt022002.FailingReason11Choice
    class ISO20022.Semt022002.FailingReason11Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.FailingReason11Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.FailingReason2Code {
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
    class ISO20022.Semt022002.FailingStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.FailingReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.FailingStatus12Choice *-- ISO20022.Semt022002.FailingReason10
    class ISO20022.Semt022002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt022002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt022002.GenericOrganisationIdentification2 {
        + Issr  : String
        + SchmeNm  : ISO20022.Semt022002.OrganisationIdentificationSchemeName2Choice
        + Id  : String
    }
    ISO20022.Semt022002.GenericOrganisationIdentification2 *-- ISO20022.Semt022002.OrganisationIdentificationSchemeName2Choice
    class ISO20022.Semt022002.MatchingStatus30Choice {
        + Prtry  : ISO20022.Semt022002.ProprietaryStatusAndReason7
        + Umtchd  : ISO20022.Semt022002.UnmatchedStatus20Choice
        + Mtchd  : ISO20022.Semt022002.ProprietaryReason5
    }
    ISO20022.Semt022002.MatchingStatus30Choice *-- ISO20022.Semt022002.ProprietaryStatusAndReason7
    ISO20022.Semt022002.MatchingStatus30Choice *-- ISO20022.Semt022002.UnmatchedStatus20Choice
    ISO20022.Semt022002.MatchingStatus30Choice *-- ISO20022.Semt022002.ProprietaryReason5
    class ISO20022.Semt022002.ModificationProcessingStatus11Choice {
        + Prtry  : ISO20022.Semt022002.ProprietaryStatusAndReason7
        + Modfd  : ISO20022.Semt022002.ModificationStatus5Choice
        + Rprd  : ISO20022.Semt022002.RepairStatus17Choice
        + Rjctd  : ISO20022.Semt022002.RejectionStatus42Choice
        + Dnd  : ISO20022.Semt022002.DeniedStatus19Choice
        + PdgPrcg  : ISO20022.Semt022002.PendingProcessingStatus16Choice
        + AckdAccptd  : ISO20022.Semt022002.AcknowledgedAcceptedStatus30Choice
    }
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.ProprietaryStatusAndReason7
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.ModificationStatus5Choice
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.RepairStatus17Choice
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.RejectionStatus42Choice
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.DeniedStatus19Choice
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.PendingProcessingStatus16Choice
    ISO20022.Semt022002.ModificationProcessingStatus11Choice *-- ISO20022.Semt022002.AcknowledgedAcceptedStatus30Choice
    class ISO20022.Semt022002.ModificationReason5 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.ModificationReason5Choice
    }
    ISO20022.Semt022002.ModificationReason5 *-- ISO20022.Semt022002.ModificationReason5Choice
    class ISO20022.Semt022002.ModificationReason5Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.ModificationReason5Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.ModificationStatus5Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.ModificationReason5~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.ModificationStatus5Choice *-- ISO20022.Semt022002.ModificationReason5
    class ISO20022.Semt022002.ModifiedStatusReason1Code {
        OTHR = 
        MDBY = 
    }
    class ISO20022.Semt022002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Semt022002.OrganisationIdentification32 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Semt022002.GenericOrganisationIdentification2~
        + AnyBIC  : String
    }
    ISO20022.Semt022002.OrganisationIdentification32 *-- ISO20022.Semt022002.GenericOrganisationIdentification2
    class ISO20022.Semt022002.OrganisationIdentificationSchemeName2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt022002.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt022002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Semt022002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Semt022002.PartyIdentification136Choice *-- ISO20022.Semt022002.GenericIdentification84
    class ISO20022.Semt022002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Semt022002.PartyIdentification136Choice
    }
    ISO20022.Semt022002.PartyIdentification156 *-- ISO20022.Semt022002.PartyIdentification136Choice
    class ISO20022.Semt022002.PendingProcessingReason12 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.PendingProcessingReason14Choice
    }
    ISO20022.Semt022002.PendingProcessingReason12 *-- ISO20022.Semt022002.PendingProcessingReason14Choice
    class ISO20022.Semt022002.PendingProcessingReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.PendingProcessingReason15Choice
    }
    ISO20022.Semt022002.PendingProcessingReason13 *-- ISO20022.Semt022002.PendingProcessingReason15Choice
    class ISO20022.Semt022002.PendingProcessingReason14Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.PendingProcessingReason14Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.PendingProcessingReason15Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.PendingProcessingReason15Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.PendingProcessingReason2Code {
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
    class ISO20022.Semt022002.PendingProcessingReason3Code {
        CERT = 
        DENO = 
        OTHR = 
        MINO = 
        NEXT = 
        MUNO = 
        BLOC = 
        ADEA = 
    }
    class ISO20022.Semt022002.PendingProcessingStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.PendingProcessingReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.PendingProcessingStatus15Choice *-- ISO20022.Semt022002.PendingProcessingReason12
    class ISO20022.Semt022002.PendingProcessingStatus16Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.PendingProcessingReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.PendingProcessingStatus16Choice *-- ISO20022.Semt022002.PendingProcessingReason13
    class ISO20022.Semt022002.PendingReason20 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.PendingReason37Choice
    }
    ISO20022.Semt022002.PendingReason20 *-- ISO20022.Semt022002.PendingReason37Choice
    class ISO20022.Semt022002.PendingReason24 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.PendingReason41Choice
    }
    ISO20022.Semt022002.PendingReason24 *-- ISO20022.Semt022002.PendingReason41Choice
    class ISO20022.Semt022002.PendingReason25 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.PendingReason42Choice
    }
    ISO20022.Semt022002.PendingReason25 *-- ISO20022.Semt022002.PendingReason42Choice
    class ISO20022.Semt022002.PendingReason2Code {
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
    class ISO20022.Semt022002.PendingReason37Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.PendingReason37Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.PendingReason41Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.PendingReason41Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.PendingReason42Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.PendingReason42Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt022002.PendingReason9Code {
        INBC = 
        CDAC = 
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt022002.PendingStatus46Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.PendingReason20~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.PendingStatus46Choice *-- ISO20022.Semt022002.PendingReason20
    class ISO20022.Semt022002.PendingStatus50Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.PendingReason24~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.PendingStatus50Choice *-- ISO20022.Semt022002.PendingReason24
    class ISO20022.Semt022002.PendingStatus51Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.PendingReason25~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.PendingStatus51Choice *-- ISO20022.Semt022002.PendingReason25
    class ISO20022.Semt022002.ProcessingStatus92Choice {
        + ModReqd  : ISO20022.Semt022002.ProprietaryReason5
        + CxlReqd  : ISO20022.Semt022002.ProprietaryReason5
        + Prtry  : ISO20022.Semt022002.ProprietaryStatusAndReason7
        + PdgCxl  : ISO20022.Semt022002.PendingStatus46Choice
        + Canc  : ISO20022.Semt022002.CancellationStatus25Choice
        + Rpr  : ISO20022.Semt022002.RepairStatus16Choice
        + Rjctd  : ISO20022.Semt022002.RejectionStatus41Choice
        + PdgPrcg  : ISO20022.Semt022002.PendingProcessingStatus15Choice
        + AckdAccptd  : ISO20022.Semt022002.AcknowledgedAcceptedStatus25Choice
    }
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.ProprietaryReason5
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.ProprietaryReason5
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.ProprietaryStatusAndReason7
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.PendingStatus46Choice
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.CancellationStatus25Choice
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.RepairStatus16Choice
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.RejectionStatus41Choice
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.PendingProcessingStatus15Choice
    ISO20022.Semt022002.ProcessingStatus92Choice *-- ISO20022.Semt022002.AcknowledgedAcceptedStatus25Choice
    class ISO20022.Semt022002.ProcessingStatus93Choice {
        + Canc  : ISO20022.Semt022002.CancellationStatus20Choice
        + Dnd  : ISO20022.Semt022002.DeniedStatus21Choice
        + Prtry  : ISO20022.Semt022002.ProprietaryStatusAndReason7
        + AckdAccptd  : ISO20022.Semt022002.AcknowledgedAcceptedStatus31Choice
        + Rpr  : ISO20022.Semt022002.RejectionOrRepairStatus46Choice
        + Rjctd  : ISO20022.Semt022002.RejectionOrRepairStatus47Choice
        + PdgCxl  : ISO20022.Semt022002.PendingStatus51Choice
    }
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.CancellationStatus20Choice
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.DeniedStatus21Choice
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.ProprietaryStatusAndReason7
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.AcknowledgedAcceptedStatus31Choice
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.RejectionOrRepairStatus46Choice
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.RejectionOrRepairStatus47Choice
    ISO20022.Semt022002.ProcessingStatus93Choice *-- ISO20022.Semt022002.PendingStatus51Choice
    class ISO20022.Semt022002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Semt022002.GenericIdentification47
    }
    ISO20022.Semt022002.ProprietaryReason5 *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Semt022002.GenericIdentification47
    }
    ISO20022.Semt022002.ProprietaryStatusAndReason7 *-- ISO20022.Semt022002.ProprietaryReason5
    ISO20022.Semt022002.ProprietaryStatusAndReason7 *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.RejectionAndRepairReason41Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.RejectionAndRepairReason41Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.RejectionAndRepairReason42Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.RejectionAndRepairReason42Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.RejectionOrRepairReason41 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.RejectionAndRepairReason41Choice
    }
    ISO20022.Semt022002.RejectionOrRepairReason41 *-- ISO20022.Semt022002.RejectionAndRepairReason41Choice
    class ISO20022.Semt022002.RejectionOrRepairReason42 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.RejectionAndRepairReason42Choice
    }
    ISO20022.Semt022002.RejectionOrRepairReason42 *-- ISO20022.Semt022002.RejectionAndRepairReason42Choice
    class ISO20022.Semt022002.RejectionOrRepairStatus46Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.RejectionOrRepairReason41~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.RejectionOrRepairStatus46Choice *-- ISO20022.Semt022002.RejectionOrRepairReason41
    class ISO20022.Semt022002.RejectionOrRepairStatus47Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.RejectionOrRepairReason42~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.RejectionOrRepairStatus47Choice *-- ISO20022.Semt022002.RejectionOrRepairReason42
    class ISO20022.Semt022002.RejectionReason47Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.RejectionReason47Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.RejectionReason48Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.RejectionReason48Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.RejectionReason62 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.RejectionReason47Choice
    }
    ISO20022.Semt022002.RejectionReason62 *-- ISO20022.Semt022002.RejectionReason47Choice
    class ISO20022.Semt022002.RejectionReason63 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.RejectionReason48Choice
    }
    ISO20022.Semt022002.RejectionReason63 *-- ISO20022.Semt022002.RejectionReason48Choice
    class ISO20022.Semt022002.RejectionReason71Code {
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
    class ISO20022.Semt022002.RejectionReason72Code {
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
    class ISO20022.Semt022002.RejectionReason73Code {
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
    class ISO20022.Semt022002.RejectionReason74Code {
        OTHR = 
        NRGM = 
        REFE = 
        NRGN = 
        LATE = 
        ADEA = 
        SAFE = 
    }
    class ISO20022.Semt022002.RejectionStatus41Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.RejectionReason62~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.RejectionStatus41Choice *-- ISO20022.Semt022002.RejectionReason62
    class ISO20022.Semt022002.RejectionStatus42Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.RejectionReason63~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.RejectionStatus42Choice *-- ISO20022.Semt022002.RejectionReason63
    class ISO20022.Semt022002.RepairReason12 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.RepairReason14Choice
    }
    ISO20022.Semt022002.RepairReason12 *-- ISO20022.Semt022002.RepairReason14Choice
    class ISO20022.Semt022002.RepairReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.RepairReason14Choice
    }
    ISO20022.Semt022002.RepairReason13 *-- ISO20022.Semt022002.RepairReason14Choice
    class ISO20022.Semt022002.RepairReason14Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.RepairReason14Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.RepairReason4Code {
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
    class ISO20022.Semt022002.RepairStatus16Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.RepairReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.RepairStatus16Choice *-- ISO20022.Semt022002.RepairReason12
    class ISO20022.Semt022002.RepairStatus17Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.RepairReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.RepairStatus17Choice *-- ISO20022.Semt022002.RepairReason13
    class ISO20022.Semt022002.SecuritiesAccount37 {
        + Nm  : String
        + Tp  : ISO20022.Semt022002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt022002.SecuritiesAccount37 *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 {
        # StsTrl  : global::System.Collections.Generic.List~ISO20022.Semt022002.StatusTrail11~
        # AcctOwnr  : ISO20022.Semt022002.PartyIdentification156
        # BlckChainAdrOrWllt  : ISO20022.Semt022002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt022002.SecuritiesAccount37
        # TxId  : ISO20022.Semt022002.TransactionIdentifications34
        # QryRef  : String
        # Pgntn  : ISO20022.Semt022002.Pagination1
    }
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.StatusTrail11
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.PartyIdentification156
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.BlockChainAddressWallet7
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.SecuritiesAccount37
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.TransactionIdentifications34
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.Pagination1
    class ISO20022.Semt022002.SettlementStatus22Choice {
        + Prtry  : ISO20022.Semt022002.ProprietaryStatusAndReason7
        + Flng  : ISO20022.Semt022002.FailingStatus12Choice
        + Pdg  : ISO20022.Semt022002.PendingStatus50Choice
    }
    ISO20022.Semt022002.SettlementStatus22Choice *-- ISO20022.Semt022002.ProprietaryStatusAndReason7
    ISO20022.Semt022002.SettlementStatus22Choice *-- ISO20022.Semt022002.FailingStatus12Choice
    ISO20022.Semt022002.SettlementStatus22Choice *-- ISO20022.Semt022002.PendingStatus50Choice
    class ISO20022.Semt022002.StatusTrail11 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt022002.SupplementaryData1~
        + Sttld  : ISO20022.Semt022002.ProprietaryReason5
        + CxlSts  : ISO20022.Semt022002.ProcessingStatus93Choice
        + ModPrcgSts  : ISO20022.Semt022002.ModificationProcessingStatus11Choice
        + SttlmSts  : ISO20022.Semt022002.SettlementStatus22Choice
        + MtchgSts  : ISO20022.Semt022002.MatchingStatus30Choice
        + IfrrdMtchgSts  : ISO20022.Semt022002.MatchingStatus30Choice
        + PrcgSts  : ISO20022.Semt022002.ProcessingStatus92Choice
        + UsrId  : String
        + SndgOrgId  : ISO20022.Semt022002.OrganisationIdentification32
        + StsDt  : DateTime
    }
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.SupplementaryData1
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.ProprietaryReason5
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.ProcessingStatus93Choice
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.ModificationProcessingStatus11Choice
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.SettlementStatus22Choice
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.MatchingStatus30Choice
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.MatchingStatus30Choice
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.ProcessingStatus92Choice
    ISO20022.Semt022002.StatusTrail11 *-- ISO20022.Semt022002.OrganisationIdentification32
    class ISO20022.Semt022002.SupplementaryData1 {
        + Envlp  : ISO20022.Semt022002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt022002.SupplementaryData1 *-- ISO20022.Semt022002.SupplementaryDataEnvelope1
    class ISO20022.Semt022002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt022002.TransactionIdentifications34 {
        + PrcrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Semt022002.UnmatchedReason12Code {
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
    class ISO20022.Semt022002.UnmatchedReason19 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt022002.UnmatchedReason26Choice
    }
    ISO20022.Semt022002.UnmatchedReason19 *-- ISO20022.Semt022002.UnmatchedReason26Choice
    class ISO20022.Semt022002.UnmatchedReason26Choice {
        + Prtry  : ISO20022.Semt022002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt022002.UnmatchedReason26Choice *-- ISO20022.Semt022002.GenericIdentification47
    class ISO20022.Semt022002.UnmatchedStatus20Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt022002.UnmatchedReason19~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt022002.UnmatchedStatus20Choice *-- ISO20022.Semt022002.UnmatchedReason19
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

## Value ISO20022.Semt022002.AcknowledgedAcceptedStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.AcknowledgementReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.AcknowledgedAcceptedStatus30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.AcknowledgementReason18>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.AcknowledgedAcceptedStatus31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.AcknowledgementReason19>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.AcknowledgementReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.AcknowledgementReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.AcknowledgementReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.AcknowledgementReason18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.AcknowledgementReason21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.AcknowledgementReason19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.AcknowledgementReason22Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.AcknowledgementReason21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.AcknowledgementReason22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022002.AcknowledgementReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022002.AcknowledgementReason5Code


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

## Enum ISO20022.Semt022002.AcknowledgementReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LATE|Int32||XmlEnum("""LATE""")||
||NSTP|Int32||XmlEnum("""NSTP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt022002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Semt022002.CancellationReason18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.CancellationReason28Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.CancellationReason24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.CancellationReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.CancellationReason28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.CancellationReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.CancellationStatus20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.CancellationReason18>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.CancellationStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.CancellationReason24>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt022002.CancelledStatusReason16Code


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

## Enum ISO20022.Semt022002.CancelledStatusReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Semt022002.DeniedReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.DeniedReason21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.DeniedReason17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.DeniedReason24Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.DeniedReason21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.DeniedReason24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022002.DeniedReason4Code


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

## Enum ISO20022.Semt022002.DeniedReason6Code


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

## Value ISO20022.Semt022002.DeniedStatus19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.DeniedReason17>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.DeniedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.DeniedReason16>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Type ISO20022.Semt022002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmTxAudtTrlRpt|ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesSttlmTxAudtTrlRpt))|

---

## Value ISO20022.Semt022002.FailingReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.FailingReason11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.FailingReason11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022002.FailingReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Value ISO20022.Semt022002.FailingStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.FailingReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt022002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt022002.GenericOrganisationIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Semt022002.OrganisationIdentificationSchemeName2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validElement(SchmeNm),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Semt022002.MatchingStatus30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.ProprietaryStatusAndReason7||XmlElement()||
|+|Umtchd|ISO20022.Semt022002.UnmatchedStatus20Choice||XmlElement()||
|+|Mtchd|ISO20022.Semt022002.ProprietaryReason5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Umtchd),validElement(Mtchd),validChoice(Prtry,Umtchd,Mtchd))|

---

## Value ISO20022.Semt022002.ModificationProcessingStatus11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.ProprietaryStatusAndReason7||XmlElement()||
|+|Modfd|ISO20022.Semt022002.ModificationStatus5Choice||XmlElement()||
|+|Rprd|ISO20022.Semt022002.RepairStatus17Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt022002.RejectionStatus42Choice||XmlElement()||
|+|Dnd|ISO20022.Semt022002.DeniedStatus19Choice||XmlElement()||
|+|PdgPrcg|ISO20022.Semt022002.PendingProcessingStatus16Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Semt022002.AcknowledgedAcceptedStatus30Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Modfd),validElement(Rprd),validElement(Rjctd),validElement(Dnd),validElement(PdgPrcg),validElement(AckdAccptd),validChoice(Prtry,Modfd,Rprd,Rjctd,Dnd,PdgPrcg,AckdAccptd))|

---

## Value ISO20022.Semt022002.ModificationReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.ModificationReason5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.ModificationReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.ModificationStatus5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.ModificationReason5>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt022002.ModifiedStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MDBY|Int32||XmlEnum("""MDBY""")||

---

## Enum ISO20022.Semt022002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Semt022002.OrganisationIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Semt022002.GenericOrganisationIdentification2>||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Semt022002.OrganisationIdentificationSchemeName2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt022002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt022002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Semt022002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt022002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt022002.PendingProcessingReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.PendingProcessingReason14Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.PendingProcessingReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.PendingProcessingReason15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.PendingProcessingReason14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.PendingProcessingReason15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022002.PendingProcessingReason2Code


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

## Enum ISO20022.Semt022002.PendingProcessingReason3Code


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

## Value ISO20022.Semt022002.PendingProcessingStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.PendingProcessingReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.PendingProcessingStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.PendingProcessingReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.PendingReason20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.PendingReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.PendingReason24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.PendingReason41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.PendingReason25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.PendingReason42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Enum ISO20022.Semt022002.PendingReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Value ISO20022.Semt022002.PendingReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.PendingReason41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.PendingReason42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022002.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt022002.PendingReason9Code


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

## Value ISO20022.Semt022002.PendingStatus46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.PendingReason20>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.PendingStatus50Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.PendingReason24>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.PendingStatus51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.PendingReason25>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.ProcessingStatus92Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ModReqd|ISO20022.Semt022002.ProprietaryReason5||XmlElement()||
|+|CxlReqd|ISO20022.Semt022002.ProprietaryReason5||XmlElement()||
|+|Prtry|ISO20022.Semt022002.ProprietaryStatusAndReason7||XmlElement()||
|+|PdgCxl|ISO20022.Semt022002.PendingStatus46Choice||XmlElement()||
|+|Canc|ISO20022.Semt022002.CancellationStatus25Choice||XmlElement()||
|+|Rpr|ISO20022.Semt022002.RepairStatus16Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt022002.RejectionStatus41Choice||XmlElement()||
|+|PdgPrcg|ISO20022.Semt022002.PendingProcessingStatus15Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Semt022002.AcknowledgedAcceptedStatus25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ModReqd),validElement(CxlReqd),validElement(Prtry),validElement(PdgCxl),validElement(Canc),validElement(Rpr),validElement(Rjctd),validElement(PdgPrcg),validElement(AckdAccptd),validChoice(ModReqd,CxlReqd,Prtry,PdgCxl,Canc,Rpr,Rjctd,PdgPrcg,AckdAccptd))|

---

## Value ISO20022.Semt022002.ProcessingStatus93Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Canc|ISO20022.Semt022002.CancellationStatus20Choice||XmlElement()||
|+|Dnd|ISO20022.Semt022002.DeniedStatus21Choice||XmlElement()||
|+|Prtry|ISO20022.Semt022002.ProprietaryStatusAndReason7||XmlElement()||
|+|AckdAccptd|ISO20022.Semt022002.AcknowledgedAcceptedStatus31Choice||XmlElement()||
|+|Rpr|ISO20022.Semt022002.RejectionOrRepairStatus46Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt022002.RejectionOrRepairStatus47Choice||XmlElement()||
|+|PdgCxl|ISO20022.Semt022002.PendingStatus51Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Canc),validElement(Dnd),validElement(Prtry),validElement(AckdAccptd),validElement(Rpr),validElement(Rjctd),validElement(PdgCxl),validChoice(Canc,Dnd,Prtry,AckdAccptd,Rpr,Rjctd,PdgCxl))|

---

## Value ISO20022.Semt022002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Rsn))|

---

## Value ISO20022.Semt022002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Semt022002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Semt022002.RejectionAndRepairReason41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.RejectionAndRepairReason42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.RejectionOrRepairReason41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.RejectionAndRepairReason41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.RejectionOrRepairReason42


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.RejectionAndRepairReason42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.RejectionOrRepairStatus46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.RejectionOrRepairReason41>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.RejectionOrRepairStatus47Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.RejectionOrRepairReason42>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.RejectionReason47Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.RejectionReason48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.RejectionReason62


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.RejectionReason47Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.RejectionReason63


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.RejectionReason48Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Enum ISO20022.Semt022002.RejectionReason71Code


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

## Enum ISO20022.Semt022002.RejectionReason72Code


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

## Enum ISO20022.Semt022002.RejectionReason73Code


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

## Enum ISO20022.Semt022002.RejectionReason74Code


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

## Value ISO20022.Semt022002.RejectionStatus41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.RejectionReason62>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.RejectionStatus42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.RejectionReason63>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.RepairReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.RepairReason14Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.RepairReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.RepairReason14Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.RepairReason14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt022002.RepairReason4Code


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

## Value ISO20022.Semt022002.RepairStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.RepairReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.RepairStatus17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.RepairReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt022002.SecuritiesAccount37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Entity ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StsTrl|global::System.Collections.Generic.List<ISO20022.Semt022002.StatusTrail11>||XmlElement()||
|#|AcctOwnr|ISO20022.Semt022002.PartyIdentification156||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt022002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt022002.SecuritiesAccount37||XmlElement()||
|#|TxId|ISO20022.Semt022002.TransactionIdentifications34||XmlElement()||
|#|QryRef|String||XmlElement()||
|#|Pgntn|ISO20022.Semt022002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""StsTrl""",StsTrl),validElement(StsTrl),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(TxId),validPattern("""QryRef""",QryRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Pgntn))|

---

## Value ISO20022.Semt022002.SettlementStatus22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.ProprietaryStatusAndReason7||XmlElement()||
|+|Flng|ISO20022.Semt022002.FailingStatus12Choice||XmlElement()||
|+|Pdg|ISO20022.Semt022002.PendingStatus50Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Value ISO20022.Semt022002.StatusTrail11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt022002.SupplementaryData1>||XmlElement()||
|+|Sttld|ISO20022.Semt022002.ProprietaryReason5||XmlElement()||
|+|CxlSts|ISO20022.Semt022002.ProcessingStatus93Choice||XmlElement()||
|+|ModPrcgSts|ISO20022.Semt022002.ModificationProcessingStatus11Choice||XmlElement()||
|+|SttlmSts|ISO20022.Semt022002.SettlementStatus22Choice||XmlElement()||
|+|MtchgSts|ISO20022.Semt022002.MatchingStatus30Choice||XmlElement()||
|+|IfrrdMtchgSts|ISO20022.Semt022002.MatchingStatus30Choice||XmlElement()||
|+|PrcgSts|ISO20022.Semt022002.ProcessingStatus92Choice||XmlElement()||
|+|UsrId|String||XmlElement()||
|+|SndgOrgId|ISO20022.Semt022002.OrganisationIdentification32||XmlElement()||
|+|StsDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Sttld),validElement(CxlSts),validElement(ModPrcgSts),validElement(SttlmSts),validElement(MtchgSts),validElement(IfrrdMtchgSts),validElement(PrcgSts),validPattern("""UsrId""",UsrId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35)"""),validElement(SndgOrgId))|

---

## Value ISO20022.Semt022002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt022002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt022002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt022002.TransactionIdentifications34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Semt022002.UnmatchedReason12Code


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

## Value ISO20022.Semt022002.UnmatchedReason19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt022002.UnmatchedReason26Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Cd))|

---

## Value ISO20022.Semt022002.UnmatchedReason26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt022002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt022002.UnmatchedStatus20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt022002.UnmatchedReason19>||XmlElement()||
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

