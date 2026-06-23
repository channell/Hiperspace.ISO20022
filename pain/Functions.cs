using System;
using System.Collections.Generic;
using System.Text;

namespace ISO20022
{
    /*
%function(unary, OwnerDbtr, ISO20022.Functions.OwnerDbtr, ISO20022.Static.Party_Dbtr);
%function(unary, OwnerUltmtDbtr, ISO20022.Functions.OwnerUltmtDbtr, ISO20022.Static.Party_UltmtDbtr);
%function(unary, OwnerChrgsAcct, ISO20022.Functions.OwnerChrgsAcct, ISO20022.Static.CashAccount_ChrgsAcct);
%function(unary, OwnerDbtrAcct, ISO20022.Functions.OwnerDbtrAcct, ISO20022.Static.CashAccount_DbtrAcct);
     */
    public static class Functions
    {
        public static ISO20022.Static.Party_Dbtr? OwnerDbtr(ISO20022.Pain001001.PaymentInstruction44? owner)
        {
            return owner?.Dbtr?.Id;
        }

        public static ISO20022.Static.Party_UltmtDbtr? OwnerUltmtDbtr(ISO20022.Pain001001.PaymentInstruction44? owner)
        {
            return owner?.UltmtDbtr?.Id;
        }

        public static ISO20022.Static.CashAccount_ChrgsAcct? OwnerChrgsAcct(ISO20022.Pain001001.PaymentInstruction44? owner)
        {
            return owner?.ChrgsAcct;
        }

        public static ISO20022.Static.CashAccount_DbtrAcct? OwnerDbtrAcct(ISO20022.Pain001001.PaymentInstruction44? owner)
        {
            return owner?.DbtrAcct;
        }
    }
}
