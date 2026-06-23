# tsmt.017.001.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsmt017001.AccountIdentification4Choice {
        + Othr  : ISO20022.Tsmt017001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Tsmt017001.AccountIdentification4Choice *-- ISO20022.Tsmt017001.GenericAccountIdentification1
    class ISO20022.Tsmt017001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Tsmt017001.Action2Code {
        CINR = 
        ARRO = 
        ARBA = 
        SBDS = 
        UPDT = 
        WAIT = 
        ARES = 
        ARCS = 
        ARDM = 
        RSBS = 
        RSTW = 
        SBTW = 
    }
    class ISO20022.Tsmt017001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Tsmt017001.Adjustment6 {
        + Amt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + Drctn  : String
        + Tp  : ISO20022.Tsmt017001.AdjustmentType1Choice
    }
    ISO20022.Tsmt017001.Adjustment6 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.Adjustment6 *-- ISO20022.Tsmt017001.AdjustmentType1Choice
    class ISO20022.Tsmt017001.AdjustmentDirection1Code {
        SUBS = 
        ADDD = 
    }
    class ISO20022.Tsmt017001.AdjustmentType1Choice {
        + OthrAdjstmntTp  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.AdjustmentType2Code {
        SURC = 
        CREN = 
        DISC = 
        REBA = 
    }
    class ISO20022.Tsmt017001.AirportDescription1 {
        + AirprtNm  : String
        + Twn  : String
    }
    class ISO20022.Tsmt017001.AirportName1Choice {
        + OthrAirprtDesc  : ISO20022.Tsmt017001.AirportDescription1
        + AirprtCd  : String
    }
    ISO20022.Tsmt017001.AirportName1Choice *-- ISO20022.Tsmt017001.AirportDescription1
    class ISO20022.Tsmt017001.AmountOrPercentage2Choice {
        + Pctg  : Decimal
        + Amt  : ISO20022.Tsmt017001.ActiveCurrencyAndAmount
    }
    ISO20022.Tsmt017001.AmountOrPercentage2Choice *-- ISO20022.Tsmt017001.ActiveCurrencyAndAmount
    class ISO20022.Tsmt017001.BICIdentification1 {
        + BIC  : String
    }
    class ISO20022.Tsmt017001.BaselineStatus3Code {
        DARQ = 
        SERQ = 
        SCRQ = 
        CLRQ = 
        RARQ = 
        AMRQ = 
        COMP = 
        ACTV = 
        ESTD = 
        PMTC = 
        CLSD = 
        PROP = 
    }
    class ISO20022.Tsmt017001.CashAccount24 {
        + Nm  : String
        + Ccy  : String
        + Tp  : ISO20022.Tsmt017001.CashAccountType2Choice
        + Id  : ISO20022.Tsmt017001.AccountIdentification4Choice
    }
    ISO20022.Tsmt017001.CashAccount24 *-- ISO20022.Tsmt017001.CashAccountType2Choice
    ISO20022.Tsmt017001.CashAccount24 *-- ISO20022.Tsmt017001.AccountIdentification4Choice
    class ISO20022.Tsmt017001.CashAccountType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Tsmt017001.CertificateDataSet2 {
        + AddtlInf  : global::System.Collections.Generic.List~String~
        + Manfctr  : ISO20022.Tsmt017001.PartyIdentification26
        + Consgn  : ISO20022.Tsmt017001.PartyIdentification26
        + Consgnr  : ISO20022.Tsmt017001.PartyIdentification26
        + GoodsDesc  : String
        + Trnsprt  : ISO20022.Tsmt017001.SingleTransport3
        + CertId  : String
        + AuthrsdInspctrInd  : String
        + InspctnDt  : ISO20022.Tsmt017001.DatePeriodDetails
        + Issr  : ISO20022.Tsmt017001.PartyIdentification26
        + PlcOfIsse  : ISO20022.Tsmt017001.PostalAddress5
        + IsseDt  : DateTime
        + CertfdChrtcs  : ISO20022.Tsmt017001.CertifiedCharacteristics2Choice
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.LineItemAndPOIdentification1~
        + CertTp  : String
        + DataSetId  : ISO20022.Tsmt017001.DocumentIdentification1
    }
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.SingleTransport3
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.DatePeriodDetails
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.PostalAddress5
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.CertifiedCharacteristics2Choice
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.LineItemAndPOIdentification1
    ISO20022.Tsmt017001.CertificateDataSet2 *-- ISO20022.Tsmt017001.DocumentIdentification1
    class ISO20022.Tsmt017001.CertifiedCharacteristics2Choice {
        + PhytosntryIndctn  : String
        + HlthIndctn  : String
        + Qty  : ISO20022.Tsmt017001.Quantity9
        + Wght  : ISO20022.Tsmt017001.Quantity9
        + Anlys  : String
        + Qlty  : String
        + Orgn  : String
    }
    ISO20022.Tsmt017001.CertifiedCharacteristics2Choice *-- ISO20022.Tsmt017001.Quantity9
    ISO20022.Tsmt017001.CertifiedCharacteristics2Choice *-- ISO20022.Tsmt017001.Quantity9
    class ISO20022.Tsmt017001.Charge25 {
        + Chrgs  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.ChargesDetails4~
        + Tp  : String
    }
    ISO20022.Tsmt017001.Charge25 *-- ISO20022.Tsmt017001.ChargesDetails4
    class ISO20022.Tsmt017001.ChargeType8Code {
        TRPT = 
        AIRF = 
        CHDE = 
        CHOR = 
        COLF = 
        INSU = 
        SECU = 
        DNGR = 
        PICK = 
        PACK = 
        STOR = 
        STDE = 
        SIGN = 
    }
    class ISO20022.Tsmt017001.ChargesDetails4 {
        + Amt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + ChrgsTp  : ISO20022.Tsmt017001.ChargesType1Choice
    }
    ISO20022.Tsmt017001.ChargesDetails4 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.ChargesDetails4 *-- ISO20022.Tsmt017001.ChargesType1Choice
    class ISO20022.Tsmt017001.ChargesType1Choice {
        + OthrChrgsTp  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.CommercialDataSet5 {
        + SttlmTerms  : ISO20022.Tsmt017001.SettlementTerms3
        + PmtTerms  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.PaymentTerms4~
        + Goods  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.LineItem15~
        + BllTo  : ISO20022.Tsmt017001.PartyIdentification26
        + Sellr  : ISO20022.Tsmt017001.PartyIdentification26
        + Buyr  : ISO20022.Tsmt017001.PartyIdentification26
        + ComrclDocRef  : ISO20022.Tsmt017001.InvoiceIdentification1
        + DataSetId  : ISO20022.Tsmt017001.DocumentIdentification1
    }
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.SettlementTerms3
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.PaymentTerms4
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.LineItem15
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.InvoiceIdentification1
    ISO20022.Tsmt017001.CommercialDataSet5 *-- ISO20022.Tsmt017001.DocumentIdentification1
    class ISO20022.Tsmt017001.Consignment3 {
        + TtlWght  : ISO20022.Tsmt017001.Quantity10
        + TtlVol  : ISO20022.Tsmt017001.Quantity10
        + TtlQty  : ISO20022.Tsmt017001.Quantity10
    }
    ISO20022.Tsmt017001.Consignment3 *-- ISO20022.Tsmt017001.Quantity10
    ISO20022.Tsmt017001.Consignment3 *-- ISO20022.Tsmt017001.Quantity10
    ISO20022.Tsmt017001.Consignment3 *-- ISO20022.Tsmt017001.Quantity10
    class ISO20022.Tsmt017001.CurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Tsmt017001.DataSetSubmissionReferences4 {
        + TxSts  : String
        + EstblishdBaselnId  : ISO20022.Tsmt017001.DocumentIdentification3
        + ForcdMtch  : String
        + UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.DocumentIdentification5~
        + PurchsOrdrRef  : ISO20022.Tsmt017001.DocumentIdentification7
        + TxId  : String
    }
    ISO20022.Tsmt017001.DataSetSubmissionReferences4 *-- ISO20022.Tsmt017001.DocumentIdentification3
    ISO20022.Tsmt017001.DataSetSubmissionReferences4 *-- ISO20022.Tsmt017001.DocumentIdentification5
    ISO20022.Tsmt017001.DataSetSubmissionReferences4 *-- ISO20022.Tsmt017001.DocumentIdentification7
    class ISO20022.Tsmt017001.DatePeriodDetails {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Tsmt017001.DocumentIdentification1 {
        + Submitr  : ISO20022.Tsmt017001.BICIdentification1
        + Vrsn  : Decimal
        + Id  : String
    }
    ISO20022.Tsmt017001.DocumentIdentification1 *-- ISO20022.Tsmt017001.BICIdentification1
    class ISO20022.Tsmt017001.DocumentIdentification3 {
        + Vrsn  : Decimal
        + Id  : String
    }
    class ISO20022.Tsmt017001.DocumentIdentification5 {
        + IdIssr  : ISO20022.Tsmt017001.BICIdentification1
        + Id  : String
    }
    ISO20022.Tsmt017001.DocumentIdentification5 *-- ISO20022.Tsmt017001.BICIdentification1
    class ISO20022.Tsmt017001.DocumentIdentification7 {
        + DtOfIsse  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt017001.FinancialInstitutionIdentification4Choice {
        + NmAndAdr  : ISO20022.Tsmt017001.NameAndAddress6
        + BIC  : String
    }
    ISO20022.Tsmt017001.FinancialInstitutionIdentification4Choice *-- ISO20022.Tsmt017001.NameAndAddress6
    class ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 {
        # ReqForActn  : ISO20022.Tsmt017001.PendingActivity2
        # OthrCertDataSet  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.OtherCertificateDataSet2~
        # CertDataSet  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.CertificateDataSet2~
        # InsrncDataSet  : ISO20022.Tsmt017001.InsuranceDataSet1
        # TrnsprtDataSet  : ISO20022.Tsmt017001.TransportDataSet5
        # ComrclDataSet  : ISO20022.Tsmt017001.CommercialDataSet5
        # SellrBk  : ISO20022.Tsmt017001.BICIdentification1
        # BuyrBk  : ISO20022.Tsmt017001.BICIdentification1
        # Submitr  : ISO20022.Tsmt017001.BICIdentification1
        # CmonSubmissnRef  : ISO20022.Tsmt017001.SimpleIdentificationInformation
        # RltdTxRefs  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.DataSetSubmissionReferences4~
        # RptId  : ISO20022.Tsmt017001.MessageIdentification1
    }
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.PendingActivity2
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.OtherCertificateDataSet2
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.CertificateDataSet2
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.InsuranceDataSet1
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.TransportDataSet5
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.CommercialDataSet5
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.BICIdentification1
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.BICIdentification1
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.BICIdentification1
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.SimpleIdentificationInformation
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.DataSetSubmissionReferences4
    ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05 *-- ISO20022.Tsmt017001.MessageIdentification1
    class ISO20022.Tsmt017001.FreightCharges1Code {
        PRPD = 
        CLCT = 
    }
    class ISO20022.Tsmt017001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Tsmt017001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Tsmt017001.GenericAccountIdentification1 *-- ISO20022.Tsmt017001.AccountSchemeName1Choice
    class ISO20022.Tsmt017001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Tsmt017001.GenericIdentification4 {
        + IdTp  : String
        + Id  : String
    }
    class ISO20022.Tsmt017001.Incoterms4 {
        + Lctn  : String
        + IncotrmsCd  : ISO20022.Tsmt017001.Incoterms4Choice
    }
    ISO20022.Tsmt017001.Incoterms4 *-- ISO20022.Tsmt017001.Incoterms4Choice
    class ISO20022.Tsmt017001.Incoterms4Choice {
        + Prtry  : ISO20022.Tsmt017001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Tsmt017001.Incoterms4Choice *-- ISO20022.Tsmt017001.GenericIdentification13
    class ISO20022.Tsmt017001.InsuranceClauses1Code {
        IRCE = 
        CMCC = 
        ISMC = 
        ICLC = 
        IREC = 
        ISCC = 
        IWCC = 
        ICAI = 
        ICCC = 
        ICCB = 
        ICCA = 
    }
    class ISO20022.Tsmt017001.InsuranceDataSet1 {
        + ClmsPyblIn  : String
        + ClmsPyblAt  : ISO20022.Tsmt017001.PostalAddress5
        + Assrd  : ISO20022.Tsmt017001.PartyIdentification29Choice
        + InsrncClauses  : global::System.Collections.Generic.List~String~
        + InsrncConds  : global::System.Collections.Generic.List~String~
        + InsrdGoodsDesc  : String
        + InsrdAmt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + Trnsprt  : ISO20022.Tsmt017001.SingleTransport3
        + InsrncDocId  : String
        + PlcOfIsse  : ISO20022.Tsmt017001.PostalAddress5
        + FctvDt  : DateTime
        + IsseDt  : DateTime
        + Issr  : ISO20022.Tsmt017001.PartyIdentification26
        + DataSetId  : ISO20022.Tsmt017001.DocumentIdentification1
    }
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.PostalAddress5
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.PartyIdentification29Choice
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.SingleTransport3
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.PostalAddress5
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.InsuranceDataSet1 *-- ISO20022.Tsmt017001.DocumentIdentification1
    class ISO20022.Tsmt017001.InvoiceIdentification1 {
        + IsseDt  : DateTime
        + InvcNb  : String
    }
    class ISO20022.Tsmt017001.LineItem15 {
        + Incotrms  : ISO20022.Tsmt017001.Incoterms4
        + SellrDfndInf  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.UserDefinedInformation1~
        + BuyrDfndInf  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.UserDefinedInformation1~
        + TtlNetAmt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + Tax  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.Tax22~
        + FrghtChrgs  : ISO20022.Tsmt017001.Charge25
        + Adjstmnt  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.Adjustment6~
        + LineItmsTtlAmt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + ComrclLineItms  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.LineItemDetails14~
        + FnlSubmissn  : String
        + PurchsOrdrRef  : ISO20022.Tsmt017001.DocumentIdentification7
    }
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.Incoterms4
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.UserDefinedInformation1
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.UserDefinedInformation1
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.Tax22
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.Charge25
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.Adjustment6
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.LineItemDetails14
    ISO20022.Tsmt017001.LineItem15 *-- ISO20022.Tsmt017001.DocumentIdentification7
    class ISO20022.Tsmt017001.LineItemAndPOIdentification1 {
        + PurchsOrdrRef  : ISO20022.Tsmt017001.DocumentIdentification7
        + LineItmId  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Tsmt017001.LineItemAndPOIdentification1 *-- ISO20022.Tsmt017001.DocumentIdentification7
    class ISO20022.Tsmt017001.LineItemDetails14 {
        + TtlAmt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + Tax  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.Tax22~
        + FrghtChrgs  : ISO20022.Tsmt017001.Charge25
        + Adjstmnt  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.Adjustment6~
        + PdctOrgn  : String
        + PdctCtgy  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.ProductCategory1Choice~
        + PdctChrtcs  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.ProductCharacteristics1Choice~
        + PdctIdr  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.ProductIdentifier2Choice~
        + PdctNm  : String
        + UnitPric  : ISO20022.Tsmt017001.UnitPrice18
        + Qty  : ISO20022.Tsmt017001.Quantity9
        + LineItmId  : String
    }
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.Tax22
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.Charge25
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.Adjustment6
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.ProductCategory1Choice
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.ProductCharacteristics1Choice
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.ProductIdentifier2Choice
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.UnitPrice18
    ISO20022.Tsmt017001.LineItemDetails14 *-- ISO20022.Tsmt017001.Quantity9
    class ISO20022.Tsmt017001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt017001.MultimodalTransport3 {
        + PlcOfFnlDstn  : String
        + TakngInChrg  : String
    }
    class ISO20022.Tsmt017001.NameAndAddress6 {
        + Adr  : ISO20022.Tsmt017001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Tsmt017001.NameAndAddress6 *-- ISO20022.Tsmt017001.PostalAddress2
    class ISO20022.Tsmt017001.OtherCertificateDataSet2 {
        + CertInf  : global::System.Collections.Generic.List~String~
        + Issr  : ISO20022.Tsmt017001.PartyIdentification26
        + IsseDt  : DateTime
        + CertTp  : String
        + CertId  : String
        + DataSetId  : ISO20022.Tsmt017001.DocumentIdentification1
    }
    ISO20022.Tsmt017001.OtherCertificateDataSet2 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.OtherCertificateDataSet2 *-- ISO20022.Tsmt017001.DocumentIdentification1
    class ISO20022.Tsmt017001.PartyIdentification26 {
        + PstlAdr  : ISO20022.Tsmt017001.PostalAddress5
        + PrtryId  : ISO20022.Tsmt017001.GenericIdentification4
        + Nm  : String
    }
    ISO20022.Tsmt017001.PartyIdentification26 *-- ISO20022.Tsmt017001.PostalAddress5
    ISO20022.Tsmt017001.PartyIdentification26 *-- ISO20022.Tsmt017001.GenericIdentification4
    class ISO20022.Tsmt017001.PartyIdentification29Choice {
        + NmAndAdr  : ISO20022.Tsmt017001.PartyIdentification26
        + BIC  : String
    }
    ISO20022.Tsmt017001.PartyIdentification29Choice *-- ISO20022.Tsmt017001.PartyIdentification26
    class ISO20022.Tsmt017001.PaymentCodeOrOther1Choice {
        + OthrPmtTerms  : String
        + PmtDueDt  : DateTime
        + PmtCd  : ISO20022.Tsmt017001.PaymentPeriod3
    }
    ISO20022.Tsmt017001.PaymentCodeOrOther1Choice *-- ISO20022.Tsmt017001.PaymentPeriod3
    class ISO20022.Tsmt017001.PaymentPeriod3 {
        + NbOfDays  : Decimal
        + Cd  : String
    }
    class ISO20022.Tsmt017001.PaymentTerms4 {
        + AmtOrPctg  : ISO20022.Tsmt017001.AmountOrPercentage2Choice
        + PmtTerms  : ISO20022.Tsmt017001.PaymentCodeOrOther1Choice
    }
    ISO20022.Tsmt017001.PaymentTerms4 *-- ISO20022.Tsmt017001.AmountOrPercentage2Choice
    ISO20022.Tsmt017001.PaymentTerms4 *-- ISO20022.Tsmt017001.PaymentCodeOrOther1Choice
    class ISO20022.Tsmt017001.PaymentTime3Code {
        IREC = 
        CASH = 
        EPSD = 
        EPRR = 
        EPPO = 
        EPAM = 
        EPIN = 
        PRMR = 
        PRMD = 
        EPRD = 
        EPBE = 
        EMTR = 
        EMTD = 
    }
    class ISO20022.Tsmt017001.PendingActivity2 {
        + Desc  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Tsmt017001.PostalAddress5 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Tsmt017001.ProductCategory1 {
        + Ctgy  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.ProductCategory1Choice {
        + OthrPdctCtgy  : ISO20022.Tsmt017001.GenericIdentification4
        + StrdPdctCtgy  : ISO20022.Tsmt017001.ProductCategory1
    }
    ISO20022.Tsmt017001.ProductCategory1Choice *-- ISO20022.Tsmt017001.GenericIdentification4
    ISO20022.Tsmt017001.ProductCategory1Choice *-- ISO20022.Tsmt017001.ProductCategory1
    class ISO20022.Tsmt017001.ProductCategory1Code {
        GNDR = 
        LOBU = 
        PRGP = 
        QOTA = 
        HRTR = 
    }
    class ISO20022.Tsmt017001.ProductCharacteristics1 {
        + Chrtcs  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.ProductCharacteristics1Choice {
        + OthrPdctChrtcs  : ISO20022.Tsmt017001.GenericIdentification4
        + StrdPdctChrtcs  : ISO20022.Tsmt017001.ProductCharacteristics1
    }
    ISO20022.Tsmt017001.ProductCharacteristics1Choice *-- ISO20022.Tsmt017001.GenericIdentification4
    ISO20022.Tsmt017001.ProductCharacteristics1Choice *-- ISO20022.Tsmt017001.ProductCharacteristics1
    class ISO20022.Tsmt017001.ProductCharacteristics1Code {
        VINR = 
        STOR = 
        SPRM = 
        SZRG = 
        SIZE = 
        SISP = 
        PCTV = 
        ORCR = 
        OPTN = 
        ENNR = 
        EDSP = 
        CLOR = 
        CHNR = 
        BISP = 
    }
    class ISO20022.Tsmt017001.ProductIdentifier2 {
        + Idr  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.ProductIdentifier2Choice {
        + OthrPdctIdr  : ISO20022.Tsmt017001.GenericIdentification4
        + StrdPdctIdr  : ISO20022.Tsmt017001.ProductIdentifier2
    }
    ISO20022.Tsmt017001.ProductIdentifier2Choice *-- ISO20022.Tsmt017001.GenericIdentification4
    ISO20022.Tsmt017001.ProductIdentifier2Choice *-- ISO20022.Tsmt017001.ProductIdentifier2
    class ISO20022.Tsmt017001.ProductIdentifier2Code {
        UPCC = 
        SUPI = 
        STYL = 
        QOTA = 
        PART = 
        MODL = 
        MANI = 
        HRTR = 
        EANC = 
        COMD = 
        BINR = 
    }
    class ISO20022.Tsmt017001.Quantity10 {
        + Val  : Decimal
        + UnitOfMeasr  : ISO20022.Tsmt017001.UnitOfMeasure3Choice
    }
    ISO20022.Tsmt017001.Quantity10 *-- ISO20022.Tsmt017001.UnitOfMeasure3Choice
    class ISO20022.Tsmt017001.Quantity9 {
        + Fctr  : String
        + Val  : Decimal
        + UnitOfMeasr  : ISO20022.Tsmt017001.UnitOfMeasure3Choice
    }
    ISO20022.Tsmt017001.Quantity9 *-- ISO20022.Tsmt017001.UnitOfMeasure3Choice
    class ISO20022.Tsmt017001.SettlementTerms3 {
        + CdtrAcct  : ISO20022.Tsmt017001.CashAccount24
        + CdtrAgt  : ISO20022.Tsmt017001.FinancialInstitutionIdentification4Choice
    }
    ISO20022.Tsmt017001.SettlementTerms3 *-- ISO20022.Tsmt017001.CashAccount24
    ISO20022.Tsmt017001.SettlementTerms3 *-- ISO20022.Tsmt017001.FinancialInstitutionIdentification4Choice
    class ISO20022.Tsmt017001.ShipmentDate1Choice {
        + ActlShipmntDt  : DateTime
        + PropsdShipmntDt  : DateTime
    }
    class ISO20022.Tsmt017001.SimpleIdentificationInformation {
        + Id  : String
    }
    class ISO20022.Tsmt017001.SingleTransport3 {
        + TrnsprtByRail  : ISO20022.Tsmt017001.TransportByRail2
        + TrnsprtByRoad  : ISO20022.Tsmt017001.TransportByRoad2
        + TrnsprtBySea  : ISO20022.Tsmt017001.TransportBySea4
        + TrnsprtByAir  : ISO20022.Tsmt017001.TransportByAir2
    }
    ISO20022.Tsmt017001.SingleTransport3 *-- ISO20022.Tsmt017001.TransportByRail2
    ISO20022.Tsmt017001.SingleTransport3 *-- ISO20022.Tsmt017001.TransportByRoad2
    ISO20022.Tsmt017001.SingleTransport3 *-- ISO20022.Tsmt017001.TransportBySea4
    ISO20022.Tsmt017001.SingleTransport3 *-- ISO20022.Tsmt017001.TransportByAir2
    class ISO20022.Tsmt017001.SingleTransport8 {
        + TrnsprtByRail  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.TransportByRail4~
        + TrnsprtByRoad  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.TransportByRoad4~
        + TrnsprtBySea  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.TransportBySea5~
        + TrnsprtByAir  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.TransportByAir4~
    }
    ISO20022.Tsmt017001.SingleTransport8 *-- ISO20022.Tsmt017001.TransportByRail4
    ISO20022.Tsmt017001.SingleTransport8 *-- ISO20022.Tsmt017001.TransportByRoad4
    ISO20022.Tsmt017001.SingleTransport8 *-- ISO20022.Tsmt017001.TransportBySea5
    ISO20022.Tsmt017001.SingleTransport8 *-- ISO20022.Tsmt017001.TransportByAir4
    class ISO20022.Tsmt017001.Tax22 {
        + Amt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + Tp  : ISO20022.Tsmt017001.TaxType2Choice
    }
    ISO20022.Tsmt017001.Tax22 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.Tax22 *-- ISO20022.Tsmt017001.TaxType2Choice
    class ISO20022.Tsmt017001.TaxType2Choice {
        + OthrTaxTp  : String
        + Tp  : String
    }
    class ISO20022.Tsmt017001.TaxType9Code {
        CUST = 
        VATA = 
        COAX = 
        STAM = 
        WITH = 
        STAT = 
        NATI = 
        PROV = 
    }
    class ISO20022.Tsmt017001.TradeCertificateType1Code {
        PHYT = 
        HEAL = 
        ORIG = 
        WEIG = 
        QUAN = 
        QUAL = 
        ANLY = 
    }
    class ISO20022.Tsmt017001.TransportByAir2 {
        + AirCrrierNm  : String
        + DstnAirprt  : ISO20022.Tsmt017001.AirportName1Choice
        + DprtureAirprt  : ISO20022.Tsmt017001.AirportName1Choice
    }
    ISO20022.Tsmt017001.TransportByAir2 *-- ISO20022.Tsmt017001.AirportName1Choice
    ISO20022.Tsmt017001.TransportByAir2 *-- ISO20022.Tsmt017001.AirportName1Choice
    class ISO20022.Tsmt017001.TransportByAir4 {
        + CrrierAgtCtry  : String
        + CrrierAgtNm  : String
        + AirCrrierCtry  : String
        + AirCrrierNm  : String
        + FlghtNb  : String
        + DstnAirprt  : ISO20022.Tsmt017001.AirportName1Choice
        + DprtureAirprt  : ISO20022.Tsmt017001.AirportName1Choice
    }
    ISO20022.Tsmt017001.TransportByAir4 *-- ISO20022.Tsmt017001.AirportName1Choice
    ISO20022.Tsmt017001.TransportByAir4 *-- ISO20022.Tsmt017001.AirportName1Choice
    class ISO20022.Tsmt017001.TransportByRail2 {
        + RailCrrierNm  : String
        + PlcOfDlvry  : String
        + PlcOfRct  : String
    }
    class ISO20022.Tsmt017001.TransportByRail4 {
        + CrrierAgtCtry  : String
        + CrrierAgtNm  : String
        + RailCrrierCtry  : String
        + RailCrrierNm  : String
        + PlcOfDlvry  : String
        + PlcOfRct  : String
    }
    class ISO20022.Tsmt017001.TransportByRoad2 {
        + RoadCrrierNm  : String
        + PlcOfDlvry  : String
        + PlcOfRct  : String
    }
    class ISO20022.Tsmt017001.TransportByRoad4 {
        + CrrierAgtCtry  : String
        + CrrierAgtNm  : String
        + RoadCrrierCtry  : String
        + RoadCrrierNm  : String
        + PlcOfDlvry  : String
        + PlcOfRct  : String
    }
    class ISO20022.Tsmt017001.TransportBySea4 {
        + SeaCrrierNm  : String
        + VsslNm  : String
        + PortOfDschrge  : String
        + PortOfLoadng  : String
    }
    class ISO20022.Tsmt017001.TransportBySea5 {
        + VygNb  : String
        + IMONb  : String
        + OwnrNm  : String
        + ChrtrrNm  : String
        + MstrNm  : String
        + CrrierAgtCtry  : String
        + CrrierAgtNm  : String
        + SeaCrrierCtry  : String
        + SeaCrrierNm  : String
        + VsslNm  : String
        + PortOfDschrge  : String
        + PortOfLoadng  : String
    }
    class ISO20022.Tsmt017001.TransportDataSet5 {
        + TrnsprtInf  : ISO20022.Tsmt017001.TransportDetails4
        + ShipTo  : ISO20022.Tsmt017001.PartyIdentification26
        + Consgn  : ISO20022.Tsmt017001.PartyIdentification26
        + Consgnr  : ISO20022.Tsmt017001.PartyIdentification26
        + Sellr  : ISO20022.Tsmt017001.PartyIdentification26
        + Buyr  : ISO20022.Tsmt017001.PartyIdentification26
        + DataSetId  : ISO20022.Tsmt017001.DocumentIdentification1
    }
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.TransportDetails4
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.PartyIdentification26
    ISO20022.Tsmt017001.TransportDataSet5 *-- ISO20022.Tsmt017001.DocumentIdentification1
    class ISO20022.Tsmt017001.TransportDetails4 {
        + Incotrms  : ISO20022.Tsmt017001.Incoterms4
        + FrghtChrgs  : ISO20022.Tsmt017001.Charge25
        + ShipmntDt  : ISO20022.Tsmt017001.ShipmentDate1Choice
        + RtgSummry  : ISO20022.Tsmt017001.TransportMeans6
        + Consgnmt  : ISO20022.Tsmt017001.Consignment3
        + TrnsprtdGoods  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.TransportedGoods1~
        + TrnsprtDocRef  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.DocumentIdentification7~
    }
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.Incoterms4
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.Charge25
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.ShipmentDate1Choice
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.TransportMeans6
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.Consignment3
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.TransportedGoods1
    ISO20022.Tsmt017001.TransportDetails4 *-- ISO20022.Tsmt017001.DocumentIdentification7
    class ISO20022.Tsmt017001.TransportMeans6 {
        + MltmdlTrnsprt  : ISO20022.Tsmt017001.MultimodalTransport3
        + IndvTrnsprt  : ISO20022.Tsmt017001.SingleTransport8
    }
    ISO20022.Tsmt017001.TransportMeans6 *-- ISO20022.Tsmt017001.MultimodalTransport3
    ISO20022.Tsmt017001.TransportMeans6 *-- ISO20022.Tsmt017001.SingleTransport8
    class ISO20022.Tsmt017001.TransportedGoods1 {
        + SellrDfndInf  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.UserDefinedInformation1~
        + BuyrDfndInf  : global::System.Collections.Generic.List~ISO20022.Tsmt017001.UserDefinedInformation1~
        + GoodsDesc  : String
        + PurchsOrdrRef  : ISO20022.Tsmt017001.DocumentIdentification7
    }
    ISO20022.Tsmt017001.TransportedGoods1 *-- ISO20022.Tsmt017001.UserDefinedInformation1
    ISO20022.Tsmt017001.TransportedGoods1 *-- ISO20022.Tsmt017001.UserDefinedInformation1
    ISO20022.Tsmt017001.TransportedGoods1 *-- ISO20022.Tsmt017001.DocumentIdentification7
    class ISO20022.Tsmt017001.UnitOfMeasure3Choice {
        + OthrUnitOfMeasr  : String
        + UnitOfMeasrCd  : String
    }
    class ISO20022.Tsmt017001.UnitOfMeasure4Code {
        TNE = 
        BL = 
        BG = 
        OZA = 
        OZI = 
        MTQ = 
        INQ = 
        CR = 
        CH = 
        CT = 
        BO = 
        BX = 
        BLL = 
        STN = 
        LBR = 
        LTR = 
        CLT = 
        MMQ = 
        KMK = 
        CMK = 
        MMK = 
        YDK = 
        KTM = 
        MMT = 
        GLL = 
        QT = 
        QTI = 
        PT = 
        PTI = 
        ONZ = 
        MIK = 
        FTK = 
        INK = 
        E1A = 
        FOT = 
        MTK = 
        CMT = 
        GRM = 
        GLI = 
        LY = 
        INH = 
        MTR = 
        LTN = 
        EA = 
        KGM = 
    }
    class ISO20022.Tsmt017001.UnitPrice18 {
        + Fctr  : String
        + Amt  : ISO20022.Tsmt017001.CurrencyAndAmount
        + UnitPric  : ISO20022.Tsmt017001.UnitOfMeasure3Choice
    }
    ISO20022.Tsmt017001.UnitPrice18 *-- ISO20022.Tsmt017001.CurrencyAndAmount
    ISO20022.Tsmt017001.UnitPrice18 *-- ISO20022.Tsmt017001.UnitOfMeasure3Choice
    class ISO20022.Tsmt017001.UserDefinedInformation1 {
        + Inf  : String
        + Labl  : String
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

## Value ISO20022.Tsmt017001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Tsmt017001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Tsmt017001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Tsmt017001.Action2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CINR|Int32||XmlEnum("""CINR""")||
||ARRO|Int32||XmlEnum("""ARRO""")||
||ARBA|Int32||XmlEnum("""ARBA""")||
||SBDS|Int32||XmlEnum("""SBDS""")||
||UPDT|Int32||XmlEnum("""UPDT""")||
||WAIT|Int32||XmlEnum("""WAIT""")||
||ARES|Int32||XmlEnum("""ARES""")||
||ARCS|Int32||XmlEnum("""ARCS""")||
||ARDM|Int32||XmlEnum("""ARDM""")||
||RSBS|Int32||XmlEnum("""RSBS""")||
||RSTW|Int32||XmlEnum("""RSTW""")||
||SBTW|Int32||XmlEnum("""SBTW""")||

---

## Value ISO20022.Tsmt017001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Tsmt017001.Adjustment6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|Drctn|String||XmlElement()||
|+|Tp|ISO20022.Tsmt017001.AdjustmentType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Tp))|

---

## Enum ISO20022.Tsmt017001.AdjustmentDirection1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUBS|Int32||XmlEnum("""SUBS""")||
||ADDD|Int32||XmlEnum("""ADDD""")||

---

## Value ISO20022.Tsmt017001.AdjustmentType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrAdjstmntTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(OthrAdjstmntTp,Tp))|

---

## Enum ISO20022.Tsmt017001.AdjustmentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SURC|Int32||XmlEnum("""SURC""")||
||CREN|Int32||XmlEnum("""CREN""")||
||DISC|Int32||XmlEnum("""DISC""")||
||REBA|Int32||XmlEnum("""REBA""")||

---

## Value ISO20022.Tsmt017001.AirportDescription1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AirprtNm|String||XmlElement()||
|+|Twn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.AirportName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrAirprtDesc|ISO20022.Tsmt017001.AirportDescription1||XmlElement()||
|+|AirprtCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrAirprtDesc),validChoice(OthrAirprtDesc,AirprtCd))|

---

## Value ISO20022.Tsmt017001.AmountOrPercentage2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pctg|Decimal||XmlElement()||
|+|Amt|ISO20022.Tsmt017001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Pctg,Amt))|

---

## Value ISO20022.Tsmt017001.BICIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""BIC""",BIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""))|

---

## Enum ISO20022.Tsmt017001.BaselineStatus3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DARQ|Int32||XmlEnum("""DARQ""")||
||SERQ|Int32||XmlEnum("""SERQ""")||
||SCRQ|Int32||XmlEnum("""SCRQ""")||
||CLRQ|Int32||XmlEnum("""CLRQ""")||
||RARQ|Int32||XmlEnum("""RARQ""")||
||AMRQ|Int32||XmlEnum("""AMRQ""")||
||COMP|Int32||XmlEnum("""COMP""")||
||ACTV|Int32||XmlEnum("""ACTV""")||
||ESTD|Int32||XmlEnum("""ESTD""")||
||PMTC|Int32||XmlEnum("""PMTC""")||
||CLSD|Int32||XmlEnum("""CLSD""")||
||PROP|Int32||XmlEnum("""PROP""")||

---

## Value ISO20022.Tsmt017001.CashAccount24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Tp|ISO20022.Tsmt017001.CashAccountType2Choice||XmlElement()||
|+|Id|ISO20022.Tsmt017001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Tsmt017001.CashAccountType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Tsmt017001.CertificateDataSet2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Manfctr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Consgn|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Consgnr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|GoodsDesc|String||XmlElement()||
|+|Trnsprt|ISO20022.Tsmt017001.SingleTransport3||XmlElement()||
|+|CertId|String||XmlElement()||
|+|AuthrsdInspctrInd|String||XmlElement()||
|+|InspctnDt|ISO20022.Tsmt017001.DatePeriodDetails||XmlElement()||
|+|Issr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|PlcOfIsse|ISO20022.Tsmt017001.PostalAddress5||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|CertfdChrtcs|ISO20022.Tsmt017001.CertifiedCharacteristics2Choice||XmlElement()||
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Tsmt017001.LineItemAndPOIdentification1>||XmlElement()||
|+|CertTp|String||XmlElement()||
|+|DataSetId|ISO20022.Tsmt017001.DocumentIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Manfctr),validElement(Consgn),validElement(Consgnr),validElement(Trnsprt),validElement(InspctnDt),validElement(Issr),validElement(PlcOfIsse),validElement(CertfdChrtcs),validList("""LineItm""",LineItm),validElement(LineItm),validElement(DataSetId))|

---

## Value ISO20022.Tsmt017001.CertifiedCharacteristics2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PhytosntryIndctn|String||XmlElement()||
|+|HlthIndctn|String||XmlElement()||
|+|Qty|ISO20022.Tsmt017001.Quantity9||XmlElement()||
|+|Wght|ISO20022.Tsmt017001.Quantity9||XmlElement()||
|+|Anlys|String||XmlElement()||
|+|Qlty|String||XmlElement()||
|+|Orgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty),validElement(Wght),validPattern("""Orgn""",Orgn,"""[A-Z]{2,2}"""),validChoice(PhytosntryIndctn,HlthIndctn,Qty,Wght,Anlys,Qlty,Orgn))|

---

## Value ISO20022.Tsmt017001.Charge25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Chrgs|global::System.Collections.Generic.List<ISO20022.Tsmt017001.ChargesDetails4>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Chrgs""",Chrgs),validElement(Chrgs))|

---

## Enum ISO20022.Tsmt017001.ChargeType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRPT|Int32||XmlEnum("""TRPT""")||
||AIRF|Int32||XmlEnum("""AIRF""")||
||CHDE|Int32||XmlEnum("""CHDE""")||
||CHOR|Int32||XmlEnum("""CHOR""")||
||COLF|Int32||XmlEnum("""COLF""")||
||INSU|Int32||XmlEnum("""INSU""")||
||SECU|Int32||XmlEnum("""SECU""")||
||DNGR|Int32||XmlEnum("""DNGR""")||
||PICK|Int32||XmlEnum("""PICK""")||
||PACK|Int32||XmlEnum("""PACK""")||
||STOR|Int32||XmlEnum("""STOR""")||
||STDE|Int32||XmlEnum("""STDE""")||
||SIGN|Int32||XmlEnum("""SIGN""")||

---

## Value ISO20022.Tsmt017001.ChargesDetails4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|ChrgsTp|ISO20022.Tsmt017001.ChargesType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(ChrgsTp))|

---

## Value ISO20022.Tsmt017001.ChargesType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrChrgsTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(OthrChrgsTp,Tp))|

---

## Value ISO20022.Tsmt017001.CommercialDataSet5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmTerms|ISO20022.Tsmt017001.SettlementTerms3||XmlElement()||
|+|PmtTerms|global::System.Collections.Generic.List<ISO20022.Tsmt017001.PaymentTerms4>||XmlElement()||
|+|Goods|global::System.Collections.Generic.List<ISO20022.Tsmt017001.LineItem15>||XmlElement()||
|+|BllTo|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Sellr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Buyr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|ComrclDocRef|ISO20022.Tsmt017001.InvoiceIdentification1||XmlElement()||
|+|DataSetId|ISO20022.Tsmt017001.DocumentIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmTerms),validRequired("""PmtTerms""",PmtTerms),validList("""PmtTerms""",PmtTerms),validElement(PmtTerms),validRequired("""Goods""",Goods),validList("""Goods""",Goods),validElement(Goods),validElement(BllTo),validElement(Sellr),validElement(Buyr),validElement(ComrclDocRef),validElement(DataSetId))|

---

## Value ISO20022.Tsmt017001.Consignment3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlWght|ISO20022.Tsmt017001.Quantity10||XmlElement()||
|+|TtlVol|ISO20022.Tsmt017001.Quantity10||XmlElement()||
|+|TtlQty|ISO20022.Tsmt017001.Quantity10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlWght),validElement(TtlVol),validElement(TtlQty))|

---

## Value ISO20022.Tsmt017001.CurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Tsmt017001.DataSetSubmissionReferences4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxSts|String||XmlElement()||
|+|EstblishdBaselnId|ISO20022.Tsmt017001.DocumentIdentification3||XmlElement()||
|+|ForcdMtch|String||XmlElement()||
|+|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt017001.DocumentIdentification5>||XmlElement()||
|+|PurchsOrdrRef|ISO20022.Tsmt017001.DocumentIdentification7||XmlElement()||
|+|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EstblishdBaselnId),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(PurchsOrdrRef))|

---

## Value ISO20022.Tsmt017001.DatePeriodDetails


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Tsmt017001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FwdDataSetSubmissnRpt|ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FwdDataSetSubmissnRpt))|

---

## Value ISO20022.Tsmt017001.DocumentIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Submitr|ISO20022.Tsmt017001.BICIdentification1||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Submitr))|

---

## Value ISO20022.Tsmt017001.DocumentIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.DocumentIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdIssr|ISO20022.Tsmt017001.BICIdentification1||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdIssr))|

---

## Value ISO20022.Tsmt017001.DocumentIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtOfIsse|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.FinancialInstitutionIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Tsmt017001.NameAndAddress6||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validPattern("""BIC""",BIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,BIC))|

---

## Entity ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt017001.PendingActivity2||XmlElement()||
|#|OthrCertDataSet|global::System.Collections.Generic.List<ISO20022.Tsmt017001.OtherCertificateDataSet2>||XmlElement()||
|#|CertDataSet|global::System.Collections.Generic.List<ISO20022.Tsmt017001.CertificateDataSet2>||XmlElement()||
|#|InsrncDataSet|ISO20022.Tsmt017001.InsuranceDataSet1||XmlElement()||
|#|TrnsprtDataSet|ISO20022.Tsmt017001.TransportDataSet5||XmlElement()||
|#|ComrclDataSet|ISO20022.Tsmt017001.CommercialDataSet5||XmlElement()||
|#|SellrBk|ISO20022.Tsmt017001.BICIdentification1||XmlElement()||
|#|BuyrBk|ISO20022.Tsmt017001.BICIdentification1||XmlElement()||
|#|Submitr|ISO20022.Tsmt017001.BICIdentification1||XmlElement()||
|#|CmonSubmissnRef|ISO20022.Tsmt017001.SimpleIdentificationInformation||XmlElement()||
|#|RltdTxRefs|global::System.Collections.Generic.List<ISO20022.Tsmt017001.DataSetSubmissionReferences4>||XmlElement()||
|#|RptId|ISO20022.Tsmt017001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validList("""OthrCertDataSet""",OthrCertDataSet),validElement(OthrCertDataSet),validList("""CertDataSet""",CertDataSet),validElement(CertDataSet),validElement(InsrncDataSet),validElement(TrnsprtDataSet),validElement(ComrclDataSet),validElement(SellrBk),validElement(BuyrBk),validElement(Submitr),validElement(CmonSubmissnRef),validRequired("""RltdTxRefs""",RltdTxRefs),validList("""RltdTxRefs""",RltdTxRefs),validElement(RltdTxRefs),validElement(RptId))|

---

## Enum ISO20022.Tsmt017001.FreightCharges1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRPD|Int32||XmlEnum("""PRPD""")||
||CLCT|Int32||XmlEnum("""CLCT""")||

---

## Value ISO20022.Tsmt017001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Tsmt017001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Tsmt017001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Tsmt017001.GenericIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.Incoterms4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lctn|String||XmlElement()||
|+|IncotrmsCd|ISO20022.Tsmt017001.Incoterms4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IncotrmsCd))|

---

## Value ISO20022.Tsmt017001.Incoterms4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Tsmt017001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Tsmt017001.InsuranceClauses1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IRCE|Int32||XmlEnum("""IRCE""")||
||CMCC|Int32||XmlEnum("""CMCC""")||
||ISMC|Int32||XmlEnum("""ISMC""")||
||ICLC|Int32||XmlEnum("""ICLC""")||
||IREC|Int32||XmlEnum("""IREC""")||
||ISCC|Int32||XmlEnum("""ISCC""")||
||IWCC|Int32||XmlEnum("""IWCC""")||
||ICAI|Int32||XmlEnum("""ICAI""")||
||ICCC|Int32||XmlEnum("""ICCC""")||
||ICCB|Int32||XmlEnum("""ICCB""")||
||ICCA|Int32||XmlEnum("""ICCA""")||

---

## Value ISO20022.Tsmt017001.InsuranceDataSet1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClmsPyblIn|String||XmlElement()||
|+|ClmsPyblAt|ISO20022.Tsmt017001.PostalAddress5||XmlElement()||
|+|Assrd|ISO20022.Tsmt017001.PartyIdentification29Choice||XmlElement()||
|+|InsrncClauses|global::System.Collections.Generic.List<String>||XmlElement()||
|+|InsrncConds|global::System.Collections.Generic.List<String>||XmlElement()||
|+|InsrdGoodsDesc|String||XmlElement()||
|+|InsrdAmt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|Trnsprt|ISO20022.Tsmt017001.SingleTransport3||XmlElement()||
|+|InsrncDocId|String||XmlElement()||
|+|PlcOfIsse|ISO20022.Tsmt017001.PostalAddress5||XmlElement()||
|+|FctvDt|DateTime||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|Issr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|DataSetId|ISO20022.Tsmt017001.DocumentIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ClmsPyblIn""",ClmsPyblIn,"""[A-Z]{3,3)"""),validElement(ClmsPyblAt),validElement(Assrd),validElement(InsrdAmt),validElement(Trnsprt),validElement(PlcOfIsse),validElement(Issr),validElement(DataSetId))|

---

## Value ISO20022.Tsmt017001.InvoiceIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IsseDt|DateTime||XmlElement()||
|+|InvcNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.LineItem15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Incotrms|ISO20022.Tsmt017001.Incoterms4||XmlElement()||
|+|SellrDfndInf|global::System.Collections.Generic.List<ISO20022.Tsmt017001.UserDefinedInformation1>||XmlElement()||
|+|BuyrDfndInf|global::System.Collections.Generic.List<ISO20022.Tsmt017001.UserDefinedInformation1>||XmlElement()||
|+|TtlNetAmt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Tsmt017001.Tax22>||XmlElement()||
|+|FrghtChrgs|ISO20022.Tsmt017001.Charge25||XmlElement()||
|+|Adjstmnt|global::System.Collections.Generic.List<ISO20022.Tsmt017001.Adjustment6>||XmlElement()||
|+|LineItmsTtlAmt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|ComrclLineItms|global::System.Collections.Generic.List<ISO20022.Tsmt017001.LineItemDetails14>||XmlElement()||
|+|FnlSubmissn|String||XmlElement()||
|+|PurchsOrdrRef|ISO20022.Tsmt017001.DocumentIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Incotrms),validList("""SellrDfndInf""",SellrDfndInf),validElement(SellrDfndInf),validList("""BuyrDfndInf""",BuyrDfndInf),validElement(BuyrDfndInf),validElement(TtlNetAmt),validList("""Tax""",Tax),validElement(Tax),validElement(FrghtChrgs),validList("""Adjstmnt""",Adjstmnt),validElement(Adjstmnt),validElement(LineItmsTtlAmt),validRequired("""ComrclLineItms""",ComrclLineItms),validList("""ComrclLineItms""",ComrclLineItms),validElement(ComrclLineItms),validElement(PurchsOrdrRef))|

---

## Value ISO20022.Tsmt017001.LineItemAndPOIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PurchsOrdrRef|ISO20022.Tsmt017001.DocumentIdentification7||XmlElement()||
|+|LineItmId|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PurchsOrdrRef),validRequired("""LineItmId""",LineItmId))|

---

## Value ISO20022.Tsmt017001.LineItemDetails14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Tsmt017001.Tax22>||XmlElement()||
|+|FrghtChrgs|ISO20022.Tsmt017001.Charge25||XmlElement()||
|+|Adjstmnt|global::System.Collections.Generic.List<ISO20022.Tsmt017001.Adjustment6>||XmlElement()||
|+|PdctOrgn|String||XmlElement()||
|+|PdctCtgy|global::System.Collections.Generic.List<ISO20022.Tsmt017001.ProductCategory1Choice>||XmlElement()||
|+|PdctChrtcs|global::System.Collections.Generic.List<ISO20022.Tsmt017001.ProductCharacteristics1Choice>||XmlElement()||
|+|PdctIdr|global::System.Collections.Generic.List<ISO20022.Tsmt017001.ProductIdentifier2Choice>||XmlElement()||
|+|PdctNm|String||XmlElement()||
|+|UnitPric|ISO20022.Tsmt017001.UnitPrice18||XmlElement()||
|+|Qty|ISO20022.Tsmt017001.Quantity9||XmlElement()||
|+|LineItmId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlAmt),validList("""Tax""",Tax),validElement(Tax),validElement(FrghtChrgs),validList("""Adjstmnt""",Adjstmnt),validElement(Adjstmnt),validPattern("""PdctOrgn""",PdctOrgn,"""[A-Z]{2,2)"""),validList("""PdctCtgy""",PdctCtgy),validElement(PdctCtgy),validList("""PdctChrtcs""",PdctChrtcs),validElement(PdctChrtcs),validList("""PdctIdr""",PdctIdr),validElement(PdctIdr),validElement(UnitPric),validElement(Qty))|

---

## Value ISO20022.Tsmt017001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.MultimodalTransport3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PlcOfFnlDstn|String||XmlElement()||
|+|TakngInChrg|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Tsmt017001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Tsmt017001.OtherCertificateDataSet2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Issr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|CertTp|String||XmlElement()||
|+|CertId|String||XmlElement()||
|+|DataSetId|ISO20022.Tsmt017001.DocumentIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr),validPattern("""CertTp""",CertTp,"""[a-zA-Z0-9]{4)"""),validElement(DataSetId))|

---

## Value ISO20022.Tsmt017001.PartyIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Tsmt017001.PostalAddress5||XmlElement()||
|+|PrtryId|ISO20022.Tsmt017001.GenericIdentification4||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr),validElement(PrtryId))|

---

## Value ISO20022.Tsmt017001.PartyIdentification29Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validPattern("""BIC""",BIC,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,BIC))|

---

## Value ISO20022.Tsmt017001.PaymentCodeOrOther1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPmtTerms|String||XmlElement()||
|+|PmtDueDt|DateTime||XmlElement()||
|+|PmtCd|ISO20022.Tsmt017001.PaymentPeriod3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PmtCd),validChoice(OthrPmtTerms,PmtDueDt,PmtCd))|

---

## Value ISO20022.Tsmt017001.PaymentPeriod3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NbOfDays|Decimal||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.PaymentTerms4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtOrPctg|ISO20022.Tsmt017001.AmountOrPercentage2Choice||XmlElement()||
|+|PmtTerms|ISO20022.Tsmt017001.PaymentCodeOrOther1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtOrPctg),validElement(PmtTerms))|

---

## Enum ISO20022.Tsmt017001.PaymentTime3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IREC|Int32||XmlEnum("""IREC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||EPSD|Int32||XmlEnum("""EPSD""")||
||EPRR|Int32||XmlEnum("""EPRR""")||
||EPPO|Int32||XmlEnum("""EPPO""")||
||EPAM|Int32||XmlEnum("""EPAM""")||
||EPIN|Int32||XmlEnum("""EPIN""")||
||PRMR|Int32||XmlEnum("""PRMR""")||
||PRMD|Int32||XmlEnum("""PRMD""")||
||EPRD|Int32||XmlEnum("""EPRD""")||
||EPBE|Int32||XmlEnum("""EPBE""")||
||EMTR|Int32||XmlEnum("""EMTR""")||
||EMTD|Int32||XmlEnum("""EMTD""")||

---

## Value ISO20022.Tsmt017001.PendingActivity2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Tsmt017001.PostalAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Tsmt017001.ProductCategory1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctgy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.ProductCategory1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPdctCtgy|ISO20022.Tsmt017001.GenericIdentification4||XmlElement()||
|+|StrdPdctCtgy|ISO20022.Tsmt017001.ProductCategory1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPdctCtgy),validElement(StrdPdctCtgy),validChoice(OthrPdctCtgy,StrdPdctCtgy))|

---

## Enum ISO20022.Tsmt017001.ProductCategory1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GNDR|Int32||XmlEnum("""GNDR""")||
||LOBU|Int32||XmlEnum("""LOBU""")||
||PRGP|Int32||XmlEnum("""PRGP""")||
||QOTA|Int32||XmlEnum("""QOTA""")||
||HRTR|Int32||XmlEnum("""HRTR""")||

---

## Value ISO20022.Tsmt017001.ProductCharacteristics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Chrtcs|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.ProductCharacteristics1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPdctChrtcs|ISO20022.Tsmt017001.GenericIdentification4||XmlElement()||
|+|StrdPdctChrtcs|ISO20022.Tsmt017001.ProductCharacteristics1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPdctChrtcs),validElement(StrdPdctChrtcs),validChoice(OthrPdctChrtcs,StrdPdctChrtcs))|

---

## Enum ISO20022.Tsmt017001.ProductCharacteristics1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VINR|Int32||XmlEnum("""VINR""")||
||STOR|Int32||XmlEnum("""STOR""")||
||SPRM|Int32||XmlEnum("""SPRM""")||
||SZRG|Int32||XmlEnum("""SZRG""")||
||SIZE|Int32||XmlEnum("""SIZE""")||
||SISP|Int32||XmlEnum("""SISP""")||
||PCTV|Int32||XmlEnum("""PCTV""")||
||ORCR|Int32||XmlEnum("""ORCR""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||ENNR|Int32||XmlEnum("""ENNR""")||
||EDSP|Int32||XmlEnum("""EDSP""")||
||CLOR|Int32||XmlEnum("""CLOR""")||
||CHNR|Int32||XmlEnum("""CHNR""")||
||BISP|Int32||XmlEnum("""BISP""")||

---

## Value ISO20022.Tsmt017001.ProductIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Idr|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.ProductIdentifier2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPdctIdr|ISO20022.Tsmt017001.GenericIdentification4||XmlElement()||
|+|StrdPdctIdr|ISO20022.Tsmt017001.ProductIdentifier2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPdctIdr),validElement(StrdPdctIdr),validChoice(OthrPdctIdr,StrdPdctIdr))|

---

## Enum ISO20022.Tsmt017001.ProductIdentifier2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPCC|Int32||XmlEnum("""UPCC""")||
||SUPI|Int32||XmlEnum("""SUPI""")||
||STYL|Int32||XmlEnum("""STYL""")||
||QOTA|Int32||XmlEnum("""QOTA""")||
||PART|Int32||XmlEnum("""PART""")||
||MODL|Int32||XmlEnum("""MODL""")||
||MANI|Int32||XmlEnum("""MANI""")||
||HRTR|Int32||XmlEnum("""HRTR""")||
||EANC|Int32||XmlEnum("""EANC""")||
||COMD|Int32||XmlEnum("""COMD""")||
||BINR|Int32||XmlEnum("""BINR""")||

---

## Value ISO20022.Tsmt017001.Quantity10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|Decimal||XmlElement()||
|+|UnitOfMeasr|ISO20022.Tsmt017001.UnitOfMeasure3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UnitOfMeasr))|

---

## Value ISO20022.Tsmt017001.Quantity9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fctr|String||XmlElement()||
|+|Val|Decimal||XmlElement()||
|+|UnitOfMeasr|ISO20022.Tsmt017001.UnitOfMeasure3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Fctr""",Fctr,"""[0-9]{1,15)"""),validElement(UnitOfMeasr))|

---

## Value ISO20022.Tsmt017001.SettlementTerms3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtrAcct|ISO20022.Tsmt017001.CashAccount24||XmlElement()||
|+|CdtrAgt|ISO20022.Tsmt017001.FinancialInstitutionIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAcct),validElement(CdtrAgt))|

---

## Value ISO20022.Tsmt017001.ShipmentDate1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActlShipmntDt|DateTime||XmlElement()||
|+|PropsdShipmntDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(ActlShipmntDt,PropsdShipmntDt))|

---

## Value ISO20022.Tsmt017001.SimpleIdentificationInformation


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.SingleTransport3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrnsprtByRail|ISO20022.Tsmt017001.TransportByRail2||XmlElement()||
|+|TrnsprtByRoad|ISO20022.Tsmt017001.TransportByRoad2||XmlElement()||
|+|TrnsprtBySea|ISO20022.Tsmt017001.TransportBySea4||XmlElement()||
|+|TrnsprtByAir|ISO20022.Tsmt017001.TransportByAir2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrnsprtByRail),validElement(TrnsprtByRoad),validElement(TrnsprtBySea),validElement(TrnsprtByAir))|

---

## Value ISO20022.Tsmt017001.SingleTransport8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrnsprtByRail|global::System.Collections.Generic.List<ISO20022.Tsmt017001.TransportByRail4>||XmlElement()||
|+|TrnsprtByRoad|global::System.Collections.Generic.List<ISO20022.Tsmt017001.TransportByRoad4>||XmlElement()||
|+|TrnsprtBySea|global::System.Collections.Generic.List<ISO20022.Tsmt017001.TransportBySea5>||XmlElement()||
|+|TrnsprtByAir|global::System.Collections.Generic.List<ISO20022.Tsmt017001.TransportByAir4>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TrnsprtByRail""",TrnsprtByRail),validElement(TrnsprtByRail),validList("""TrnsprtByRoad""",TrnsprtByRoad),validElement(TrnsprtByRoad),validList("""TrnsprtBySea""",TrnsprtBySea),validElement(TrnsprtBySea),validList("""TrnsprtByAir""",TrnsprtByAir),validElement(TrnsprtByAir))|

---

## Value ISO20022.Tsmt017001.Tax22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Tsmt017001.TaxType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Tp))|

---

## Value ISO20022.Tsmt017001.TaxType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrTaxTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(OthrTaxTp,Tp))|

---

## Enum ISO20022.Tsmt017001.TaxType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CUST|Int32||XmlEnum("""CUST""")||
||VATA|Int32||XmlEnum("""VATA""")||
||COAX|Int32||XmlEnum("""COAX""")||
||STAM|Int32||XmlEnum("""STAM""")||
||WITH|Int32||XmlEnum("""WITH""")||
||STAT|Int32||XmlEnum("""STAT""")||
||NATI|Int32||XmlEnum("""NATI""")||
||PROV|Int32||XmlEnum("""PROV""")||

---

## Enum ISO20022.Tsmt017001.TradeCertificateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHYT|Int32||XmlEnum("""PHYT""")||
||HEAL|Int32||XmlEnum("""HEAL""")||
||ORIG|Int32||XmlEnum("""ORIG""")||
||WEIG|Int32||XmlEnum("""WEIG""")||
||QUAN|Int32||XmlEnum("""QUAN""")||
||QUAL|Int32||XmlEnum("""QUAL""")||
||ANLY|Int32||XmlEnum("""ANLY""")||

---

## Value ISO20022.Tsmt017001.TransportByAir2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AirCrrierNm|String||XmlElement()||
|+|DstnAirprt|ISO20022.Tsmt017001.AirportName1Choice||XmlElement()||
|+|DprtureAirprt|ISO20022.Tsmt017001.AirportName1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DstnAirprt),validElement(DprtureAirprt))|

---

## Value ISO20022.Tsmt017001.TransportByAir4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CrrierAgtCtry|String||XmlElement()||
|+|CrrierAgtNm|String||XmlElement()||
|+|AirCrrierCtry|String||XmlElement()||
|+|AirCrrierNm|String||XmlElement()||
|+|FlghtNb|String||XmlElement()||
|+|DstnAirprt|ISO20022.Tsmt017001.AirportName1Choice||XmlElement()||
|+|DprtureAirprt|ISO20022.Tsmt017001.AirportName1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CrrierAgtCtry""",CrrierAgtCtry,"""[A-Z]{2,2)"""),validPattern("""AirCrrierCtry""",AirCrrierCtry,"""[A-Z]{2,2)"""),validElement(DstnAirprt),validElement(DprtureAirprt))|

---

## Value ISO20022.Tsmt017001.TransportByRail2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RailCrrierNm|String||XmlElement()||
|+|PlcOfDlvry|String||XmlElement()||
|+|PlcOfRct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.TransportByRail4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CrrierAgtCtry|String||XmlElement()||
|+|CrrierAgtNm|String||XmlElement()||
|+|RailCrrierCtry|String||XmlElement()||
|+|RailCrrierNm|String||XmlElement()||
|+|PlcOfDlvry|String||XmlElement()||
|+|PlcOfRct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CrrierAgtCtry""",CrrierAgtCtry,"""[A-Z]{2,2)"""),validPattern("""RailCrrierCtry""",RailCrrierCtry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Tsmt017001.TransportByRoad2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RoadCrrierNm|String||XmlElement()||
|+|PlcOfDlvry|String||XmlElement()||
|+|PlcOfRct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.TransportByRoad4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CrrierAgtCtry|String||XmlElement()||
|+|CrrierAgtNm|String||XmlElement()||
|+|RoadCrrierCtry|String||XmlElement()||
|+|RoadCrrierNm|String||XmlElement()||
|+|PlcOfDlvry|String||XmlElement()||
|+|PlcOfRct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CrrierAgtCtry""",CrrierAgtCtry,"""[A-Z]{2,2)"""),validPattern("""RoadCrrierCtry""",RoadCrrierCtry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Tsmt017001.TransportBySea4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SeaCrrierNm|String||XmlElement()||
|+|VsslNm|String||XmlElement()||
|+|PortOfDschrge|String||XmlElement()||
|+|PortOfLoadng|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt017001.TransportBySea5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VygNb|String||XmlElement()||
|+|IMONb|String||XmlElement()||
|+|OwnrNm|String||XmlElement()||
|+|ChrtrrNm|String||XmlElement()||
|+|MstrNm|String||XmlElement()||
|+|CrrierAgtCtry|String||XmlElement()||
|+|CrrierAgtNm|String||XmlElement()||
|+|SeaCrrierCtry|String||XmlElement()||
|+|SeaCrrierNm|String||XmlElement()||
|+|VsslNm|String||XmlElement()||
|+|PortOfDschrge|String||XmlElement()||
|+|PortOfLoadng|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IMONb""",IMONb,"""[0-9]{7)"""),validPattern("""CrrierAgtCtry""",CrrierAgtCtry,"""[A-Z]{2,2)"""),validPattern("""SeaCrrierCtry""",SeaCrrierCtry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Tsmt017001.TransportDataSet5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrnsprtInf|ISO20022.Tsmt017001.TransportDetails4||XmlElement()||
|+|ShipTo|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Consgn|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Consgnr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Sellr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|Buyr|ISO20022.Tsmt017001.PartyIdentification26||XmlElement()||
|+|DataSetId|ISO20022.Tsmt017001.DocumentIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrnsprtInf),validElement(ShipTo),validElement(Consgn),validElement(Consgnr),validElement(Sellr),validElement(Buyr),validElement(DataSetId))|

---

## Value ISO20022.Tsmt017001.TransportDetails4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Incotrms|ISO20022.Tsmt017001.Incoterms4||XmlElement()||
|+|FrghtChrgs|ISO20022.Tsmt017001.Charge25||XmlElement()||
|+|ShipmntDt|ISO20022.Tsmt017001.ShipmentDate1Choice||XmlElement()||
|+|RtgSummry|ISO20022.Tsmt017001.TransportMeans6||XmlElement()||
|+|Consgnmt|ISO20022.Tsmt017001.Consignment3||XmlElement()||
|+|TrnsprtdGoods|global::System.Collections.Generic.List<ISO20022.Tsmt017001.TransportedGoods1>||XmlElement()||
|+|TrnsprtDocRef|global::System.Collections.Generic.List<ISO20022.Tsmt017001.DocumentIdentification7>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Incotrms),validElement(FrghtChrgs),validElement(ShipmntDt),validElement(RtgSummry),validElement(Consgnmt),validRequired("""TrnsprtdGoods""",TrnsprtdGoods),validList("""TrnsprtdGoods""",TrnsprtdGoods),validElement(TrnsprtdGoods),validRequired("""TrnsprtDocRef""",TrnsprtDocRef),validList("""TrnsprtDocRef""",TrnsprtDocRef),validElement(TrnsprtDocRef))|

---

## Value ISO20022.Tsmt017001.TransportMeans6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MltmdlTrnsprt|ISO20022.Tsmt017001.MultimodalTransport3||XmlElement()||
|+|IndvTrnsprt|ISO20022.Tsmt017001.SingleTransport8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MltmdlTrnsprt),validElement(IndvTrnsprt))|

---

## Value ISO20022.Tsmt017001.TransportedGoods1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SellrDfndInf|global::System.Collections.Generic.List<ISO20022.Tsmt017001.UserDefinedInformation1>||XmlElement()||
|+|BuyrDfndInf|global::System.Collections.Generic.List<ISO20022.Tsmt017001.UserDefinedInformation1>||XmlElement()||
|+|GoodsDesc|String||XmlElement()||
|+|PurchsOrdrRef|ISO20022.Tsmt017001.DocumentIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SellrDfndInf""",SellrDfndInf),validElement(SellrDfndInf),validList("""BuyrDfndInf""",BuyrDfndInf),validElement(BuyrDfndInf),validElement(PurchsOrdrRef))|

---

## Value ISO20022.Tsmt017001.UnitOfMeasure3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrUnitOfMeasr|String||XmlElement()||
|+|UnitOfMeasrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(OthrUnitOfMeasr,UnitOfMeasrCd))|

---

## Enum ISO20022.Tsmt017001.UnitOfMeasure4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TNE|Int32||XmlEnum("""TNE""")||
||BL|Int32||XmlEnum("""BL""")||
||BG|Int32||XmlEnum("""BG""")||
||OZA|Int32||XmlEnum("""OZA""")||
||OZI|Int32||XmlEnum("""OZI""")||
||MTQ|Int32||XmlEnum("""MTQ""")||
||INQ|Int32||XmlEnum("""INQ""")||
||CR|Int32||XmlEnum("""CR""")||
||CH|Int32||XmlEnum("""CH""")||
||CT|Int32||XmlEnum("""CT""")||
||BO|Int32||XmlEnum("""BO""")||
||BX|Int32||XmlEnum("""BX""")||
||BLL|Int32||XmlEnum("""BLL""")||
||STN|Int32||XmlEnum("""STN""")||
||LBR|Int32||XmlEnum("""LBR""")||
||LTR|Int32||XmlEnum("""LTR""")||
||CLT|Int32||XmlEnum("""CLT""")||
||MMQ|Int32||XmlEnum("""MMQ""")||
||KMK|Int32||XmlEnum("""KMK""")||
||CMK|Int32||XmlEnum("""CMK""")||
||MMK|Int32||XmlEnum("""MMK""")||
||YDK|Int32||XmlEnum("""YDK""")||
||KTM|Int32||XmlEnum("""KTM""")||
||MMT|Int32||XmlEnum("""MMT""")||
||GLL|Int32||XmlEnum("""GLL""")||
||QT|Int32||XmlEnum("""QT""")||
||QTI|Int32||XmlEnum("""QTI""")||
||PT|Int32||XmlEnum("""PT""")||
||PTI|Int32||XmlEnum("""PTI""")||
||ONZ|Int32||XmlEnum("""ONZ""")||
||MIK|Int32||XmlEnum("""MIK""")||
||FTK|Int32||XmlEnum("""FTK""")||
||INK|Int32||XmlEnum("""INK""")||
||E1A|Int32||XmlEnum("""1A""")||
||FOT|Int32||XmlEnum("""FOT""")||
||MTK|Int32||XmlEnum("""MTK""")||
||CMT|Int32||XmlEnum("""CMT""")||
||GRM|Int32||XmlEnum("""GRM""")||
||GLI|Int32||XmlEnum("""GLI""")||
||LY|Int32||XmlEnum("""LY""")||
||INH|Int32||XmlEnum("""INH""")||
||MTR|Int32||XmlEnum("""MTR""")||
||LTN|Int32||XmlEnum("""LTN""")||
||EA|Int32||XmlEnum("""EA""")||
||KGM|Int32||XmlEnum("""KGM""")||

---

## Value ISO20022.Tsmt017001.UnitPrice18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fctr|String||XmlElement()||
|+|Amt|ISO20022.Tsmt017001.CurrencyAndAmount||XmlElement()||
|+|UnitPric|ISO20022.Tsmt017001.UnitOfMeasure3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Fctr""",Fctr,"""[0-9]{1,15)"""),validElement(Amt),validElement(UnitPric))|

---

## Value ISO20022.Tsmt017001.UserDefinedInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Inf|String||XmlElement()||
|+|Labl|String||XmlElement()||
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

