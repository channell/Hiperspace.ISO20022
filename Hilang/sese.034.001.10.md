# sese.034.001.10
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese034001.AcknowledgedAcceptedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.AcknowledgementReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.AcknowledgedAcceptedStatus21Choice *-- ISO20022.Sese034001.AcknowledgementReason9
    class ISO20022.Sese034001.AcknowledgedAcceptedStatus22Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.AcknowledgementReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.AcknowledgedAcceptedStatus22Choice *-- ISO20022.Sese034001.AcknowledgementReason10
    class ISO20022.Sese034001.AcknowledgementReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.AcknowledgementReason13Choice
    }
    ISO20022.Sese034001.AcknowledgementReason10 *-- ISO20022.Sese034001.AcknowledgementReason13Choice
    class ISO20022.Sese034001.AcknowledgementReason12Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.AcknowledgementReason12Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.AcknowledgementReason13Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.AcknowledgementReason13Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.AcknowledgementReason5Code {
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
    class ISO20022.Sese034001.AcknowledgementReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.AcknowledgementReason12Choice
    }
    ISO20022.Sese034001.AcknowledgementReason9 *-- ISO20022.Sese034001.AcknowledgementReason12Choice
    class ISO20022.Sese034001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese034001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Sese034001.AlternatePartyIdentification7 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Sese034001.IdentificationType42Choice
    }
    ISO20022.Sese034001.AlternatePartyIdentification7 *-- ISO20022.Sese034001.IdentificationType42Choice
    class ISO20022.Sese034001.AmountAndDirection21 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese034001.AmountAndDirection21 *-- ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese034001.AmountAndDirection51 {
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese034001.ActiveCurrencyAndAmount
    }
    ISO20022.Sese034001.AmountAndDirection51 *-- ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese034001.AmountAndDirection51 *-- ISO20022.Sese034001.ActiveCurrencyAndAmount
    class ISO20022.Sese034001.BeneficialOwnership4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Sese034001.BeneficialOwnership4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Sese034001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Sese034001.BlockChainAddressWallet3 *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.BlockTrade1Code {
        BLCH = 
        BLPA = 
    }
    class ISO20022.Sese034001.BlockTrade4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.BlockTrade4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.CancellationReason12 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.CancellationReason23Choice
    }
    ISO20022.Sese034001.CancellationReason12 *-- ISO20022.Sese034001.CancellationReason23Choice
    class ISO20022.Sese034001.CancellationReason23Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.CancellationReason23Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.CancellationStatus16Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.CancellationReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.CancellationStatus16Choice *-- ISO20022.Sese034001.CancellationReason12
    class ISO20022.Sese034001.CancelledStatusReason9Code {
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
    class ISO20022.Sese034001.CashSettlementSystem2Code {
        NETS = 
        GROS = 
    }
    class ISO20022.Sese034001.CashSettlementSystem4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.CashSettlementSystem4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.CentralCounterPartyEligibility4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Sese034001.CentralCounterPartyEligibility4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Sese034001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Sese034001.DateCode18Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.DateCode18Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.DateType3Code {
        VARI = 
    }
    class ISO20022.Sese034001.DateType4Code {
        UKWN = 
        OPEN = 
    }
    class ISO20022.Sese034001.DateType5Code {
        OPEN = 
    }
    class ISO20022.Sese034001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Sese034001.DeniedReason12 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.DeniedReason17Choice
    }
    ISO20022.Sese034001.DeniedReason12 *-- ISO20022.Sese034001.DeniedReason17Choice
    class ISO20022.Sese034001.DeniedReason17Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.DeniedReason17Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.DeniedReason3Code {
        OTHR = 
        LATE = 
        DFOR = 
        DCAL = 
        ADEA = 
    }
    class ISO20022.Sese034001.DeniedStatus17Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.DeniedReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.DeniedStatus17Choice *-- ISO20022.Sese034001.DeniedReason12
    class ISO20022.Sese034001.FailingReason2Code {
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
    class ISO20022.Sese034001.FailingReason8 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.FailingReason8Choice
    }
    ISO20022.Sese034001.FailingReason8 *-- ISO20022.Sese034001.FailingReason8Choice
    class ISO20022.Sese034001.FailingReason8Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.FailingReason8Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.FailingStatus10Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.FailingReason8~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.FailingStatus10Choice *-- ISO20022.Sese034001.FailingReason8
    class ISO20022.Sese034001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Sese034001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese034001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese034001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Sese034001.GenericIdentification30
    }
    ISO20022.Sese034001.GenericIdentification78 *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Sese034001.IdentificationType42Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.IdentificationType42Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.MarketClientSide1Code {
        MAKT = 
        CLNT = 
    }
    class ISO20022.Sese034001.MarketClientSide6Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.MarketClientSide6Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.MarketIdentification1Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese034001.MarketIdentification84 {
        + Tp  : ISO20022.Sese034001.MarketType8Choice
        + Id  : ISO20022.Sese034001.MarketIdentification1Choice
    }
    ISO20022.Sese034001.MarketIdentification84 *-- ISO20022.Sese034001.MarketType8Choice
    ISO20022.Sese034001.MarketIdentification84 *-- ISO20022.Sese034001.MarketIdentification1Choice
    class ISO20022.Sese034001.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Sese034001.MarketType8Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.MarketType8Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.MatchingStatus26Choice {
        + Prtry  : ISO20022.Sese034001.ProprietaryStatusAndReason6
        + Umtchd  : ISO20022.Sese034001.UnmatchedStatus18Choice
        + Mtchd  : ISO20022.Sese034001.ProprietaryReason4
    }
    ISO20022.Sese034001.MatchingStatus26Choice *-- ISO20022.Sese034001.ProprietaryStatusAndReason6
    ISO20022.Sese034001.MatchingStatus26Choice *-- ISO20022.Sese034001.UnmatchedStatus18Choice
    ISO20022.Sese034001.MatchingStatus26Choice *-- ISO20022.Sese034001.ProprietaryReason4
    class ISO20022.Sese034001.NameAndAddress5 {
        + Adr  : ISO20022.Sese034001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Sese034001.NameAndAddress5 *-- ISO20022.Sese034001.PostalAddress1
    class ISO20022.Sese034001.NettingEligibility4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Sese034001.NettingEligibility4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Sese034001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Sese034001.OtherIdentification1 {
        + Tp  : ISO20022.Sese034001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Sese034001.OtherIdentification1 *-- ISO20022.Sese034001.IdentificationSource3Choice
    class ISO20022.Sese034001.OwnershipLegalRestrictions1Code {
        RSTR = 
        NRST = 
        A144 = 
    }
    class ISO20022.Sese034001.PartyIdentification120Choice {
        + NmAndAdr  : ISO20022.Sese034001.NameAndAddress5
        + PrtryId  : ISO20022.Sese034001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Sese034001.PartyIdentification120Choice *-- ISO20022.Sese034001.NameAndAddress5
    ISO20022.Sese034001.PartyIdentification120Choice *-- ISO20022.Sese034001.GenericIdentification36
    class ISO20022.Sese034001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Sese034001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Sese034001.PartyIdentification127Choice *-- ISO20022.Sese034001.GenericIdentification36
    class ISO20022.Sese034001.PartyIdentification134Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese034001.NameAndAddress5
        + PrtryId  : ISO20022.Sese034001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Sese034001.PartyIdentification134Choice *-- ISO20022.Sese034001.NameAndAddress5
    ISO20022.Sese034001.PartyIdentification134Choice *-- ISO20022.Sese034001.GenericIdentification36
    class ISO20022.Sese034001.PartyIdentification144 {
        + LEI  : String
        + Id  : ISO20022.Sese034001.PartyIdentification127Choice
    }
    ISO20022.Sese034001.PartyIdentification144 *-- ISO20022.Sese034001.PartyIdentification127Choice
    class ISO20022.Sese034001.PartyIdentification149 {
        + LEI  : String
        + Id  : ISO20022.Sese034001.PartyIdentification134Choice
    }
    ISO20022.Sese034001.PartyIdentification149 *-- ISO20022.Sese034001.PartyIdentification134Choice
    class ISO20022.Sese034001.PartyIdentification257Choice {
        + DgtlLdgrId  : String
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese034001.NameAndAddress5
        + AnyBIC  : String
    }
    ISO20022.Sese034001.PartyIdentification257Choice *-- ISO20022.Sese034001.NameAndAddress5
    class ISO20022.Sese034001.PartyIdentification315 {
        + AddtlInf  : ISO20022.Sese034001.PartyTextInformation1
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese034001.DateAndDateTime2Choice
        + AltrnId  : ISO20022.Sese034001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Sese034001.PartyIdentification257Choice
    }
    ISO20022.Sese034001.PartyIdentification315 *-- ISO20022.Sese034001.PartyTextInformation1
    ISO20022.Sese034001.PartyIdentification315 *-- ISO20022.Sese034001.DateAndDateTime2Choice
    ISO20022.Sese034001.PartyIdentification315 *-- ISO20022.Sese034001.AlternatePartyIdentification7
    ISO20022.Sese034001.PartyIdentification315 *-- ISO20022.Sese034001.PartyIdentification257Choice
    class ISO20022.Sese034001.PartyIdentificationAndAccount199 {
        + AddtlInf  : ISO20022.Sese034001.PartyTextInformation1
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese034001.DateAndDateTime2Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese034001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Sese034001.SecuritiesAccount22
        + AltrnId  : ISO20022.Sese034001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Sese034001.PartyIdentification120Choice
    }
    ISO20022.Sese034001.PartyIdentificationAndAccount199 *-- ISO20022.Sese034001.PartyTextInformation1
    ISO20022.Sese034001.PartyIdentificationAndAccount199 *-- ISO20022.Sese034001.DateAndDateTime2Choice
    ISO20022.Sese034001.PartyIdentificationAndAccount199 *-- ISO20022.Sese034001.BlockChainAddressWallet3
    ISO20022.Sese034001.PartyIdentificationAndAccount199 *-- ISO20022.Sese034001.SecuritiesAccount22
    ISO20022.Sese034001.PartyIdentificationAndAccount199 *-- ISO20022.Sese034001.AlternatePartyIdentification7
    ISO20022.Sese034001.PartyIdentificationAndAccount199 *-- ISO20022.Sese034001.PartyIdentification120Choice
    class ISO20022.Sese034001.PartyTextInformation1 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese034001.PendingProcessingReason11Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.PendingProcessingReason11Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.PendingProcessingReason1Code {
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
    class ISO20022.Sese034001.PendingProcessingReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.PendingProcessingReason11Choice
    }
    ISO20022.Sese034001.PendingProcessingReason9 *-- ISO20022.Sese034001.PendingProcessingReason11Choice
    class ISO20022.Sese034001.PendingProcessingStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.PendingProcessingReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.PendingProcessingStatus12Choice *-- ISO20022.Sese034001.PendingProcessingReason9
    class ISO20022.Sese034001.PendingReason16 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.PendingReason28Choice
    }
    ISO20022.Sese034001.PendingReason16 *-- ISO20022.Sese034001.PendingReason28Choice
    class ISO20022.Sese034001.PendingReason18 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.PendingReason31Choice
    }
    ISO20022.Sese034001.PendingReason18 *-- ISO20022.Sese034001.PendingReason31Choice
    class ISO20022.Sese034001.PendingReason1Code {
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
    class ISO20022.Sese034001.PendingReason28Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.PendingReason28Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.PendingReason31Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.PendingReason31Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Sese034001.PendingStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.PendingReason16~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.PendingStatus38Choice *-- ISO20022.Sese034001.PendingReason16
    class ISO20022.Sese034001.PendingStatus40Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.PendingReason18~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.PendingStatus40Choice *-- ISO20022.Sese034001.PendingReason18
    class ISO20022.Sese034001.PlaceOfTradeIdentification1 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Sese034001.MarketIdentification84
    }
    ISO20022.Sese034001.PlaceOfTradeIdentification1 *-- ISO20022.Sese034001.MarketIdentification84
    class ISO20022.Sese034001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Sese034001.ProcessingStatus83Choice {
        + ModReqd  : ISO20022.Sese034001.ProprietaryReason4
        + CxlReqd  : ISO20022.Sese034001.ProprietaryReason4
        + Prtry  : ISO20022.Sese034001.ProprietaryStatusAndReason6
        + Canc  : ISO20022.Sese034001.CancellationStatus16Choice
        + Rpr  : ISO20022.Sese034001.RepairStatus14Choice
        + Rjctd  : ISO20022.Sese034001.RejectionStatus36Choice
        + PdgPrcg  : ISO20022.Sese034001.PendingProcessingStatus12Choice
        + AckdAccptd  : ISO20022.Sese034001.AcknowledgedAcceptedStatus21Choice
        + PdgCxl  : ISO20022.Sese034001.PendingStatus38Choice
    }
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.ProprietaryReason4
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.ProprietaryReason4
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.ProprietaryStatusAndReason6
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.CancellationStatus16Choice
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.RepairStatus14Choice
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.RejectionStatus36Choice
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.PendingProcessingStatus12Choice
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.AcknowledgedAcceptedStatus21Choice
    ISO20022.Sese034001.ProcessingStatus83Choice *-- ISO20022.Sese034001.PendingStatus38Choice
    class ISO20022.Sese034001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Sese034001.GenericIdentification30
    }
    ISO20022.Sese034001.ProprietaryReason4 *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Sese034001.GenericIdentification30
    }
    ISO20022.Sese034001.ProprietaryStatusAndReason6 *-- ISO20022.Sese034001.ProprietaryReason4
    ISO20022.Sese034001.ProprietaryStatusAndReason6 *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.Quantity51Choice {
        + OrgnlAndCurFace  : ISO20022.Sese034001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Sese034001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Sese034001.Quantity51Choice *-- ISO20022.Sese034001.OriginalAndCurrentQuantities1
    ISO20022.Sese034001.Quantity51Choice *-- ISO20022.Sese034001.FinancialInstrumentQuantity33Choice
    class ISO20022.Sese034001.Rate2 {
        + Rate  : Decimal
        + Sgn  : String
    }
    class ISO20022.Sese034001.RateName1 {
        + RateNm  : String
        + Issr  : String
    }
    class ISO20022.Sese034001.RateOrName1Choice {
        + RateNm  : ISO20022.Sese034001.RateName1
        + Rate  : ISO20022.Sese034001.Rate2
    }
    ISO20022.Sese034001.RateOrName1Choice *-- ISO20022.Sese034001.RateName1
    ISO20022.Sese034001.RateOrName1Choice *-- ISO20022.Sese034001.Rate2
    class ISO20022.Sese034001.RateType1Code {
        VARI = 
        FORF = 
        FIXE = 
    }
    class ISO20022.Sese034001.RateType35Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.RateType35Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Sese034001.RejectionReason41Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.RejectionReason41Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.RejectionReason60 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.RejectionReason41Choice
    }
    ISO20022.Sese034001.RejectionReason60 *-- ISO20022.Sese034001.RejectionReason41Choice
    class ISO20022.Sese034001.RejectionReason70Code {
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
    class ISO20022.Sese034001.RejectionStatus36Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.RejectionReason60~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.RejectionStatus36Choice *-- ISO20022.Sese034001.RejectionReason60
    class ISO20022.Sese034001.RepairReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.RepairReason12Choice
    }
    ISO20022.Sese034001.RepairReason10 *-- ISO20022.Sese034001.RepairReason12Choice
    class ISO20022.Sese034001.RepairReason12Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.RepairReason12Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.RepairReason5Code {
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
    class ISO20022.Sese034001.RepairStatus14Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.RepairReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.RepairStatus14Choice *-- ISO20022.Sese034001.RepairReason10
    class ISO20022.Sese034001.RepoCallAcknowledgementReason2Code {
        ADEA = 
        CALP = 
        CALD = 
    }
    class ISO20022.Sese034001.RepoCallRequestStatus7Choice {
        + Prtry  : ISO20022.Sese034001.ProprietaryStatusAndReason6
        + Dnd  : ISO20022.Sese034001.DeniedStatus17Choice
        + AckdAccptd  : ISO20022.Sese034001.AcknowledgedAcceptedStatus22Choice
    }
    ISO20022.Sese034001.RepoCallRequestStatus7Choice *-- ISO20022.Sese034001.ProprietaryStatusAndReason6
    ISO20022.Sese034001.RepoCallRequestStatus7Choice *-- ISO20022.Sese034001.DeniedStatus17Choice
    ISO20022.Sese034001.RepoCallRequestStatus7Choice *-- ISO20022.Sese034001.AcknowledgedAcceptedStatus22Choice
    class ISO20022.Sese034001.Restriction5Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.Restriction5Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SafeKeepingPlace5 {
        + LEI  : String
        + SfkpgPlcFrmt  : ISO20022.Sese034001.SafekeepingPlaceFormat41Choice
    }
    ISO20022.Sese034001.SafeKeepingPlace5 *-- ISO20022.Sese034001.SafekeepingPlaceFormat41Choice
    class ISO20022.Sese034001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Sese034001.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Sese034001.SafekeepingPlaceFormat41Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification78
        + TpAndId  : ISO20022.Sese034001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Sese034001.SafekeepingPlaceTypeAndText8
    }
    ISO20022.Sese034001.SafekeepingPlaceFormat41Choice *-- ISO20022.Sese034001.GenericIdentification78
    ISO20022.Sese034001.SafekeepingPlaceFormat41Choice *-- ISO20022.Sese034001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Sese034001.SafekeepingPlaceFormat41Choice *-- ISO20022.Sese034001.SafekeepingPlaceTypeAndText8
    class ISO20022.Sese034001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese034001.SafekeepingPlaceTypeAndText8 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese034001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Sese034001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Sese034001.SecuritiesAccount19 *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SecuritiesAccount22 {
        + Nm  : String
        + Tp  : ISO20022.Sese034001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Sese034001.SecuritiesAccount22 *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese034001.SupplementaryData1~
        # TxDtls  : ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57
        # RepoCallReqSts  : ISO20022.Sese034001.RepoCallRequestStatus7Choice
        # SttlmSts  : ISO20022.Sese034001.SettlementStatus18Choice
        # IfrrdMtchgSts  : ISO20022.Sese034001.MatchingStatus26Choice
        # MtchgSts  : ISO20022.Sese034001.MatchingStatus26Choice
        # PrcgSts  : ISO20022.Sese034001.ProcessingStatus83Choice
        # TxId  : ISO20022.Sese034001.TransactionIdentifications53
    }
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.SupplementaryData1
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.RepoCallRequestStatus7Choice
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.SettlementStatus18Choice
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.MatchingStatus26Choice
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.MatchingStatus26Choice
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.ProcessingStatus83Choice
    ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10 *-- ISO20022.Sese034001.TransactionIdentifications53
    class ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 {
        + SttlmInstrPrcgAddtlDtls  : String
        + Invstr  : ISO20022.Sese034001.PartyIdentification149
        + RcvgSttlmPties  : ISO20022.Sese034001.SettlementParties127
        + DlvrgSttlmPties  : ISO20022.Sese034001.SettlementParties127
        + Sprd  : ISO20022.Sese034001.Rate2
        + PricgRate  : ISO20022.Sese034001.RateOrName1Choice
        + SctiesHrcut  : ISO20022.Sese034001.Rate2
        + StockLnMrgn  : ISO20022.Sese034001.Rate2
        + RpRate  : ISO20022.Sese034001.Rate2
        + VarblRateSpprt  : ISO20022.Sese034001.RateName1
        + RateTp  : ISO20022.Sese034001.RateType35Choice
        + SttlmParams  : ISO20022.Sese034001.SettlementDetails170
        + Pmt  : String
        + SctiesMvmntTp  : String
        + SctiesFincgTxTp  : String
        + RateChngDt  : ISO20022.Sese034001.DateAndDateTime2Choice
        + LateDlvryDt  : ISO20022.Sese034001.DateAndDateTime2Choice
        + XpctdValDt  : ISO20022.Sese034001.DateAndDateTime2Choice
        + XpctdSttlmDt  : ISO20022.Sese034001.DateAndDateTime2Choice
        + TradDt  : ISO20022.Sese034001.TradeDate8Choice
        + TermntnDt  : ISO20022.Sese034001.TerminationDate6Choice
        + OpngSttlmDt  : ISO20022.Sese034001.SettlementDate19Choice
        + TermntnTxAmt  : ISO20022.Sese034001.AmountAndDirection21
        + OpngSttlmAmt  : ISO20022.Sese034001.AmountAndDirection51
        + SttlmQty  : ISO20022.Sese034001.Quantity51Choice
        + FinInstrmId  : ISO20022.Sese034001.SecurityIdentification19
        + PlcOfTrad  : ISO20022.Sese034001.PlaceOfTradeIdentification1
        + SfkpgPlc  : ISO20022.Sese034001.SafeKeepingPlace5
        + BlckChainAdrOrWllt  : ISO20022.Sese034001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Sese034001.SecuritiesAccount19
        + AcctOwnr  : ISO20022.Sese034001.PartyIdentification144
        + ClntTrptyCollTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + CorpActnEvtId  : String
        + PoolId  : String
        + ClsgLegId  : String
        + SctiesFincgUnqTxIdr  : String
        + SctiesFincgTradId  : String
    }
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.PartyIdentification149
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SettlementParties127
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SettlementParties127
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.Rate2
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.RateOrName1Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.Rate2
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.Rate2
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.Rate2
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.RateName1
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.RateType35Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SettlementDetails170
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.DateAndDateTime2Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.DateAndDateTime2Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.DateAndDateTime2Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.DateAndDateTime2Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.TradeDate8Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.TerminationDate6Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SettlementDate19Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.AmountAndDirection21
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.AmountAndDirection51
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.Quantity51Choice
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SecurityIdentification19
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.PlaceOfTradeIdentification1
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SafeKeepingPlace5
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.BlockChainAddressWallet3
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.SecuritiesAccount19
    ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57 *-- ISO20022.Sese034001.PartyIdentification144
    class ISO20022.Sese034001.SecuritiesFinancingTransactionType2Code {
        SBBK = 
        BSBK = 
        SECL = 
        SECB = 
        RVPO = 
        REPU = 
    }
    class ISO20022.Sese034001.SecuritiesRTGS4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Sese034001.SecuritiesRTGS4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Sese034001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Sese034001.SecurityIdentification19 *-- ISO20022.Sese034001.OtherIdentification1
    class ISO20022.Sese034001.SettlementDate19Choice {
        + DtCd  : ISO20022.Sese034001.SettlementDateCode8Choice
        + Dt  : ISO20022.Sese034001.DateAndDateTime2Choice
    }
    ISO20022.Sese034001.SettlementDate19Choice *-- ISO20022.Sese034001.SettlementDateCode8Choice
    ISO20022.Sese034001.SettlementDate19Choice *-- ISO20022.Sese034001.DateAndDateTime2Choice
    class ISO20022.Sese034001.SettlementDateCode8Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.SettlementDateCode8Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SettlementDetails170 {
        + ElgblForColl  : String
        + PrtlSttlmInd  : String
        + CCPElgblty  : ISO20022.Sese034001.CentralCounterPartyEligibility4Choice
        + NetgElgblty  : ISO20022.Sese034001.NettingEligibility4Choice
        + SttlmSysMtd  : ISO20022.Sese034001.SettlementSystemMethod4Choice
        + LglRstrctns  : ISO20022.Sese034001.Restriction5Choice
        + BlckTrad  : ISO20022.Sese034001.BlockTrade4Choice
        + MktClntSd  : ISO20022.Sese034001.MarketClientSide6Choice
        + TaxCpcty  : ISO20022.Sese034001.TaxCapacityParty4Choice
        + CshClrSys  : ISO20022.Sese034001.CashSettlementSystem4Choice
        + BnfclOwnrsh  : ISO20022.Sese034001.BeneficialOwnership4Choice
        + SctiesRTGS  : ISO20022.Sese034001.SecuritiesRTGS4Choice
        + StmpDtyTaxBsis  : ISO20022.Sese034001.GenericIdentification30
        + SttlgCpcty  : ISO20022.Sese034001.SettlingCapacity7Choice
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Sese034001.SettlementTransactionCondition18Choice~
        + HldInd  : String
    }
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.CentralCounterPartyEligibility4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.NettingEligibility4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.SettlementSystemMethod4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.Restriction5Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.BlockTrade4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.MarketClientSide6Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.TaxCapacityParty4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.CashSettlementSystem4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.BeneficialOwnership4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.SecuritiesRTGS4Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.GenericIdentification30
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.SettlingCapacity7Choice
    ISO20022.Sese034001.SettlementDetails170 *-- ISO20022.Sese034001.SettlementTransactionCondition18Choice
    class ISO20022.Sese034001.SettlementParties127 {
        + Pty5  : ISO20022.Sese034001.PartyIdentificationAndAccount199
        + Pty4  : ISO20022.Sese034001.PartyIdentificationAndAccount199
        + Pty3  : ISO20022.Sese034001.PartyIdentificationAndAccount199
        + Pty2  : ISO20022.Sese034001.PartyIdentificationAndAccount199
        + Pty1  : ISO20022.Sese034001.PartyIdentificationAndAccount199
        + Dpstry  : ISO20022.Sese034001.PartyIdentification315
    }
    ISO20022.Sese034001.SettlementParties127 *-- ISO20022.Sese034001.PartyIdentificationAndAccount199
    ISO20022.Sese034001.SettlementParties127 *-- ISO20022.Sese034001.PartyIdentificationAndAccount199
    ISO20022.Sese034001.SettlementParties127 *-- ISO20022.Sese034001.PartyIdentificationAndAccount199
    ISO20022.Sese034001.SettlementParties127 *-- ISO20022.Sese034001.PartyIdentificationAndAccount199
    ISO20022.Sese034001.SettlementParties127 *-- ISO20022.Sese034001.PartyIdentificationAndAccount199
    ISO20022.Sese034001.SettlementParties127 *-- ISO20022.Sese034001.PartyIdentification315
    class ISO20022.Sese034001.SettlementStatus18Choice {
        + Prtry  : ISO20022.Sese034001.ProprietaryStatusAndReason6
        + Flng  : ISO20022.Sese034001.FailingStatus10Choice
        + Pdg  : ISO20022.Sese034001.PendingStatus40Choice
    }
    ISO20022.Sese034001.SettlementStatus18Choice *-- ISO20022.Sese034001.ProprietaryStatusAndReason6
    ISO20022.Sese034001.SettlementStatus18Choice *-- ISO20022.Sese034001.FailingStatus10Choice
    ISO20022.Sese034001.SettlementStatus18Choice *-- ISO20022.Sese034001.PendingStatus40Choice
    class ISO20022.Sese034001.SettlementSystemMethod1Code {
        YSET = 
        NSET = 
    }
    class ISO20022.Sese034001.SettlementSystemMethod4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.SettlementSystemMethod4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SettlementTransactionCondition18Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.SettlementTransactionCondition18Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese034001.SettlementTransactionCondition6Code {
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
    class ISO20022.Sese034001.SettlingCapacity2Code {
        RISP = 
        SPRI = 
        CUST = 
        SAGE = 
    }
    class ISO20022.Sese034001.SettlingCapacity7Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.SettlingCapacity7Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.SupplementaryData1 {
        + Envlp  : ISO20022.Sese034001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese034001.SupplementaryData1 *-- ISO20022.Sese034001.SupplementaryDataEnvelope1
    class ISO20022.Sese034001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese034001.TaxCapacityParty4Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.TaxCapacityParty4Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.TaxLiability1Code {
        AGEN = 
        PRIN = 
    }
    class ISO20022.Sese034001.TerminationDate6Choice {
        + Cd  : ISO20022.Sese034001.DateCode18Choice
        + Dt  : ISO20022.Sese034001.DateAndDateTime2Choice
    }
    ISO20022.Sese034001.TerminationDate6Choice *-- ISO20022.Sese034001.DateCode18Choice
    ISO20022.Sese034001.TerminationDate6Choice *-- ISO20022.Sese034001.DateAndDateTime2Choice
    class ISO20022.Sese034001.TradeDate8Choice {
        + DtCd  : ISO20022.Sese034001.TradeDateCode3Choice
        + Dt  : ISO20022.Sese034001.DateAndDateTime2Choice
    }
    ISO20022.Sese034001.TradeDate8Choice *-- ISO20022.Sese034001.TradeDateCode3Choice
    ISO20022.Sese034001.TradeDate8Choice *-- ISO20022.Sese034001.DateAndDateTime2Choice
    class ISO20022.Sese034001.TradeDateCode3Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.TradeDateCode3Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.TransactionIdentifications53 {
        + NonceId  : String
        + CmonId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Sese034001.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Sese034001.UnmatchedReason13Code {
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
    class ISO20022.Sese034001.UnmatchedReason17 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese034001.UnmatchedReason24Choice
    }
    ISO20022.Sese034001.UnmatchedReason17 *-- ISO20022.Sese034001.UnmatchedReason24Choice
    class ISO20022.Sese034001.UnmatchedReason24Choice {
        + Prtry  : ISO20022.Sese034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese034001.UnmatchedReason24Choice *-- ISO20022.Sese034001.GenericIdentification30
    class ISO20022.Sese034001.UnmatchedStatus18Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese034001.UnmatchedReason17~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese034001.UnmatchedStatus18Choice *-- ISO20022.Sese034001.UnmatchedReason17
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

## Value ISO20022.Sese034001.AcknowledgedAcceptedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.AcknowledgementReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.AcknowledgedAcceptedStatus22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.AcknowledgementReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.AcknowledgementReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.AcknowledgementReason13Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.AcknowledgementReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.AcknowledgementReason13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.AcknowledgementReason5Code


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

## Value ISO20022.Sese034001.AcknowledgementReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.AcknowledgementReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Sese034001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Sese034001.AlternatePartyIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Sese034001.IdentificationType42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Sese034001.AmountAndDirection21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Sese034001.AmountAndDirection51


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese034001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese034001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese034001.BeneficialOwnership4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese034001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Sese034001.BlockTrade1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BLCH|Int32||XmlEnum("""BLCH""")||
||BLPA|Int32||XmlEnum("""BLPA""")||

---

## Value ISO20022.Sese034001.BlockTrade4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.CancellationReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.CancellationReason23Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.CancellationReason23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.CancellationStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.CancellationReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese034001.CancelledStatusReason9Code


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

## Enum ISO20022.Sese034001.CashSettlementSystem2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETS|Int32||XmlEnum("""NETS""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Value ISO20022.Sese034001.CashSettlementSystem4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.CentralCounterPartyEligibility4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Enum ISO20022.Sese034001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Sese034001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Sese034001.DateCode18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.DateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Enum ISO20022.Sese034001.DateType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Sese034001.DateType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Sese034001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Value ISO20022.Sese034001.DeniedReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.DeniedReason17Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.DeniedReason17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.DeniedReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DFOR|Int32||XmlEnum("""DFOR""")||
||DCAL|Int32||XmlEnum("""DCAL""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese034001.DeniedStatus17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.DeniedReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Type ISO20022.Sese034001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesFincgStsAdvc|ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesFincgStsAdvc))|

---

## Enum ISO20022.Sese034001.FailingReason2Code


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

## Value ISO20022.Sese034001.FailingReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.FailingReason8Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.FailingReason8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.FailingStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.FailingReason8>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Sese034001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese034001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Sese034001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.IdentificationType42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.MarketClientSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MAKT|Int32||XmlEnum("""MAKT""")||
||CLNT|Int32||XmlEnum("""CLNT""")||

---

## Value ISO20022.Sese034001.MarketClientSide6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.MarketIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese034001.MarketIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese034001.MarketType8Choice||XmlElement()||
|+|Id|ISO20022.Sese034001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Enum ISO20022.Sese034001.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Value ISO20022.Sese034001.MarketType8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.MatchingStatus26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.ProprietaryStatusAndReason6||XmlElement()||
|+|Umtchd|ISO20022.Sese034001.UnmatchedStatus18Choice||XmlElement()||
|+|Mtchd|ISO20022.Sese034001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Umtchd),validElement(Mtchd),validChoice(Prtry,Umtchd,Mtchd))|

---

## Value ISO20022.Sese034001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Sese034001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Sese034001.NettingEligibility4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Enum ISO20022.Sese034001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Sese034001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese034001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Sese034001.OwnershipLegalRestrictions1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSTR|Int32||XmlEnum("""RSTR""")||
||NRST|Int32||XmlEnum("""NRST""")||
||A144|Int32||XmlEnum("""A144""")||

---

## Value ISO20022.Sese034001.PartyIdentification120Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Sese034001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Sese034001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese034001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese034001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese034001.PartyIdentification134Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese034001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Sese034001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese034001.PartyIdentification144


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034001.PartyIdentification127Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034001.PartyIdentification149


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034001.PartyIdentification134Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034001.PartyIdentification257Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese034001.NameAndAddress5||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8}"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(DgtlLdgrId,Ctry,NmAndAdr,AnyBIC))|

---

## Value ISO20022.Sese034001.PartyIdentification315


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese034001.PartyTextInformation1||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese034001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034001.PartyIdentification257Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(PrcgDt),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034001.PartyIdentificationAndAccount199


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese034001.PartyTextInformation1||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese034001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese034001.SecuritiesAccount22||XmlElement()||
|+|AltrnId|ISO20022.Sese034001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese034001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(PrcgDt),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese034001.PartyTextInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.PendingProcessingReason11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.PendingProcessingReason1Code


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

## Value ISO20022.Sese034001.PendingProcessingReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.PendingProcessingReason11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.PendingProcessingStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.PendingProcessingReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.PendingReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.PendingReason28Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.PendingReason18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.PendingReason31Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Sese034001.PendingReason1Code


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

## Value ISO20022.Sese034001.PendingReason28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.PendingReason31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese034001.PendingStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.PendingReason16>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.PendingStatus40Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.PendingReason18>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.PlaceOfTradeIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Sese034001.MarketIdentification84||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Value ISO20022.Sese034001.PostalAddress1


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

## Value ISO20022.Sese034001.ProcessingStatus83Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ModReqd|ISO20022.Sese034001.ProprietaryReason4||XmlElement()||
|+|CxlReqd|ISO20022.Sese034001.ProprietaryReason4||XmlElement()||
|+|Prtry|ISO20022.Sese034001.ProprietaryStatusAndReason6||XmlElement()||
|+|Canc|ISO20022.Sese034001.CancellationStatus16Choice||XmlElement()||
|+|Rpr|ISO20022.Sese034001.RepairStatus14Choice||XmlElement()||
|+|Rjctd|ISO20022.Sese034001.RejectionStatus36Choice||XmlElement()||
|+|PdgPrcg|ISO20022.Sese034001.PendingProcessingStatus12Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Sese034001.AcknowledgedAcceptedStatus21Choice||XmlElement()||
|+|PdgCxl|ISO20022.Sese034001.PendingStatus38Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ModReqd),validElement(CxlReqd),validElement(Prtry),validElement(Canc),validElement(Rpr),validElement(Rjctd),validElement(PdgPrcg),validElement(AckdAccptd),validElement(PdgCxl),validChoice(ModReqd,CxlReqd,Prtry,Canc,Rpr,Rjctd,PdgPrcg,AckdAccptd,PdgCxl))|

---

## Value ISO20022.Sese034001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Sese034001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Sese034001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Sese034001.Quantity51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Sese034001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Sese034001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Sese034001.Rate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Sgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.RateName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.RateOrName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|ISO20022.Sese034001.RateName1||XmlElement()||
|+|Rate|ISO20022.Sese034001.Rate2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateNm),validElement(Rate),validChoice(RateNm,Rate))|

---

## Enum ISO20022.Sese034001.RateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FIXE|Int32||XmlEnum("""FIXE""")||

---

## Value ISO20022.Sese034001.RateType35Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Sese034001.RejectionReason41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.RejectionReason60


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.RejectionReason41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Sese034001.RejectionReason70Code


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

## Value ISO20022.Sese034001.RejectionStatus36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.RejectionReason60>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese034001.RepairReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.RepairReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.RepairReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.RepairReason5Code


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

## Value ISO20022.Sese034001.RepairStatus14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.RepairReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese034001.RepoCallAcknowledgementReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADEA|Int32||XmlEnum("""ADEA""")||
||CALP|Int32||XmlEnum("""CALP""")||
||CALD|Int32||XmlEnum("""CALD""")||

---

## Value ISO20022.Sese034001.RepoCallRequestStatus7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.ProprietaryStatusAndReason6||XmlElement()||
|+|Dnd|ISO20022.Sese034001.DeniedStatus17Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Sese034001.AcknowledgedAcceptedStatus22Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Dnd),validElement(AckdAccptd),validChoice(Prtry,Dnd,AckdAccptd))|

---

## Value ISO20022.Sese034001.Restriction5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.SafeKeepingPlace5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|SfkpgPlcFrmt|ISO20022.Sese034001.SafekeepingPlaceFormat41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(SfkpgPlcFrmt))|

---

## Enum ISO20022.Sese034001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Sese034001.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Sese034001.SafekeepingPlaceFormat41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Sese034001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Sese034001.SafekeepingPlaceTypeAndText8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8}"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Sese034001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese034001.SafekeepingPlaceTypeAndText8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Sese034001.SecuritiesAccount22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Entity ISO20022.Sese034001.SecuritiesFinancingStatusAdviceV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese034001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57||XmlElement()||
|#|RepoCallReqSts|ISO20022.Sese034001.RepoCallRequestStatus7Choice||XmlElement()||
|#|SttlmSts|ISO20022.Sese034001.SettlementStatus18Choice||XmlElement()||
|#|IfrrdMtchgSts|ISO20022.Sese034001.MatchingStatus26Choice||XmlElement()||
|#|MtchgSts|ISO20022.Sese034001.MatchingStatus26Choice||XmlElement()||
|#|PrcgSts|ISO20022.Sese034001.ProcessingStatus83Choice||XmlElement()||
|#|TxId|ISO20022.Sese034001.TransactionIdentifications53||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(RepoCallReqSts),validElement(SttlmSts),validElement(IfrrdMtchgSts),validElement(MtchgSts),validElement(PrcgSts),validElement(TxId))|

---

## Value ISO20022.Sese034001.SecuritiesFinancingTransactionDetails57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmInstrPrcgAddtlDtls|String||XmlElement()||
|+|Invstr|ISO20022.Sese034001.PartyIdentification149||XmlElement()||
|+|RcvgSttlmPties|ISO20022.Sese034001.SettlementParties127||XmlElement()||
|+|DlvrgSttlmPties|ISO20022.Sese034001.SettlementParties127||XmlElement()||
|+|Sprd|ISO20022.Sese034001.Rate2||XmlElement()||
|+|PricgRate|ISO20022.Sese034001.RateOrName1Choice||XmlElement()||
|+|SctiesHrcut|ISO20022.Sese034001.Rate2||XmlElement()||
|+|StockLnMrgn|ISO20022.Sese034001.Rate2||XmlElement()||
|+|RpRate|ISO20022.Sese034001.Rate2||XmlElement()||
|+|VarblRateSpprt|ISO20022.Sese034001.RateName1||XmlElement()||
|+|RateTp|ISO20022.Sese034001.RateType35Choice||XmlElement()||
|+|SttlmParams|ISO20022.Sese034001.SettlementDetails170||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
|+|SctiesFincgTxTp|String||XmlElement()||
|+|RateChngDt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
|+|LateDlvryDt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
|+|XpctdValDt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
|+|XpctdSttlmDt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
|+|TradDt|ISO20022.Sese034001.TradeDate8Choice||XmlElement()||
|+|TermntnDt|ISO20022.Sese034001.TerminationDate6Choice||XmlElement()||
|+|OpngSttlmDt|ISO20022.Sese034001.SettlementDate19Choice||XmlElement()||
|+|TermntnTxAmt|ISO20022.Sese034001.AmountAndDirection21||XmlElement()||
|+|OpngSttlmAmt|ISO20022.Sese034001.AmountAndDirection51||XmlElement()||
|+|SttlmQty|ISO20022.Sese034001.Quantity51Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Sese034001.SecurityIdentification19||XmlElement()||
|+|PlcOfTrad|ISO20022.Sese034001.PlaceOfTradeIdentification1||XmlElement()||
|+|SfkpgPlc|ISO20022.Sese034001.SafeKeepingPlace5||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese034001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese034001.SecuritiesAccount19||XmlElement()||
|+|AcctOwnr|ISO20022.Sese034001.PartyIdentification144||XmlElement()||
|+|ClntTrptyCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|ClsgLegId|String||XmlElement()||
|+|SctiesFincgUnqTxIdr|String||XmlElement()||
|+|SctiesFincgTradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Invstr),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(Sprd),validElement(PricgRate),validElement(SctiesHrcut),validElement(StockLnMrgn),validElement(RpRate),validElement(VarblRateSpprt),validElement(RateTp),validElement(SttlmParams),validElement(RateChngDt),validElement(LateDlvryDt),validElement(XpctdValDt),validElement(XpctdSttlmDt),validElement(TradDt),validElement(TermntnDt),validElement(OpngSttlmDt),validElement(TermntnTxAmt),validElement(OpngSttlmAmt),validElement(SttlmQty),validElement(FinInstrmId),validElement(PlcOfTrad),validElement(SfkpgPlc),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""SctiesFincgUnqTxIdr""",SctiesFincgUnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""))|

---

## Enum ISO20022.Sese034001.SecuritiesFinancingTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SBBK|Int32||XmlEnum("""SBBK""")||
||BSBK|Int32||XmlEnum("""BSBK""")||
||SECL|Int32||XmlEnum("""SECL""")||
||SECB|Int32||XmlEnum("""SECB""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||REPU|Int32||XmlEnum("""REPU""")||

---

## Value ISO20022.Sese034001.SecuritiesRTGS4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese034001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Sese034001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Sese034001.SettlementDate19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese034001.SettlementDateCode8Choice||XmlElement()||
|+|Dt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese034001.SettlementDateCode8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.SettlementDetails170


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElgblForColl|String||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|CCPElgblty|ISO20022.Sese034001.CentralCounterPartyEligibility4Choice||XmlElement()||
|+|NetgElgblty|ISO20022.Sese034001.NettingEligibility4Choice||XmlElement()||
|+|SttlmSysMtd|ISO20022.Sese034001.SettlementSystemMethod4Choice||XmlElement()||
|+|LglRstrctns|ISO20022.Sese034001.Restriction5Choice||XmlElement()||
|+|BlckTrad|ISO20022.Sese034001.BlockTrade4Choice||XmlElement()||
|+|MktClntSd|ISO20022.Sese034001.MarketClientSide6Choice||XmlElement()||
|+|TaxCpcty|ISO20022.Sese034001.TaxCapacityParty4Choice||XmlElement()||
|+|CshClrSys|ISO20022.Sese034001.CashSettlementSystem4Choice||XmlElement()||
|+|BnfclOwnrsh|ISO20022.Sese034001.BeneficialOwnership4Choice||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese034001.SecuritiesRTGS4Choice||XmlElement()||
|+|StmpDtyTaxBsis|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|SttlgCpcty|ISO20022.Sese034001.SettlingCapacity7Choice||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Sese034001.SettlementTransactionCondition18Choice>||XmlElement()||
|+|HldInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CCPElgblty),validElement(NetgElgblty),validElement(SttlmSysMtd),validElement(LglRstrctns),validElement(BlckTrad),validElement(MktClntSd),validElement(TaxCpcty),validElement(CshClrSys),validElement(BnfclOwnrsh),validElement(SctiesRTGS),validElement(StmpDtyTaxBsis),validElement(SttlgCpcty),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond))|

---

## Value ISO20022.Sese034001.SettlementParties127


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Sese034001.PartyIdentificationAndAccount199||XmlElement()||
|+|Pty4|ISO20022.Sese034001.PartyIdentificationAndAccount199||XmlElement()||
|+|Pty3|ISO20022.Sese034001.PartyIdentificationAndAccount199||XmlElement()||
|+|Pty2|ISO20022.Sese034001.PartyIdentificationAndAccount199||XmlElement()||
|+|Pty1|ISO20022.Sese034001.PartyIdentificationAndAccount199||XmlElement()||
|+|Dpstry|ISO20022.Sese034001.PartyIdentification315||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Value ISO20022.Sese034001.SettlementStatus18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.ProprietaryStatusAndReason6||XmlElement()||
|+|Flng|ISO20022.Sese034001.FailingStatus10Choice||XmlElement()||
|+|Pdg|ISO20022.Sese034001.PendingStatus40Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Enum ISO20022.Sese034001.SettlementSystemMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YSET|Int32||XmlEnum("""YSET""")||
||NSET|Int32||XmlEnum("""NSET""")||

---

## Value ISO20022.Sese034001.SettlementSystemMethod4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.SettlementTransactionCondition18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Enum ISO20022.Sese034001.SettlementTransactionCondition6Code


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

## Enum ISO20022.Sese034001.SettlingCapacity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RISP|Int32||XmlEnum("""RISP""")||
||SPRI|Int32||XmlEnum("""SPRI""")||
||CUST|Int32||XmlEnum("""CUST""")||
||SAGE|Int32||XmlEnum("""SAGE""")||

---

## Value ISO20022.Sese034001.SettlingCapacity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese034001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese034001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese034001.TaxCapacityParty4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese034001.TaxLiability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGEN|Int32||XmlEnum("""AGEN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Value ISO20022.Sese034001.TerminationDate6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Sese034001.DateCode18Choice||XmlElement()||
|+|Dt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Sese034001.TradeDate8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese034001.TradeDateCode3Choice||XmlElement()||
|+|Dt|ISO20022.Sese034001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese034001.TradeDateCode3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.TransactionIdentifications53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NonceId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Sese034001.TypeOfIdentification1Code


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

## Enum ISO20022.Sese034001.UnmatchedReason13Code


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

## Value ISO20022.Sese034001.UnmatchedReason17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese034001.UnmatchedReason24Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese034001.UnmatchedReason24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese034001.UnmatchedStatus18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese034001.UnmatchedReason17>||XmlElement()||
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

