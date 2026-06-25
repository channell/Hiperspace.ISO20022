# auth.080.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth080001.ActiveOrHistoricCurrencyAnd20DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth080001.AgreementType1Choice {
        + Prtry  : String
        + Tp  : String
    }
    class ISO20022.Auth080001.AgreementType2Choice {
        + Prtry  : String
        + Tp  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityDairy1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityForestry1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityGrain2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityLiveStock1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityOilSeed1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityOliveOil2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityOther1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommodityPotato1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommoditySeafood1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AgriculturalCommoditySoft1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AmountAndDirection107 {
        + Sgn  : String
        + Amt  : ISO20022.Auth080001.ActiveOrHistoricCurrencyAnd20DecimalAmount
    }
    ISO20022.Auth080001.AmountAndDirection107 *-- ISO20022.Auth080001.ActiveOrHistoricCurrencyAnd20DecimalAmount
    class ISO20022.Auth080001.AmountAndDirection53 {
        + Sgn  : String
        + Amt  : ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Auth080001.AmountAndDirection53 *-- ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Auth080001.AssetClassCommodity5Choice {
        + Othr  : ISO20022.Auth080001.AssetClassCommodityOther1
        + OffclEcnmcSttstcs  : ISO20022.Auth080001.AssetClassCommodityOfficialEconomicStatistics1
        + MultiCmmdtyExtc  : ISO20022.Auth080001.AssetClassCommodityMultiCommodityExotic1
        + Infltn  : ISO20022.Auth080001.AssetClassCommodityInflation1
        + Plprpln  : ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice
        + Ppr  : ISO20022.Auth080001.AssetClassCommodityPaper3Choice
        + OthrC10  : ISO20022.Auth080001.AssetClassCommodityOtherC102Choice
        + Metl  : ISO20022.Auth080001.AssetClassCommodityMetal1Choice
        + IndstrlPdct  : ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice
        + Frght  : ISO20022.Auth080001.AssetClassCommodityFreight3Choice
        + Frtlzr  : ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice
        + Envttl  : ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice
        + Nrgy  : ISO20022.Auth080001.AssetClassCommodityEnergy2Choice
        + Agrcltrl  : ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice
    }
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityOther1
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityOfficialEconomicStatistics1
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityMultiCommodityExotic1
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityInflation1
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityPaper3Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityOtherC102Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityMetal1Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityFreight3Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityEnergy2Choice
    ISO20022.Auth080001.AssetClassCommodity5Choice *-- ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice
    class ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice {
        + Othr  : ISO20022.Auth080001.AgriculturalCommodityOther1
        + Grn  : ISO20022.Auth080001.AgriculturalCommodityGrain2
        + LiveStock  : ISO20022.Auth080001.AgriculturalCommodityLiveStock1
        + Sfd  : ISO20022.Auth080001.AgriculturalCommoditySeafood1
        + Frstry  : ISO20022.Auth080001.AgriculturalCommodityForestry1
        + Dairy  : ISO20022.Auth080001.AgriculturalCommodityDairy1
        + OlvOil  : ISO20022.Auth080001.AgriculturalCommodityOliveOil2
        + Ptt  : ISO20022.Auth080001.AgriculturalCommodityPotato1
        + Soft  : ISO20022.Auth080001.AgriculturalCommoditySoft1
        + GrnOilSeed  : ISO20022.Auth080001.AgriculturalCommodityOilSeed1
    }
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityOther1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityGrain2
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityLiveStock1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommoditySeafood1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityForestry1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityDairy1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityOliveOil2
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityPotato1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommoditySoft1
    ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice *-- ISO20022.Auth080001.AgriculturalCommodityOilSeed1
    class ISO20022.Auth080001.AssetClassCommodityEnergy2Choice {
        + Othr  : ISO20022.Auth080001.EnergyCommodityOther1
        + Dstllts  : ISO20022.Auth080001.EnergyCommodityDistillates1
        + LghtEnd  : ISO20022.Auth080001.EnergyCommodityLightEnd1
        + RnwblNrgy  : ISO20022.Auth080001.EnergyCommodityRenewableEnergy1
        + IntrNrgy  : ISO20022.Auth080001.EnergyCommodityInterEnergy1
        + Coal  : ISO20022.Auth080001.EnergyCommodityCoal1
        + Oil  : ISO20022.Auth080001.EnergyCommodityOil2
        + NtrlGas  : ISO20022.Auth080001.EnergyCommodityNaturalGas2
        + Elctrcty  : ISO20022.Auth080001.EnergyCommodityElectricity1
    }
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityOther1
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityDistillates1
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityLightEnd1
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityRenewableEnergy1
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityInterEnergy1
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityCoal1
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityOil2
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityNaturalGas2
    ISO20022.Auth080001.AssetClassCommodityEnergy2Choice *-- ISO20022.Auth080001.EnergyCommodityElectricity1
    class ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice {
        + Othr  : ISO20022.Auth080001.EnvironmentCommodityOther1
        + CrbnRltd  : ISO20022.Auth080001.EnvironmentalCommodityCarbonRelated1
        + Wthr  : ISO20022.Auth080001.EnvironmentalCommodityWeather1
        + Emssns  : ISO20022.Auth080001.EnvironmentalCommodityEmission2
    }
    ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice *-- ISO20022.Auth080001.EnvironmentCommodityOther1
    ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice *-- ISO20022.Auth080001.EnvironmentalCommodityCarbonRelated1
    ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice *-- ISO20022.Auth080001.EnvironmentalCommodityWeather1
    ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice *-- ISO20022.Auth080001.EnvironmentalCommodityEmission2
    class ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice {
        + Othr  : ISO20022.Auth080001.FertilizerCommodityOther1
        + UreaAndAmmnmNtrt  : ISO20022.Auth080001.FertilizerCommodityUreaAndAmmoniumNitrate1
        + Urea  : ISO20022.Auth080001.FertilizerCommodityUrea1
        + Slphr  : ISO20022.Auth080001.FertilizerCommoditySulphur1
        + Ptsh  : ISO20022.Auth080001.FertilizerCommodityPotash1
        + DmmnmPhspht  : ISO20022.Auth080001.FertilizerCommodityDiammoniumPhosphate1
        + Ammn  : ISO20022.Auth080001.FertilizerCommodityAmmonia1
    }
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommodityOther1
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommodityUreaAndAmmoniumNitrate1
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommodityUrea1
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommoditySulphur1
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommodityPotash1
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommodityDiammoniumPhosphate1
    ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice *-- ISO20022.Auth080001.FertilizerCommodityAmmonia1
    class ISO20022.Auth080001.AssetClassCommodityFreight3Choice {
        + Othr  : ISO20022.Auth080001.FreightCommodityOther1
        + CntnrShip  : ISO20022.Auth080001.FreightCommodityContainerShip1
        + Wet  : ISO20022.Auth080001.FreightCommodityWet2
        + Dry  : ISO20022.Auth080001.FreightCommodityDry2
    }
    ISO20022.Auth080001.AssetClassCommodityFreight3Choice *-- ISO20022.Auth080001.FreightCommodityOther1
    ISO20022.Auth080001.AssetClassCommodityFreight3Choice *-- ISO20022.Auth080001.FreightCommodityContainerShip1
    ISO20022.Auth080001.AssetClassCommodityFreight3Choice *-- ISO20022.Auth080001.FreightCommodityWet2
    ISO20022.Auth080001.AssetClassCommodityFreight3Choice *-- ISO20022.Auth080001.FreightCommodityDry2
    class ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice {
        + Manfctg  : ISO20022.Auth080001.IndustrialProductCommodityManufacturing1
        + Cnstrctn  : ISO20022.Auth080001.IndustrialProductCommodityConstruction1
    }
    ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice *-- ISO20022.Auth080001.IndustrialProductCommodityManufacturing1
    ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice *-- ISO20022.Auth080001.IndustrialProductCommodityConstruction1
    class ISO20022.Auth080001.AssetClassCommodityInflation1 {
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AssetClassCommodityMetal1Choice {
        + Prcs  : ISO20022.Auth080001.MetalCommodityPrecious1
        + NonPrcs  : ISO20022.Auth080001.MetalCommodityNonPrecious1
    }
    ISO20022.Auth080001.AssetClassCommodityMetal1Choice *-- ISO20022.Auth080001.MetalCommodityPrecious1
    ISO20022.Auth080001.AssetClassCommodityMetal1Choice *-- ISO20022.Auth080001.MetalCommodityNonPrecious1
    class ISO20022.Auth080001.AssetClassCommodityMultiCommodityExotic1 {
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AssetClassCommodityOfficialEconomicStatistics1 {
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AssetClassCommodityOther1 {
        + BasePdct  : String
    }
    class ISO20022.Auth080001.AssetClassCommodityOtherC102Choice {
        + NonDlvrbl  : ISO20022.Auth080001.OtherC10CommodityNonDeliverable2
        + Dlvrbl  : ISO20022.Auth080001.OtherC10CommodityDeliverable2
    }
    ISO20022.Auth080001.AssetClassCommodityOtherC102Choice *-- ISO20022.Auth080001.OtherC10CommodityNonDeliverable2
    ISO20022.Auth080001.AssetClassCommodityOtherC102Choice *-- ISO20022.Auth080001.OtherC10CommodityDeliverable2
    class ISO20022.Auth080001.AssetClassCommodityPaper3Choice {
        + Othr  : ISO20022.Auth080001.PaperCommodityRecoveredPaper2
        + RcvrdPpr  : ISO20022.Auth080001.PaperCommodityRecoveredPaper1
        + Pulp  : ISO20022.Auth080001.PaperCommodityPulp1
        + Nwsprnt  : ISO20022.Auth080001.PaperCommodityNewsprint1
        + CntnrBrd  : ISO20022.Auth080001.PaperCommodityContainerBoard1
    }
    ISO20022.Auth080001.AssetClassCommodityPaper3Choice *-- ISO20022.Auth080001.PaperCommodityRecoveredPaper2
    ISO20022.Auth080001.AssetClassCommodityPaper3Choice *-- ISO20022.Auth080001.PaperCommodityRecoveredPaper1
    ISO20022.Auth080001.AssetClassCommodityPaper3Choice *-- ISO20022.Auth080001.PaperCommodityPulp1
    ISO20022.Auth080001.AssetClassCommodityPaper3Choice *-- ISO20022.Auth080001.PaperCommodityNewsprint1
    ISO20022.Auth080001.AssetClassCommodityPaper3Choice *-- ISO20022.Auth080001.PaperCommodityContainerBoard1
    class ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice {
        + Othr  : ISO20022.Auth080001.PolypropyleneCommodityOther1
        + Plstc  : ISO20022.Auth080001.PolypropyleneCommodityPlastic1
    }
    ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice *-- ISO20022.Auth080001.PolypropyleneCommodityOther1
    ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice *-- ISO20022.Auth080001.PolypropyleneCommodityPlastic1
    class ISO20022.Auth080001.AssetClassDetailedSubProductType10Code {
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
    class ISO20022.Auth080001.AssetClassDetailedSubProductType11Code {
        SLVR = 
        PTNM = 
        PLDM = 
        OTHR = 
        GOLD = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType1Code {
        RICE = 
        CORN = 
        OTHR = 
        RPSD = 
        SOYB = 
        FWHT = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType29Code {
        OTHR = 
        LAMP = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType2Code {
        OTHR = 
        WHSG = 
        BRWN = 
        CCOA = 
        ROBU = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType30Code {
        OTHR = 
        MWHT = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType31Code {
        OTHR = 
        NBPG = 
        TTFG = 
        NCGG = 
        LNGG = 
        GASP = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType32Code {
        OTHR = 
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
    class ISO20022.Auth080001.AssetClassDetailedSubProductType33Code {
        OTHR = 
        DBCR = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType34Code {
        OTHR = 
        TNKR = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType5Code {
        OTHR = 
        OFFP = 
        PKLD = 
        FITR = 
        BSLD = 
    }
    class ISO20022.Auth080001.AssetClassDetailedSubProductType8Code {
        OTHR = 
        EUAA = 
        EUAE = 
        ERUE = 
        CERE = 
    }
    class ISO20022.Auth080001.AssetClassProductType11Code {
        OTHC = 
    }
    class ISO20022.Auth080001.AssetClassProductType12Code {
        INFL = 
    }
    class ISO20022.Auth080001.AssetClassProductType13Code {
        MCEX = 
    }
    class ISO20022.Auth080001.AssetClassProductType14Code {
        OEST = 
    }
    class ISO20022.Auth080001.AssetClassProductType15Code {
        OTHR = 
    }
    class ISO20022.Auth080001.AssetClassProductType1Code {
        AGRI = 
    }
    class ISO20022.Auth080001.AssetClassProductType2Code {
        NRGY = 
    }
    class ISO20022.Auth080001.AssetClassProductType3Code {
        ENVR = 
    }
    class ISO20022.Auth080001.AssetClassProductType4Code {
        FRGT = 
    }
    class ISO20022.Auth080001.AssetClassProductType5Code {
        FRTL = 
    }
    class ISO20022.Auth080001.AssetClassProductType6Code {
        INDP = 
    }
    class ISO20022.Auth080001.AssetClassProductType7Code {
        METL = 
    }
    class ISO20022.Auth080001.AssetClassProductType8Code {
        PAPR = 
    }
    class ISO20022.Auth080001.AssetClassProductType9Code {
        POLY = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType10Code {
        EMIS = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType15Code {
        NPRM = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType16Code {
        PRME = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType18Code {
        PLST = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType1Code {
        GROS = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType20Code {
        DIRY = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType21Code {
        FRST = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType22Code {
        LSTK = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType23Code {
        SEAF = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType24Code {
        COAL = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType25Code {
        DIST = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType26Code {
        INRG = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType27Code {
        LGHT = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType28Code {
        RNNG = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType29Code {
        CRBR = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType2Code {
        SOFT = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType30Code {
        WTHR = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType31Code {
        DRYF = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType32Code {
        WETF = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType33Code {
        CSTR = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType34Code {
        MFTG = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType35Code {
        CBRD = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType36Code {
        NSPT = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType37Code {
        PULP = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType38Code {
        RCVP = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType39Code {
        AMMO = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType3Code {
        OOLI = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType40Code {
        DAPH = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType41Code {
        PTSH = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType42Code {
        SLPH = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType43Code {
        UREA = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType44Code {
        UAAN = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType45Code {
        POTA = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType46Code {
        CSHP = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType47Code {
        DLVR = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType48Code {
        NDLV = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType49Code {
        OTHR = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType5Code {
        GRIN = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType6Code {
        ELEC = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType7Code {
        NGAS = 
    }
    class ISO20022.Auth080001.AssetClassSubProductType8Code {
        OILP = 
    }
    class ISO20022.Auth080001.BenchmarkCurveName10Choice {
        + Nm  : String
        + Indx  : String
    }
    class ISO20022.Auth080001.BenchmarkCurveName3Code {
        SONA = 
        SOFR = 
        WIBO = 
        TREA = 
        TIBO = 
        TLBO = 
        SWAP = 
        STBO = 
        PRBO = 
        PFAN = 
        NIBO = 
        MAAA = 
        MOSP = 
        LIBO = 
        LIBI = 
        JIBA = 
        ISDA = 
        GCFR = 
        FUSW = 
        EUCH = 
        EUUS = 
        EURI = 
        EONS = 
        EONA = 
        CIBO = 
        CDOR = 
        BUBO = 
        BBSW = 
        ESTR = 
    }
    class ISO20022.Auth080001.CashCompare3 {
        + HrcutOrMrgn  : ISO20022.Auth080001.ComparePercentageRate3
        + Val  : ISO20022.Auth080001.CompareAmountAndDirection2
    }
    ISO20022.Auth080001.CashCompare3 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.CashCompare3 *-- ISO20022.Auth080001.CompareAmountAndDirection2
    class ISO20022.Auth080001.Cleared4Choice {
        + NonClrd  : String
        + Clrd  : String
    }
    class ISO20022.Auth080001.CollateralDeliveryMethod1Code {
        TTCA = 
        SIUR = 
        SICA = 
    }
    class ISO20022.Auth080001.CollateralMatchingCriteria6 {
        + BsktIdr  : ISO20022.Auth080001.CompareSecurityIdentification4
        + AsstTp  : ISO20022.Auth080001.SecurityCommodityCash4
        + CollValDt  : ISO20022.Auth080001.CompareDate3
        + NetXpsrCollstnInd  : ISO20022.Auth080001.CompareTrueFalseIndicator3
        + UncollsdFlg  : ISO20022.Auth080001.CompareTrueFalseIndicator3
    }
    ISO20022.Auth080001.CollateralMatchingCriteria6 *-- ISO20022.Auth080001.CompareSecurityIdentification4
    ISO20022.Auth080001.CollateralMatchingCriteria6 *-- ISO20022.Auth080001.SecurityCommodityCash4
    ISO20022.Auth080001.CollateralMatchingCriteria6 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.CollateralMatchingCriteria6 *-- ISO20022.Auth080001.CompareTrueFalseIndicator3
    ISO20022.Auth080001.CollateralMatchingCriteria6 *-- ISO20022.Auth080001.CompareTrueFalseIndicator3
    class ISO20022.Auth080001.CollateralQualityType1Code {
        NOAP = 
        NOTR = 
        NIVG = 
        INVG = 
    }
    class ISO20022.Auth080001.CollateralRole1Code {
        TAKE = 
        GIVE = 
    }
    class ISO20022.Auth080001.Commodity42 {
        + UnitOfMeasr  : ISO20022.Auth080001.CompareUnitOfMeasure3
        + MktVal  : ISO20022.Auth080001.CompareAmountAndDirection2
        + UnitPric  : ISO20022.Auth080001.CompareUnitPrice6
        + Qty  : ISO20022.Auth080001.CompareDecimalNumber3
        + Clssfctn  : ISO20022.Auth080001.CompareCommodityAssetClass3
    }
    ISO20022.Auth080001.Commodity42 *-- ISO20022.Auth080001.CompareUnitOfMeasure3
    ISO20022.Auth080001.Commodity42 *-- ISO20022.Auth080001.CompareAmountAndDirection2
    ISO20022.Auth080001.Commodity42 *-- ISO20022.Auth080001.CompareUnitPrice6
    ISO20022.Auth080001.Commodity42 *-- ISO20022.Auth080001.CompareDecimalNumber3
    ISO20022.Auth080001.Commodity42 *-- ISO20022.Auth080001.CompareCommodityAssetClass3
    class ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3 {
        + Val2  : ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount
        + Val1  : ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3 *-- ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3 *-- ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Auth080001.CompareAgreementType2 {
        + Val2  : ISO20022.Auth080001.AgreementType1Choice
        + Val1  : ISO20022.Auth080001.AgreementType1Choice
    }
    ISO20022.Auth080001.CompareAgreementType2 *-- ISO20022.Auth080001.AgreementType1Choice
    ISO20022.Auth080001.CompareAgreementType2 *-- ISO20022.Auth080001.AgreementType1Choice
    class ISO20022.Auth080001.CompareAmountAndDirection1 {
        + Val2  : ISO20022.Auth080001.AmountAndDirection53
        + Val1  : ISO20022.Auth080001.AmountAndDirection53
    }
    ISO20022.Auth080001.CompareAmountAndDirection1 *-- ISO20022.Auth080001.AmountAndDirection53
    ISO20022.Auth080001.CompareAmountAndDirection1 *-- ISO20022.Auth080001.AmountAndDirection53
    class ISO20022.Auth080001.CompareAmountAndDirection2 {
        + Val2  : ISO20022.Auth080001.AmountAndDirection53
        + Val1  : ISO20022.Auth080001.AmountAndDirection53
    }
    ISO20022.Auth080001.CompareAmountAndDirection2 *-- ISO20022.Auth080001.AmountAndDirection53
    ISO20022.Auth080001.CompareAmountAndDirection2 *-- ISO20022.Auth080001.AmountAndDirection53
    class ISO20022.Auth080001.CompareBenchmarkCurveName3 {
        + Val2  : ISO20022.Auth080001.BenchmarkCurveName10Choice
        + Val1  : ISO20022.Auth080001.BenchmarkCurveName10Choice
    }
    ISO20022.Auth080001.CompareBenchmarkCurveName3 *-- ISO20022.Auth080001.BenchmarkCurveName10Choice
    ISO20022.Auth080001.CompareBenchmarkCurveName3 *-- ISO20022.Auth080001.BenchmarkCurveName10Choice
    class ISO20022.Auth080001.CompareCFIIdentifier3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareClearingStatus3 {
        + Val2  : ISO20022.Auth080001.Cleared4Choice
        + Val1  : ISO20022.Auth080001.Cleared4Choice
    }
    ISO20022.Auth080001.CompareClearingStatus3 *-- ISO20022.Auth080001.Cleared4Choice
    ISO20022.Auth080001.CompareClearingStatus3 *-- ISO20022.Auth080001.Cleared4Choice
    class ISO20022.Auth080001.CompareCollateralQualityType3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareCommodityAssetClass3 {
        + Val2  : ISO20022.Auth080001.AssetClassCommodity5Choice
        + Val1  : ISO20022.Auth080001.AssetClassCommodity5Choice
    }
    ISO20022.Auth080001.CompareCommodityAssetClass3 *-- ISO20022.Auth080001.AssetClassCommodity5Choice
    ISO20022.Auth080001.CompareCommodityAssetClass3 *-- ISO20022.Auth080001.AssetClassCommodity5Choice
    class ISO20022.Auth080001.CompareCounterpartySide2 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareCountryCode3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareDate3 {
        + Val2  : DateTime
        + Val1  : DateTime
    }
    class ISO20022.Auth080001.CompareDateTime3 {
        + Val2  : DateTime
        + Val1  : DateTime
    }
    class ISO20022.Auth080001.CompareDecimalNumber3 {
        + Val2  : Decimal
        + Val1  : Decimal
    }
    class ISO20022.Auth080001.CompareDeliveryMethod3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareExposureType3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareISINIdentifier4 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareInterestComputationMethod3 {
        + Val2  : ISO20022.Auth080001.InterestComputationMethodFormat6Choice
        + Val1  : ISO20022.Auth080001.InterestComputationMethodFormat6Choice
    }
    ISO20022.Auth080001.CompareInterestComputationMethod3 *-- ISO20022.Auth080001.InterestComputationMethodFormat6Choice
    ISO20022.Auth080001.CompareInterestComputationMethod3 *-- ISO20022.Auth080001.InterestComputationMethodFormat6Choice
    class ISO20022.Auth080001.CompareInterestRate1 {
        + BsisPtSprd  : ISO20022.Auth080001.CompareDecimalNumber3
        + FltgIntrstRateRstFrqcyVal  : ISO20022.Auth080001.CompareNumber6
        + FltgIntrstRateRstFrqcyUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgIntrstRatePmtFrqcyVal  : ISO20022.Auth080001.CompareNumber5
        + FltgIntrstRatePmtFrqcyUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgIntrstRateTermVal  : ISO20022.Auth080001.CompareNumber5
        + FltgIntrstRateTermUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgIntrstRefRate  : ISO20022.Auth080001.CompareBenchmarkCurveName3
        + DayCntBsis  : ISO20022.Auth080001.CompareInterestComputationMethod3
        + FxdIntrstRate  : ISO20022.Auth080001.ComparePercentageRate3
        + MrgnLnAmt  : ISO20022.Auth080001.CompareAmountAndDirection1
    }
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareDecimalNumber3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareNumber6
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareNumber5
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareNumber5
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareBenchmarkCurveName3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareInterestComputationMethod3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.CompareInterestRate1 *-- ISO20022.Auth080001.CompareAmountAndDirection1
    class ISO20022.Auth080001.CompareMICIdentifier3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareNumber5 {
        + Val2  : Decimal
        + Val1  : Decimal
    }
    class ISO20022.Auth080001.CompareNumber6 {
        + Val2  : Decimal
        + Val1  : Decimal
    }
    class ISO20022.Auth080001.CompareOrganisationIdentification6 {
        + Val2  : ISO20022.Auth080001.OrganisationIdentification15Choice
        + Val1  : ISO20022.Auth080001.OrganisationIdentification15Choice
    }
    ISO20022.Auth080001.CompareOrganisationIdentification6 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    ISO20022.Auth080001.CompareOrganisationIdentification6 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    class ISO20022.Auth080001.CompareOrganisationIdentification7 {
        + Val2  : ISO20022.Auth080001.PartyIdentification236Choice
        + Val1  : ISO20022.Auth080001.PartyIdentification236Choice
    }
    ISO20022.Auth080001.CompareOrganisationIdentification7 *-- ISO20022.Auth080001.PartyIdentification236Choice
    ISO20022.Auth080001.CompareOrganisationIdentification7 *-- ISO20022.Auth080001.PartyIdentification236Choice
    class ISO20022.Auth080001.ComparePercentageRate3 {
        + Val2  : Decimal
        + Val1  : Decimal
    }
    class ISO20022.Auth080001.CompareRateBasis3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareReportingLevelType3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareSecuritiesLendingType3 {
        + Val2  : ISO20022.Auth080001.SecuritiesLendingType3Choice
        + Val1  : ISO20022.Auth080001.SecuritiesLendingType3Choice
    }
    ISO20022.Auth080001.CompareSecuritiesLendingType3 *-- ISO20022.Auth080001.SecuritiesLendingType3Choice
    ISO20022.Auth080001.CompareSecuritiesLendingType3 *-- ISO20022.Auth080001.SecuritiesLendingType3Choice
    class ISO20022.Auth080001.CompareSecurityIdentification4 {
        + Val2  : ISO20022.Auth080001.SecurityIdentification26Choice
        + Val1  : ISO20022.Auth080001.SecurityIdentification26Choice
    }
    ISO20022.Auth080001.CompareSecurityIdentification4 *-- ISO20022.Auth080001.SecurityIdentification26Choice
    ISO20022.Auth080001.CompareSecurityIdentification4 *-- ISO20022.Auth080001.SecurityIdentification26Choice
    class ISO20022.Auth080001.CompareSpecialCollateral3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareTerminationOption3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareText2 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareTrueFalseIndicator3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareUnitOfMeasure3 {
        + Val2  : String
        + Val1  : String
    }
    class ISO20022.Auth080001.CompareUnitPrice6 {
        + Val2  : ISO20022.Auth080001.SecuritiesTransactionPrice19Choice
        + Val1  : ISO20022.Auth080001.SecuritiesTransactionPrice19Choice
    }
    ISO20022.Auth080001.CompareUnitPrice6 *-- ISO20022.Auth080001.SecuritiesTransactionPrice19Choice
    ISO20022.Auth080001.CompareUnitPrice6 *-- ISO20022.Auth080001.SecuritiesTransactionPrice19Choice
    class ISO20022.Auth080001.CounterpartyMatchingCriteria4 {
        + CtrPtySd  : ISO20022.Auth080001.CompareCounterpartySide2
        + OthrCtrPty  : ISO20022.Auth080001.CompareOrganisationIdentification7
        + RptgCtrPty  : ISO20022.Auth080001.CompareOrganisationIdentification6
    }
    ISO20022.Auth080001.CounterpartyMatchingCriteria4 *-- ISO20022.Auth080001.CompareCounterpartySide2
    ISO20022.Auth080001.CounterpartyMatchingCriteria4 *-- ISO20022.Auth080001.CompareOrganisationIdentification7
    ISO20022.Auth080001.CounterpartyMatchingCriteria4 *-- ISO20022.Auth080001.CompareOrganisationIdentification6
    class ISO20022.Auth080001.EnergyCommodityCoal1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityDistillates1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityElectricity1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityInterEnergy1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityLightEnd1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityNaturalGas2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityOil2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityOther1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnergyCommodityRenewableEnergy1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnvironmentCommodityOther1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnvironmentalCommodityCarbonRelated1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnvironmentalCommodityEmission2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.EnvironmentalCommodityWeather1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.ExposureType10Code {
        REPO = 
        SLEB = 
        MGLD = 
        SBSC = 
    }
    class ISO20022.Auth080001.FertilizerCommodityAmmonia1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FertilizerCommodityDiammoniumPhosphate1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FertilizerCommodityOther1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FertilizerCommodityPotash1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FertilizerCommoditySulphur1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FertilizerCommodityUrea1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FertilizerCommodityUreaAndAmmoniumNitrate1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FreightCommodityContainerShip1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FreightCommodityDry2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FreightCommodityOther1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.FreightCommodityWet2 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.GenericIdentification175 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Auth080001.IndustrialProductCommodityConstruction1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.IndustrialProductCommodityManufacturing1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.InterestComputationMethod1Code {
        A014 = 
        A013 = 
        A012 = 
        A011 = 
        A010 = 
        A009 = 
        A008 = 
        A007 = 
        A006 = 
        A005 = 
        A004 = 
        A003 = 
        A002 = 
        A001 = 
    }
    class ISO20022.Auth080001.InterestComputationMethodFormat6Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Auth080001.LoanMatchingCriteria9 {
        + UnitOfMeasr  : ISO20022.Auth080001.CompareUnitOfMeasure3
        + LvlTp  : ISO20022.Auth080001.CompareReportingLevelType3
        + ShrtMktValAmt  : ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
        + OutsdngMrgnLnAmt  : ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
        + LndgFee  : ISO20022.Auth080001.ComparePercentageRate3
        + FltgRateAdjstmntDt  : global::System.Collections.Generic.List~ISO20022.Auth080001.CompareDate3~
        + FltgRateAdjstmnt  : global::System.Collections.Generic.List~ISO20022.Auth080001.ComparePercentageRate3~
        + RbtRateBsisPtSprd  : ISO20022.Auth080001.CompareDecimalNumber3
        + FltgRbtRateRstFrqcyVal  : ISO20022.Auth080001.CompareNumber6
        + FltgRbtRateRstFrqcyUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgRbtRatePmtFrqcyVal  : ISO20022.Auth080001.CompareNumber6
        + FltgRbtRatePmtFrqcyUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgRbtRateTermVal  : ISO20022.Auth080001.CompareNumber6
        + FltgRbtRateTermUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgRbtRefRate  : ISO20022.Auth080001.CompareBenchmarkCurveName3
        + FxdRbtRefRate  : ISO20022.Auth080001.ComparePercentageRate3
        + LnVal  : ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
        + AsstTp  : ISO20022.Auth080001.SecurityCommodity7Choice
        + PrncplAmtMtrtyDtAmt  : ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
        + PrncplAmtValDtAmt  : ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
        + MrgnLnAttr  : global::System.Collections.Generic.List~ISO20022.Auth080001.CompareInterestRate1~
        + BsisPtSprd  : ISO20022.Auth080001.CompareDecimalNumber3
        + FltgIntrstRateRstFrqcyVal  : ISO20022.Auth080001.CompareNumber6
        + FltgIntrstRateRstFrqcyUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgIntrstRatePmtFrqcyVal  : ISO20022.Auth080001.CompareNumber5
        + FltgIntrstRatePmtFrqcyUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgIntrstRateTermVal  : ISO20022.Auth080001.CompareNumber5
        + FltgIntrstRateTermUnit  : ISO20022.Auth080001.CompareRateBasis3
        + FltgIntrstRefRate  : ISO20022.Auth080001.CompareBenchmarkCurveName3
        + DayCntBsis  : ISO20022.Auth080001.CompareInterestComputationMethod3
        + FxdIntrstRate  : ISO20022.Auth080001.ComparePercentageRate3
        + TermntnOptn  : ISO20022.Auth080001.CompareTerminationOption3
        + OpnTerm  : ISO20022.Auth080001.CompareTrueFalseIndicator3
        + CollDlvryMtd  : ISO20022.Auth080001.CompareDeliveryMethod3
        + DlvryByVal  : ISO20022.Auth080001.CompareTrueFalseIndicator3
        + GnlColl  : ISO20022.Auth080001.CompareSpecialCollateral3
        + EarlstCallBckDt  : ISO20022.Auth080001.CompareDate3
        + MinNtcePrd  : ISO20022.Auth080001.CompareNumber5
        + MtrtyDt  : ISO20022.Auth080001.CompareDate3
        + ValDt  : ISO20022.Auth080001.CompareDate3
        + ExctnDtTm  : ISO20022.Auth080001.CompareDateTime3
        + MstrAgrmtTp  : ISO20022.Auth080001.CompareAgreementType2
        + TradgVn  : ISO20022.Auth080001.CompareMICIdentifier3
        + CCP  : ISO20022.Auth080001.CompareOrganisationIdentification6
        + ClrDtTm  : ISO20022.Auth080001.CompareDateTime3
        + ClrSts  : ISO20022.Auth080001.CompareClearingStatus3
        + CtrctTp  : ISO20022.Auth080001.CompareExposureType3
        + TermntnDt  : ISO20022.Auth080001.CompareDate3
        + UnqTradIdr  : ISO20022.Auth080001.CompareText2
    }
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareUnitOfMeasure3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareReportingLevelType3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDecimalNumber3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber6
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber6
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber6
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareBenchmarkCurveName3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.SecurityCommodity7Choice
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareInterestRate1
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDecimalNumber3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber6
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber5
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber5
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareRateBasis3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareBenchmarkCurveName3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareInterestComputationMethod3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareTerminationOption3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareTrueFalseIndicator3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDeliveryMethod3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareTrueFalseIndicator3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareSpecialCollateral3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareNumber5
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDateTime3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareAgreementType2
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareMICIdentifier3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareOrganisationIdentification6
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDateTime3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareClearingStatus3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareExposureType3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.LoanMatchingCriteria9 *-- ISO20022.Auth080001.CompareText2
    class ISO20022.Auth080001.MasterAgreement7 {
        + OthrMstrAgrmtDtls  : String
        + Vrsn  : String
        + Tp  : ISO20022.Auth080001.AgreementType2Choice
    }
    ISO20022.Auth080001.MasterAgreement7 *-- ISO20022.Auth080001.AgreementType2Choice
    class ISO20022.Auth080001.MatchingCriteria10 {
        + CollMtchgCrit  : ISO20022.Auth080001.CollateralMatchingCriteria6
        + LnMtchgCrit  : ISO20022.Auth080001.LoanMatchingCriteria9
        + CtrPtyMtchgCrit  : ISO20022.Auth080001.CounterpartyMatchingCriteria4
    }
    ISO20022.Auth080001.MatchingCriteria10 *-- ISO20022.Auth080001.CollateralMatchingCriteria6
    ISO20022.Auth080001.MatchingCriteria10 *-- ISO20022.Auth080001.LoanMatchingCriteria9
    ISO20022.Auth080001.MatchingCriteria10 *-- ISO20022.Auth080001.CounterpartyMatchingCriteria4
    class ISO20022.Auth080001.MetalCommodityNonPrecious1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.MetalCommodityPrecious1 {
        + AddtlSubPdct  : String
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.ModificationLevel1Code {
        TCTN = 
        PSTN = 
    }
    class ISO20022.Auth080001.NaturalPersonIdentification2 {
        + Dmcl  : String
        + Nm  : String
        + Id  : ISO20022.Auth080001.GenericIdentification175
    }
    ISO20022.Auth080001.NaturalPersonIdentification2 *-- ISO20022.Auth080001.GenericIdentification175
    class ISO20022.Auth080001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Auth080001.NotAvailable1Code {
        NTAV = 
    }
    class ISO20022.Auth080001.NumberOfReportsPerStatus4 {
        + DtldSts  : String
        + DtldNbOfRpts  : String
    }
    class ISO20022.Auth080001.OrganisationIdentification15Choice {
        + AnyBIC  : String
        + Othr  : ISO20022.Auth080001.OrganisationIdentification38
        + LEI  : String
    }
    ISO20022.Auth080001.OrganisationIdentification15Choice *-- ISO20022.Auth080001.OrganisationIdentification38
    class ISO20022.Auth080001.OrganisationIdentification38 {
        + Dmcl  : String
        + Nm  : String
        + Id  : ISO20022.Auth080001.GenericIdentification175
    }
    ISO20022.Auth080001.OrganisationIdentification38 *-- ISO20022.Auth080001.GenericIdentification175
    class ISO20022.Auth080001.OtherC10CommodityDeliverable2 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.OtherC10CommodityNonDeliverable2 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PairedReconciled3Code {
        UNPR = 
        RECO = 
        PARD = 
        LNRC = 
        CLRC = 
    }
    class ISO20022.Auth080001.PaperCommodityContainerBoard1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PaperCommodityNewsprint1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PaperCommodityPulp1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PaperCommodityRecoveredPaper1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PaperCommodityRecoveredPaper2 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PartyIdentification236Choice {
        + Ntrl  : ISO20022.Auth080001.NaturalPersonIdentification2
        + Lgl  : ISO20022.Auth080001.OrganisationIdentification15Choice
    }
    ISO20022.Auth080001.PartyIdentification236Choice *-- ISO20022.Auth080001.NaturalPersonIdentification2
    ISO20022.Auth080001.PartyIdentification236Choice *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    class ISO20022.Auth080001.PolypropyleneCommodityOther1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PolypropyleneCommodityPlastic1 {
        + SubPdct  : String
        + BasePdct  : String
    }
    class ISO20022.Auth080001.PriceStatus1Code {
        NOAP = 
        PNDG = 
    }
    class ISO20022.Auth080001.RateBasis1Code {
        YEAR = 
        WEEK = 
        MNTH = 
        DAYS = 
    }
    class ISO20022.Auth080001.ReconciliationMatchedStatus9Choice {
        + NotMtchd  : ISO20022.Auth080001.ReconciliationResult10
        + Mtchd  : String
    }
    ISO20022.Auth080001.ReconciliationMatchedStatus9Choice *-- ISO20022.Auth080001.ReconciliationResult10
    class ISO20022.Auth080001.ReconciliationReport8 {
        + RcncltnSts  : ISO20022.Auth080001.ReconciliationStatus8Choice
        + Modfd  : String
        + TxId  : ISO20022.Auth080001.TradeTransactionIdentification19
        + TechRcrdId  : String
    }
    ISO20022.Auth080001.ReconciliationReport8 *-- ISO20022.Auth080001.ReconciliationStatus8Choice
    ISO20022.Auth080001.ReconciliationReport8 *-- ISO20022.Auth080001.TradeTransactionIdentification19
    class ISO20022.Auth080001.ReconciliationResult10 {
        + MtchgCrit  : ISO20022.Auth080001.MatchingCriteria10
        + CtrPty2  : ISO20022.Auth080001.OrganisationIdentification15Choice
        + CtrPty1  : ISO20022.Auth080001.OrganisationIdentification15Choice
    }
    ISO20022.Auth080001.ReconciliationResult10 *-- ISO20022.Auth080001.MatchingCriteria10
    ISO20022.Auth080001.ReconciliationResult10 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    ISO20022.Auth080001.ReconciliationResult10 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    class ISO20022.Auth080001.ReconciliationStatus8Choice {
        + RptgData  : ISO20022.Auth080001.ReconciliationMatchedStatus9Choice
        + NoRcncltnReqrd  : String
    }
    ISO20022.Auth080001.ReconciliationStatus8Choice *-- ISO20022.Auth080001.ReconciliationMatchedStatus9Choice
    class ISO20022.Auth080001.RepoTerminationOption2Code {
        NOAP = 
        ETSB = 
        EGAE = 
        EGRN = 
    }
    class ISO20022.Auth080001.ReportPeriodActivity1Code {
        NOTX = 
    }
    class ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth080001.SupplementaryData1~
        # RcncltnData  : ISO20022.Auth080001.TradeData34Choice
    }
    ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02 *-- ISO20022.Auth080001.SupplementaryData1
    ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02 *-- ISO20022.Auth080001.TradeData34Choice
    class ISO20022.Auth080001.SecuritiesLendingType3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Auth080001.SecuritiesTransactionPrice19Choice {
        + Othr  : ISO20022.Auth080001.SecuritiesTransactionPrice5
        + PdgPric  : String
        + Dcml  : Decimal
        + Yld  : Decimal
        + Pctg  : Decimal
        + Unit  : Decimal
        + MntryVal  : ISO20022.Auth080001.AmountAndDirection107
    }
    ISO20022.Auth080001.SecuritiesTransactionPrice19Choice *-- ISO20022.Auth080001.SecuritiesTransactionPrice5
    ISO20022.Auth080001.SecuritiesTransactionPrice19Choice *-- ISO20022.Auth080001.AmountAndDirection107
    class ISO20022.Auth080001.SecuritiesTransactionPrice5 {
        + Tp  : String
        + Val  : Decimal
    }
    class ISO20022.Auth080001.Security48 {
        + HrcutOrMrgn  : ISO20022.Auth080001.ComparePercentageRate3
        + AvlblForCollReuse  : ISO20022.Auth080001.CompareTrueFalseIndicator3
        + MktVal  : ISO20022.Auth080001.CompareAmountAndDirection2
        + ExclsvArrgmnt  : ISO20022.Auth080001.CompareTrueFalseIndicator3
        + UnitPric  : ISO20022.Auth080001.CompareUnitPrice6
        + Tp  : global::System.Collections.Generic.List~ISO20022.Auth080001.CompareSecuritiesLendingType3~
        + IssrCtry  : ISO20022.Auth080001.CompareCountryCode3
        + IssrId  : ISO20022.Auth080001.CompareOrganisationIdentification6
        + Mtrty  : ISO20022.Auth080001.CompareDate3
        + Qlty  : ISO20022.Auth080001.CompareCollateralQualityType3
        + NmnlVal  : ISO20022.Auth080001.CompareAmountAndDirection2
        + Qty  : ISO20022.Auth080001.CompareDecimalNumber3
        + ClssfctnTp  : ISO20022.Auth080001.CompareCFIIdentifier3
        + Id  : ISO20022.Auth080001.CompareISINIdentifier4
    }
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.ComparePercentageRate3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareTrueFalseIndicator3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareAmountAndDirection2
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareTrueFalseIndicator3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareUnitPrice6
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareSecuritiesLendingType3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareCountryCode3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareOrganisationIdentification6
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareDate3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareCollateralQualityType3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareAmountAndDirection2
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareDecimalNumber3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareCFIIdentifier3
    ISO20022.Auth080001.Security48 *-- ISO20022.Auth080001.CompareISINIdentifier4
    class ISO20022.Auth080001.SecurityCommodity7Choice {
        + Cmmdty  : global::System.Collections.Generic.List~ISO20022.Auth080001.Commodity42~
        + Scty  : global::System.Collections.Generic.List~ISO20022.Auth080001.Security48~
    }
    ISO20022.Auth080001.SecurityCommodity7Choice *-- ISO20022.Auth080001.Commodity42
    ISO20022.Auth080001.SecurityCommodity7Choice *-- ISO20022.Auth080001.Security48
    class ISO20022.Auth080001.SecurityCommodityCash4 {
        + Csh  : global::System.Collections.Generic.List~ISO20022.Auth080001.CashCompare3~
        + Cmmdty  : global::System.Collections.Generic.List~ISO20022.Auth080001.Commodity42~
        + Scty  : global::System.Collections.Generic.List~ISO20022.Auth080001.Security48~
    }
    ISO20022.Auth080001.SecurityCommodityCash4 *-- ISO20022.Auth080001.CashCompare3
    ISO20022.Auth080001.SecurityCommodityCash4 *-- ISO20022.Auth080001.Commodity42
    ISO20022.Auth080001.SecurityCommodityCash4 *-- ISO20022.Auth080001.Security48
    class ISO20022.Auth080001.SecurityIdentification26Choice {
        + NotAvlbl  : String
        + Id  : String
    }
    class ISO20022.Auth080001.SpecialCollateral1Code {
        SPEC = 
        GENE = 
    }
    class ISO20022.Auth080001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth080001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth080001.SupplementaryData1 *-- ISO20022.Auth080001.SupplementaryDataEnvelope1
    class ISO20022.Auth080001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth080001.TradeData28 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth080001.SupplementaryData1~
        + RcncltnRpt  : global::System.Collections.Generic.List~ISO20022.Auth080001.ReconciliationReport8~
        + PairgRcncltnSts  : global::System.Collections.Generic.List~ISO20022.Auth080001.NumberOfReportsPerStatus4~
    }
    ISO20022.Auth080001.TradeData28 *-- ISO20022.Auth080001.SupplementaryData1
    ISO20022.Auth080001.TradeData28 *-- ISO20022.Auth080001.ReconciliationReport8
    ISO20022.Auth080001.TradeData28 *-- ISO20022.Auth080001.NumberOfReportsPerStatus4
    class ISO20022.Auth080001.TradeData34Choice {
        + Rpt  : global::System.Collections.Generic.List~ISO20022.Auth080001.TradeData28~
        + DataSetActn  : String
    }
    ISO20022.Auth080001.TradeData34Choice *-- ISO20022.Auth080001.TradeData28
    class ISO20022.Auth080001.TradeTransactionIdentification19 {
        + TrptyAgt  : ISO20022.Auth080001.OrganisationIdentification15Choice
        + AgtLndr  : ISO20022.Auth080001.OrganisationIdentification15Choice
        + MstrAgrmt  : ISO20022.Auth080001.MasterAgreement7
        + UnqTradIdr  : String
        + NttyRspnsblForRpt  : ISO20022.Auth080001.OrganisationIdentification15Choice
        + OthrCtrPty  : ISO20022.Auth080001.PartyIdentification236Choice
        + RptgCtrPty  : ISO20022.Auth080001.OrganisationIdentification15Choice
    }
    ISO20022.Auth080001.TradeTransactionIdentification19 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    ISO20022.Auth080001.TradeTransactionIdentification19 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    ISO20022.Auth080001.TradeTransactionIdentification19 *-- ISO20022.Auth080001.MasterAgreement7
    ISO20022.Auth080001.TradeTransactionIdentification19 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    ISO20022.Auth080001.TradeTransactionIdentification19 *-- ISO20022.Auth080001.PartyIdentification236Choice
    ISO20022.Auth080001.TradeTransactionIdentification19 *-- ISO20022.Auth080001.OrganisationIdentification15Choice
    class ISO20022.Auth080001.UnitOfMeasure11Code {
        USQA = 
        GGEU = 
        TOCD = 
        DGEU = 
        PWRD = 
        IPNT = 
        UCWT = 
        OZTR = 
        MBTU = 
        MIBA = 
        TONE = 
        MWYC = 
        MMOC = 
        MWMC = 
        MWHC = 
        MWHO = 
        MWDC = 
        KWYC = 
        KWMC = 
        KMOC = 
        KWHC = 
        KWHO = 
        KWDC = 
        HUWG = 
        ENVO = 
        ENVC = 
        DMET = 
        DAYS = 
        CBME = 
        PUND = 
        LITR = 
        CELI = 
        MILI = 
        SQKI = 
        HECT = 
        SCMT = 
        SMIL = 
        ARES = 
        ACRE = 
        SQYA = 
        KMET = 
        MMET = 
        USGA = 
        GBQA = 
        USPI = 
        GBPI = 
        USOU = 
        GBOU = 
        SQMI = 
        SQFO = 
        SQIN = 
        MILE = 
        FOOT = 
        SMET = 
        CMET = 
        GRAM = 
        GBGA = 
        YARD = 
        INCH = 
        METR = 
        TONS = 
        PIEC = 
        KILO = 
        CLRT = 
        CEER = 
        BUSL = 
        BDFT = 
        BCUF = 
        BARL = 
        ACCY = 
        ALOW = 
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

## Value ISO20022.Auth080001.ActiveOrHistoricCurrencyAnd20DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth080001.AgreementType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Tp))|

---

## Value ISO20022.Auth080001.AgreementType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Tp))|

---

## Value ISO20022.Auth080001.AgriculturalCommodityDairy1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityForestry1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityGrain2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityLiveStock1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityOilSeed1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityOliveOil2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommodityPotato1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommoditySeafood1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AgriculturalCommoditySoft1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AmountAndDirection107


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Auth080001.ActiveOrHistoricCurrencyAnd20DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Auth080001.AmountAndDirection53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Auth080001.AssetClassCommodity5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.AssetClassCommodityOther1||XmlElement()||
|+|OffclEcnmcSttstcs|ISO20022.Auth080001.AssetClassCommodityOfficialEconomicStatistics1||XmlElement()||
|+|MultiCmmdtyExtc|ISO20022.Auth080001.AssetClassCommodityMultiCommodityExotic1||XmlElement()||
|+|Infltn|ISO20022.Auth080001.AssetClassCommodityInflation1||XmlElement()||
|+|Plprpln|ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice||XmlElement()||
|+|Ppr|ISO20022.Auth080001.AssetClassCommodityPaper3Choice||XmlElement()||
|+|OthrC10|ISO20022.Auth080001.AssetClassCommodityOtherC102Choice||XmlElement()||
|+|Metl|ISO20022.Auth080001.AssetClassCommodityMetal1Choice||XmlElement()||
|+|IndstrlPdct|ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice||XmlElement()||
|+|Frght|ISO20022.Auth080001.AssetClassCommodityFreight3Choice||XmlElement()||
|+|Frtlzr|ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice||XmlElement()||
|+|Envttl|ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice||XmlElement()||
|+|Nrgy|ISO20022.Auth080001.AssetClassCommodityEnergy2Choice||XmlElement()||
|+|Agrcltrl|ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(OffclEcnmcSttstcs),validElement(MultiCmmdtyExtc),validElement(Infltn),validElement(Plprpln),validElement(Ppr),validElement(OthrC10),validElement(Metl),validElement(IndstrlPdct),validElement(Frght),validElement(Frtlzr),validElement(Envttl),validElement(Nrgy),validElement(Agrcltrl),validChoice(Othr,OffclEcnmcSttstcs,MultiCmmdtyExtc,Infltn,Plprpln,Ppr,OthrC10,Metl,IndstrlPdct,Frght,Frtlzr,Envttl,Nrgy,Agrcltrl))|

---

## Value ISO20022.Auth080001.AssetClassCommodityAgricultural5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.AgriculturalCommodityOther1||XmlElement()||
|+|Grn|ISO20022.Auth080001.AgriculturalCommodityGrain2||XmlElement()||
|+|LiveStock|ISO20022.Auth080001.AgriculturalCommodityLiveStock1||XmlElement()||
|+|Sfd|ISO20022.Auth080001.AgriculturalCommoditySeafood1||XmlElement()||
|+|Frstry|ISO20022.Auth080001.AgriculturalCommodityForestry1||XmlElement()||
|+|Dairy|ISO20022.Auth080001.AgriculturalCommodityDairy1||XmlElement()||
|+|OlvOil|ISO20022.Auth080001.AgriculturalCommodityOliveOil2||XmlElement()||
|+|Ptt|ISO20022.Auth080001.AgriculturalCommodityPotato1||XmlElement()||
|+|Soft|ISO20022.Auth080001.AgriculturalCommoditySoft1||XmlElement()||
|+|GrnOilSeed|ISO20022.Auth080001.AgriculturalCommodityOilSeed1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(Grn),validElement(LiveStock),validElement(Sfd),validElement(Frstry),validElement(Dairy),validElement(OlvOil),validElement(Ptt),validElement(Soft),validElement(GrnOilSeed),validChoice(Othr,Grn,LiveStock,Sfd,Frstry,Dairy,OlvOil,Ptt,Soft,GrnOilSeed))|

---

## Value ISO20022.Auth080001.AssetClassCommodityEnergy2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.EnergyCommodityOther1||XmlElement()||
|+|Dstllts|ISO20022.Auth080001.EnergyCommodityDistillates1||XmlElement()||
|+|LghtEnd|ISO20022.Auth080001.EnergyCommodityLightEnd1||XmlElement()||
|+|RnwblNrgy|ISO20022.Auth080001.EnergyCommodityRenewableEnergy1||XmlElement()||
|+|IntrNrgy|ISO20022.Auth080001.EnergyCommodityInterEnergy1||XmlElement()||
|+|Coal|ISO20022.Auth080001.EnergyCommodityCoal1||XmlElement()||
|+|Oil|ISO20022.Auth080001.EnergyCommodityOil2||XmlElement()||
|+|NtrlGas|ISO20022.Auth080001.EnergyCommodityNaturalGas2||XmlElement()||
|+|Elctrcty|ISO20022.Auth080001.EnergyCommodityElectricity1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(Dstllts),validElement(LghtEnd),validElement(RnwblNrgy),validElement(IntrNrgy),validElement(Coal),validElement(Oil),validElement(NtrlGas),validElement(Elctrcty),validChoice(Othr,Dstllts,LghtEnd,RnwblNrgy,IntrNrgy,Coal,Oil,NtrlGas,Elctrcty))|

---

## Value ISO20022.Auth080001.AssetClassCommodityEnvironmental2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.EnvironmentCommodityOther1||XmlElement()||
|+|CrbnRltd|ISO20022.Auth080001.EnvironmentalCommodityCarbonRelated1||XmlElement()||
|+|Wthr|ISO20022.Auth080001.EnvironmentalCommodityWeather1||XmlElement()||
|+|Emssns|ISO20022.Auth080001.EnvironmentalCommodityEmission2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(CrbnRltd),validElement(Wthr),validElement(Emssns),validChoice(Othr,CrbnRltd,Wthr,Emssns))|

---

## Value ISO20022.Auth080001.AssetClassCommodityFertilizer3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.FertilizerCommodityOther1||XmlElement()||
|+|UreaAndAmmnmNtrt|ISO20022.Auth080001.FertilizerCommodityUreaAndAmmoniumNitrate1||XmlElement()||
|+|Urea|ISO20022.Auth080001.FertilizerCommodityUrea1||XmlElement()||
|+|Slphr|ISO20022.Auth080001.FertilizerCommoditySulphur1||XmlElement()||
|+|Ptsh|ISO20022.Auth080001.FertilizerCommodityPotash1||XmlElement()||
|+|DmmnmPhspht|ISO20022.Auth080001.FertilizerCommodityDiammoniumPhosphate1||XmlElement()||
|+|Ammn|ISO20022.Auth080001.FertilizerCommodityAmmonia1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(UreaAndAmmnmNtrt),validElement(Urea),validElement(Slphr),validElement(Ptsh),validElement(DmmnmPhspht),validElement(Ammn),validChoice(Othr,UreaAndAmmnmNtrt,Urea,Slphr,Ptsh,DmmnmPhspht,Ammn))|

---

## Value ISO20022.Auth080001.AssetClassCommodityFreight3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.FreightCommodityOther1||XmlElement()||
|+|CntnrShip|ISO20022.Auth080001.FreightCommodityContainerShip1||XmlElement()||
|+|Wet|ISO20022.Auth080001.FreightCommodityWet2||XmlElement()||
|+|Dry|ISO20022.Auth080001.FreightCommodityDry2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(CntnrShip),validElement(Wet),validElement(Dry),validChoice(Othr,CntnrShip,Wet,Dry))|

---

## Value ISO20022.Auth080001.AssetClassCommodityIndustrialProduct1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Manfctg|ISO20022.Auth080001.IndustrialProductCommodityManufacturing1||XmlElement()||
|+|Cnstrctn|ISO20022.Auth080001.IndustrialProductCommodityConstruction1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Manfctg),validElement(Cnstrctn),validChoice(Manfctg,Cnstrctn))|

---

## Value ISO20022.Auth080001.AssetClassCommodityInflation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AssetClassCommodityMetal1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcs|ISO20022.Auth080001.MetalCommodityPrecious1||XmlElement()||
|+|NonPrcs|ISO20022.Auth080001.MetalCommodityNonPrecious1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prcs),validElement(NonPrcs),validChoice(Prcs,NonPrcs))|

---

## Value ISO20022.Auth080001.AssetClassCommodityMultiCommodityExotic1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AssetClassCommodityOfficialEconomicStatistics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AssetClassCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.AssetClassCommodityOtherC102Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NonDlvrbl|ISO20022.Auth080001.OtherC10CommodityNonDeliverable2||XmlElement()||
|+|Dlvrbl|ISO20022.Auth080001.OtherC10CommodityDeliverable2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NonDlvrbl),validElement(Dlvrbl),validChoice(NonDlvrbl,Dlvrbl))|

---

## Value ISO20022.Auth080001.AssetClassCommodityPaper3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.PaperCommodityRecoveredPaper2||XmlElement()||
|+|RcvrdPpr|ISO20022.Auth080001.PaperCommodityRecoveredPaper1||XmlElement()||
|+|Pulp|ISO20022.Auth080001.PaperCommodityPulp1||XmlElement()||
|+|Nwsprnt|ISO20022.Auth080001.PaperCommodityNewsprint1||XmlElement()||
|+|CntnrBrd|ISO20022.Auth080001.PaperCommodityContainerBoard1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(RcvrdPpr),validElement(Pulp),validElement(Nwsprnt),validElement(CntnrBrd),validChoice(Othr,RcvrdPpr,Pulp,Nwsprnt,CntnrBrd))|

---

## Value ISO20022.Auth080001.AssetClassCommodityPolypropylene3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.PolypropyleneCommodityOther1||XmlElement()||
|+|Plstc|ISO20022.Auth080001.PolypropyleneCommodityPlastic1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(Plstc),validChoice(Othr,Plstc))|

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType10Code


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

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SLVR|Int32||XmlEnum("""SLVR""")||
||PTNM|Int32||XmlEnum("""PTNM""")||
||PLDM|Int32||XmlEnum("""PLDM""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||GOLD|Int32||XmlEnum("""GOLD""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RICE|Int32||XmlEnum("""RICE""")||
||CORN|Int32||XmlEnum("""CORN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||RPSD|Int32||XmlEnum("""RPSD""")||
||SOYB|Int32||XmlEnum("""SOYB""")||
||FWHT|Int32||XmlEnum("""FWHT""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType29Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LAMP|Int32||XmlEnum("""LAMP""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||WHSG|Int32||XmlEnum("""WHSG""")||
||BRWN|Int32||XmlEnum("""BRWN""")||
||CCOA|Int32||XmlEnum("""CCOA""")||
||ROBU|Int32||XmlEnum("""ROBU""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType30Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MWHT|Int32||XmlEnum("""MWHT""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType31Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||NBPG|Int32||XmlEnum("""NBPG""")||
||TTFG|Int32||XmlEnum("""TTFG""")||
||NCGG|Int32||XmlEnum("""NCGG""")||
||LNGG|Int32||XmlEnum("""LNGG""")||
||GASP|Int32||XmlEnum("""GASP""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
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

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||DBCR|Int32||XmlEnum("""DBCR""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType34Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||TNKR|Int32||XmlEnum("""TNKR""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFP|Int32||XmlEnum("""OFFP""")||
||PKLD|Int32||XmlEnum("""PKLD""")||
||FITR|Int32||XmlEnum("""FITR""")||
||BSLD|Int32||XmlEnum("""BSLD""")||

---

## Enum ISO20022.Auth080001.AssetClassDetailedSubProductType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||EUAA|Int32||XmlEnum("""EUAA""")||
||EUAE|Int32||XmlEnum("""EUAE""")||
||ERUE|Int32||XmlEnum("""ERUE""")||
||CERE|Int32||XmlEnum("""CERE""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHC|Int32||XmlEnum("""OTHC""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFL|Int32||XmlEnum("""INFL""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MCEX|Int32||XmlEnum("""MCEX""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OEST|Int32||XmlEnum("""OEST""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGRI|Int32||XmlEnum("""AGRI""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRGY|Int32||XmlEnum("""NRGY""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENVR|Int32||XmlEnum("""ENVR""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRGT|Int32||XmlEnum("""FRGT""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRTL|Int32||XmlEnum("""FRTL""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INDP|Int32||XmlEnum("""INDP""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||METL|Int32||XmlEnum("""METL""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PAPR|Int32||XmlEnum("""PAPR""")||

---

## Enum ISO20022.Auth080001.AssetClassProductType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POLY|Int32||XmlEnum("""POLY""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EMIS|Int32||XmlEnum("""EMIS""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NPRM|Int32||XmlEnum("""NPRM""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRME|Int32||XmlEnum("""PRME""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PLST|Int32||XmlEnum("""PLST""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GROS|Int32||XmlEnum("""GROS""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DIRY|Int32||XmlEnum("""DIRY""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType21Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRST|Int32||XmlEnum("""FRST""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType22Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LSTK|Int32||XmlEnum("""LSTK""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType23Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SEAF|Int32||XmlEnum("""SEAF""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType24Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COAL|Int32||XmlEnum("""COAL""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType25Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DIST|Int32||XmlEnum("""DIST""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType26Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INRG|Int32||XmlEnum("""INRG""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType27Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LGHT|Int32||XmlEnum("""LGHT""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType28Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RNNG|Int32||XmlEnum("""RNNG""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType29Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRBR|Int32||XmlEnum("""CRBR""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SOFT|Int32||XmlEnum("""SOFT""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType30Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WTHR|Int32||XmlEnum("""WTHR""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType31Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DRYF|Int32||XmlEnum("""DRYF""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WETF|Int32||XmlEnum("""WETF""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CSTR|Int32||XmlEnum("""CSTR""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType34Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MFTG|Int32||XmlEnum("""MFTG""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType35Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBRD|Int32||XmlEnum("""CBRD""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType36Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NSPT|Int32||XmlEnum("""NSPT""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType37Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PULP|Int32||XmlEnum("""PULP""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType38Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RCVP|Int32||XmlEnum("""RCVP""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType39Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AMMO|Int32||XmlEnum("""AMMO""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OOLI|Int32||XmlEnum("""OOLI""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType40Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DAPH|Int32||XmlEnum("""DAPH""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType41Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PTSH|Int32||XmlEnum("""PTSH""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType42Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SLPH|Int32||XmlEnum("""SLPH""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType43Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UREA|Int32||XmlEnum("""UREA""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType44Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UAAN|Int32||XmlEnum("""UAAN""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType45Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POTA|Int32||XmlEnum("""POTA""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType46Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CSHP|Int32||XmlEnum("""CSHP""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType47Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVR|Int32||XmlEnum("""DLVR""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType48Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NDLV|Int32||XmlEnum("""NDLV""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType49Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GRIN|Int32||XmlEnum("""GRIN""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ELEC|Int32||XmlEnum("""ELEC""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NGAS|Int32||XmlEnum("""NGAS""")||

---

## Enum ISO20022.Auth080001.AssetClassSubProductType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OILP|Int32||XmlEnum("""OILP""")||

---

## Value ISO20022.Auth080001.BenchmarkCurveName10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Indx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Nm,Indx))|

---

## Enum ISO20022.Auth080001.BenchmarkCurveName3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SONA|Int32||XmlEnum("""SONA""")||
||SOFR|Int32||XmlEnum("""SOFR""")||
||WIBO|Int32||XmlEnum("""WIBO""")||
||TREA|Int32||XmlEnum("""TREA""")||
||TIBO|Int32||XmlEnum("""TIBO""")||
||TLBO|Int32||XmlEnum("""TLBO""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||STBO|Int32||XmlEnum("""STBO""")||
||PRBO|Int32||XmlEnum("""PRBO""")||
||PFAN|Int32||XmlEnum("""PFAN""")||
||NIBO|Int32||XmlEnum("""NIBO""")||
||MAAA|Int32||XmlEnum("""MAAA""")||
||MOSP|Int32||XmlEnum("""MOSP""")||
||LIBO|Int32||XmlEnum("""LIBO""")||
||LIBI|Int32||XmlEnum("""LIBI""")||
||JIBA|Int32||XmlEnum("""JIBA""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||GCFR|Int32||XmlEnum("""GCFR""")||
||FUSW|Int32||XmlEnum("""FUSW""")||
||EUCH|Int32||XmlEnum("""EUCH""")||
||EUUS|Int32||XmlEnum("""EUUS""")||
||EURI|Int32||XmlEnum("""EURI""")||
||EONS|Int32||XmlEnum("""EONS""")||
||EONA|Int32||XmlEnum("""EONA""")||
||CIBO|Int32||XmlEnum("""CIBO""")||
||CDOR|Int32||XmlEnum("""CDOR""")||
||BUBO|Int32||XmlEnum("""BUBO""")||
||BBSW|Int32||XmlEnum("""BBSW""")||
||ESTR|Int32||XmlEnum("""ESTR""")||

---

## Value ISO20022.Auth080001.CashCompare3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HrcutOrMrgn|ISO20022.Auth080001.ComparePercentageRate3||XmlElement()||
|+|Val|ISO20022.Auth080001.CompareAmountAndDirection2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(HrcutOrMrgn),validElement(Val))|

---

## Value ISO20022.Auth080001.Cleared4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NonClrd|String||XmlElement()||
|+|Clrd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(NonClrd,Clrd))|

---

## Enum ISO20022.Auth080001.CollateralDeliveryMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TTCA|Int32||XmlEnum("""TTCA""")||
||SIUR|Int32||XmlEnum("""SIUR""")||
||SICA|Int32||XmlEnum("""SICA""")||

---

## Value ISO20022.Auth080001.CollateralMatchingCriteria6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BsktIdr|ISO20022.Auth080001.CompareSecurityIdentification4||XmlElement()||
|+|AsstTp|ISO20022.Auth080001.SecurityCommodityCash4||XmlElement()||
|+|CollValDt|ISO20022.Auth080001.CompareDate3||XmlElement()||
|+|NetXpsrCollstnInd|ISO20022.Auth080001.CompareTrueFalseIndicator3||XmlElement()||
|+|UncollsdFlg|ISO20022.Auth080001.CompareTrueFalseIndicator3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BsktIdr),validElement(AsstTp),validElement(CollValDt),validElement(NetXpsrCollstnInd),validElement(UncollsdFlg))|

---

## Enum ISO20022.Auth080001.CollateralQualityType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOAP|Int32||XmlEnum("""NOAP""")||
||NOTR|Int32||XmlEnum("""NOTR""")||
||NIVG|Int32||XmlEnum("""NIVG""")||
||INVG|Int32||XmlEnum("""INVG""")||

---

## Enum ISO20022.Auth080001.CollateralRole1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||GIVE|Int32||XmlEnum("""GIVE""")||

---

## Value ISO20022.Auth080001.Commodity42


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfMeasr|ISO20022.Auth080001.CompareUnitOfMeasure3||XmlElement()||
|+|MktVal|ISO20022.Auth080001.CompareAmountAndDirection2||XmlElement()||
|+|UnitPric|ISO20022.Auth080001.CompareUnitPrice6||XmlElement()||
|+|Qty|ISO20022.Auth080001.CompareDecimalNumber3||XmlElement()||
|+|Clssfctn|ISO20022.Auth080001.CompareCommodityAssetClass3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UnitOfMeasr),validElement(MktVal),validElement(UnitPric),validElement(Qty),validElement(Clssfctn))|

---

## Value ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Val1|ISO20022.Auth080001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareAgreementType2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.AgreementType1Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.AgreementType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareAmountAndDirection1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.AmountAndDirection53||XmlElement()||
|+|Val1|ISO20022.Auth080001.AmountAndDirection53||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareAmountAndDirection2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.AmountAndDirection53||XmlElement()||
|+|Val1|ISO20022.Auth080001.AmountAndDirection53||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareBenchmarkCurveName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.BenchmarkCurveName10Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.BenchmarkCurveName10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareCFIIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Val2""",Val2,"""[A-Z]{6,6}"""),validPattern("""Val1""",Val1,"""[A-Z]{6,6}"""))|

---

## Value ISO20022.Auth080001.CompareClearingStatus3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.Cleared4Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.Cleared4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareCollateralQualityType3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareCommodityAssetClass3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.AssetClassCommodity5Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.AssetClassCommodity5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareCounterpartySide2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareCountryCode3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Val2""",Val2,"""[A-Z]{2,2}"""),validPattern("""Val1""",Val1,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Auth080001.CompareDate3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|DateTime||XmlElement()||
|+|Val1|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareDateTime3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|DateTime||XmlElement()||
|+|Val1|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareDecimalNumber3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|Decimal||XmlElement()||
|+|Val1|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareDeliveryMethod3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareExposureType3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareISINIdentifier4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Val2""",Val2,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validPattern("""Val1""",Val1,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Auth080001.CompareInterestComputationMethod3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.InterestComputationMethodFormat6Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.InterestComputationMethodFormat6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareInterestRate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BsisPtSprd|ISO20022.Auth080001.CompareDecimalNumber3||XmlElement()||
|+|FltgIntrstRateRstFrqcyVal|ISO20022.Auth080001.CompareNumber6||XmlElement()||
|+|FltgIntrstRateRstFrqcyUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgIntrstRatePmtFrqcyVal|ISO20022.Auth080001.CompareNumber5||XmlElement()||
|+|FltgIntrstRatePmtFrqcyUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgIntrstRateTermVal|ISO20022.Auth080001.CompareNumber5||XmlElement()||
|+|FltgIntrstRateTermUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgIntrstRefRate|ISO20022.Auth080001.CompareBenchmarkCurveName3||XmlElement()||
|+|DayCntBsis|ISO20022.Auth080001.CompareInterestComputationMethod3||XmlElement()||
|+|FxdIntrstRate|ISO20022.Auth080001.ComparePercentageRate3||XmlElement()||
|+|MrgnLnAmt|ISO20022.Auth080001.CompareAmountAndDirection1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BsisPtSprd),validElement(FltgIntrstRateRstFrqcyVal),validElement(FltgIntrstRateRstFrqcyUnit),validElement(FltgIntrstRatePmtFrqcyVal),validElement(FltgIntrstRatePmtFrqcyUnit),validElement(FltgIntrstRateTermVal),validElement(FltgIntrstRateTermUnit),validElement(FltgIntrstRefRate),validElement(DayCntBsis),validElement(FxdIntrstRate),validElement(MrgnLnAmt))|

---

## Value ISO20022.Auth080001.CompareMICIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Val2""",Val2,"""[A-Z0-9]{4,4}"""),validPattern("""Val1""",Val1,"""[A-Z0-9]{4,4}"""))|

---

## Value ISO20022.Auth080001.CompareNumber5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|Decimal||XmlElement()||
|+|Val1|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareNumber6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|Decimal||XmlElement()||
|+|Val1|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareOrganisationIdentification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareOrganisationIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.PartyIdentification236Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.PartyIdentification236Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.ComparePercentageRate3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|Decimal||XmlElement()||
|+|Val1|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareRateBasis3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareReportingLevelType3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareSecuritiesLendingType3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.SecuritiesLendingType3Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.SecuritiesLendingType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareSecurityIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.SecurityIdentification26Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.SecurityIdentification26Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CompareSpecialCollateral3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareTerminationOption3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareText2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareTrueFalseIndicator3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareUnitOfMeasure3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|String||XmlElement()||
|+|Val1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.CompareUnitPrice6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val2|ISO20022.Auth080001.SecuritiesTransactionPrice19Choice||XmlElement()||
|+|Val1|ISO20022.Auth080001.SecuritiesTransactionPrice19Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val2),validElement(Val1))|

---

## Value ISO20022.Auth080001.CounterpartyMatchingCriteria4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtrPtySd|ISO20022.Auth080001.CompareCounterpartySide2||XmlElement()||
|+|OthrCtrPty|ISO20022.Auth080001.CompareOrganisationIdentification7||XmlElement()||
|+|RptgCtrPty|ISO20022.Auth080001.CompareOrganisationIdentification6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtrPtySd),validElement(OthrCtrPty),validElement(RptgCtrPty))|

---

## Type ISO20022.Auth080001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesFincgRptgRcncltnStsAdvc|ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesFincgRptgRcncltnStsAdvc))|

---

## Value ISO20022.Auth080001.EnergyCommodityCoal1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityDistillates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityElectricity1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityInterEnergy1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityLightEnd1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityNaturalGas2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityOil2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnergyCommodityRenewableEnergy1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnvironmentCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnvironmentalCommodityCarbonRelated1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnvironmentalCommodityEmission2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.EnvironmentalCommodityWeather1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth080001.ExposureType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REPO|Int32||XmlEnum("""REPO""")||
||SLEB|Int32||XmlEnum("""SLEB""")||
||MGLD|Int32||XmlEnum("""MGLD""")||
||SBSC|Int32||XmlEnum("""SBSC""")||

---

## Value ISO20022.Auth080001.FertilizerCommodityAmmonia1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FertilizerCommodityDiammoniumPhosphate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FertilizerCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FertilizerCommodityPotash1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FertilizerCommoditySulphur1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FertilizerCommodityUrea1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FertilizerCommodityUreaAndAmmoniumNitrate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FreightCommodityContainerShip1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FreightCommodityDry2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FreightCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.FreightCommodityWet2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.GenericIdentification175


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.IndustrialProductCommodityConstruction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.IndustrialProductCommodityManufacturing1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth080001.InterestComputationMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||A014|Int32||XmlEnum("""A014""")||
||A013|Int32||XmlEnum("""A013""")||
||A012|Int32||XmlEnum("""A012""")||
||A011|Int32||XmlEnum("""A011""")||
||A010|Int32||XmlEnum("""A010""")||
||A009|Int32||XmlEnum("""A009""")||
||A008|Int32||XmlEnum("""A008""")||
||A007|Int32||XmlEnum("""A007""")||
||A006|Int32||XmlEnum("""A006""")||
||A005|Int32||XmlEnum("""A005""")||
||A004|Int32||XmlEnum("""A004""")||
||A003|Int32||XmlEnum("""A003""")||
||A002|Int32||XmlEnum("""A002""")||
||A001|Int32||XmlEnum("""A001""")||

---

## Value ISO20022.Auth080001.InterestComputationMethodFormat6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Auth080001.LoanMatchingCriteria9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfMeasr|ISO20022.Auth080001.CompareUnitOfMeasure3||XmlElement()||
|+|LvlTp|ISO20022.Auth080001.CompareReportingLevelType3||XmlElement()||
|+|ShrtMktValAmt|ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3||XmlElement()||
|+|OutsdngMrgnLnAmt|ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3||XmlElement()||
|+|LndgFee|ISO20022.Auth080001.ComparePercentageRate3||XmlElement()||
|+|FltgRateAdjstmntDt|global::System.Collections.Generic.List<ISO20022.Auth080001.CompareDate3>||XmlElement()||
|+|FltgRateAdjstmnt|global::System.Collections.Generic.List<ISO20022.Auth080001.ComparePercentageRate3>||XmlElement()||
|+|RbtRateBsisPtSprd|ISO20022.Auth080001.CompareDecimalNumber3||XmlElement()||
|+|FltgRbtRateRstFrqcyVal|ISO20022.Auth080001.CompareNumber6||XmlElement()||
|+|FltgRbtRateRstFrqcyUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgRbtRatePmtFrqcyVal|ISO20022.Auth080001.CompareNumber6||XmlElement()||
|+|FltgRbtRatePmtFrqcyUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgRbtRateTermVal|ISO20022.Auth080001.CompareNumber6||XmlElement()||
|+|FltgRbtRateTermUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgRbtRefRate|ISO20022.Auth080001.CompareBenchmarkCurveName3||XmlElement()||
|+|FxdRbtRefRate|ISO20022.Auth080001.ComparePercentageRate3||XmlElement()||
|+|LnVal|ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3||XmlElement()||
|+|AsstTp|ISO20022.Auth080001.SecurityCommodity7Choice||XmlElement()||
|+|PrncplAmtMtrtyDtAmt|ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3||XmlElement()||
|+|PrncplAmtValDtAmt|ISO20022.Auth080001.CompareActiveOrHistoricCurrencyAndAmount3||XmlElement()||
|+|MrgnLnAttr|global::System.Collections.Generic.List<ISO20022.Auth080001.CompareInterestRate1>||XmlElement()||
|+|BsisPtSprd|ISO20022.Auth080001.CompareDecimalNumber3||XmlElement()||
|+|FltgIntrstRateRstFrqcyVal|ISO20022.Auth080001.CompareNumber6||XmlElement()||
|+|FltgIntrstRateRstFrqcyUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgIntrstRatePmtFrqcyVal|ISO20022.Auth080001.CompareNumber5||XmlElement()||
|+|FltgIntrstRatePmtFrqcyUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgIntrstRateTermVal|ISO20022.Auth080001.CompareNumber5||XmlElement()||
|+|FltgIntrstRateTermUnit|ISO20022.Auth080001.CompareRateBasis3||XmlElement()||
|+|FltgIntrstRefRate|ISO20022.Auth080001.CompareBenchmarkCurveName3||XmlElement()||
|+|DayCntBsis|ISO20022.Auth080001.CompareInterestComputationMethod3||XmlElement()||
|+|FxdIntrstRate|ISO20022.Auth080001.ComparePercentageRate3||XmlElement()||
|+|TermntnOptn|ISO20022.Auth080001.CompareTerminationOption3||XmlElement()||
|+|OpnTerm|ISO20022.Auth080001.CompareTrueFalseIndicator3||XmlElement()||
|+|CollDlvryMtd|ISO20022.Auth080001.CompareDeliveryMethod3||XmlElement()||
|+|DlvryByVal|ISO20022.Auth080001.CompareTrueFalseIndicator3||XmlElement()||
|+|GnlColl|ISO20022.Auth080001.CompareSpecialCollateral3||XmlElement()||
|+|EarlstCallBckDt|ISO20022.Auth080001.CompareDate3||XmlElement()||
|+|MinNtcePrd|ISO20022.Auth080001.CompareNumber5||XmlElement()||
|+|MtrtyDt|ISO20022.Auth080001.CompareDate3||XmlElement()||
|+|ValDt|ISO20022.Auth080001.CompareDate3||XmlElement()||
|+|ExctnDtTm|ISO20022.Auth080001.CompareDateTime3||XmlElement()||
|+|MstrAgrmtTp|ISO20022.Auth080001.CompareAgreementType2||XmlElement()||
|+|TradgVn|ISO20022.Auth080001.CompareMICIdentifier3||XmlElement()||
|+|CCP|ISO20022.Auth080001.CompareOrganisationIdentification6||XmlElement()||
|+|ClrDtTm|ISO20022.Auth080001.CompareDateTime3||XmlElement()||
|+|ClrSts|ISO20022.Auth080001.CompareClearingStatus3||XmlElement()||
|+|CtrctTp|ISO20022.Auth080001.CompareExposureType3||XmlElement()||
|+|TermntnDt|ISO20022.Auth080001.CompareDate3||XmlElement()||
|+|UnqTradIdr|ISO20022.Auth080001.CompareText2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UnitOfMeasr),validElement(LvlTp),validElement(ShrtMktValAmt),validElement(OutsdngMrgnLnAmt),validElement(LndgFee),validList("""FltgRateAdjstmntDt""",FltgRateAdjstmntDt),validElement(FltgRateAdjstmntDt),validList("""FltgRateAdjstmnt""",FltgRateAdjstmnt),validElement(FltgRateAdjstmnt),validElement(RbtRateBsisPtSprd),validElement(FltgRbtRateRstFrqcyVal),validElement(FltgRbtRateRstFrqcyUnit),validElement(FltgRbtRatePmtFrqcyVal),validElement(FltgRbtRatePmtFrqcyUnit),validElement(FltgRbtRateTermVal),validElement(FltgRbtRateTermUnit),validElement(FltgRbtRefRate),validElement(FxdRbtRefRate),validElement(LnVal),validElement(AsstTp),validElement(PrncplAmtMtrtyDtAmt),validElement(PrncplAmtValDtAmt),validList("""MrgnLnAttr""",MrgnLnAttr),validElement(MrgnLnAttr),validElement(BsisPtSprd),validElement(FltgIntrstRateRstFrqcyVal),validElement(FltgIntrstRateRstFrqcyUnit),validElement(FltgIntrstRatePmtFrqcyVal),validElement(FltgIntrstRatePmtFrqcyUnit),validElement(FltgIntrstRateTermVal),validElement(FltgIntrstRateTermUnit),validElement(FltgIntrstRefRate),validElement(DayCntBsis),validElement(FxdIntrstRate),validElement(TermntnOptn),validElement(OpnTerm),validElement(CollDlvryMtd),validElement(DlvryByVal),validElement(GnlColl),validElement(EarlstCallBckDt),validElement(MinNtcePrd),validElement(MtrtyDt),validElement(ValDt),validElement(ExctnDtTm),validElement(MstrAgrmtTp),validElement(TradgVn),validElement(CCP),validElement(ClrDtTm),validElement(ClrSts),validElement(CtrctTp),validElement(TermntnDt),validElement(UnqTradIdr))|

---

## Value ISO20022.Auth080001.MasterAgreement7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrMstrAgrmtDtls|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|Tp|ISO20022.Auth080001.AgreementType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Auth080001.MatchingCriteria10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollMtchgCrit|ISO20022.Auth080001.CollateralMatchingCriteria6||XmlElement()||
|+|LnMtchgCrit|ISO20022.Auth080001.LoanMatchingCriteria9||XmlElement()||
|+|CtrPtyMtchgCrit|ISO20022.Auth080001.CounterpartyMatchingCriteria4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollMtchgCrit),validElement(LnMtchgCrit),validElement(CtrPtyMtchgCrit))|

---

## Value ISO20022.Auth080001.MetalCommodityNonPrecious1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.MetalCommodityPrecious1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSubPdct|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth080001.ModificationLevel1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TCTN|Int32||XmlEnum("""TCTN""")||
||PSTN|Int32||XmlEnum("""PSTN""")||

---

## Value ISO20022.Auth080001.NaturalPersonIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dmcl|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Auth080001.GenericIdentification175||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Enum ISO20022.Auth080001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Enum ISO20022.Auth080001.NotAvailable1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NTAV|Int32||XmlEnum("""NTAV""")||

---

## Value ISO20022.Auth080001.NumberOfReportsPerStatus4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldSts|String||XmlElement()||
|+|DtldNbOfRpts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DtldNbOfRpts""",DtldNbOfRpts,"""[0-9]{1,15}"""))|

---

## Value ISO20022.Auth080001.OrganisationIdentification15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AnyBIC|String||XmlElement()||
|+|Othr|ISO20022.Auth080001.OrganisationIdentification38||XmlElement()||
|+|LEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validElement(Othr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validChoice(AnyBIC,Othr,LEI))|

---

## Value ISO20022.Auth080001.OrganisationIdentification38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dmcl|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Auth080001.GenericIdentification175||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Auth080001.OtherC10CommodityDeliverable2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.OtherC10CommodityNonDeliverable2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth080001.PairedReconciled3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNPR|Int32||XmlEnum("""UNPR""")||
||RECO|Int32||XmlEnum("""RECO""")||
||PARD|Int32||XmlEnum("""PARD""")||
||LNRC|Int32||XmlEnum("""LNRC""")||
||CLRC|Int32||XmlEnum("""CLRC""")||

---

## Value ISO20022.Auth080001.PaperCommodityContainerBoard1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.PaperCommodityNewsprint1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.PaperCommodityPulp1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.PaperCommodityRecoveredPaper1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.PaperCommodityRecoveredPaper2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.PartyIdentification236Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ntrl|ISO20022.Auth080001.NaturalPersonIdentification2||XmlElement()||
|+|Lgl|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ntrl),validElement(Lgl),validChoice(Ntrl,Lgl))|

---

## Value ISO20022.Auth080001.PolypropyleneCommodityOther1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.PolypropyleneCommodityPlastic1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth080001.PriceStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOAP|Int32||XmlEnum("""NOAP""")||
||PNDG|Int32||XmlEnum("""PNDG""")||

---

## Enum ISO20022.Auth080001.RateBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||DAYS|Int32||XmlEnum("""DAYS""")||

---

## Value ISO20022.Auth080001.ReconciliationMatchedStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotMtchd|ISO20022.Auth080001.ReconciliationResult10||XmlElement()||
|+|Mtchd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NotMtchd),validChoice(NotMtchd,Mtchd))|

---

## Value ISO20022.Auth080001.ReconciliationReport8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcncltnSts|ISO20022.Auth080001.ReconciliationStatus8Choice||XmlElement()||
|+|Modfd|String||XmlElement()||
|+|TxId|ISO20022.Auth080001.TradeTransactionIdentification19||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcncltnSts),validElement(TxId))|

---

## Value ISO20022.Auth080001.ReconciliationResult10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MtchgCrit|ISO20022.Auth080001.MatchingCriteria10||XmlElement()||
|+|CtrPty2|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
|+|CtrPty1|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MtchgCrit),validElement(CtrPty2),validElement(CtrPty1))|

---

## Value ISO20022.Auth080001.ReconciliationStatus8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RptgData|ISO20022.Auth080001.ReconciliationMatchedStatus9Choice||XmlElement()||
|+|NoRcncltnReqrd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgData),validChoice(RptgData,NoRcncltnReqrd))|

---

## Enum ISO20022.Auth080001.RepoTerminationOption2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOAP|Int32||XmlEnum("""NOAP""")||
||ETSB|Int32||XmlEnum("""ETSB""")||
||EGAE|Int32||XmlEnum("""EGAE""")||
||EGRN|Int32||XmlEnum("""EGRN""")||

---

## Enum ISO20022.Auth080001.ReportPeriodActivity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOTX|Int32||XmlEnum("""NOTX""")||

---

## Entity ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth080001.SupplementaryData1>||XmlElement()||
|#|RcncltnData|ISO20022.Auth080001.TradeData34Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RcncltnData))|

---

## Value ISO20022.Auth080001.SecuritiesLendingType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Auth080001.SecuritiesTransactionPrice19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth080001.SecuritiesTransactionPrice5||XmlElement()||
|+|PdgPric|String||XmlElement()||
|+|Dcml|Decimal||XmlElement()||
|+|Yld|Decimal||XmlElement()||
|+|Pctg|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
|+|MntryVal|ISO20022.Auth080001.AmountAndDirection107||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validElement(MntryVal),validChoice(Othr,PdgPric,Dcml,Yld,Pctg,Unit,MntryVal))|

---

## Value ISO20022.Auth080001.SecuritiesTransactionPrice5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Val|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.Security48


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HrcutOrMrgn|ISO20022.Auth080001.ComparePercentageRate3||XmlElement()||
|+|AvlblForCollReuse|ISO20022.Auth080001.CompareTrueFalseIndicator3||XmlElement()||
|+|MktVal|ISO20022.Auth080001.CompareAmountAndDirection2||XmlElement()||
|+|ExclsvArrgmnt|ISO20022.Auth080001.CompareTrueFalseIndicator3||XmlElement()||
|+|UnitPric|ISO20022.Auth080001.CompareUnitPrice6||XmlElement()||
|+|Tp|global::System.Collections.Generic.List<ISO20022.Auth080001.CompareSecuritiesLendingType3>||XmlElement()||
|+|IssrCtry|ISO20022.Auth080001.CompareCountryCode3||XmlElement()||
|+|IssrId|ISO20022.Auth080001.CompareOrganisationIdentification6||XmlElement()||
|+|Mtrty|ISO20022.Auth080001.CompareDate3||XmlElement()||
|+|Qlty|ISO20022.Auth080001.CompareCollateralQualityType3||XmlElement()||
|+|NmnlVal|ISO20022.Auth080001.CompareAmountAndDirection2||XmlElement()||
|+|Qty|ISO20022.Auth080001.CompareDecimalNumber3||XmlElement()||
|+|ClssfctnTp|ISO20022.Auth080001.CompareCFIIdentifier3||XmlElement()||
|+|Id|ISO20022.Auth080001.CompareISINIdentifier4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(HrcutOrMrgn),validElement(AvlblForCollReuse),validElement(MktVal),validElement(ExclsvArrgmnt),validElement(UnitPric),validList("""Tp""",Tp),validElement(Tp),validElement(IssrCtry),validElement(IssrId),validElement(Mtrty),validElement(Qlty),validElement(NmnlVal),validElement(Qty),validElement(ClssfctnTp),validElement(Id))|

---

## Value ISO20022.Auth080001.SecurityCommodity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmmdty|global::System.Collections.Generic.List<ISO20022.Auth080001.Commodity42>||XmlElement()||
|+|Scty|global::System.Collections.Generic.List<ISO20022.Auth080001.Security48>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmmdty""",Cmmdty),validElement(Cmmdty),validList("""Scty""",Scty),validElement(Scty),validChoice(Cmmdty,Scty))|

---

## Value ISO20022.Auth080001.SecurityCommodityCash4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Csh|global::System.Collections.Generic.List<ISO20022.Auth080001.CashCompare3>||XmlElement()||
|+|Cmmdty|global::System.Collections.Generic.List<ISO20022.Auth080001.Commodity42>||XmlElement()||
|+|Scty|global::System.Collections.Generic.List<ISO20022.Auth080001.Security48>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Csh""",Csh),validElement(Csh),validList("""Cmmdty""",Cmmdty),validElement(Cmmdty),validList("""Scty""",Scty),validElement(Scty))|

---

## Value ISO20022.Auth080001.SecurityIdentification26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotAvlbl|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""),validChoice(NotAvlbl,Id))|

---

## Enum ISO20022.Auth080001.SpecialCollateral1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SPEC|Int32||XmlEnum("""SPEC""")||
||GENE|Int32||XmlEnum("""GENE""")||

---

## Value ISO20022.Auth080001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth080001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth080001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth080001.TradeData28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth080001.SupplementaryData1>||XmlElement()||
|+|RcncltnRpt|global::System.Collections.Generic.List<ISO20022.Auth080001.ReconciliationReport8>||XmlElement()||
|+|PairgRcncltnSts|global::System.Collections.Generic.List<ISO20022.Auth080001.NumberOfReportsPerStatus4>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""RcncltnRpt""",RcncltnRpt),validList("""RcncltnRpt""",RcncltnRpt),validElement(RcncltnRpt),validList("""PairgRcncltnSts""",PairgRcncltnSts),validElement(PairgRcncltnSts))|

---

## Value ISO20022.Auth080001.TradeData34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rpt|global::System.Collections.Generic.List<ISO20022.Auth080001.TradeData28>||XmlElement()||
|+|DataSetActn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rpt""",Rpt),validList("""Rpt""",Rpt),validElement(Rpt),validChoice(Rpt,DataSetActn))|

---

## Value ISO20022.Auth080001.TradeTransactionIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
|+|AgtLndr|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
|+|MstrAgrmt|ISO20022.Auth080001.MasterAgreement7||XmlElement()||
|+|UnqTradIdr|String||XmlElement()||
|+|NttyRspnsblForRpt|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
|+|OthrCtrPty|ISO20022.Auth080001.PartyIdentification236Choice||XmlElement()||
|+|RptgCtrPty|ISO20022.Auth080001.OrganisationIdentification15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyAgt),validElement(AgtLndr),validElement(MstrAgrmt),validElement(NttyRspnsblForRpt),validElement(OthrCtrPty),validElement(RptgCtrPty))|

---

## Enum ISO20022.Auth080001.UnitOfMeasure11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USQA|Int32||XmlEnum("""USQA""")||
||GGEU|Int32||XmlEnum("""GGEU""")||
||TOCD|Int32||XmlEnum("""TOCD""")||
||DGEU|Int32||XmlEnum("""DGEU""")||
||PWRD|Int32||XmlEnum("""PWRD""")||
||IPNT|Int32||XmlEnum("""IPNT""")||
||UCWT|Int32||XmlEnum("""UCWT""")||
||OZTR|Int32||XmlEnum("""OZTR""")||
||MBTU|Int32||XmlEnum("""MBTU""")||
||MIBA|Int32||XmlEnum("""MIBA""")||
||TONE|Int32||XmlEnum("""TONE""")||
||MWYC|Int32||XmlEnum("""MWYC""")||
||MMOC|Int32||XmlEnum("""MMOC""")||
||MWMC|Int32||XmlEnum("""MWMC""")||
||MWHC|Int32||XmlEnum("""MWHC""")||
||MWHO|Int32||XmlEnum("""MWHO""")||
||MWDC|Int32||XmlEnum("""MWDC""")||
||KWYC|Int32||XmlEnum("""KWYC""")||
||KWMC|Int32||XmlEnum("""KWMC""")||
||KMOC|Int32||XmlEnum("""KMOC""")||
||KWHC|Int32||XmlEnum("""KWHC""")||
||KWHO|Int32||XmlEnum("""KWHO""")||
||KWDC|Int32||XmlEnum("""KWDC""")||
||HUWG|Int32||XmlEnum("""HUWG""")||
||ENVO|Int32||XmlEnum("""ENVO""")||
||ENVC|Int32||XmlEnum("""ENVC""")||
||DMET|Int32||XmlEnum("""DMET""")||
||DAYS|Int32||XmlEnum("""DAYS""")||
||CBME|Int32||XmlEnum("""CBME""")||
||PUND|Int32||XmlEnum("""PUND""")||
||LITR|Int32||XmlEnum("""LITR""")||
||CELI|Int32||XmlEnum("""CELI""")||
||MILI|Int32||XmlEnum("""MILI""")||
||SQKI|Int32||XmlEnum("""SQKI""")||
||HECT|Int32||XmlEnum("""HECT""")||
||SCMT|Int32||XmlEnum("""SCMT""")||
||SMIL|Int32||XmlEnum("""SMIL""")||
||ARES|Int32||XmlEnum("""ARES""")||
||ACRE|Int32||XmlEnum("""ACRE""")||
||SQYA|Int32||XmlEnum("""SQYA""")||
||KMET|Int32||XmlEnum("""KMET""")||
||MMET|Int32||XmlEnum("""MMET""")||
||USGA|Int32||XmlEnum("""USGA""")||
||GBQA|Int32||XmlEnum("""GBQA""")||
||USPI|Int32||XmlEnum("""USPI""")||
||GBPI|Int32||XmlEnum("""GBPI""")||
||USOU|Int32||XmlEnum("""USOU""")||
||GBOU|Int32||XmlEnum("""GBOU""")||
||SQMI|Int32||XmlEnum("""SQMI""")||
||SQFO|Int32||XmlEnum("""SQFO""")||
||SQIN|Int32||XmlEnum("""SQIN""")||
||MILE|Int32||XmlEnum("""MILE""")||
||FOOT|Int32||XmlEnum("""FOOT""")||
||SMET|Int32||XmlEnum("""SMET""")||
||CMET|Int32||XmlEnum("""CMET""")||
||GRAM|Int32||XmlEnum("""GRAM""")||
||GBGA|Int32||XmlEnum("""GBGA""")||
||YARD|Int32||XmlEnum("""YARD""")||
||INCH|Int32||XmlEnum("""INCH""")||
||METR|Int32||XmlEnum("""METR""")||
||TONS|Int32||XmlEnum("""TONS""")||
||PIEC|Int32||XmlEnum("""PIEC""")||
||KILO|Int32||XmlEnum("""KILO""")||
||CLRT|Int32||XmlEnum("""CLRT""")||
||CEER|Int32||XmlEnum("""CEER""")||
||BUSL|Int32||XmlEnum("""BUSL""")||
||BDFT|Int32||XmlEnum("""BDFT""")||
||BCUF|Int32||XmlEnum("""BCUF""")||
||BARL|Int32||XmlEnum("""BARL""")||
||ACCY|Int32||XmlEnum("""ACCY""")||
||ALOW|Int32||XmlEnum("""ALOW""")||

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

