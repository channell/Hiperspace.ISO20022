using AwesomeAssertions;
using Hiperspace.Heap;
using ISO20022;
using ISO20022pain;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System.Text;
using System.Xml.Serialization;
using Xunit.Abstractions;
using Pain = ISO20022.Pain001001;

namespace Hiperspace.ISO20022.Test
{
    public class PainTest
    {
        ITestOutputHelper _output;
        public PainTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void Test1()
        {
            using var heap = new HeapSpace();
            using var pain = new ISO20022painSpace(heap);
            var serialiser = new XmlSerializer(typeof(Document),
                new XmlRootAttribute("Document")
                {
                    Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.12"
                });
            var source = """
                <?xml version="1.0" encoding="UTF-8" ?>
                <Document xmlns="urn:iso:std:iso:20022:tech:xsd:pain.001.001.12">
                	<CstmrCdtTrfInitn>
                		<GrpHdr>
                			<MsgId>Message-Id</MsgId>
                			<CreDtTm>2024-05-10T16:10:02.017+00:00</CreDtTm>
                			<NbOfTxs>1</NbOfTxs>
                			<CtrlSum>510.24</CtrlSum>
                			<InitgPty>
                				<Id>
                					<OrgId>
                						<Othr>
                							<Id>Client-Id</Id>
                						</Othr>
                					</OrgId>
                				</Id>
                			</InitgPty>
                		</GrpHdr>
                		<PmtInf>
                			<PmtInfId>Batch-Id</PmtInfId>
                			<PmtMtd>TRF</PmtMtd>
                			<ReqdExctnDt>YYYY-MM-DD</ReqdExctnDt>
                			<Dbtr>
                				<Nm>Debtor Account Holder Name</Nm>
                			</Dbtr>
                			<DbtrAcct>
                				<Id>
                					<Othr>
                						<Id>Debtor Account Id</Id>
                					</Othr>
                				</Id>
                			</DbtrAcct>
                			<DbtrAgt>
                				<FinInstnId>
                					<BIC>BANK BIC</BIC>
                				</FinInstnId>
                			</DbtrAgt>
                			<CdtTrfTxInf>
                				<PmtId>
                					<EndToEndId>End-to-End-Id</EndToEndId>
                				</PmtId>
                				<Amt>
                					<InstdAmt Ccy="USD">510.24</InstdAmt>
                				</Amt>
                				<CdtrAgt>
                					<FinInstnId>
                						<BIC>BANK BIC</BIC>
                					</FinInstnId>
                				</CdtrAgt>
                				<Cdtr>
                					<Nm>Creditor Account Holder Name</Nm>
                				</Cdtr>
                				<CdtrAcct>
                					<Id>
                						<Othr>
                							<Id>Creditor Account ID</Id>
                						</Othr>
                					</Id>
                				</CdtrAcct>
                			</CdtTrfTxInf>
                		</PmtInf>
                	</CstmrCdtTrfInitn>
                </Document>
                """;
            using var stringReader = new StringReader(source);
            var document = serialiser.Deserialize(stringReader) as Document;
            document.Should().NotBeNull();
            if (document is not null)
            {
                pain.Documents.BindAll(document);
                using (var read = new ISO20022painSpace(pain))
                {

#pragma warning disable CS8602 // LINQ does not support null coalescent (?.) in expressions and raised warnings
#pragma warning disable CS8629 // LINQ does not support null coalescent (?.) in results and raised warnings

                    var adoc = (from doc in read.Documents
                                where doc.CstmrCdtTrfInitn.GrpHdr.MsgId == "Message-Id"
                                select doc
                                ).FirstOrDefault();

                    var query = from d in read.Documents               // documents set
                                from pay in d.CstmrCdtTrfInitn.PmtInf  // payments set
                                from trans in pay.CdtTrfTxInf          // transfers set
                                where d.CstmrCdtTrfInitn.GrpHdr.MsgId == "Message-Id"
                                select new
                                { 
                                    d.CstmrCdtTrfInitn.GrpHdr.CtrlSum, 
                                    trans.Cdtr, 
                                    trans.CdtrAcct, pay.Dbtr,
                                    pay.DbtrAcct,
                                    trans.Amt.Value.InstdAmt.Value.Ccy,
                                    trans.Amt.Value.InstdAmt.Value.Value
                                };

                    var alter = from tran in read.CreditTransferTransaction61s
                                where tran.owner.owner.GrpHdr.MsgId == "Message-Id"
                                select new
                                {
                                    tran.owner.owner.GrpHdr.CtrlSum,
                                    tran.Cdtr,
                                    tran.CdtrAcct,
                                    tran.owner.Dbtr,
                                    tran.owner.DbtrAcct,
                                    tran.Amt.Value.InstdAmt.Value.Ccy,
                                    tran.Amt.Value.InstdAmt.Value.Value
                                };

#pragma warning restore CS8629 // LINQ does not support null coalescent (?.) in results and raised warnings
#pragma warning restore CS8602 // LINQ does not support null coalescent (?.) in expressions and raised warnings

                    _output.WriteLine("Query explain output");
                    var explain = new QueryExplain(query.Expression);
                    _output.WriteLine(explain.ToString());

                    _output.WriteLine("Alter explain output");
                    var explain2 = new QueryExplain(alter.Expression);
                    _output.WriteLine(explain2.ToString());

                    var sum = (from row in query select row.Value).Sum();
                    sum.Should().BeGreaterThan(0);
                    sum.Should().Be(adoc?.CstmrCdtTrfInitn?.GrpHdr?.CtrlSum);

                    _output.WriteLine("========================================================================");
                    _output.WriteLine("Cdtr ,\tCdtrAcct ,\tDbtr ,\tDbtrAcct ,\tCcy ,\tValue");

                    foreach (var item in query)
                    {
                        sum.Should().Be(item.CtrlSum);
                        _output.WriteLine($" \"{item.Cdtr?.Nm}\"\t, \"{item.CdtrAcct.Id?.Othr?.Id}\"\t, \"{item.Dbtr?.Nm}\"\t, \"{item.DbtrAcct.Id?.Othr?.Id}\"\t, \"{item.Ccy}\"\t, \"{item.Value}\"");
                    }

                    _output.WriteLine("========================================================================");
                    _output.WriteLine("Dump");

                    foreach (var item in pain.Dump())
                    {
                        _output.WriteLine($"{item}");
                    }
                    _output.WriteLine("========================================================================");
                }
            }
        }


        [Fact]
        public void Test2()
        {
            using var heap = new HeapSpace();
            using var pain = new ISO20022painSpace(heap);
            var serialiser = new XmlSerializer(typeof(Document),
                new XmlRootAttribute("Document")
                {
                    Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.12"
                });
            var path = Path.Combine("..", "..", "..", "Test", "Samples");

            var files = Directory.GetFiles(path, "pain.001.001*");

            for (int c = 0; c < files.Length; c++)
            {
                _output.WriteLine($"Loading file {files[c]}");
                var reader = new StreamReader(files[c]);
                var document = serialiser.Deserialize(reader) as Document;
                if (document is not null)
                    pain.Documents.BindAll(document);
            }

            using var read = new ISO20022painSpace(pain);

            var all = (from tran in read.CreditTransferTransaction61s select tran).ToArray();

            var query = from tran in read.CreditTransferTransaction61s
                        select new
                        { 
                            tran.Cdtr, 
                            tran.CdtrAcct, 
                            tran.Amt.Value.InstdAmt.Value.Ccy, 
                            tran.Amt.Value.InstdAmt.Value.Value
                        };

            _output.WriteLine("Query explain output");
            var explain = new QueryExplain(query.Expression);
            _output.WriteLine(explain.ToString());

            decimal total = 0m;
            foreach (var row in query)
            {
                total += row.Value;
                _output.WriteLine($"{row.Value}\t{row.Ccy}\t{row.Cdtr?.Nm}\t{row.CdtrAcct.Id?.Othr?.Id}");
            }
            _output.WriteLine($"==========\n{total}");

            var sum = query.Select(row => row.Value).Sum();
            total.Should().Be(sum);

            //_output.WriteLine("========================================================================");
            //_output.WriteLine("Dump");

            //foreach (var item in pain.Dump())
            //{
            //    _output.WriteLine($"{item}");
            //}
            //_output.WriteLine("========================================================================");
        }

        [Fact]
        public void Test2SQL()
        {
            using var heap = new HeapSpace();
            using var pain = new ISO20022painSpace(heap);
            var serialiser = new XmlSerializer(typeof(Document),
                new XmlRootAttribute("Document")
                {
                    Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.12"
                });
            var path = Path.Combine("..", "..", "..", "Test", "Samples");

            var files = Directory.GetFiles(path, "pain.001.001*");

            for (int c = 0; c < files.Length; c++)
            {
                _output.WriteLine($"Loading file {files[c]}");
                var reader = new StreamReader(files[c]);
                var document = serialiser.Deserialize(reader) as Document;
                if (document is not null)
                    pain.Documents.BindAll(document);
            }

            using var read = new ISO20022painSpace(pain);
            var engine = new Hiperspace.SQL.Engine(read);

            var sqlQuery = @"
    SELECT  tran.Cdtr,
            tran.CdtrAcct,
            tran.Amt.Value.InstdAmt.Value.Ccy,
            tran.Amt.Value.InstdAmt.Value.Value
    FROM    CreditTransferTransaction61s;
                ";

            _output.WriteLine("Query explain output");
            var explain = engine.Explain(sqlQuery, new Dictionary<string, object>());
            foreach (var row in explain)
                _output.WriteLine(row);

            var results = engine.Execute(sqlQuery, new Dictionary<string, object>());

            if (results is not null && results.Length > 0)
            {
                foreach(var result in results)
                {
                    var headers = String.Join('\t', result.Keys);
                    _output.WriteLine(headers);
                    int size = result.Count;
                    for (int c = 0; c < size; c++)
                    {
                        var sb = new StringBuilder();
                        foreach (var col in result.Keys)
                        {
                            sb.Append(result[col][c].ToString());
                        }
                        sb.AppendLine();
                        _output.WriteLine(sb.ToString());
                    }
                }
            }
        }
    }
}
