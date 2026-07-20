using ISO20022.Cube;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit.Abstractions;

namespace Hiperspace.ISO20022.Test.Samples
{
    /// <summary>
    /// Simulate the aggregation that will bew performed by HiperSpace.DB
    /// </summary>
    public static class FakeAggregation
    {
        public static void Full (this global::ISO20022pain.ISO20022painSpace space)
        {
            var query =
                from row in space.CreditTransferTransactions
                group row by new
                {
                    row.BranchAndFinancialInstitution_CdtrAgt_Dimension,
                    row.BranchAndFinancialInstitution_IntrmyAgt1_Dimension,
                    row.BranchAndFinancialInstitution_IntrmyAgt2_Dimension,
                    row.BranchAndFinancialInstitution_IntrmyAgt3_Dimension,
                    row.CashAccount_CdtrAcct_Dimension,
                    row.CashAccount_DbtrAcct_Dimension,
                    row.CashAccount_ChrgsAcct_Dimension,
                    row.CashAccount_CdtrAgtAcct_Dimension,
                    row.CashAccount_IntrmyAgt1Acct_Dimension,
                    row.CashAccount_IntrmyAgt2Acct_Dimension,
                    row.CashAccount_IntrmyAgt3Acct_Dimension,
                } into g
                select new CreditTransferTransaction_Fact
                {
                    BranchAndFinancialInstitution_CdtrAgt = g.Key.BranchAndFinancialInstitution_CdtrAgt_Dimension,
                    BranchAndFinancialInstitution_IntrmyAgt1 = g.Key.BranchAndFinancialInstitution_IntrmyAgt1_Dimension,
                    BranchAndFinancialInstitution_IntrmyAgt2 = g.Key.BranchAndFinancialInstitution_IntrmyAgt2_Dimension,
                    BranchAndFinancialInstitution_IntrmyAgt3 = g.Key.BranchAndFinancialInstitution_IntrmyAgt3_Dimension,
                    CashAccount_CdtrAcct = g.Key.CashAccount_CdtrAcct_Dimension,
                    CashAccount_DbtrAcct = g.Key.CashAccount_DbtrAcct_Dimension,
                    CashAccount_ChrgsAcct = g.Key.CashAccount_ChrgsAcct_Dimension,
                    CashAccount_CdtrAgtAcct = g.Key.CashAccount_CdtrAgtAcct_Dimension,
                    CashAccount_IntrmyAgt1Acct = g.Key.CashAccount_IntrmyAgt1Acct_Dimension,
                    CashAccount_IntrmyAgt2Acct = g.Key.CashAccount_IntrmyAgt2Acct_Dimension,
                    CashAccount_IntrmyAgt3Acct = g.Key.CashAccount_IntrmyAgt3Acct_Dimension,

                    InstdAmt_Close = g.Sum(v => v.InstdAmt_Close),
                    InstdAmt_Spot = g.Sum(v => v.InstdAmt_Spot),
                    EqvtAmt_Close = g.Sum(v => v.EqvtAmt_Close),
                    EqvtAmt_Spot = g.Sum(v => v.EqvtAmt_Spot)
                };

            foreach (var fact in query)
            {
                space.CreditTransferTransaction_Facts.Add(fact);
            }
        }
        public static void PrintCube(this global::ISO20022pain.ISO20022painSpace space, ITestOutputHelper output)
        {
            var query =
                (from row in space.BranchAndFinancialInstitution_CdtrAgts
                 let key = row.BankName ?? row.LegalEntityName
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.BranchAndFinancialInstitution_IntrmyAgt1s
                 let key = row.BankName ?? row.LegalEntityName
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.BranchAndFinancialInstitution_IntrmyAgt2s
                 let key = row.BankName ?? row.LegalEntityName
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.BranchAndFinancialInstitution_IntrmyAgt3s
                 let key = row.BankName ?? row.LegalEntityName
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_CdtrAccts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_DbtrAccts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_ChrgsAccts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_CdtrAgtAccts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_IntrmyAgt1Accts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_IntrmyAgt1Accts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_IntrmyAgt2Accts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                .Union
                (from row in space.CashAccount_IntrmyAgt3Accts
                 let key = row.Nm
                 select new { key, row.CreditTransferTransaction_Cube }
                )
                ;

            foreach (var row in query)
            {
                var fact = row.CreditTransferTransaction_Cube;
                output.WriteLine($"{row?.key} has {fact?.InstdAmt_Close} / {fact?.InstdAmt_Spot}");
            }
        }
    }
}
