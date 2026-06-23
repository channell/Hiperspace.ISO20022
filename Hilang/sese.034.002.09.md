# sese.034.002.09
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese034002.AcknowledgedAcceptedStatus25Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.AcknowledgementReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.AcknowledgedAcceptedStatus25Choice *-- ISO20022.Sese034002.AcknowledgementReason13
    class ISO20022.Sese034002.AcknowledgedAcceptedStatus27Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.AcknowledgementReason15~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.AcknowledgedAcceptedStatus27Choice *-- ISO20022.Sese034002.AcknowledgementReason15
    class ISO20022.Sese034002.AcknowledgementReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.AcknowledgementReason16Choice
    }
    ISO20022.Sese034002.AcknowledgementReason13 *-- ISO20022.Sese034002.AcknowledgementReason16Choice
    class ISO20022.Sese034002.AcknowledgementReason15 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.AcknowledgementReason18Choice
    }
    ISO20022.Sese034002.AcknowledgementReason15 *-- ISO20022.Sese034002.AcknowledgementReason18Choice
    class ISO20022.Sese034002.AcknowledgementReason16Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.AcknowledgementReason16Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.AcknowledgementReason18Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.AcknowledgementReason18Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.AcknowledgementReason5Code {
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
    class ISO20022.Sese034002.AlternatePartyIdentification9 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Sese034002.IdentificationType44Choice
    }
    ISO20022.Sese034002.AlternatePartyIdentification9 *-- ISO20022.Sese034002.IdentificationType44Choice
    class ISO20022.Sese034002.AmountAndDirection59 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese034002.AmountAndDirection59 *-- ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese034002.AmountAndDirection67 {
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese034002.RestrictedFINActiveCurrencyAndAmount
    }
    ISO20022.Sese034002.AmountAndDirection67 *-- ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese034002.AmountAndDirection67 *-- ISO20022.Sese034002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese034002.BeneficialOwnership5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese034002.BeneficialOwnership5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Sese034002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese034002.BlockChainAddressWallet7 *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.BlockTrade1Code {
        BLCH = 
        BLPA = 
    }
    class ISO20022.Sese034002.BlockTrade5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.BlockTrade5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.CancellationReason15 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.CancellationReason25Choice
    }
    ISO20022.Sese034002.CancellationReason15 *-- ISO20022.Sese034002.CancellationReason25Choice
    class ISO20022.Sese034002.CancellationReason25Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.CancellationReason25Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.CancellationStatus18Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.CancellationReason15~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.CancellationStatus18Choice *-- ISO20022.Sese034002.CancellationReason15
    class ISO20022.Sese034002.CancelledStatusReason9Code {
        OTHR = 
        SCEX = 
        CORP = 
        CANZ = 
        CANT = 
        CXLR = 
        CSUB = 
        CANS = 
        CANI = 
    }
    class ISO20022.Sese034002.CashSettlementSystem2Code {
        NETS = 
        GROS = 
    }
    class ISO20022.Sese034002.CashSettlementSystem5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.CashSettlementSystem5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.CentralCounterPartyEligibility5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese034002.CentralCounterPartyEligibility5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Sese034002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Sese034002.DateCode32Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.DateCode32Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.DateType3Code {
        VARI = 
    }
    class ISO20022.Sese034002.DateType4Code {
        UKWN = 
        OPEN = 
    }
    class ISO20022.Sese034002.DateType5Code {
        OPEN = 
    }
    class ISO20022.Sese034002.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Sese034002.DeniedReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.DeniedReason18Choice
    }
    ISO20022.Sese034002.DeniedReason13 *-- ISO20022.Sese034002.DeniedReason18Choice
    class ISO20022.Sese034002.DeniedReason18Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.DeniedReason18Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.DeniedReason3Code {
        OTHR = 
        LATE = 
        DFOR = 
        DCAL = 
        ADEA = 
    }
    class ISO20022.Sese034002.DeniedStatus18Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.DeniedReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.DeniedStatus18Choice *-- ISO20022.Sese034002.DeniedReason13
    class ISO20022.Sese034002.FailingReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.FailingReason11Choice
    }
    ISO20022.Sese034002.FailingReason10 *-- ISO20022.Sese034002.FailingReason11Choice
    class ISO20022.Sese034002.FailingReason11Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.FailingReason11Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.FailingReason2Code {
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
    class ISO20022.Sese034002.FailingStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.FailingReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.FailingStatus12Choice *-- ISO20022.Sese034002.FailingReason10
    class ISO20022.Sese034002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Sese034002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese034002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese034002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Sese034002.GenericIdentification47
    }
    ISO20022.Sese034002.GenericIdentification85 *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Sese034002.IdentificationType44Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.IdentificationType44Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.MarketClientSide1Code {
        MAKT = 
        CLNT = 
    }
    class ISO20022.Sese034002.MarketClientSide7Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.MarketClientSide7Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.MarketIdentification2Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese034002.MarketIdentification90 {
        + Tp  : ISO20022.Sese034002.MarketType16Choice
        + Id  : ISO20022.Sese034002.MarketIdentification2Choice
    }
    ISO20022.Sese034002.MarketIdentification90 *-- ISO20022.Sese034002.MarketType16Choice
    ISO20022.Sese034002.MarketIdentification90 *-- ISO20022.Sese034002.MarketIdentification2Choice
    class ISO20022.Sese034002.MarketType16Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.MarketType16Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Sese034002.MatchingStatus29Choice {
        + Prtry  : ISO20022.Sese034002.ProprietaryStatusAndReason7
        + Umtchd  : ISO20022.Sese034002.UnmatchedStatus19Choice
        + Mtchd  : ISO20022.Sese034002.ProprietaryReason5
    }
    ISO20022.Sese034002.MatchingStatus29Choice *-- ISO20022.Sese034002.ProprietaryStatusAndReason7
    ISO20022.Sese034002.MatchingStatus29Choice *-- ISO20022.Sese034002.UnmatchedStatus19Choice
    ISO20022.Sese034002.MatchingStatus29Choice *-- ISO20022.Sese034002.ProprietaryReason5
    class ISO20022.Sese034002.NameAndAddress12 {
        + Nm  : String
    }
    class ISO20022.Sese034002.NettingEligibility5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese034002.NettingEligibility5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Sese034002.OriginalAndCurrentQuantities4 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Sese034002.OtherIdentification2 {
        + Tp  : ISO20022.Sese034002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Sese034002.OtherIdentification2 *-- ISO20022.Sese034002.IdentificationSource4Choice
    class ISO20022.Sese034002.OwnershipLegalRestrictions1Code {
        RSTR = 
        NRST = 
        A144 = 
    }
    class ISO20022.Sese034002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Sese034002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese034002.PartyIdentification136Choice *-- ISO20022.Sese034002.GenericIdentification84
    class ISO20022.Sese034002.PartyIdentification137Choice {
        + NmAndAdr  : ISO20022.Sese034002.NameAndAddress12
        + PrtryId  : ISO20022.Sese034002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese034002.PartyIdentification137Choice *-- ISO20022.Sese034002.NameAndAddress12
    ISO20022.Sese034002.PartyIdentification137Choice *-- ISO20022.Sese034002.GenericIdentification84
    class ISO20022.Sese034002.PartyIdentification145Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese034002.NameAndAddress12
        + AnyBIC  : String
    }
    ISO20022.Sese034002.PartyIdentification145Choice *-- ISO20022.Sese034002.NameAndAddress12
    class ISO20022.Sese034002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Sese034002.PartyIdentification136Choice
    }
    ISO20022.Sese034002.PartyIdentification156 *-- ISO20022.Sese034002.PartyIdentification136Choice
    class ISO20022.Sese034002.PartyIdentification162 {
        + AddtlInf  : ISO20022.Sese034002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese034002.DateAndDateTime2Choice
        + AltrnId  : ISO20022.Sese034002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese034002.PartyIdentification145Choice
    }
    ISO20022.Sese034002.PartyIdentification162 *-- ISO20022.Sese034002.PartyTextInformation3
    ISO20022.Sese034002.PartyIdentification162 *-- ISO20022.Sese034002.DateAndDateTime2Choice
    ISO20022.Sese034002.PartyIdentification162 *-- ISO20022.Sese034002.AlternatePartyIdentification9
    ISO20022.Sese034002.PartyIdentification162 *-- ISO20022.Sese034002.PartyIdentification145Choice
    class ISO20022.Sese034002.PartyIdentification170 {
        + LEI  : String
        + Id  : ISO20022.Sese034002.PartyIdentification176Choice
    }
    ISO20022.Sese034002.PartyIdentification170 *-- ISO20022.Sese034002.PartyIdentification176Choice
    class ISO20022.Sese034002.PartyIdentification176Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese034002.NameAndAddress12
        + PrtryId  : ISO20022.Sese034002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese034002.PartyIdentification176Choice *-- ISO20022.Sese034002.NameAndAddress12
    ISO20022.Sese034002.PartyIdentification176Choice *-- ISO20022.Sese034002.GenericIdentification84
    class ISO20022.Sese034002.PartyIdentificationAndAccount213 {
        + AddtlInf  : ISO20022.Sese034002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese034002.DateAndDateTime2Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese034002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese034002.SecuritiesAccount37
        + AltrnId  : ISO20022.Sese034002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese034002.PartyIdentification137Choice
    }
    ISO20022.Sese034002.PartyIdentificationAndAccount213 *-- ISO20022.Sese034002.PartyTextInformation3
    ISO20022.Sese034002.PartyIdentificationAndAccount213 *-- ISO20022.Sese034002.DateAndDateTime2Choice
    ISO20022.Sese034002.PartyIdentificationAndAccount213 *-- ISO20022.Sese034002.BlockChainAddressWallet7
    ISO20022.Sese034002.PartyIdentificationAndAccount213 *-- ISO20022.Sese034002.SecuritiesAccount37
    ISO20022.Sese034002.PartyIdentificationAndAccount213 *-- ISO20022.Sese034002.AlternatePartyIdentification9
    ISO20022.Sese034002.PartyIdentificationAndAccount213 *-- ISO20022.Sese034002.PartyIdentification137Choice
    class ISO20022.Sese034002.PartyTextInformation3 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese034002.PendingProcessingReason11 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.PendingProcessingReason13Choice
    }
    ISO20022.Sese034002.PendingProcessingReason11 *-- ISO20022.Sese034002.PendingProcessingReason13Choice
    class ISO20022.Sese034002.PendingProcessingReason13Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.PendingProcessingReason13Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.PendingProcessingReason1Code {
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
    class ISO20022.Sese034002.PendingProcessingStatus14Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.PendingProcessingReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.PendingProcessingStatus14Choice *-- ISO20022.Sese034002.PendingProcessingReason11
    class ISO20022.Sese034002.PendingReason1Code {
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
    class ISO20022.Sese034002.PendingReason20 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.PendingReason37Choice
    }
    ISO20022.Sese034002.PendingReason20 *-- ISO20022.Sese034002.PendingReason37Choice
    class ISO20022.Sese034002.PendingReason21 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.PendingReason38Choice
    }
    ISO20022.Sese034002.PendingReason21 *-- ISO20022.Sese034002.PendingReason38Choice
    class ISO20022.Sese034002.PendingReason37Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.PendingReason37Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.PendingReason38Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.PendingReason38Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Sese034002.PendingStatus46Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.PendingReason20~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.PendingStatus46Choice *-- ISO20022.Sese034002.PendingReason20
    class ISO20022.Sese034002.PendingStatus47Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.PendingReason21~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.PendingStatus47Choice *-- ISO20022.Sese034002.PendingReason21
    class ISO20022.Sese034002.PlaceOfTradeIdentification2 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Sese034002.MarketIdentification90
    }
    ISO20022.Sese034002.PlaceOfTradeIdentification2 *-- ISO20022.Sese034002.MarketIdentification90
    class ISO20022.Sese034002.ProcessingStatus90Choice {
        + ModReqd  : ISO20022.Sese034002.ProprietaryReason5
        + CxlReqd  : ISO20022.Sese034002.ProprietaryReason5
        + Prtry  : ISO20022.Sese034002.ProprietaryStatusAndReason7
        + Canc  : ISO20022.Sese034002.CancellationStatus18Choice
        + Rpr  : ISO20022.Sese034002.RepairStatus15Choice
        + Rjctd  : ISO20022.Sese034002.RejectionStatus40Choice
        + PdgPrcg  : ISO20022.Sese034002.PendingProcessingStatus14Choice
        + AckdAccptd  : ISO20022.Sese034002.AcknowledgedAcceptedStatus25Choice
        + PdgCxl  : ISO20022.Sese034002.PendingStatus46Choice
    }
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.ProprietaryReason5
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.ProprietaryReason5
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.ProprietaryStatusAndReason7
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.CancellationStatus18Choice
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.RepairStatus15Choice
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.RejectionStatus40Choice
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.PendingProcessingStatus14Choice
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.AcknowledgedAcceptedStatus25Choice
    ISO20022.Sese034002.ProcessingStatus90Choice *-- ISO20022.Sese034002.PendingStatus46Choice
    class ISO20022.Sese034002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Sese034002.GenericIdentification47
    }
    ISO20022.Sese034002.ProprietaryReason5 *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Sese034002.GenericIdentification47
    }
    ISO20022.Sese034002.ProprietaryStatusAndReason7 *-- ISO20022.Sese034002.ProprietaryReason5
    ISO20022.Sese034002.ProprietaryStatusAndReason7 *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.Quantity54Choice {
        + OrgnlAndCurFace  : ISO20022.Sese034002.OriginalAndCurrentQuantities4
        + Qty  : ISO20022.Sese034002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Sese034002.Quantity54Choice *-- ISO20022.Sese034002.OriginalAndCurrentQuantities4
    ISO20022.Sese034002.Quantity54Choice *-- ISO20022.Sese034002.FinancialInstrumentQuantity36Choice
    class ISO20022.Sese034002.Rate2 {
        + Rate  : Decimal
        + Sgn  : String
    }
    class ISO20022.Sese034002.RateName2 {
        + RateNm  : String
        + Issr  : String
    }
    class ISO20022.Sese034002.RateOrName2Choice {
        + RateNm  : ISO20022.Sese034002.RateName2
        + Rate  : ISO20022.Sese034002.Rate2
    }
    ISO20022.Sese034002.RateOrName2Choice *-- ISO20022.Sese034002.RateName2
    ISO20022.Sese034002.RateOrName2Choice *-- ISO20022.Sese034002.Rate2
    class ISO20022.Sese034002.RateType1Code {
        VARI = 
        FORF = 
        FIXE = 
    }
    class ISO20022.Sese034002.RateType67Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.RateType67Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Sese034002.RejectionReason46Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.RejectionReason46Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.RejectionReason64 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.RejectionReason46Choice
    }
    ISO20022.Sese034002.RejectionReason64 *-- ISO20022.Sese034002.RejectionReason46Choice
    class ISO20022.Sese034002.RejectionReason70Code {
        PLIS = 
        INVE = 
        IEXE = 
        OTHR = 
        DEPT = 
        ICUS = 
        INPS = 
        ICAG = 
        RSPR = 
        RERT = 
        REPP = 
        REPO = 
        REPA = 
        VASU = 
        TERM = 
        FORF = 
        CADE = 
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
    class ISO20022.Sese034002.RejectionStatus40Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.RejectionReason64~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.RejectionStatus40Choice *-- ISO20022.Sese034002.RejectionReason64
    class ISO20022.Sese034002.RepairReason11 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.RepairReason13Choice
    }
    ISO20022.Sese034002.RepairReason11 *-- ISO20022.Sese034002.RepairReason13Choice
    class ISO20022.Sese034002.RepairReason13Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.RepairReason13Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.RepairReason5Code {
        FORF = 
        TERM = 
        REPP = 
        REPO = 
        VASU = 
        RSPR = 
        RERT = 
        CADE = 
        REPA = 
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
    class ISO20022.Sese034002.RepairStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.RepairReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.RepairStatus15Choice *-- ISO20022.Sese034002.RepairReason11
    class ISO20022.Sese034002.RepoCallAcknowledgementReason2Code {
        ADEA = 
        CALP = 
        CALD = 
    }
    class ISO20022.Sese034002.RepoCallRequestStatus9Choice {
        + Prtry  : ISO20022.Sese034002.ProprietaryStatusAndReason7
        + Dnd  : ISO20022.Sese034002.DeniedStatus18Choice
        + AckdAccptd  : ISO20022.Sese034002.AcknowledgedAcceptedStatus27Choice
    }
    ISO20022.Sese034002.RepoCallRequestStatus9Choice *-- ISO20022.Sese034002.ProprietaryStatusAndReason7
    ISO20022.Sese034002.RepoCallRequestStatus9Choice *-- ISO20022.Sese034002.DeniedStatus18Choice
    ISO20022.Sese034002.RepoCallRequestStatus9Choice *-- ISO20022.Sese034002.AcknowledgedAcceptedStatus27Choice
    class ISO20022.Sese034002.RestrictedFINActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese034002.Restriction6Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.Restriction6Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SafeKeepingPlace4 {
        + LEI  : String
        + SfkpgPlcFrmt  : ISO20022.Sese034002.SafekeepingPlaceFormat39Choice
    }
    ISO20022.Sese034002.SafeKeepingPlace4 *-- ISO20022.Sese034002.SafekeepingPlaceFormat39Choice
    class ISO20022.Sese034002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Sese034002.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Sese034002.SafekeepingPlaceFormat39Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification85
        + TpAndId  : ISO20022.Sese034002.SafekeepingPlaceTypeAndIdentification1
        + Ctry  : String
        + Id  : ISO20022.Sese034002.SafekeepingPlaceTypeAndText15
    }
    ISO20022.Sese034002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese034002.GenericIdentification85
    ISO20022.Sese034002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese034002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Sese034002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese034002.SafekeepingPlaceTypeAndText15
    class ISO20022.Sese034002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese034002.SafekeepingPlaceTypeAndText15 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese034002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Sese034002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese034002.SecuritiesAccount30 *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SecuritiesAccount37 {
        + Nm  : String
        + Tp  : ISO20022.Sese034002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese034002.SecuritiesAccount37 *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese034002.SupplementaryData1~
        # TxDtls  : ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53
        # RepoCallReqSts  : ISO20022.Sese034002.RepoCallRequestStatus9Choice
        # SttlmSts  : ISO20022.Sese034002.SettlementStatus21Choice
        # IfrrdMtchgSts  : ISO20022.Sese034002.MatchingStatus29Choice
        # MtchgSts  : ISO20022.Sese034002.MatchingStatus29Choice
        # PrcgSts  : ISO20022.Sese034002.ProcessingStatus90Choice
        # TxId  : ISO20022.Sese034002.TransactionIdentifications35
    }
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.SupplementaryData1
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.RepoCallRequestStatus9Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.SettlementStatus21Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.MatchingStatus29Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.MatchingStatus29Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.ProcessingStatus90Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.TransactionIdentifications35
    class ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 {
        + SttlmInstrPrcgAddtlDtls  : String
        + Invstr  : ISO20022.Sese034002.PartyIdentification170
        + RcvgSttlmPties  : ISO20022.Sese034002.SettlementParties107
        + DlvrgSttlmPties  : ISO20022.Sese034002.SettlementParties107
        + Sprd  : ISO20022.Sese034002.Rate2
        + PricgRate  : ISO20022.Sese034002.RateOrName2Choice
        + SctiesHrcut  : ISO20022.Sese034002.Rate2
        + StockLnMrgn  : ISO20022.Sese034002.Rate2
        + RpRate  : ISO20022.Sese034002.Rate2
        + VarblRateSpprt  : ISO20022.Sese034002.RateName2
        + RateTp  : ISO20022.Sese034002.RateType67Choice
        + SttlmParams  : ISO20022.Sese034002.SettlementDetails173
        + Pmt  : String
        + SctiesMvmntTp  : String
        + SctiesFincgTxTp  : String
        + RateChngDt  : ISO20022.Sese034002.DateAndDateTime2Choice
        + LateDlvryDt  : ISO20022.Sese034002.DateAndDateTime2Choice
        + XpctdValDt  : ISO20022.Sese034002.DateAndDateTime2Choice
        + XpctdSttlmDt  : ISO20022.Sese034002.DateAndDateTime2Choice
        + TradDt  : ISO20022.Sese034002.TradeDate9Choice
        + TermntnDt  : ISO20022.Sese034002.TerminationDate7Choice
        + OpngSttlmDt  : ISO20022.Sese034002.SettlementDate32Choice
        + TermntnTxAmt  : ISO20022.Sese034002.AmountAndDirection59
        + OpngSttlmAmt  : ISO20022.Sese034002.AmountAndDirection67
        + SttlmQty  : ISO20022.Sese034002.Quantity54Choice
        + FinInstrmId  : ISO20022.Sese034002.SecurityIdentification20
        + PlcOfTrad  : ISO20022.Sese034002.PlaceOfTradeIdentification2
        + SfkpgPlc  : ISO20022.Sese034002.SafeKeepingPlace4
        + BlckChainAdrOrWllt  : ISO20022.Sese034002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese034002.SecuritiesAccount30
        + AcctOwnr  : ISO20022.Sese034002.PartyIdentification156
        + ClntTrptyCollTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + CorpActnEvtId  : String
        + PoolId  : String
        + ClsgLegId  : String
        + SctiesFincgTradId  : String
    }
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.PartyIdentification170
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SettlementParties107
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SettlementParties107
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.Rate2
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.RateOrName2Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.Rate2
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.Rate2
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.Rate2
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.RateName2
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.RateType67Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SettlementDetails173
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.DateAndDateTime2Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.DateAndDateTime2Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.DateAndDateTime2Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.DateAndDateTime2Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.TradeDate9Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.TerminationDate7Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SettlementDate32Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.AmountAndDirection59
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.AmountAndDirection67
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.Quantity54Choice
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SecurityIdentification20
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.PlaceOfTradeIdentification2
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SafeKeepingPlace4
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.BlockChainAddressWallet7
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.SecuritiesAccount30
    ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53 *-- ISO20022.Sese034002.PartyIdentification156
    class ISO20022.Sese034002.SecuritiesFinancingTransactionType2Code {
        SBBK = 
        BSBK = 
        SECL = 
        SECB = 
        RVPO = 
        REPU = 
    }
    class ISO20022.Sese034002.SecuritiesRTGS5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese034002.SecuritiesRTGS5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Sese034002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Sese034002.SecurityIdentification20 *-- ISO20022.Sese034002.OtherIdentification2
    class ISO20022.Sese034002.SettlementDate32Choice {
        + DtCd  : ISO20022.Sese034002.SettlementDateCode11Choice
        + Dt  : ISO20022.Sese034002.DateAndDateTime2Choice
    }
    ISO20022.Sese034002.SettlementDate32Choice *-- ISO20022.Sese034002.SettlementDateCode11Choice
    ISO20022.Sese034002.SettlementDate32Choice *-- ISO20022.Sese034002.DateAndDateTime2Choice
    class ISO20022.Sese034002.SettlementDateCode11Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.SettlementDateCode11Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SettlementDetails173 {
        + ElgblForColl  : String
        + PrtlSttlmInd  : String
        + CCPElgblty  : ISO20022.Sese034002.CentralCounterPartyEligibility5Choice
        + NetgElgblty  : ISO20022.Sese034002.NettingEligibility5Choice
        + SttlmSysMtd  : ISO20022.Sese034002.SettlementSystemMethod5Choice
        + LglRstrctns  : ISO20022.Sese034002.Restriction6Choice
        + BlckTrad  : ISO20022.Sese034002.BlockTrade5Choice
        + MktClntSd  : ISO20022.Sese034002.MarketClientSide7Choice
        + TaxCpcty  : ISO20022.Sese034002.TaxCapacityParty5Choice
        + CshClrSys  : ISO20022.Sese034002.CashSettlementSystem5Choice
        + BnfclOwnrsh  : ISO20022.Sese034002.BeneficialOwnership5Choice
        + SctiesRTGS  : ISO20022.Sese034002.SecuritiesRTGS5Choice
        + StmpDtyTaxBsis  : ISO20022.Sese034002.GenericIdentification47
        + SttlgCpcty  : ISO20022.Sese034002.SettlingCapacity8Choice
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Sese034002.SettlementTransactionCondition22Choice~
        + HldInd  : String
    }
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.CentralCounterPartyEligibility5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.NettingEligibility5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.SettlementSystemMethod5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.Restriction6Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.BlockTrade5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.MarketClientSide7Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.TaxCapacityParty5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.CashSettlementSystem5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.BeneficialOwnership5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.SecuritiesRTGS5Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.GenericIdentification47
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.SettlingCapacity8Choice
    ISO20022.Sese034002.SettlementDetails173 *-- ISO20022.Sese034002.SettlementTransactionCondition22Choice
    class ISO20022.Sese034002.SettlementParties107 {
        + Pty5  : ISO20022.Sese034002.PartyIdentificationAndAccount213
        + Pty4  : ISO20022.Sese034002.PartyIdentificationAndAccount213
        + Pty3  : ISO20022.Sese034002.PartyIdentificationAndAccount213
        + Pty2  : ISO20022.Sese034002.PartyIdentificationAndAccount213
        + Pty1  : ISO20022.Sese034002.PartyIdentificationAndAccount213
        + Dpstry  : ISO20022.Sese034002.PartyIdentification162
    }
    ISO20022.Sese034002.SettlementParties107 *-- ISO20022.Sese034002.PartyIdentificationAndAccount213
    ISO20022.Sese034002.SettlementParties107 *-- ISO20022.Sese034002.PartyIdentificationAndAccount213
    ISO20022.Sese034002.SettlementParties107 *-- ISO20022.Sese034002.PartyIdentificationAndAccount213
    ISO20022.Sese034002.SettlementParties107 *-- ISO20022.Sese034002.PartyIdentificationAndAccount213
    ISO20022.Sese034002.SettlementParties107 *-- ISO20022.Sese034002.PartyIdentificationAndAccount213
    ISO20022.Sese034002.SettlementParties107 *-- ISO20022.Sese034002.PartyIdentification162
    class ISO20022.Sese034002.SettlementStatus21Choice {
        + Prtry  : ISO20022.Sese034002.ProprietaryStatusAndReason7
        + Flng  : ISO20022.Sese034002.FailingStatus12Choice
        + Pdg  : ISO20022.Sese034002.PendingStatus47Choice
    }
    ISO20022.Sese034002.SettlementStatus21Choice *-- ISO20022.Sese034002.ProprietaryStatusAndReason7
    ISO20022.Sese034002.SettlementStatus21Choice *-- ISO20022.Sese034002.FailingStatus12Choice
    ISO20022.Sese034002.SettlementStatus21Choice *-- ISO20022.Sese034002.PendingStatus47Choice
    class ISO20022.Sese034002.SettlementSystemMethod1Code {
        YSET = 
        NSET = 
    }
    class ISO20022.Sese034002.SettlementSystemMethod5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.SettlementSystemMethod5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SettlementTransactionCondition22Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.SettlementTransactionCondition22Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese034002.SettlementTransactionCondition6Code {
        ADEA = 
        RHYP = 
        TRAN = 
        NOMC = 
        TRIP = 
        UNEX = 
        PENS = 
        EXPI = 
        SPST = 
        SPDL = 
        SHOR = 
        RESI = 
        PHYS = 
        KNOC = 
        FRCL = 
        EXER = 
        DRAW = 
        DLWM = 
        DIRT = 
        CLEN = 
        BUTC = 
        ASGN = 
    }
    class ISO20022.Sese034002.SettlingCapacity2Code {
        RISP = 
        SPRI = 
        CUST = 
        SAGE = 
    }
    class ISO20022.Sese034002.SettlingCapacity8Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.SettlingCapacity8Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.SupplementaryData1 {
        + Envlp  : ISO20022.Sese034002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese034002.SupplementaryData1 *-- ISO20022.Sese034002.SupplementaryDataEnvelope1
    class ISO20022.Sese034002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese034002.TaxCapacityParty5Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.TaxCapacityParty5Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.TaxLiability1Code {
        AGEN = 
        PRIN = 
    }
    class ISO20022.Sese034002.TerminationDate7Choice {
        + Cd  : ISO20022.Sese034002.DateCode32Choice
        + Dt  : ISO20022.Sese034002.DateAndDateTime2Choice
    }
    ISO20022.Sese034002.TerminationDate7Choice *-- ISO20022.Sese034002.DateCode32Choice
    ISO20022.Sese034002.TerminationDate7Choice *-- ISO20022.Sese034002.DateAndDateTime2Choice
    class ISO20022.Sese034002.TradeDate9Choice {
        + DtCd  : ISO20022.Sese034002.TradeDateCode4Choice
        + Dt  : ISO20022.Sese034002.DateAndDateTime2Choice
    }
    ISO20022.Sese034002.TradeDate9Choice *-- ISO20022.Sese034002.TradeDateCode4Choice
    ISO20022.Sese034002.TradeDate9Choice *-- ISO20022.Sese034002.DateAndDateTime2Choice
    class ISO20022.Sese034002.TradeDateCode4Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.TradeDateCode4Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.TransactionIdentifications35 {
        + CmonId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Sese034002.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Sese034002.UnmatchedReason13Code {
        DCMX = 
        DMCT = 
        VASU = 
        DELN = 
        DTRD = 
        TXST = 
        SETR = 
        SETS = 
        DDAT = 
        DMON = 
        SAFE = 
        RTGS = 
        RERT = 
        REPO = 
        REPP = 
        CADE = 
        REPA = 
        REGD = 
        IEXE = 
        ICUS = 
        ICAG = 
        DEPT = 
        PODU = 
        PLCE = 
        INPS = 
        PLIS = 
        PHYS = 
        FRAP = 
        OTHR = 
        DTRA = 
        NMAS = 
        CMIS = 
        LATE = 
        LEOG = 
        INVE = 
        FORF = 
        DQUA = 
        DSEC = 
        DDEA = 
        NCRR = 
        CLAT = 
        CPCA = 
        IIND = 
        TERM = 
        ACRU = 
        ADEA = 
    }
    class ISO20022.Sese034002.UnmatchedReason18 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034002.UnmatchedReason25Choice
    }
    ISO20022.Sese034002.UnmatchedReason18 *-- ISO20022.Sese034002.UnmatchedReason25Choice
    class ISO20022.Sese034002.UnmatchedReason25Choice {
        + Prtry  : ISO20022.Sese034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese034002.UnmatchedReason25Choice *-- ISO20022.Sese034002.GenericIdentification47
    class ISO20022.Sese034002.UnmatchedStatus19Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034002.UnmatchedReason18~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034002.UnmatchedStatus19Choice *-- ISO20022.Sese034002.UnmatchedReason18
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

## Value ISO20022.Sese034002.AcknowledgedAcceptedStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.AcknowledgementReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034002.AcknowledgedAcceptedStatus27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.AcknowledgementReason15>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034002.AcknowledgementReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.AcknowledgementReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.AcknowledgementReason15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.AcknowledgementReason18Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.AcknowledgementReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.AcknowledgementReason18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.AcknowledgementReason5Code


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

## Value ISO20022.Sese034002.AlternatePartyIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Sese034002.IdentificationType44Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AltrnId""",AltrnId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Sese034002.AmountAndDirection59


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Sese034002.AmountAndDirection67


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese034002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese034002.BeneficialOwnership5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese034002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Enum ISO20022.Sese034002.BlockTrade1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BLCH|Int32||XmlEnum("""BLCH""")||
||BLPA|Int32||XmlEnum("""BLPA""")||

---

## Value ISO20022.Sese034002.BlockTrade5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.CancellationReason15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.CancellationReason25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.CancellationReason25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.CancellationStatus18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.CancellationReason15>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese034002.CancelledStatusReason9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||SCEX|Int32||XmlEnum("""SCEX""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CANZ|Int32||XmlEnum("""CANZ""")||
||CANT|Int32||XmlEnum("""CANT""")||
||CXLR|Int32||XmlEnum("""CXLR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Enum ISO20022.Sese034002.CashSettlementSystem2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETS|Int32||XmlEnum("""NETS""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Value ISO20022.Sese034002.CashSettlementSystem5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.CentralCounterPartyEligibility5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Enum ISO20022.Sese034002.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Sese034002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Sese034002.DateCode32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.DateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Enum ISO20022.Sese034002.DateType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Sese034002.DateType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Sese034002.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Value ISO20022.Sese034002.DeniedReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.DeniedReason18Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.DeniedReason18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.DeniedReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DFOR|Int32||XmlEnum("""DFOR""")||
||DCAL|Int32||XmlEnum("""DCAL""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese034002.DeniedStatus18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.DeniedReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Type ISO20022.Sese034002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesFincgStsAdvc|ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesFincgStsAdvc))|

---

## Value ISO20022.Sese034002.FailingReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.FailingReason11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.FailingReason11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.FailingReason2Code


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

## Value ISO20022.Sese034002.FailingStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.FailingReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Sese034002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese034002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese034002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Sese034002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.IdentificationType44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.MarketClientSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MAKT|Int32||XmlEnum("""MAKT""")||
||CLNT|Int32||XmlEnum("""CLNT""")||

---

## Value ISO20022.Sese034002.MarketClientSide7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.MarketIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese034002.MarketIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese034002.MarketType16Choice||XmlElement()||
|+|Id|ISO20022.Sese034002.MarketIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Sese034002.MarketType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Value ISO20022.Sese034002.MatchingStatus29Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.ProprietaryStatusAndReason7||XmlElement()||
|+|Umtchd|ISO20022.Sese034002.UnmatchedStatus19Choice||XmlElement()||
|+|Mtchd|ISO20022.Sese034002.ProprietaryReason5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Umtchd),validElement(Mtchd),validChoice(Prtry,Umtchd,Mtchd))|

---

## Value ISO20022.Sese034002.NameAndAddress12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Sese034002.NettingEligibility5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Enum ISO20022.Sese034002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Sese034002.OriginalAndCurrentQuantities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese034002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31}"""))|

---

## Enum ISO20022.Sese034002.OwnershipLegalRestrictions1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSTR|Int32||XmlEnum("""RSTR""")||
||NRST|Int32||XmlEnum("""NRST""")||
||A144|Int32||XmlEnum("""A144""")||

---

## Value ISO20022.Sese034002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese034002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese034002.PartyIdentification137Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Sese034002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Sese034002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese034002.PartyIdentification145Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese034002.NameAndAddress12||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,AnyBIC))|

---

## Value ISO20022.Sese034002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034002.PartyIdentification162


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese034002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese034002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034002.PartyIdentification145Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034002.PartyIdentification170


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034002.PartyIdentification176Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034002.PartyIdentification176Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese034002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Sese034002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese034002.PartyIdentificationAndAccount213


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese034002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese034002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese034002.SecuritiesAccount37||XmlElement()||
|+|AltrnId|ISO20022.Sese034002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034002.PartyTextInformation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RegnDtls""",RegnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese034002.PendingProcessingReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.PendingProcessingReason13Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.PendingProcessingReason13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.PendingProcessingReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Value ISO20022.Sese034002.PendingProcessingStatus14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.PendingProcessingReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese034002.PendingReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Value ISO20022.Sese034002.PendingReason20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.PendingReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.PendingReason21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.PendingReason38Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.PendingReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.PendingReason38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese034002.PendingStatus46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.PendingReason20>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034002.PendingStatus47Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.PendingReason21>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034002.PlaceOfTradeIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Sese034002.MarketIdentification90||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Value ISO20022.Sese034002.ProcessingStatus90Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ModReqd|ISO20022.Sese034002.ProprietaryReason5||XmlElement()||
|+|CxlReqd|ISO20022.Sese034002.ProprietaryReason5||XmlElement()||
|+|Prtry|ISO20022.Sese034002.ProprietaryStatusAndReason7||XmlElement()||
|+|Canc|ISO20022.Sese034002.CancellationStatus18Choice||XmlElement()||
|+|Rpr|ISO20022.Sese034002.RepairStatus15Choice||XmlElement()||
|+|Rjctd|ISO20022.Sese034002.RejectionStatus40Choice||XmlElement()||
|+|PdgPrcg|ISO20022.Sese034002.PendingProcessingStatus14Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Sese034002.AcknowledgedAcceptedStatus25Choice||XmlElement()||
|+|PdgCxl|ISO20022.Sese034002.PendingStatus46Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ModReqd),validElement(CxlReqd),validElement(Prtry),validElement(Canc),validElement(Rpr),validElement(Rjctd),validElement(PdgPrcg),validElement(AckdAccptd),validElement(PdgCxl),validChoice(ModReqd,CxlReqd,Prtry,Canc,Rpr,Rjctd,PdgPrcg,AckdAccptd,PdgCxl))|

---

## Value ISO20022.Sese034002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Rsn))|

---

## Value ISO20022.Sese034002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Sese034002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Sese034002.Quantity54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Sese034002.OriginalAndCurrentQuantities4||XmlElement()||
|+|Qty|ISO20022.Sese034002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Sese034002.Rate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Sgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034002.RateName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RateNm""",RateNm,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Issr""",Issr,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,8}"""))|

---

## Value ISO20022.Sese034002.RateOrName2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|ISO20022.Sese034002.RateName2||XmlElement()||
|+|Rate|ISO20022.Sese034002.Rate2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateNm),validElement(Rate),validChoice(RateNm,Rate))|

---

## Enum ISO20022.Sese034002.RateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FIXE|Int32||XmlEnum("""FIXE""")||

---

## Value ISO20022.Sese034002.RateType67Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Sese034002.RejectionReason46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.RejectionReason64


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.RejectionReason46Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Enum ISO20022.Sese034002.RejectionReason70Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PLIS|Int32||XmlEnum("""PLIS""")||
||INVE|Int32||XmlEnum("""INVE""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||INPS|Int32||XmlEnum("""INPS""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||REPA|Int32||XmlEnum("""REPA""")||
||VASU|Int32||XmlEnum("""VASU""")||
||TERM|Int32||XmlEnum("""TERM""")||
||FORF|Int32||XmlEnum("""FORF""")||
||CADE|Int32||XmlEnum("""CADE""")||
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

## Value ISO20022.Sese034002.RejectionStatus40Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.RejectionReason64>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034002.RepairReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.RepairReason13Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.RepairReason13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.RepairReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FORF|Int32||XmlEnum("""FORF""")||
||TERM|Int32||XmlEnum("""TERM""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||VASU|Int32||XmlEnum("""VASU""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||CADE|Int32||XmlEnum("""CADE""")||
||REPA|Int32||XmlEnum("""REPA""")||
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

## Value ISO20022.Sese034002.RepairStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.RepairReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese034002.RepoCallAcknowledgementReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADEA|Int32||XmlEnum("""ADEA""")||
||CALP|Int32||XmlEnum("""CALP""")||
||CALD|Int32||XmlEnum("""CALD""")||

---

## Value ISO20022.Sese034002.RepoCallRequestStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.ProprietaryStatusAndReason7||XmlElement()||
|+|Dnd|ISO20022.Sese034002.DeniedStatus18Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Sese034002.AcknowledgedAcceptedStatus27Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Dnd),validElement(AckdAccptd),validChoice(Prtry,Dnd,AckdAccptd))|

---

## Value ISO20022.Sese034002.RestrictedFINActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese034002.RestrictedFINActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese034002.Restriction6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.SafeKeepingPlace4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|SfkpgPlcFrmt|ISO20022.Sese034002.SafekeepingPlaceFormat39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(SfkpgPlcFrmt))|

---

## Enum ISO20022.Sese034002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Sese034002.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Sese034002.SafekeepingPlaceFormat39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Sese034002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Sese034002.SafekeepingPlaceTypeAndText15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Sese034002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese034002.SafekeepingPlaceTypeAndText15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese034002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Sese034002.SecuritiesAccount37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Entity ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese034002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53||XmlElement()||
|#|RepoCallReqSts|ISO20022.Sese034002.RepoCallRequestStatus9Choice||XmlElement()||
|#|SttlmSts|ISO20022.Sese034002.SettlementStatus21Choice||XmlElement()||
|#|IfrrdMtchgSts|ISO20022.Sese034002.MatchingStatus29Choice||XmlElement()||
|#|MtchgSts|ISO20022.Sese034002.MatchingStatus29Choice||XmlElement()||
|#|PrcgSts|ISO20022.Sese034002.ProcessingStatus90Choice||XmlElement()||
|#|TxId|ISO20022.Sese034002.TransactionIdentifications35||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(RepoCallReqSts),validElement(SttlmSts),validElement(IfrrdMtchgSts),validElement(MtchgSts),validElement(PrcgSts),validElement(TxId))|

---

## Value ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmInstrPrcgAddtlDtls|String||XmlElement()||
|+|Invstr|ISO20022.Sese034002.PartyIdentification170||XmlElement()||
|+|RcvgSttlmPties|ISO20022.Sese034002.SettlementParties107||XmlElement()||
|+|DlvrgSttlmPties|ISO20022.Sese034002.SettlementParties107||XmlElement()||
|+|Sprd|ISO20022.Sese034002.Rate2||XmlElement()||
|+|PricgRate|ISO20022.Sese034002.RateOrName2Choice||XmlElement()||
|+|SctiesHrcut|ISO20022.Sese034002.Rate2||XmlElement()||
|+|StockLnMrgn|ISO20022.Sese034002.Rate2||XmlElement()||
|+|RpRate|ISO20022.Sese034002.Rate2||XmlElement()||
|+|VarblRateSpprt|ISO20022.Sese034002.RateName2||XmlElement()||
|+|RateTp|ISO20022.Sese034002.RateType67Choice||XmlElement()||
|+|SttlmParams|ISO20022.Sese034002.SettlementDetails173||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
|+|SctiesFincgTxTp|String||XmlElement()||
|+|RateChngDt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
|+|LateDlvryDt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
|+|XpctdValDt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
|+|XpctdSttlmDt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
|+|TradDt|ISO20022.Sese034002.TradeDate9Choice||XmlElement()||
|+|TermntnDt|ISO20022.Sese034002.TerminationDate7Choice||XmlElement()||
|+|OpngSttlmDt|ISO20022.Sese034002.SettlementDate32Choice||XmlElement()||
|+|TermntnTxAmt|ISO20022.Sese034002.AmountAndDirection59||XmlElement()||
|+|OpngSttlmAmt|ISO20022.Sese034002.AmountAndDirection67||XmlElement()||
|+|SttlmQty|ISO20022.Sese034002.Quantity54Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Sese034002.SecurityIdentification20||XmlElement()||
|+|PlcOfTrad|ISO20022.Sese034002.PlaceOfTradeIdentification2||XmlElement()||
|+|SfkpgPlc|ISO20022.Sese034002.SafeKeepingPlace4||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese034002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese034002.SecuritiesAccount30||XmlElement()||
|+|AcctOwnr|ISO20022.Sese034002.PartyIdentification156||XmlElement()||
|+|ClntTrptyCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|ClsgLegId|String||XmlElement()||
|+|SctiesFincgTradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SttlmInstrPrcgAddtlDtls""",SttlmInstrPrcgAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validElement(Invstr),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(Sprd),validElement(PricgRate),validElement(SctiesHrcut),validElement(StockLnMrgn),validElement(RpRate),validElement(VarblRateSpprt),validElement(RateTp),validElement(SttlmParams),validElement(RateChngDt),validElement(LateDlvryDt),validElement(XpctdValDt),validElement(XpctdSttlmDt),validElement(TradDt),validElement(TermntnDt),validElement(OpngSttlmDt),validElement(TermntnTxAmt),validElement(OpngSttlmAmt),validElement(SttlmQty),validElement(FinInstrmId),validElement(PlcOfTrad),validElement(SfkpgPlc),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""ClntTrptyCollTxId""",ClntTrptyCollTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""TrptyAgtSvcPrvdrCollTxId""",TrptyAgtSvcPrvdrCollTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""ClsgLegId""",ClsgLegId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""SctiesFincgTradId""",SctiesFincgTradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52)"""))|

---

## Enum ISO20022.Sese034002.SecuritiesFinancingTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SBBK|Int32||XmlEnum("""SBBK""")||
||BSBK|Int32||XmlEnum("""BSBK""")||
||SECL|Int32||XmlEnum("""SECL""")||
||SECB|Int32||XmlEnum("""SECB""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||REPU|Int32||XmlEnum("""REPU""")||

---

## Value ISO20022.Sese034002.SecuritiesRTGS5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese034002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Sese034002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Sese034002.SettlementDate32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese034002.SettlementDateCode11Choice||XmlElement()||
|+|Dt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese034002.SettlementDateCode11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.SettlementDetails173


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElgblForColl|String||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|CCPElgblty|ISO20022.Sese034002.CentralCounterPartyEligibility5Choice||XmlElement()||
|+|NetgElgblty|ISO20022.Sese034002.NettingEligibility5Choice||XmlElement()||
|+|SttlmSysMtd|ISO20022.Sese034002.SettlementSystemMethod5Choice||XmlElement()||
|+|LglRstrctns|ISO20022.Sese034002.Restriction6Choice||XmlElement()||
|+|BlckTrad|ISO20022.Sese034002.BlockTrade5Choice||XmlElement()||
|+|MktClntSd|ISO20022.Sese034002.MarketClientSide7Choice||XmlElement()||
|+|TaxCpcty|ISO20022.Sese034002.TaxCapacityParty5Choice||XmlElement()||
|+|CshClrSys|ISO20022.Sese034002.CashSettlementSystem5Choice||XmlElement()||
|+|BnfclOwnrsh|ISO20022.Sese034002.BeneficialOwnership5Choice||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese034002.SecuritiesRTGS5Choice||XmlElement()||
|+|StmpDtyTaxBsis|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|SttlgCpcty|ISO20022.Sese034002.SettlingCapacity8Choice||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Sese034002.SettlementTransactionCondition22Choice>||XmlElement()||
|+|HldInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CCPElgblty),validElement(NetgElgblty),validElement(SttlmSysMtd),validElement(LglRstrctns),validElement(BlckTrad),validElement(MktClntSd),validElement(TaxCpcty),validElement(CshClrSys),validElement(BnfclOwnrsh),validElement(SctiesRTGS),validElement(StmpDtyTaxBsis),validElement(SttlgCpcty),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond))|

---

## Value ISO20022.Sese034002.SettlementParties107


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Sese034002.PartyIdentificationAndAccount213||XmlElement()||
|+|Pty4|ISO20022.Sese034002.PartyIdentificationAndAccount213||XmlElement()||
|+|Pty3|ISO20022.Sese034002.PartyIdentificationAndAccount213||XmlElement()||
|+|Pty2|ISO20022.Sese034002.PartyIdentificationAndAccount213||XmlElement()||
|+|Pty1|ISO20022.Sese034002.PartyIdentificationAndAccount213||XmlElement()||
|+|Dpstry|ISO20022.Sese034002.PartyIdentification162||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Value ISO20022.Sese034002.SettlementStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.ProprietaryStatusAndReason7||XmlElement()||
|+|Flng|ISO20022.Sese034002.FailingStatus12Choice||XmlElement()||
|+|Pdg|ISO20022.Sese034002.PendingStatus47Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Enum ISO20022.Sese034002.SettlementSystemMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YSET|Int32||XmlEnum("""YSET""")||
||NSET|Int32||XmlEnum("""NSET""")||

---

## Value ISO20022.Sese034002.SettlementSystemMethod5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.SettlementTransactionCondition22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Enum ISO20022.Sese034002.SettlementTransactionCondition6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADEA|Int32||XmlEnum("""ADEA""")||
||RHYP|Int32||XmlEnum("""RHYP""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||NOMC|Int32||XmlEnum("""NOMC""")||
||TRIP|Int32||XmlEnum("""TRIP""")||
||UNEX|Int32||XmlEnum("""UNEX""")||
||PENS|Int32||XmlEnum("""PENS""")||
||EXPI|Int32||XmlEnum("""EXPI""")||
||SPST|Int32||XmlEnum("""SPST""")||
||SPDL|Int32||XmlEnum("""SPDL""")||
||SHOR|Int32||XmlEnum("""SHOR""")||
||RESI|Int32||XmlEnum("""RESI""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||KNOC|Int32||XmlEnum("""KNOC""")||
||FRCL|Int32||XmlEnum("""FRCL""")||
||EXER|Int32||XmlEnum("""EXER""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DLWM|Int32||XmlEnum("""DLWM""")||
||DIRT|Int32||XmlEnum("""DIRT""")||
||CLEN|Int32||XmlEnum("""CLEN""")||
||BUTC|Int32||XmlEnum("""BUTC""")||
||ASGN|Int32||XmlEnum("""ASGN""")||

---

## Enum ISO20022.Sese034002.SettlingCapacity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RISP|Int32||XmlEnum("""RISP""")||
||SPRI|Int32||XmlEnum("""SPRI""")||
||CUST|Int32||XmlEnum("""CUST""")||
||SAGE|Int32||XmlEnum("""SAGE""")||

---

## Value ISO20022.Sese034002.SettlingCapacity8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese034002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese034002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034002.TaxCapacityParty5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034002.TaxLiability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGEN|Int32||XmlEnum("""AGEN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Value ISO20022.Sese034002.TerminationDate7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Sese034002.DateCode32Choice||XmlElement()||
|+|Dt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Sese034002.TradeDate9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese034002.TradeDateCode4Choice||XmlElement()||
|+|Dt|ISO20022.Sese034002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese034002.TradeDateCode4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.TransactionIdentifications35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmonId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CmonId""",CmonId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese034002.TypeOfIdentification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||DRLC|Int32||XmlEnum("""DRLC""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CHTY|Int32||XmlEnum("""CHTY""")||
||CCPT|Int32||XmlEnum("""CCPT""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## Enum ISO20022.Sese034002.UnmatchedReason13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DCMX|Int32||XmlEnum("""DCMX""")||
||DMCT|Int32||XmlEnum("""DMCT""")||
||VASU|Int32||XmlEnum("""VASU""")||
||DELN|Int32||XmlEnum("""DELN""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||TXST|Int32||XmlEnum("""TXST""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SETS|Int32||XmlEnum("""SETS""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DMON|Int32||XmlEnum("""DMON""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REPO|Int32||XmlEnum("""REPO""")||
||REPP|Int32||XmlEnum("""REPP""")||
||CADE|Int32||XmlEnum("""CADE""")||
||REPA|Int32||XmlEnum("""REPA""")||
||REGD|Int32||XmlEnum("""REGD""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||PODU|Int32||XmlEnum("""PODU""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||INPS|Int32||XmlEnum("""INPS""")||
||PLIS|Int32||XmlEnum("""PLIS""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||FRAP|Int32||XmlEnum("""FRAP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||DTRA|Int32||XmlEnum("""DTRA""")||
||NMAS|Int32||XmlEnum("""NMAS""")||
||CMIS|Int32||XmlEnum("""CMIS""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LEOG|Int32||XmlEnum("""LEOG""")||
||INVE|Int32||XmlEnum("""INVE""")||
||FORF|Int32||XmlEnum("""FORF""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||CPCA|Int32||XmlEnum("""CPCA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||TERM|Int32||XmlEnum("""TERM""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese034002.UnmatchedReason18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034002.UnmatchedReason25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Cd))|

---

## Value ISO20022.Sese034002.UnmatchedReason25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034002.UnmatchedStatus19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034002.UnmatchedReason18>||XmlElement()||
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

