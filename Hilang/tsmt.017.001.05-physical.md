# tsmt.017.001.05-physical
```mermaid
classDiagram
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
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05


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

