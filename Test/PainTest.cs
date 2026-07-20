using AwesomeAssertions;
using Hiperspace.Heap;
using Hiperspace.ISO20022.Test.Samples;
using ISO20022;
using ISO20022.Auth031001;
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

        private static readonly System.Text.Json.JsonSerializerOptions JsonOptions = new()
        {
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        };

        [Fact]
        public void Test1()
        {
            using var heap = new HeapSpace();
            using var pain = new ISO20022painSpace(heap);

            // Create an external reference to another database for graph edge
            pain.Banks.Bind(new global::ISO20022.Static.Bank
            {
                AnyBIC = "BANK BIC",
                External_Reference = "Cube.ggIPCg1Hb2xkbWFuIFNhY2hz",
                Name = "Goldman Sachs"
            });

            var serialiser = new XmlSerializer(typeof(global::ISO20022.Pain.Document),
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
                					<BICFI>BANK BIC</BICFI>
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
                						<BICFI>BANK BIC</BICFI>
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
            var document = serialiser.Deserialize(stringReader) as global::ISO20022.Pain.Document;

            var writer = new StringWriter();
            serialiser.Serialize(writer, document);
            var orig = writer.ToString();
            _output.WriteLine(orig);

          
            var json = System.Text.Json.JsonSerializer.Serialize<global::ISO20022.Pain.Document>(document!, JsonOptions);
            _output.WriteLine(json);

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
                    _output.WriteLine("Cdtr,\tCdtrAcct,\tDbtr,\tDbtrAcct,\tCcy,\tValue");

                    foreach (var item in query)
                    {
                        sum.Should().Be(item.CtrlSum);
                        _output.WriteLine($" \"{item.Cdtr?.Nm}\"\t, \"{item.CdtrAcct.Id?.Othr?.Id}\"\t, \"{item.Dbtr?.Nm}\"\t, \"{item.DbtrAcct.Id?.Othr?.Id}\"\t, \"{item.Ccy}\"\t, \"{item.Value}\"");
                    }

                    _output.WriteLine("========================================================================");
                    _output.WriteLine("Nodes");
                    _output.WriteLine("-----");

                    foreach (var node in from node in read.Nodes select node)
                    {
                        _output.WriteLine($"\nName: {node.Name}, TypeName: {node.TypeName}, SKey: {node.SKey}");
                        foreach (var edge in node.Froms)
                        {
                            _output.WriteLine($"\tName: {edge.Name}, TypeName: {edge.TypeName}, SKey: {edge.SKey}");
                        }
                    }

                    _output.WriteLine("========================================================================");
                    _output.WriteLine("Dump");

                    foreach (var item in pain.Dump())
                    {
                        _output.WriteLine($"{item}");
                    }
                    _output.WriteLine("========================================================================");
                    read.Full();
                    read.PrintCube(_output);
                }
            }
        }

        [Fact]
        public void Test2()
        {
            using var heap = new HeapSpace();
            using var pain = new ISO20022painSpace(heap);
            var serialiser = new XmlSerializer(typeof(global::ISO20022.Pain.Document),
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
                var document = serialiser.Deserialize(reader) as global::ISO20022.Pain.Document;
                if (document is not null)
                    pain.Documents.BindAll(document);
            }

            using var read = new ISO20022painSpace(pain);

#pragma warning disable CS8602 // LINQ does not support null coalescent (?.) in expressions and raised warnings
#pragma warning disable CS8629 // LINQ does not support null coalescent (?.) in results and raised warnings
            var query = from tran in read.CreditTransferTransaction61s
                        select new
                        {
                            tran.Cdtr,
                            tran.CdtrAcct,
                            tran.Amt.Value.InstdAmt.Value.Ccy,
                            tran.Amt.Value.InstdAmt.Value.Value
                        };
#pragma warning restore CS8629 // LINQ does not support null coalescent (?.) in results and raised warnings
#pragma warning restore CS8602 // LINQ does not support null coalescent (?.) in expressions and raised warnings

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

            _output.WriteLine("========================================================================");
            _output.WriteLine("Nodes");
            _output.WriteLine("-----");

            foreach (var node in from node in read.Nodes select node)
            {
                _output.WriteLine($"\nName: {node.Name}, TypeName: {node.TypeName}, SKey: {node.SKey}");
                foreach (var edge in node.Froms)
                {
                    _output.WriteLine($"\tName: {edge.Name}, TypeName: {edge.TypeName}, SKey: {edge.SKey}");
                }
            }

            _output.WriteLine("========================================================================");
            _output.WriteLine("Dump");

            foreach (var item in pain.Dump())
            {
                _output.WriteLine($"{item}");
            }
            _output.WriteLine("========================================================================");

            read.Full();
            read.PrintCube(_output);
        }
        [Fact]
        public void Test2Remote()
        {
            var g = new Guid(Convert.FromBase64String("+KVCu5fcfUKcdvs8cfe1Tw=="));
            using var remote = new global::Hiperspace.Remote.RemoteSpace("ISO20022", new ISO20022pain.MetaModel(), "https://localhost:7011/", "steve.channell@cepheis.com", "+KVCu5fcfUKcdvs8cfe1Tw==");
            using var pain = new ISO20022painSpace(remote);
            var serialiser = new XmlSerializer(typeof(global::ISO20022.Pain.Document),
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
                var document = serialiser.Deserialize(reader) as global::ISO20022.Pain.Document;
                if (document is not null)
                    pain.Documents.BindAll(document);
            }

            using var read = new ISO20022painSpace(pain);

#pragma warning disable CS8602 // LINQ does not support null coalescent (?.) in expressions and raised warnings
#pragma warning disable CS8629 // LINQ does not support null coalescent (?.) in results and raised warnings
            var query = from tran in read.CreditTransferTransaction61s
                        select new
                        {
                            tran.Cdtr,
                            tran.CdtrAcct,
                            tran.Amt.Value.InstdAmt.Value.Ccy,
                            tran.Amt.Value.InstdAmt.Value.Value
                        };
#pragma warning restore CS8629 // LINQ does not support null coalescent (?.) in results and raised warnings
#pragma warning restore CS8602 // LINQ does not support null coalescent (?.) in expressions and raised warnings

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

            _output.WriteLine("========================================================================");
            _output.WriteLine("Nodes");
            _output.WriteLine("-----");

            foreach (var node in from node in read.Nodes select node)
            {
                _output.WriteLine($"\nName: {node.Name}, TypeName: {node.TypeName}, SKey: {node.SKey}");
                foreach (var edge in node.Froms)
                {
                    _output.WriteLine($"\tName: {edge.Name}, TypeName: {edge.TypeName}, SKey: {edge.SKey}");
                }
            }
            _output.WriteLine("========================================================================");
            _output.WriteLine("Dump");

            foreach (var item in pain.Dump())
            {
                _output.WriteLine($"{item}");
            }
            _output.WriteLine("========================================================================");
        }

        [Fact]
        public void Test2SQL()
        {
            using var heap = new HeapSpace();
            using var pain = new ISO20022painSpace(heap);
            var serialiser = new XmlSerializer(typeof(global::ISO20022.Pain.Document),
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
                var document = serialiser.Deserialize(reader) as global::ISO20022.Pain.Document;
                if (document is not null)
                    pain.Documents.BindAll(document);
            }

            using var read = new ISO20022painSpace(pain);
            var engine = new Hiperspace.SQL.Engine(read);
            var sqlQuery = @"
    SELECT tran.Cdtr.Value.Nm
         , tran.CdtrAcct.Id.Value.Othr.Value.Id
         , tran.Amt.Value.InstdAmt.Value.Ccy
         , tran.Amt.Value.InstdAmt.Value.Value
    FROM   CreditTransferTransaction61s AS tran;
                ";

            _output.WriteLine("Query explain output");
            var explain = engine.Explain(sqlQuery, new Dictionary<string, object>());
            foreach (var row in explain)
                _output.WriteLine(row);

            var results = engine.Execute(sqlQuery, new Dictionary<string, object>());

            if (results is not null && results.Length > 0)
            {
                foreach (var result in results)
                {
                    PrintResultSet(result);
                }
            }
        }
        void PrintResultSet(IDictionary<string, object[]> result)
        {
            if (result is null) return;
            var cols = result.Keys.ToArray();
            if (cols is null || cols.Length == 0) return;
            var rows = result.First().Value.Length; // all items in a frame has the same number of rows

            var grid = new string[cols.Length, rows];
            var sizes = cols.Select(c => c.Length).ToArray();

            for (int c = 0; c < cols.Length; c++)
            {
                var row = result[cols[c]];
                for (int r = 0; r < row.Length && r < rows; r++)
                {
                    var node = row[r].ToString() ?? "N/A";
                    grid[c, r] = node;
                    if (node.Length > sizes[c]) sizes[c] = node.Length;
                }
            }

            var sb = new StringBuilder("|");

            for (int c = 0; c < cols.Length; c++)
            {
                sb.Append($" {cols[c].PadLeft(sizes[c])} |");
            }
            sb.AppendLine();
            sb.Append("|");
            for (int c = 0; c < cols.Length; c++)
            {
                sb.Append($"-{new string('-', sizes[c])}-|");
            }
            sb.AppendLine();
            for (int r = 0; r < rows; r++)
            {
                sb.Append("|");
                for (int c = 0; c < cols.Length; c++)
                {
                    sb.Append($" {grid[c, r].PadLeft(sizes[c])} |");
                }
                sb.AppendLine();
            }
            _output.WriteLine(sb.ToString());
        }
    }
}
