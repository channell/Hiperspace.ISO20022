# auth.036.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth036001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityDairy1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityForestry1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityGrain1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityLiveStock1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityOilSeed1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityOliveOil1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommodityPotato1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommoditySeafood1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AgriculturalCommoditySoft1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AmountAndDirection61 {
        + Sgn  : String
        + Amt  : ISO20022.Auth036001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Auth036001.AmountAndDirection61 *-- ISO20022.Auth036001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Auth036001.AssetClass2 {
        + FX  : ISO20022.Auth036001.DerivativeForeignExchange3
        + Intrst  : ISO20022.Auth036001.DerivativeInterest3
        + Cmmdty  : ISO20022.Auth036001.DerivativeCommodity2
    }
    ISO20022.Auth036001.AssetClass2 *-- ISO20022.Auth036001.DerivativeForeignExchange3
    ISO20022.Auth036001.AssetClass2 *-- ISO20022.Auth036001.DerivativeInterest3
    ISO20022.Auth036001.AssetClass2 *-- ISO20022.Auth036001.DerivativeCommodity2
    class ISO20022.Auth036001.AssetClassCommodity3Choice {
        + Othr  : ISO20022.Auth036001.AssetClassCommodityOther1
        + OffclEcnmcSttstcs  : ISO20022.Auth036001.AssetClassCommodityOfficialEconomicStatistics1
        + MultiCmmdtyExtc  : ISO20022.Auth036001.AssetClassCommodityMultiCommodityExotic1
        + Infltn  : ISO20022.Auth036001.AssetClassCommodityInflation1
        + Plprpln  : ISO20022.Auth036001.AssetClassCommodityPolypropylene1Choice
        + Ppr  : ISO20022.Auth036001.AssetClassCommodityPaper1Choice
        + OthrC10  : ISO20022.Auth036001.AssetClassCommodityOtherC102Choice
        + Metl  : ISO20022.Auth036001.AssetClassCommodityMetal1Choice
        + IndstrlPdct  : ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice
        + Frght  : ISO20022.Auth036001.AssetClassCommodityFreight1Choice
        + Frtlzr  : ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice
        + Envttl  : ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice
        + Nrgy  : ISO20022.Auth036001.AssetClassCommodityEnergy1Choice
        + Agrcltrl  : ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice
    }
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityOther1
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityOfficialEconomicStatistics1
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityMultiCommodityExotic1
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityInflation1
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityPolypropylene1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityPaper1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityOtherC102Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityMetal1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityFreight1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityEnergy1Choice
    ISO20022.Auth036001.AssetClassCommodity3Choice *-- ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice
    class ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice {
        + Grn  : ISO20022.Auth036001.AgriculturalCommodityGrain1
        + LiveStock  : ISO20022.Auth036001.AgriculturalCommodityLiveStock1
        + Sfd  : ISO20022.Auth036001.AgriculturalCommoditySeafood1
        + Frstry  : ISO20022.Auth036001.AgriculturalCommodityForestry1
        + Dairy  : ISO20022.Auth036001.AgriculturalCommodityDairy1
        + OlvOil  : ISO20022.Auth036001.AgriculturalCommodityOliveOil1
        + Ptt  : ISO20022.Auth036001.AgriculturalCommodityPotato1
        + Soft  : ISO20022.Auth036001.AgriculturalCommoditySoft1
        + GrnOilSeed  : ISO20022.Auth036001.AgriculturalCommodityOilSeed1
    }
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityGrain1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityLiveStock1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommoditySeafood1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityForestry1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityDairy1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityOliveOil1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityPotato1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommoditySoft1
    ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice *-- ISO20022.Auth036001.AgriculturalCommodityOilSeed1
    class ISO20022.Auth036001.AssetClassCommodityEnergy1Choice {
        + Dstllts  : ISO20022.Auth036001.EnergyCommodityDistillates1
        + LghtEnd  : ISO20022.Auth036001.EnergyCommodityLightEnd1
        + RnwblNrgy  : ISO20022.Auth036001.EnergyCommodityRenewableEnergy1
        + IntrNrgy  : ISO20022.Auth036001.EnergyCommodityInterEnergy1
        + Coal  : ISO20022.Auth036001.EnergyCommodityCoal1
        + Oil  : ISO20022.Auth036001.EnergyCommodityOil1
        + NtrlGas  : ISO20022.Auth036001.EnergyCommodityNaturalGas1
        + Elctrcty  : ISO20022.Auth036001.EnergyCommodityElectricity1
    }
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityDistillates1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityLightEnd1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityRenewableEnergy1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityInterEnergy1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityCoal1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityOil1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityNaturalGas1
    ISO20022.Auth036001.AssetClassCommodityEnergy1Choice *-- ISO20022.Auth036001.EnergyCommodityElectricity1
    class ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice {
        + CrbnRltd  : ISO20022.Auth036001.EnvironmentalCommodityCarbonRelated1
        + Wthr  : ISO20022.Auth036001.EnvironmentalCommodityWeather1
        + Emssns  : ISO20022.Auth036001.EnvironmentalCommodityEmission1
    }
    ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice *-- ISO20022.Auth036001.EnvironmentalCommodityCarbonRelated1
    ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice *-- ISO20022.Auth036001.EnvironmentalCommodityWeather1
    ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice *-- ISO20022.Auth036001.EnvironmentalCommodityEmission1
    class ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice {
        + UreaAndAmmnmNtrt  : ISO20022.Auth036001.FertilizerCommodityUreaAndAmmoniumNitrate1
        + Urea  : ISO20022.Auth036001.FertilizerCommodityUrea1
        + Slphr  : ISO20022.Auth036001.FertilizerCommoditySulphur1
        + Ptsh  : ISO20022.Auth036001.FertilizerCommodityPotash1
        + DmmnmPhspht  : ISO20022.Auth036001.FertilizerCommodityDiammoniumPhosphate1
        + Ammn  : ISO20022.Auth036001.FertilizerCommodityAmmonia1
    }
    ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice *-- ISO20022.Auth036001.FertilizerCommodityUreaAndAmmoniumNitrate1
    ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice *-- ISO20022.Auth036001.FertilizerCommodityUrea1
    ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice *-- ISO20022.Auth036001.FertilizerCommoditySulphur1
    ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice *-- ISO20022.Auth036001.FertilizerCommodityPotash1
    ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice *-- ISO20022.Auth036001.FertilizerCommodityDiammoniumPhosphate1
    ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice *-- ISO20022.Auth036001.FertilizerCommodityAmmonia1
    class ISO20022.Auth036001.AssetClassCommodityFreight1Choice {
        + CntnrShip  : ISO20022.Auth036001.FreightCommodityContainerShip1
        + Wet  : ISO20022.Auth036001.FreightCommodityWet1
        + Dry  : ISO20022.Auth036001.FreightCommodityDry1
    }
    ISO20022.Auth036001.AssetClassCommodityFreight1Choice *-- ISO20022.Auth036001.FreightCommodityContainerShip1
    ISO20022.Auth036001.AssetClassCommodityFreight1Choice *-- ISO20022.Auth036001.FreightCommodityWet1
    ISO20022.Auth036001.AssetClassCommodityFreight1Choice *-- ISO20022.Auth036001.FreightCommodityDry1
    class ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice {
        + Manfctg  : ISO20022.Auth036001.IndustrialProductCommodityManufacturing1
        + Cnstrctn  : ISO20022.Auth036001.IndustrialProductCommodityConstruction1
    }
    ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice *-- ISO20022.Auth036001.IndustrialProductCommodityManufacturing1
    ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice *-- ISO20022.Auth036001.IndustrialProductCommodityConstruction1
    class ISO20022.Auth036001.AssetClassCommodityInflation1 {
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AssetClassCommodityMetal1Choice {
        + Prcs  : ISO20022.Auth036001.MetalCommodityPrecious1
        + NonPrcs  : ISO20022.Auth036001.MetalCommodityNonPrecious1
    }
    ISO20022.Auth036001.AssetClassCommodityMetal1Choice *-- ISO20022.Auth036001.MetalCommodityPrecious1
    ISO20022.Auth036001.AssetClassCommodityMetal1Choice *-- ISO20022.Auth036001.MetalCommodityNonPrecious1
    class ISO20022.Auth036001.AssetClassCommodityMultiCommodityExotic1 {
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AssetClassCommodityOfficialEconomicStatistics1 {
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AssetClassCommodityOther1 {
        + BasePdct  : String
    }
    class ISO20022.Auth036001.AssetClassCommodityOtherC102Choice {
        + NonDlvrbl  : ISO20022.Auth036001.OtherC10CommodityNonDeliverable2
        + Dlvrbl  : ISO20022.Auth036001.OtherC10CommodityDeliverable2
    }
    ISO20022.Auth036001.AssetClassCommodityOtherC102Choice *-- ISO20022.Auth036001.OtherC10CommodityNonDeliverable2
    ISO20022.Auth036001.AssetClassCommodityOtherC102Choice *-- ISO20022.Auth036001.OtherC10CommodityDeliverable2
    class ISO20022.Auth036001.AssetClassCommodityPaper1Choice {
        + RcvrdPpr  : ISO20022.Auth036001.PaperCommodityRecoveredPaper1
        + Pulp  : ISO20022.Auth036001.PaperCommodityPulp1
        + Nwsprnt  : ISO20022.Auth036001.PaperCommodityNewsprint1
        + CntnrBrd  : ISO20022.Auth036001.PaperCommodityContainerBoard1
    }
    ISO20022.Auth036001.AssetClassCommodityPaper1Choice *-- ISO20022.Auth036001.PaperCommodityRecoveredPaper1
    ISO20022.Auth036001.AssetClassCommodityPaper1Choice *-- ISO20022.Auth036001.PaperCommodityPulp1
    ISO20022.Auth036001.AssetClassCommodityPaper1Choice *-- ISO20022.Auth036001.PaperCommodityNewsprint1
    ISO20022.Auth036001.AssetClassCommodityPaper1Choice *-- ISO20022.Auth036001.PaperCommodityContainerBoard1
    class ISO20022.Auth036001.AssetClassCommodityPolypropylene1Choice {
        + Plstc  : ISO20022.Auth036001.PolypropyleneCommodityPlastic1
    }
    ISO20022.Auth036001.AssetClassCommodityPolypropylene1Choice *-- ISO20022.Auth036001.PolypropyleneCommodityPlastic1
    class ISO20022.Auth036001.AssetClassDetailedSubProductType10Code {
        LEAD = 
        OTHR = 
        ZINC = 
        TINN = 
        STEL = 
        NICK = 
        NASC = 
        MOLY = 
        IRON = 
        COPR = 
        CBLT = 
        ALUA = 
        ALUM = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType11Code {
        SLVR = 
        PTNM = 
        PLDM = 
        OTHR = 
        GOLD = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType12Code {
        TNKR = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType14Code {
        DBCR = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType15Code {
        MWHT = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType1Code {
        RICE = 
        CORN = 
        OTHR = 
        RPSD = 
        SOYB = 
        FWHT = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType2Code {
        OTHR = 
        WHSG = 
        BRWN = 
        CCOA = 
        ROBU = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType4Code {
        LAMP = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType5Code {
        OTHR = 
        OFFP = 
        PKLD = 
        FITR = 
        BSLD = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType6Code {
        NBPG = 
        TTFG = 
        NCGG = 
        LNGG = 
        GASP = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType7Code {
        URAL = 
        WTIO = 
        TAPI = 
        NGLO = 
        NAPH = 
        MARS = 
        LLSO = 
        KERO = 
        JTFL = 
        HEAT = 
        GSLN = 
        GOIL = 
        FOIL = 
        FUEL = 
        ETHA = 
        ESPO = 
        DUBA = 
        DSEL = 
        COND = 
        CNDA = 
        BRNX = 
        BRNT = 
        BDSL = 
        BAKK = 
    }
    class ISO20022.Auth036001.AssetClassDetailedSubProductType8Code {
        OTHR = 
        EUAA = 
        EUAE = 
        ERUE = 
        CERE = 
    }
    class ISO20022.Auth036001.AssetClassProductType11Code {
        OTHC = 
    }
    class ISO20022.Auth036001.AssetClassProductType12Code {
        INFL = 
    }
    class ISO20022.Auth036001.AssetClassProductType13Code {
        MCEX = 
    }
    class ISO20022.Auth036001.AssetClassProductType14Code {
        OEST = 
    }
    class ISO20022.Auth036001.AssetClassProductType15Code {
        OTHR = 
    }
    class ISO20022.Auth036001.AssetClassProductType1Code {
        AGRI = 
    }
    class ISO20022.Auth036001.AssetClassProductType2Code {
        NRGY = 
    }
    class ISO20022.Auth036001.AssetClassProductType3Code {
        ENVR = 
    }
    class ISO20022.Auth036001.AssetClassProductType4Code {
        FRGT = 
    }
    class ISO20022.Auth036001.AssetClassProductType5Code {
        FRTL = 
    }
    class ISO20022.Auth036001.AssetClassProductType6Code {
        INDP = 
    }
    class ISO20022.Auth036001.AssetClassProductType7Code {
        METL = 
    }
    class ISO20022.Auth036001.AssetClassProductType8Code {
        PAPR = 
    }
    class ISO20022.Auth036001.AssetClassProductType9Code {
        POLY = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType10Code {
        EMIS = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType15Code {
        NPRM = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType16Code {
        PRME = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType18Code {
        PLST = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType1Code {
        GROS = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType20Code {
        DIRY = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType21Code {
        FRST = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType22Code {
        LSTK = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType23Code {
        SEAF = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType24Code {
        COAL = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType25Code {
        DIST = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType26Code {
        INRG = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType27Code {
        LGHT = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType28Code {
        RNNG = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType29Code {
        CRBR = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType2Code {
        SOFT = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType30Code {
        WTHR = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType31Code {
        DRYF = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType32Code {
        WETF = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType33Code {
        CSTR = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType34Code {
        MFTG = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType35Code {
        CBRD = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType36Code {
        NSPT = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType37Code {
        PULP = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType38Code {
        RCVP = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType39Code {
        AMMO = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType3Code {
        OOLI = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType40Code {
        DAPH = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType41Code {
        PTSH = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType42Code {
        SLPH = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType43Code {
        UREA = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType44Code {
        UAAN = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType45Code {
        POTA = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType46Code {
        CSHP = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType47Code {
        DLVR = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType48Code {
        NDLV = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType5Code {
        GRIN = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType6Code {
        ELEC = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType7Code {
        NGAS = 
    }
    class ISO20022.Auth036001.AssetClassSubProductType8Code {
        OILP = 
    }
    class ISO20022.Auth036001.AssetClassTransactionType1Code {
        OTHR = 
        TAPO = 
        SWAP = 
        ORIT = 
        OTCT = 
        OPTN = 
        MINI = 
        FUTR = 
        DIFF = 
        CRCK = 
    }
    class ISO20022.Auth036001.AssetFXSubProductType1Code {
        FXMJ = 
        FXEM = 
        FXCR = 
    }
    class ISO20022.Auth036001.AssetPriceType1Code {
        PLAT = 
        OTHR = 
        IHSM = 
        GBCL = 
        EXOF = 
        BLTC = 
        ARGM = 
    }
    class ISO20022.Auth036001.BenchmarkCurveName2Code {
        BBSW = 
        BUBO = 
        CDOR = 
        CIBO = 
        EONA = 
        EONS = 
        EURI = 
        EUUS = 
        EUCH = 
        FUSW = 
        GCFR = 
        ISDA = 
        JIBA = 
        LIBI = 
        LIBO = 
        MOSP = 
        MAAA = 
        NIBO = 
        PFAN = 
        PRBO = 
        STBO = 
        SWAP = 
        TLBO = 
        TIBO = 
        TREA = 
        WIBO = 
    }
    class ISO20022.Auth036001.BenchmarkCurveName5Choice {
        + Nm  : String
        + Indx  : String
    }
    class ISO20022.Auth036001.BenchmarkCurveName6Choice {
        + Nm  : String
        + Indx  : String
        + ISIN  : String
    }
    class ISO20022.Auth036001.DebtInstrument2 {
        + DebtSnrty  : String
        + IntrstRate  : ISO20022.Auth036001.InterestRate6Choice
        + NmnlValPerUnit  : ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount
        + MtrtyDt  : DateTime
        + TtlIssdNmnlAmt  : ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Auth036001.DebtInstrument2 *-- ISO20022.Auth036001.InterestRate6Choice
    ISO20022.Auth036001.DebtInstrument2 *-- ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Auth036001.DebtInstrument2 *-- ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Auth036001.DebtInstrumentSeniorityType1Code {
        JUND = 
        MZZD = 
        SNDB = 
        SBOD = 
    }
    class ISO20022.Auth036001.DerivativeCommodity2 {
        + FnlPricTp  : String
        + TxTp  : String
        + Pdct  : ISO20022.Auth036001.AssetClassCommodity3Choice
    }
    ISO20022.Auth036001.DerivativeCommodity2 *-- ISO20022.Auth036001.AssetClassCommodity3Choice
    class ISO20022.Auth036001.DerivativeForeignExchange3 {
        + OthrNtnlCcy  : String
        + FxTp  : String
    }
    class ISO20022.Auth036001.DerivativeInstrument5 {
        + AsstClssSpcfcAttrbts  : ISO20022.Auth036001.AssetClass2
        + DlvryTp  : String
        + OptnExrcStyle  : String
        + StrkPric  : ISO20022.Auth036001.SecuritiesTransactionPrice4Choice
        + OptnTp  : String
        + UndrlygInstrm  : ISO20022.Auth036001.FinancialInstrumentIdentification5Choice
        + PricMltplr  : Decimal
        + XpryDt  : DateTime
    }
    ISO20022.Auth036001.DerivativeInstrument5 *-- ISO20022.Auth036001.AssetClass2
    ISO20022.Auth036001.DerivativeInstrument5 *-- ISO20022.Auth036001.SecuritiesTransactionPrice4Choice
    ISO20022.Auth036001.DerivativeInstrument5 *-- ISO20022.Auth036001.FinancialInstrumentIdentification5Choice
    class ISO20022.Auth036001.DerivativeInterest3 {
        + OthrLegIntrstRate  : ISO20022.Auth036001.InterestRate8Choice
        + OthrNtnlCcy  : String
        + FrstLegIntrstRate  : ISO20022.Auth036001.InterestRate8Choice
        + IntrstRate  : ISO20022.Auth036001.FloatingInterestRate8
    }
    ISO20022.Auth036001.DerivativeInterest3 *-- ISO20022.Auth036001.InterestRate8Choice
    ISO20022.Auth036001.DerivativeInterest3 *-- ISO20022.Auth036001.InterestRate8Choice
    ISO20022.Auth036001.DerivativeInterest3 *-- ISO20022.Auth036001.FloatingInterestRate8
    class ISO20022.Auth036001.EnergyCommodityCoal1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityDistillates1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityElectricity1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityInterEnergy1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityLightEnd1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityNaturalGas1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityOil1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnergyCommodityRenewableEnergy1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnvironmentalCommodityCarbonRelated1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnvironmentalCommodityEmission1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.EnvironmentalCommodityWeather1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FertilizerCommodityAmmonia1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FertilizerCommodityDiammoniumPhosphate1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FertilizerCommodityPotash1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FertilizerCommoditySulphur1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FertilizerCommodityUrea1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FertilizerCommodityUreaAndAmmoniumNitrate1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FinancialInstrument48Choice {
        + Indx  : ISO20022.Auth036001.FinancialInstrument58
        + LEI  : String
        + ISIN  : String
    }
    ISO20022.Auth036001.FinancialInstrument48Choice *-- ISO20022.Auth036001.FinancialInstrument58
    class ISO20022.Auth036001.FinancialInstrument53 {
        + LEI  : global::System.Collections.Generic.List~String~
        + ISIN  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Auth036001.FinancialInstrument58 {
        + Nm  : ISO20022.Auth036001.FloatingInterestRate8
        + ISIN  : String
    }
    ISO20022.Auth036001.FinancialInstrument58 *-- ISO20022.Auth036001.FloatingInterestRate8
    class ISO20022.Auth036001.FinancialInstrumentIdentification5Choice {
        + Bskt  : ISO20022.Auth036001.FinancialInstrument53
        + Sngl  : ISO20022.Auth036001.FinancialInstrument48Choice
    }
    ISO20022.Auth036001.FinancialInstrumentIdentification5Choice *-- ISO20022.Auth036001.FinancialInstrument53
    ISO20022.Auth036001.FinancialInstrumentIdentification5Choice *-- ISO20022.Auth036001.FinancialInstrument48Choice
    class ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth036001.SupplementaryData1~
        # FinInstrm  : global::System.Collections.Generic.List~ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice~
        # RptHdr  : ISO20022.Auth036001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 *-- ISO20022.Auth036001.SupplementaryData1
    ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 *-- ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice
    ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03 *-- ISO20022.Auth036001.SecuritiesMarketReportHeader1
    class ISO20022.Auth036001.FloatingInterestRate6 {
        + BsisPtSprd  : Decimal
        + Term  : ISO20022.Auth036001.InterestRateContractTerm2
        + RefRate  : ISO20022.Auth036001.BenchmarkCurveName6Choice
    }
    ISO20022.Auth036001.FloatingInterestRate6 *-- ISO20022.Auth036001.InterestRateContractTerm2
    ISO20022.Auth036001.FloatingInterestRate6 *-- ISO20022.Auth036001.BenchmarkCurveName6Choice
    class ISO20022.Auth036001.FloatingInterestRate8 {
        + Term  : ISO20022.Auth036001.InterestRateContractTerm2
        + RefRate  : ISO20022.Auth036001.BenchmarkCurveName5Choice
    }
    ISO20022.Auth036001.FloatingInterestRate8 *-- ISO20022.Auth036001.InterestRateContractTerm2
    ISO20022.Auth036001.FloatingInterestRate8 *-- ISO20022.Auth036001.BenchmarkCurveName5Choice
    class ISO20022.Auth036001.FreightCommodityContainerShip1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FreightCommodityDry1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.FreightCommodityWet1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.IndustrialProductCommodityConstruction1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.IndustrialProductCommodityManufacturing1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.InterestRate6Choice {
        + Fltg  : ISO20022.Auth036001.FloatingInterestRate6
        + Fxd  : Decimal
    }
    ISO20022.Auth036001.InterestRate6Choice *-- ISO20022.Auth036001.FloatingInterestRate6
    class ISO20022.Auth036001.InterestRate8Choice {
        + Fltg  : ISO20022.Auth036001.FloatingInterestRate8
        + Fxd  : Decimal
    }
    ISO20022.Auth036001.InterestRate8Choice *-- ISO20022.Auth036001.FloatingInterestRate8
    class ISO20022.Auth036001.InterestRateContractTerm2 {
        + Val  : Decimal
        + Unit  : String
    }
    class ISO20022.Auth036001.MetalCommodityNonPrecious1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.MetalCommodityPrecious1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.OptionStyle7Code {
        OTHR = 
        EURO = 
        BERM = 
        ASIA = 
        AMER = 
    }
    class ISO20022.Auth036001.OptionType2Code {
        OTHR = 
        PUTO = 
        CALL = 
    }
    class ISO20022.Auth036001.OtherC10CommodityDeliverable2 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.OtherC10CommodityNonDeliverable2 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.PaperCommodityContainerBoard1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.PaperCommodityNewsprint1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.PaperCommodityPulp1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.PaperCommodityRecoveredPaper1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth036001.Period4Choice {
        + FrDtToDt  : ISO20022.Auth036001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Auth036001.Period4Choice *-- ISO20022.Auth036001.Period2
    class ISO20022.Auth036001.PhysicalTransferType4Code {
        CASH = 
        OPTL = 
        PHYS = 
    }
    class ISO20022.Auth036001.PolypropyleneCommodityPlastic1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth036001.PriceStatus1Code {
        NOAP = 
        PNDG = 
    }
    class ISO20022.Auth036001.RateBasis1Code {
        YEAR = 
        WEEK = 
        MNTH = 
        DAYS = 
    }
    class ISO20022.Auth036001.RecordTechnicalData4 {
        + RlvntTradgVn  : String
        + NvrPblshd  : String
        + PblctnPrd  : ISO20022.Auth036001.Period4Choice
        + RlvntCmptntAuthrty  : String
        + SubmissnDtTm  : DateTime
        + LastUpd  : DateTime
        + IncnsstncyInd  : String
    }
    ISO20022.Auth036001.RecordTechnicalData4 *-- ISO20022.Auth036001.Period4Choice
    class ISO20022.Auth036001.SecuritiesMarketReportHeader1 {
        + SubmissnDtTm  : DateTime
        + RptgPrd  : ISO20022.Auth036001.Period4Choice
        + RptgNtty  : ISO20022.Auth036001.TradingVenueIdentification1Choice
    }
    ISO20022.Auth036001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth036001.Period4Choice
    ISO20022.Auth036001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth036001.TradingVenueIdentification1Choice
    class ISO20022.Auth036001.SecuritiesReferenceDataReport6 {
        + TechAttrbts  : ISO20022.Auth036001.RecordTechnicalData4
        + DerivInstrmAttrbts  : ISO20022.Auth036001.DerivativeInstrument5
        + DebtInstrmAttrbts  : ISO20022.Auth036001.DebtInstrument2
        + TradgVnRltdAttrbts  : global::System.Collections.Generic.List~ISO20022.Auth036001.TradingVenueAttributes1~
        + Issr  : String
        + FinInstrmGnlAttrbts  : ISO20022.Auth036001.SecurityInstrumentDescription9
        + TechRcrdId  : String
    }
    ISO20022.Auth036001.SecuritiesReferenceDataReport6 *-- ISO20022.Auth036001.RecordTechnicalData4
    ISO20022.Auth036001.SecuritiesReferenceDataReport6 *-- ISO20022.Auth036001.DerivativeInstrument5
    ISO20022.Auth036001.SecuritiesReferenceDataReport6 *-- ISO20022.Auth036001.DebtInstrument2
    ISO20022.Auth036001.SecuritiesReferenceDataReport6 *-- ISO20022.Auth036001.TradingVenueAttributes1
    ISO20022.Auth036001.SecuritiesReferenceDataReport6 *-- ISO20022.Auth036001.SecurityInstrumentDescription9
    class ISO20022.Auth036001.SecuritiesReferenceDataReport7 {
        + TechAttrbts  : ISO20022.Auth036001.RecordTechnicalData4
        + DerivInstrmAttrbts  : ISO20022.Auth036001.DerivativeInstrument5
        + DebtInstrmAttrbts  : ISO20022.Auth036001.DebtInstrument2
        + TradgVnRltdAttrbts  : global::System.Collections.Generic.List~ISO20022.Auth036001.TradingVenueAttributes2~
        + Issr  : String
        + FinInstrmGnlAttrbts  : ISO20022.Auth036001.SecurityInstrumentDescription17
        + TechRcrdId  : String
    }
    ISO20022.Auth036001.SecuritiesReferenceDataReport7 *-- ISO20022.Auth036001.RecordTechnicalData4
    ISO20022.Auth036001.SecuritiesReferenceDataReport7 *-- ISO20022.Auth036001.DerivativeInstrument5
    ISO20022.Auth036001.SecuritiesReferenceDataReport7 *-- ISO20022.Auth036001.DebtInstrument2
    ISO20022.Auth036001.SecuritiesReferenceDataReport7 *-- ISO20022.Auth036001.TradingVenueAttributes2
    ISO20022.Auth036001.SecuritiesReferenceDataReport7 *-- ISO20022.Auth036001.SecurityInstrumentDescription17
    class ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice {
        + CancRcrd  : ISO20022.Auth036001.SecuritiesReferenceDataReport7
        + TermntdRcrd  : ISO20022.Auth036001.SecuritiesReferenceDataReport6
        + NewRcrd  : ISO20022.Auth036001.SecuritiesReferenceDataReport6
        + ModfdRcrd  : ISO20022.Auth036001.SecuritiesReferenceDataReport6
    }
    ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice *-- ISO20022.Auth036001.SecuritiesReferenceDataReport7
    ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice *-- ISO20022.Auth036001.SecuritiesReferenceDataReport6
    ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice *-- ISO20022.Auth036001.SecuritiesReferenceDataReport6
    ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice *-- ISO20022.Auth036001.SecuritiesReferenceDataReport6
    class ISO20022.Auth036001.SecuritiesTransactionPrice1 {
        + Ccy  : String
        + Pdg  : String
    }
    class ISO20022.Auth036001.SecuritiesTransactionPrice2Choice {
        + BsisPts  : Decimal
        + Yld  : Decimal
        + Pctg  : Decimal
        + MntryVal  : ISO20022.Auth036001.AmountAndDirection61
    }
    ISO20022.Auth036001.SecuritiesTransactionPrice2Choice *-- ISO20022.Auth036001.AmountAndDirection61
    class ISO20022.Auth036001.SecuritiesTransactionPrice4Choice {
        + NoPric  : ISO20022.Auth036001.SecuritiesTransactionPrice1
        + Pric  : ISO20022.Auth036001.SecuritiesTransactionPrice2Choice
    }
    ISO20022.Auth036001.SecuritiesTransactionPrice4Choice *-- ISO20022.Auth036001.SecuritiesTransactionPrice1
    ISO20022.Auth036001.SecuritiesTransactionPrice4Choice *-- ISO20022.Auth036001.SecuritiesTransactionPrice2Choice
    class ISO20022.Auth036001.SecurityInstrumentDescription17 {
        + CmmdtyDerivInd  : String
        + NtnlCcy  : String
        + ClssfctnTp  : String
        + ShrtNm  : String
        + FullNm  : String
        + Id  : String
    }
    class ISO20022.Auth036001.SecurityInstrumentDescription9 {
        + CmmdtyDerivInd  : String
        + NtnlCcy  : String
        + ClssfctnTp  : String
        + ShrtNm  : String
        + FullNm  : String
        + Id  : String
    }
    class ISO20022.Auth036001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth036001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth036001.SupplementaryData1 *-- ISO20022.Auth036001.SupplementaryDataEnvelope1
    class ISO20022.Auth036001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth036001.TradingVenue2Code {
        CTPS = 
        APPA = 
    }
    class ISO20022.Auth036001.TradingVenueAttributes1 {
        + TermntnDt  : DateTime
        + FrstTradDt  : DateTime
        + ReqForAdmssnDt  : DateTime
        + AdmssnApprvlDtByIssr  : DateTime
        + IssrReq  : String
        + Id  : String
    }
    class ISO20022.Auth036001.TradingVenueAttributes2 {
        + TermntnDt  : DateTime
        + FrstTradDt  : DateTime
        + ReqForAdmssnDt  : DateTime
        + AdmssnApprvlDtByIssr  : DateTime
        + IssrReq  : String
        + Id  : String
    }
    class ISO20022.Auth036001.TradingVenueIdentification1Choice {
        + Othr  : ISO20022.Auth036001.TradingVenueIdentification2
        + NtlCmptntAuthrty  : String
        + MktIdCd  : String
    }
    ISO20022.Auth036001.TradingVenueIdentification1Choice *-- ISO20022.Auth036001.TradingVenueIdentification2
    class ISO20022.Auth036001.TradingVenueIdentification2 {
        + Tp  : String
        + Id  : String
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

## Value ISO20022.Auth036001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth036001.AgriculturalCommodityDairy1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommodityForestry1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommodityGrain1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommodityLiveStock1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommodityOilSeed1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommodityOliveOil1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommodityPotato1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommoditySeafood1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AgriculturalCommoditySoft1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AmountAndDirection61


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Auth036001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Auth036001.AssetClass2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FX|ISO20022.Auth036001.DerivativeForeignExchange3||XmlElement()||
|+|Intrst|ISO20022.Auth036001.DerivativeInterest3||XmlElement()||
|+|Cmmdty|ISO20022.Auth036001.DerivativeCommodity2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FX),validElement(Intrst),validElement(Cmmdty))|

---

## Value ISO20022.Auth036001.AssetClassCommodity3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth036001.AssetClassCommodityOther1||XmlElement()||
|+|OffclEcnmcSttstcs|ISO20022.Auth036001.AssetClassCommodityOfficialEconomicStatistics1||XmlElement()||
|+|MultiCmmdtyExtc|ISO20022.Auth036001.AssetClassCommodityMultiCommodityExotic1||XmlElement()||
|+|Infltn|ISO20022.Auth036001.AssetClassCommodityInflation1||XmlElement()||
|+|Plprpln|ISO20022.Auth036001.AssetClassCommodityPolypropylene1Choice||XmlElement()||
|+|Ppr|ISO20022.Auth036001.AssetClassCommodityPaper1Choice||XmlElement()||
|+|OthrC10|ISO20022.Auth036001.AssetClassCommodityOtherC102Choice||XmlElement()||
|+|Metl|ISO20022.Auth036001.AssetClassCommodityMetal1Choice||XmlElement()||
|+|IndstrlPdct|ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice||XmlElement()||
|+|Frght|ISO20022.Auth036001.AssetClassCommodityFreight1Choice||XmlElement()||
|+|Frtlzr|ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice||XmlElement()||
|+|Envttl|ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice||XmlElement()||
|+|Nrgy|ISO20022.Auth036001.AssetClassCommodityEnergy1Choice||XmlElement()||
|+|Agrcltrl|ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(OffclEcnmcSttstcs),validElement(MultiCmmdtyExtc),validElement(Infltn),validElement(Plprpln),validElement(Ppr),validElement(OthrC10),validElement(Metl),validElement(IndstrlPdct),validElement(Frght),validElement(Frtlzr),validElement(Envttl),validElement(Nrgy),validElement(Agrcltrl),validChoice(Othr,OffclEcnmcSttstcs,MultiCmmdtyExtc,Infltn,Plprpln,Ppr,OthrC10,Metl,IndstrlPdct,Frght,Frtlzr,Envttl,Nrgy,Agrcltrl))|

---

## Value ISO20022.Auth036001.AssetClassCommodityAgricultural1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Grn|ISO20022.Auth036001.AgriculturalCommodityGrain1||XmlElement()||
|+|LiveStock|ISO20022.Auth036001.AgriculturalCommodityLiveStock1||XmlElement()||
|+|Sfd|ISO20022.Auth036001.AgriculturalCommoditySeafood1||XmlElement()||
|+|Frstry|ISO20022.Auth036001.AgriculturalCommodityForestry1||XmlElement()||
|+|Dairy|ISO20022.Auth036001.AgriculturalCommodityDairy1||XmlElement()||
|+|OlvOil|ISO20022.Auth036001.AgriculturalCommodityOliveOil1||XmlElement()||
|+|Ptt|ISO20022.Auth036001.AgriculturalCommodityPotato1||XmlElement()||
|+|Soft|ISO20022.Auth036001.AgriculturalCommoditySoft1||XmlElement()||
|+|GrnOilSeed|ISO20022.Auth036001.AgriculturalCommodityOilSeed1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Grn),validElement(LiveStock),validElement(Sfd),validElement(Frstry),validElement(Dairy),validElement(OlvOil),validElement(Ptt),validElement(Soft),validElement(GrnOilSeed),validChoice(Grn,LiveStock,Sfd,Frstry,Dairy,OlvOil,Ptt,Soft,GrnOilSeed))|

---

## Value ISO20022.Auth036001.AssetClassCommodityEnergy1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dstllts|ISO20022.Auth036001.EnergyCommodityDistillates1||XmlElement()||
|+|LghtEnd|ISO20022.Auth036001.EnergyCommodityLightEnd1||XmlElement()||
|+|RnwblNrgy|ISO20022.Auth036001.EnergyCommodityRenewableEnergy1||XmlElement()||
|+|IntrNrgy|ISO20022.Auth036001.EnergyCommodityInterEnergy1||XmlElement()||
|+|Coal|ISO20022.Auth036001.EnergyCommodityCoal1||XmlElement()||
|+|Oil|ISO20022.Auth036001.EnergyCommodityOil1||XmlElement()||
|+|NtrlGas|ISO20022.Auth036001.EnergyCommodityNaturalGas1||XmlElement()||
|+|Elctrcty|ISO20022.Auth036001.EnergyCommodityElectricity1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Dstllts),validElement(LghtEnd),validElement(RnwblNrgy),validElement(IntrNrgy),validElement(Coal),validElement(Oil),validElement(NtrlGas),validElement(Elctrcty),validChoice(Dstllts,LghtEnd,RnwblNrgy,IntrNrgy,Coal,Oil,NtrlGas,Elctrcty))|

---

## Value ISO20022.Auth036001.AssetClassCommodityEnvironmental1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CrbnRltd|ISO20022.Auth036001.EnvironmentalCommodityCarbonRelated1||XmlElement()||
|+|Wthr|ISO20022.Auth036001.EnvironmentalCommodityWeather1||XmlElement()||
|+|Emssns|ISO20022.Auth036001.EnvironmentalCommodityEmission1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CrbnRltd),validElement(Wthr),validElement(Emssns),validChoice(CrbnRltd,Wthr,Emssns))|

---

## Value ISO20022.Auth036001.AssetClassCommodityFertilizer1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UreaAndAmmnmNtrt|ISO20022.Auth036001.FertilizerCommodityUreaAndAmmoniumNitrate1||XmlElement()||
|+|Urea|ISO20022.Auth036001.FertilizerCommodityUrea1||XmlElement()||
|+|Slphr|ISO20022.Auth036001.FertilizerCommoditySulphur1||XmlElement()||
|+|Ptsh|ISO20022.Auth036001.FertilizerCommodityPotash1||XmlElement()||
|+|DmmnmPhspht|ISO20022.Auth036001.FertilizerCommodityDiammoniumPhosphate1||XmlElement()||
|+|Ammn|ISO20022.Auth036001.FertilizerCommodityAmmonia1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UreaAndAmmnmNtrt),validElement(Urea),validElement(Slphr),validElement(Ptsh),validElement(DmmnmPhspht),validElement(Ammn),validChoice(UreaAndAmmnmNtrt,Urea,Slphr,Ptsh,DmmnmPhspht,Ammn))|

---

## Value ISO20022.Auth036001.AssetClassCommodityFreight1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CntnrShip|ISO20022.Auth036001.FreightCommodityContainerShip1||XmlElement()||
|+|Wet|ISO20022.Auth036001.FreightCommodityWet1||XmlElement()||
|+|Dry|ISO20022.Auth036001.FreightCommodityDry1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CntnrShip),validElement(Wet),validElement(Dry),validChoice(CntnrShip,Wet,Dry))|

---

## Value ISO20022.Auth036001.AssetClassCommodityIndustrialProduct1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Manfctg|ISO20022.Auth036001.IndustrialProductCommodityManufacturing1||XmlElement()||
|+|Cnstrctn|ISO20022.Auth036001.IndustrialProductCommodityConstruction1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Manfctg),validElement(Cnstrctn),validChoice(Manfctg,Cnstrctn))|

---

## Value ISO20022.Auth036001.AssetClassCommodityInflation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AssetClassCommodityMetal1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcs|ISO20022.Auth036001.MetalCommodityPrecious1||XmlElement()||
|+|NonPrcs|ISO20022.Auth036001.MetalCommodityNonPrecious1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prcs),validElement(NonPrcs),validChoice(Prcs,NonPrcs))|

---

## Value ISO20022.Auth036001.AssetClassCommodityMultiCommodityExotic1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AssetClassCommodityOfficialEconomicStatistics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AssetClassCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.AssetClassCommodityOtherC102Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NonDlvrbl|ISO20022.Auth036001.OtherC10CommodityNonDeliverable2||XmlElement()||
|+|Dlvrbl|ISO20022.Auth036001.OtherC10CommodityDeliverable2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NonDlvrbl),validElement(Dlvrbl),validChoice(NonDlvrbl,Dlvrbl))|

---

## Value ISO20022.Auth036001.AssetClassCommodityPaper1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcvrdPpr|ISO20022.Auth036001.PaperCommodityRecoveredPaper1||XmlElement()||
|+|Pulp|ISO20022.Auth036001.PaperCommodityPulp1||XmlElement()||
|+|Nwsprnt|ISO20022.Auth036001.PaperCommodityNewsprint1||XmlElement()||
|+|CntnrBrd|ISO20022.Auth036001.PaperCommodityContainerBoard1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcvrdPpr),validElement(Pulp),validElement(Nwsprnt),validElement(CntnrBrd),validChoice(RcvrdPpr,Pulp,Nwsprnt,CntnrBrd))|

---

## Value ISO20022.Auth036001.AssetClassCommodityPolypropylene1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Plstc|ISO20022.Auth036001.PolypropyleneCommodityPlastic1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Plstc),validChoice(Plstc))|

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LEAD|Int32||XmlEnum("""LEAD""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ZINC|Int32||XmlEnum("""ZINC""")||
||TINN|Int32||XmlEnum("""TINN""")||
||STEL|Int32||XmlEnum("""STEL""")||
||NICK|Int32||XmlEnum("""NICK""")||
||NASC|Int32||XmlEnum("""NASC""")||
||MOLY|Int32||XmlEnum("""MOLY""")||
||IRON|Int32||XmlEnum("""IRON""")||
||COPR|Int32||XmlEnum("""COPR""")||
||CBLT|Int32||XmlEnum("""CBLT""")||
||ALUA|Int32||XmlEnum("""ALUA""")||
||ALUM|Int32||XmlEnum("""ALUM""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SLVR|Int32||XmlEnum("""SLVR""")||
||PTNM|Int32||XmlEnum("""PTNM""")||
||PLDM|Int32||XmlEnum("""PLDM""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||GOLD|Int32||XmlEnum("""GOLD""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TNKR|Int32||XmlEnum("""TNKR""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBCR|Int32||XmlEnum("""DBCR""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MWHT|Int32||XmlEnum("""MWHT""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RICE|Int32||XmlEnum("""RICE""")||
||CORN|Int32||XmlEnum("""CORN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||RPSD|Int32||XmlEnum("""RPSD""")||
||SOYB|Int32||XmlEnum("""SOYB""")||
||FWHT|Int32||XmlEnum("""FWHT""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||WHSG|Int32||XmlEnum("""WHSG""")||
||BRWN|Int32||XmlEnum("""BRWN""")||
||CCOA|Int32||XmlEnum("""CCOA""")||
||ROBU|Int32||XmlEnum("""ROBU""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LAMP|Int32||XmlEnum("""LAMP""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFP|Int32||XmlEnum("""OFFP""")||
||PKLD|Int32||XmlEnum("""PKLD""")||
||FITR|Int32||XmlEnum("""FITR""")||
||BSLD|Int32||XmlEnum("""BSLD""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NBPG|Int32||XmlEnum("""NBPG""")||
||TTFG|Int32||XmlEnum("""TTFG""")||
||NCGG|Int32||XmlEnum("""NCGG""")||
||LNGG|Int32||XmlEnum("""LNGG""")||
||GASP|Int32||XmlEnum("""GASP""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||URAL|Int32||XmlEnum("""URAL""")||
||WTIO|Int32||XmlEnum("""WTIO""")||
||TAPI|Int32||XmlEnum("""TAPI""")||
||NGLO|Int32||XmlEnum("""NGLO""")||
||NAPH|Int32||XmlEnum("""NAPH""")||
||MARS|Int32||XmlEnum("""MARS""")||
||LLSO|Int32||XmlEnum("""LLSO""")||
||KERO|Int32||XmlEnum("""KERO""")||
||JTFL|Int32||XmlEnum("""JTFL""")||
||HEAT|Int32||XmlEnum("""HEAT""")||
||GSLN|Int32||XmlEnum("""GSLN""")||
||GOIL|Int32||XmlEnum("""GOIL""")||
||FOIL|Int32||XmlEnum("""FOIL""")||
||FUEL|Int32||XmlEnum("""FUEL""")||
||ETHA|Int32||XmlEnum("""ETHA""")||
||ESPO|Int32||XmlEnum("""ESPO""")||
||DUBA|Int32||XmlEnum("""DUBA""")||
||DSEL|Int32||XmlEnum("""DSEL""")||
||COND|Int32||XmlEnum("""COND""")||
||CNDA|Int32||XmlEnum("""CNDA""")||
||BRNX|Int32||XmlEnum("""BRNX""")||
||BRNT|Int32||XmlEnum("""BRNT""")||
||BDSL|Int32||XmlEnum("""BDSL""")||
||BAKK|Int32||XmlEnum("""BAKK""")||

---

## Enum ISO20022.Auth036001.AssetClassDetailedSubProductType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||EUAA|Int32||XmlEnum("""EUAA""")||
||EUAE|Int32||XmlEnum("""EUAE""")||
||ERUE|Int32||XmlEnum("""ERUE""")||
||CERE|Int32||XmlEnum("""CERE""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHC|Int32||XmlEnum("""OTHC""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFL|Int32||XmlEnum("""INFL""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MCEX|Int32||XmlEnum("""MCEX""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OEST|Int32||XmlEnum("""OEST""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGRI|Int32||XmlEnum("""AGRI""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRGY|Int32||XmlEnum("""NRGY""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENVR|Int32||XmlEnum("""ENVR""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRGT|Int32||XmlEnum("""FRGT""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRTL|Int32||XmlEnum("""FRTL""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INDP|Int32||XmlEnum("""INDP""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||METL|Int32||XmlEnum("""METL""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PAPR|Int32||XmlEnum("""PAPR""")||

---

## Enum ISO20022.Auth036001.AssetClassProductType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POLY|Int32||XmlEnum("""POLY""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EMIS|Int32||XmlEnum("""EMIS""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NPRM|Int32||XmlEnum("""NPRM""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRME|Int32||XmlEnum("""PRME""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PLST|Int32||XmlEnum("""PLST""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GROS|Int32||XmlEnum("""GROS""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DIRY|Int32||XmlEnum("""DIRY""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType21Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRST|Int32||XmlEnum("""FRST""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType22Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LSTK|Int32||XmlEnum("""LSTK""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType23Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SEAF|Int32||XmlEnum("""SEAF""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType24Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COAL|Int32||XmlEnum("""COAL""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType25Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DIST|Int32||XmlEnum("""DIST""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType26Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INRG|Int32||XmlEnum("""INRG""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType27Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LGHT|Int32||XmlEnum("""LGHT""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType28Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RNNG|Int32||XmlEnum("""RNNG""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType29Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRBR|Int32||XmlEnum("""CRBR""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SOFT|Int32||XmlEnum("""SOFT""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType30Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WTHR|Int32||XmlEnum("""WTHR""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType31Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DRYF|Int32||XmlEnum("""DRYF""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WETF|Int32||XmlEnum("""WETF""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CSTR|Int32||XmlEnum("""CSTR""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType34Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MFTG|Int32||XmlEnum("""MFTG""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType35Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBRD|Int32||XmlEnum("""CBRD""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType36Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NSPT|Int32||XmlEnum("""NSPT""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType37Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PULP|Int32||XmlEnum("""PULP""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType38Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RCVP|Int32||XmlEnum("""RCVP""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType39Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AMMO|Int32||XmlEnum("""AMMO""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OOLI|Int32||XmlEnum("""OOLI""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType40Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DAPH|Int32||XmlEnum("""DAPH""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType41Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PTSH|Int32||XmlEnum("""PTSH""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType42Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SLPH|Int32||XmlEnum("""SLPH""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType43Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UREA|Int32||XmlEnum("""UREA""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType44Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UAAN|Int32||XmlEnum("""UAAN""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType45Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POTA|Int32||XmlEnum("""POTA""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType46Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CSHP|Int32||XmlEnum("""CSHP""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType47Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVR|Int32||XmlEnum("""DLVR""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType48Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NDLV|Int32||XmlEnum("""NDLV""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GRIN|Int32||XmlEnum("""GRIN""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ELEC|Int32||XmlEnum("""ELEC""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NGAS|Int32||XmlEnum("""NGAS""")||

---

## Enum ISO20022.Auth036001.AssetClassSubProductType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OILP|Int32||XmlEnum("""OILP""")||

---

## Enum ISO20022.Auth036001.AssetClassTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||TAPO|Int32||XmlEnum("""TAPO""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||ORIT|Int32||XmlEnum("""ORIT""")||
||OTCT|Int32||XmlEnum("""OTCT""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||MINI|Int32||XmlEnum("""MINI""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||DIFF|Int32||XmlEnum("""DIFF""")||
||CRCK|Int32||XmlEnum("""CRCK""")||

---

## Enum ISO20022.Auth036001.AssetFXSubProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FXMJ|Int32||XmlEnum("""FXMJ""")||
||FXEM|Int32||XmlEnum("""FXEM""")||
||FXCR|Int32||XmlEnum("""FXCR""")||

---

## Enum ISO20022.Auth036001.AssetPriceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PLAT|Int32||XmlEnum("""PLAT""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IHSM|Int32||XmlEnum("""IHSM""")||
||GBCL|Int32||XmlEnum("""GBCL""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||BLTC|Int32||XmlEnum("""BLTC""")||
||ARGM|Int32||XmlEnum("""ARGM""")||

---

## Enum ISO20022.Auth036001.BenchmarkCurveName2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BBSW|Int32||XmlEnum("""BBSW""")||
||BUBO|Int32||XmlEnum("""BUBO""")||
||CDOR|Int32||XmlEnum("""CDOR""")||
||CIBO|Int32||XmlEnum("""CIBO""")||
||EONA|Int32||XmlEnum("""EONA""")||
||EONS|Int32||XmlEnum("""EONS""")||
||EURI|Int32||XmlEnum("""EURI""")||
||EUUS|Int32||XmlEnum("""EUUS""")||
||EUCH|Int32||XmlEnum("""EUCH""")||
||FUSW|Int32||XmlEnum("""FUSW""")||
||GCFR|Int32||XmlEnum("""GCFR""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||JIBA|Int32||XmlEnum("""JIBA""")||
||LIBI|Int32||XmlEnum("""LIBI""")||
||LIBO|Int32||XmlEnum("""LIBO""")||
||MOSP|Int32||XmlEnum("""MOSP""")||
||MAAA|Int32||XmlEnum("""MAAA""")||
||NIBO|Int32||XmlEnum("""NIBO""")||
||PFAN|Int32||XmlEnum("""PFAN""")||
||PRBO|Int32||XmlEnum("""PRBO""")||
||STBO|Int32||XmlEnum("""STBO""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||TLBO|Int32||XmlEnum("""TLBO""")||
||TIBO|Int32||XmlEnum("""TIBO""")||
||TREA|Int32||XmlEnum("""TREA""")||
||WIBO|Int32||XmlEnum("""WIBO""")||

---

## Value ISO20022.Auth036001.BenchmarkCurveName5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Indx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Nm,Indx))|

---

## Value ISO20022.Auth036001.BenchmarkCurveName6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Indx|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validChoice(Nm,Indx,ISIN))|

---

## Value ISO20022.Auth036001.DebtInstrument2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DebtSnrty|String||XmlElement()||
|+|IntrstRate|ISO20022.Auth036001.InterestRate6Choice||XmlElement()||
|+|NmnlValPerUnit|ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|MtrtyDt|DateTime||XmlElement()||
|+|TtlIssdNmnlAmt|ISO20022.Auth036001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntrstRate),validElement(NmnlValPerUnit),validElement(TtlIssdNmnlAmt))|

---

## Enum ISO20022.Auth036001.DebtInstrumentSeniorityType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||JUND|Int32||XmlEnum("""JUND""")||
||MZZD|Int32||XmlEnum("""MZZD""")||
||SNDB|Int32||XmlEnum("""SNDB""")||
||SBOD|Int32||XmlEnum("""SBOD""")||

---

## Value ISO20022.Auth036001.DerivativeCommodity2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FnlPricTp|String||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|Pdct|ISO20022.Auth036001.AssetClassCommodity3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pdct))|

---

## Value ISO20022.Auth036001.DerivativeForeignExchange3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrNtnlCcy|String||XmlElement()||
|+|FxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OthrNtnlCcy""",OthrNtnlCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth036001.DerivativeInstrument5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AsstClssSpcfcAttrbts|ISO20022.Auth036001.AssetClass2||XmlElement()||
|+|DlvryTp|String||XmlElement()||
|+|OptnExrcStyle|String||XmlElement()||
|+|StrkPric|ISO20022.Auth036001.SecuritiesTransactionPrice4Choice||XmlElement()||
|+|OptnTp|String||XmlElement()||
|+|UndrlygInstrm|ISO20022.Auth036001.FinancialInstrumentIdentification5Choice||XmlElement()||
|+|PricMltplr|Decimal||XmlElement()||
|+|XpryDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AsstClssSpcfcAttrbts),validElement(StrkPric),validElement(UndrlygInstrm))|

---

## Value ISO20022.Auth036001.DerivativeInterest3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrLegIntrstRate|ISO20022.Auth036001.InterestRate8Choice||XmlElement()||
|+|OthrNtnlCcy|String||XmlElement()||
|+|FrstLegIntrstRate|ISO20022.Auth036001.InterestRate8Choice||XmlElement()||
|+|IntrstRate|ISO20022.Auth036001.FloatingInterestRate8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrLegIntrstRate),validPattern("""OthrNtnlCcy""",OthrNtnlCcy,"""[A-Z]{3,3}"""),validElement(FrstLegIntrstRate),validElement(IntrstRate))|

---

## Type ISO20022.Auth036001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmRptgRefDataDltaRpt|ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmRptgRefDataDltaRpt))|

---

## Value ISO20022.Auth036001.EnergyCommodityCoal1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityDistillates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityElectricity1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityInterEnergy1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityLightEnd1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityNaturalGas1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityOil1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnergyCommodityRenewableEnergy1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnvironmentalCommodityCarbonRelated1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnvironmentalCommodityEmission1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.EnvironmentalCommodityWeather1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FertilizerCommodityAmmonia1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FertilizerCommodityDiammoniumPhosphate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FertilizerCommodityPotash1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FertilizerCommoditySulphur1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FertilizerCommodityUrea1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FertilizerCommodityUreaAndAmmoniumNitrate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FinancialInstrument48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indx|ISO20022.Auth036001.FinancialInstrument58||XmlElement()||
|+|LEI|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indx),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validChoice(Indx,LEI,ISIN))|

---

## Value ISO20022.Auth036001.FinancialInstrument53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ISIN|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Auth036001.FinancialInstrument58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|ISO20022.Auth036001.FloatingInterestRate8||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Nm),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Auth036001.FinancialInstrumentIdentification5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bskt|ISO20022.Auth036001.FinancialInstrument53||XmlElement()||
|+|Sngl|ISO20022.Auth036001.FinancialInstrument48Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Bskt),validElement(Sngl),validChoice(Bskt,Sngl))|

---

## Entity ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth036001.SupplementaryData1>||XmlElement()||
|#|FinInstrm|global::System.Collections.Generic.List<ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice>||XmlElement()||
|#|RptHdr|ISO20022.Auth036001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""FinInstrm""",FinInstrm),validElement(FinInstrm),validElement(RptHdr))|

---

## Value ISO20022.Auth036001.FloatingInterestRate6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BsisPtSprd|Decimal||XmlElement()||
|+|Term|ISO20022.Auth036001.InterestRateContractTerm2||XmlElement()||
|+|RefRate|ISO20022.Auth036001.BenchmarkCurveName6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Term),validElement(RefRate))|

---

## Value ISO20022.Auth036001.FloatingInterestRate8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Term|ISO20022.Auth036001.InterestRateContractTerm2||XmlElement()||
|+|RefRate|ISO20022.Auth036001.BenchmarkCurveName5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Term),validElement(RefRate))|

---

## Value ISO20022.Auth036001.FreightCommodityContainerShip1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FreightCommodityDry1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.FreightCommodityWet1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.IndustrialProductCommodityConstruction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.IndustrialProductCommodityManufacturing1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.InterestRate6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fltg|ISO20022.Auth036001.FloatingInterestRate6||XmlElement()||
|+|Fxd|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Fltg),validChoice(Fltg,Fxd))|

---

## Value ISO20022.Auth036001.InterestRate8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fltg|ISO20022.Auth036001.FloatingInterestRate8||XmlElement()||
|+|Fxd|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Fltg),validChoice(Fltg,Fxd))|

---

## Value ISO20022.Auth036001.InterestRateContractTerm2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|Decimal||XmlElement()||
|+|Unit|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.MetalCommodityNonPrecious1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.MetalCommodityPrecious1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth036001.OptionStyle7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||EURO|Int32||XmlEnum("""EURO""")||
||BERM|Int32||XmlEnum("""BERM""")||
||ASIA|Int32||XmlEnum("""ASIA""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Enum ISO20022.Auth036001.OptionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Auth036001.OtherC10CommodityDeliverable2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.OtherC10CommodityNonDeliverable2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.PaperCommodityContainerBoard1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.PaperCommodityNewsprint1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.PaperCommodityPulp1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.PaperCommodityRecoveredPaper1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth036001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Auth036001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Enum ISO20022.Auth036001.PhysicalTransferType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CASH|Int32||XmlEnum("""CASH""")||
||OPTL|Int32||XmlEnum("""OPTL""")||
||PHYS|Int32||XmlEnum("""PHYS""")||

---

## Value ISO20022.Auth036001.PolypropyleneCommodityPlastic1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth036001.PriceStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOAP|Int32||XmlEnum("""NOAP""")||
||PNDG|Int32||XmlEnum("""PNDG""")||

---

## Enum ISO20022.Auth036001.RateBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||DAYS|Int32||XmlEnum("""DAYS""")||

---

## Value ISO20022.Auth036001.RecordTechnicalData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RlvntTradgVn|String||XmlElement()||
|+|NvrPblshd|String||XmlElement()||
|+|PblctnPrd|ISO20022.Auth036001.Period4Choice||XmlElement()||
|+|RlvntCmptntAuthrty|String||XmlElement()||
|+|SubmissnDtTm|DateTime||XmlElement()||
|+|LastUpd|DateTime||XmlElement()||
|+|IncnsstncyInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RlvntTradgVn""",RlvntTradgVn,"""[A-Z0-9]{4,4)"""),validElement(PblctnPrd),validPattern("""RlvntCmptntAuthrty""",RlvntCmptntAuthrty,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Auth036001.SecuritiesMarketReportHeader1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmissnDtTm|DateTime||XmlElement()||
|+|RptgPrd|ISO20022.Auth036001.Period4Choice||XmlElement()||
|+|RptgNtty|ISO20022.Auth036001.TradingVenueIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgPrd),validElement(RptgNtty))|

---

## Value ISO20022.Auth036001.SecuritiesReferenceDataReport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TechAttrbts|ISO20022.Auth036001.RecordTechnicalData4||XmlElement()||
|+|DerivInstrmAttrbts|ISO20022.Auth036001.DerivativeInstrument5||XmlElement()||
|+|DebtInstrmAttrbts|ISO20022.Auth036001.DebtInstrument2||XmlElement()||
|+|TradgVnRltdAttrbts|global::System.Collections.Generic.List<ISO20022.Auth036001.TradingVenueAttributes1>||XmlElement()||
|+|Issr|String||XmlElement()||
|+|FinInstrmGnlAttrbts|ISO20022.Auth036001.SecurityInstrumentDescription9||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TechAttrbts),validElement(DerivInstrmAttrbts),validElement(DebtInstrmAttrbts),validRequired("""TradgVnRltdAttrbts""",TradgVnRltdAttrbts),validList("""TradgVnRltdAttrbts""",TradgVnRltdAttrbts),validElement(TradgVnRltdAttrbts),validPattern("""Issr""",Issr,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(FinInstrmGnlAttrbts))|

---

## Value ISO20022.Auth036001.SecuritiesReferenceDataReport7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TechAttrbts|ISO20022.Auth036001.RecordTechnicalData4||XmlElement()||
|+|DerivInstrmAttrbts|ISO20022.Auth036001.DerivativeInstrument5||XmlElement()||
|+|DebtInstrmAttrbts|ISO20022.Auth036001.DebtInstrument2||XmlElement()||
|+|TradgVnRltdAttrbts|global::System.Collections.Generic.List<ISO20022.Auth036001.TradingVenueAttributes2>||XmlElement()||
|+|Issr|String||XmlElement()||
|+|FinInstrmGnlAttrbts|ISO20022.Auth036001.SecurityInstrumentDescription17||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TechAttrbts),validElement(DerivInstrmAttrbts),validElement(DebtInstrmAttrbts),validRequired("""TradgVnRltdAttrbts""",TradgVnRltdAttrbts),validList("""TradgVnRltdAttrbts""",TradgVnRltdAttrbts),validElement(TradgVnRltdAttrbts),validPattern("""Issr""",Issr,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(FinInstrmGnlAttrbts))|

---

## Value ISO20022.Auth036001.SecuritiesReferenceDeltaStatusReport5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CancRcrd|ISO20022.Auth036001.SecuritiesReferenceDataReport7||XmlElement()||
|+|TermntdRcrd|ISO20022.Auth036001.SecuritiesReferenceDataReport6||XmlElement()||
|+|NewRcrd|ISO20022.Auth036001.SecuritiesReferenceDataReport6||XmlElement()||
|+|ModfdRcrd|ISO20022.Auth036001.SecuritiesReferenceDataReport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CancRcrd),validElement(TermntdRcrd),validElement(NewRcrd),validElement(ModfdRcrd),validChoice(CancRcrd,TermntdRcrd,NewRcrd,ModfdRcrd))|

---

## Value ISO20022.Auth036001.SecuritiesTransactionPrice1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|Pdg|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Auth036001.SecuritiesTransactionPrice2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BsisPts|Decimal||XmlElement()||
|+|Yld|Decimal||XmlElement()||
|+|Pctg|Decimal||XmlElement()||
|+|MntryVal|ISO20022.Auth036001.AmountAndDirection61||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MntryVal),validChoice(BsisPts,Yld,Pctg,MntryVal))|

---

## Value ISO20022.Auth036001.SecuritiesTransactionPrice4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoPric|ISO20022.Auth036001.SecuritiesTransactionPrice1||XmlElement()||
|+|Pric|ISO20022.Auth036001.SecuritiesTransactionPrice2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NoPric),validElement(Pric),validChoice(NoPric,Pric))|

---

## Value ISO20022.Auth036001.SecurityInstrumentDescription17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmmdtyDerivInd|String||XmlElement()||
|+|NtnlCcy|String||XmlElement()||
|+|ClssfctnTp|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|FullNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NtnlCcy""",NtnlCcy,"""[A-Z]{3,3)"""),validPattern("""ClssfctnTp""",ClssfctnTp,"""[A-Z]{6,6)"""),validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Auth036001.SecurityInstrumentDescription9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmmdtyDerivInd|String||XmlElement()||
|+|NtnlCcy|String||XmlElement()||
|+|ClssfctnTp|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|FullNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NtnlCcy""",NtnlCcy,"""[A-Z]{3,3)"""),validPattern("""ClssfctnTp""",ClssfctnTp,"""[A-Z]{6,6)"""),validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Auth036001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth036001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth036001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth036001.TradingVenue2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTPS|Int32||XmlEnum("""CTPS""")||
||APPA|Int32||XmlEnum("""APPA""")||

---

## Value ISO20022.Auth036001.TradingVenueAttributes1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TermntnDt|DateTime||XmlElement()||
|+|FrstTradDt|DateTime||XmlElement()||
|+|ReqForAdmssnDt|DateTime||XmlElement()||
|+|AdmssnApprvlDtByIssr|DateTime||XmlElement()||
|+|IssrReq|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)"""))|

---

## Value ISO20022.Auth036001.TradingVenueAttributes2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TermntnDt|DateTime||XmlElement()||
|+|FrstTradDt|DateTime||XmlElement()||
|+|ReqForAdmssnDt|DateTime||XmlElement()||
|+|AdmssnApprvlDtByIssr|DateTime||XmlElement()||
|+|IssrReq|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)"""))|

---

## Value ISO20022.Auth036001.TradingVenueIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth036001.TradingVenueIdentification2||XmlElement()||
|+|NtlCmptntAuthrty|String||XmlElement()||
|+|MktIdCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""NtlCmptntAuthrty""",NtlCmptntAuthrty,"""[A-Z]{2,2)"""),validPattern("""MktIdCd""",MktIdCd,"""[A-Z0-9]{4,4)"""),validChoice(Othr,NtlCmptntAuthrty,MktIdCd))|

---

## Value ISO20022.Auth036001.TradingVenueIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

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

