using ISO20022.Static;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static HiLang.Ast.Boolean;

namespace ISO20022pain
{
    public partial class ISO20022painSpace 
    {
     
        /// <summary>
        /// Add triggers to create dimensions if they do not exists
        /// </summary>
        protected override void OnInitialized()
        {

            Party_Cdtrs.OnBound += Party_Cdtrs_OnBound;
            Party_Dbtrs.OnBound += Party_Dbtrs_OnBound;
            Party_UltmtDbtrs.OnBound += Party_UltmtDbtrs_OnBound;
            Party_UltmtCdtrs.OnBound += Party_UltmtCdtrs_OnBound;
            CashAccount_ChrgsAccts.OnBound += CashAccount_ChrgsAccts_OnBound;
            CashAccount_CdtrAccts.OnBound += CashAccount_CdtrAccts_OnBound;
            CashAccount_DbtrAccts.OnBound += CashAccount_DbtrAccts_OnBound;
            CashAccount_CdtrAgtAccts.OnBound += CashAccount_CdtrAgtAccts_OnBound;
            CashAccount_IntrmyAgt3Accts.OnBound += CashAccount_IntrmyAgt3Accts_OnBound;
            CashAccount_IntrmyAgt2Accts.OnBound += CashAccount_IntrmyAgt2Accts_OnBound;
            CashAccount_IntrmyAgt1Accts.OnBound += CashAccount_IntrmyAgt1Accts_OnBound;
            BranchAndFinancialInstitution_CdtrAgts.OnBound += BranchAndFinancialInstitution_CdtrAgts_OnBound;
            BranchAndFinancialInstitution_IntrmyAgt3s.OnBound += BranchAndFinancialInstitution_IntrmyAgt3s_OnBound;
            BranchAndFinancialInstitution_IntrmyAgt2s.OnBound += BranchAndFinancialInstitution_IntrmyAgt2s_OnBound;
            BranchAndFinancialInstitution_IntrmyAgt1s.OnBound += BranchAndFinancialInstitution_IntrmyAgt1s_OnBound;
        }

        private void BranchAndFinancialInstitution_IntrmyAgt1s_OnBound(BranchAndFinancialInstitution_IntrmyAgt1 entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.FinInstnId?.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.FinInstnId?.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.FinInstnId?.BICFI is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.FinInstnId?.BICFI
                };
                Banks.Bind(bank, false);
            }
        }

        private void BranchAndFinancialInstitution_IntrmyAgt2s_OnBound(BranchAndFinancialInstitution_IntrmyAgt2 entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.FinInstnId?.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.FinInstnId?.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.FinInstnId?.BICFI is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.FinInstnId?.BICFI
                };
                Banks.Bind(bank, false);
            }
        }

        private void BranchAndFinancialInstitution_IntrmyAgt3s_OnBound(BranchAndFinancialInstitution_IntrmyAgt3 entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.FinInstnId?.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.FinInstnId?.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.FinInstnId?.BICFI is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.FinInstnId?.BICFI
                };
                Banks.Bind(bank, false);
            }
        }

        private void BranchAndFinancialInstitution_CdtrAgts_OnBound(BranchAndFinancialInstitution_CdtrAgt entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.FinInstnId?.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.FinInstnId?.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.FinInstnId?.BICFI is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.FinInstnId?.BICFI
                };
                Banks.Bind(bank, false);
            }
        }

        private void CashAccount_IntrmyAgt1Accts_OnBound(CashAccount_IntrmyAgt1Acct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void CashAccount_IntrmyAgt2Accts_OnBound(CashAccount_IntrmyAgt2Acct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void CashAccount_IntrmyAgt3Accts_OnBound(CashAccount_IntrmyAgt3Acct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void CashAccount_CdtrAgtAccts_OnBound(CashAccount_CdtrAgtAcct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void CashAccount_DbtrAccts_OnBound(ISO20022.Static.CashAccount_DbtrAcct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void CashAccount_CdtrAccts_OnBound(ISO20022.Static.CashAccount_CdtrAcct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void CashAccount_ChrgsAccts_OnBound(ISO20022.Static.CashAccount_ChrgsAcct entity)
        {
            // reference to entity.Account will trigger a Get() from Hiperspace, if null
            // then we need to create an Account to be visible as a graph and cube dimension
            if (entity.Id?.IBAN is not null && entity.Account is null)
            {
                var account = new Account
                {
                    IBAN = entity.Id?.IBAN
                };
                Accounts.Bind(account, false);
            }
        }

        private void Party_UltmtCdtrs_OnBound(ISO20022.Static.Party_UltmtCdtr entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.AnyBIC is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.AnyBIC
                };
                Banks.Bind(bank, false);
            }
        }

        private void Party_UltmtDbtrs_OnBound(ISO20022.Static.Party_UltmtDbtr entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.AnyBIC is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.AnyBIC
                };
                Banks.Bind(bank, false);
            }
        }

        private void Party_Dbtrs_OnBound(ISO20022.Static.Party_Dbtr entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.AnyBIC is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.AnyBIC
                };
                Banks.Bind(bank, false);
            }
        }

        private void Party_Cdtrs_OnBound(ISO20022.Static.Party_Cdtr entity)
        {
            // reference to entity.LegalEntity will trigger a Get() from Hiperspace, if null
            // then we need to create a LegalEntity to be visible as a graph and cube dimension
            if (entity.LEI is not null && entity.LegalEntity is null)
            {
                var lei = new LegalEntity
                {
                    LEI = entity.LEI
                };
                LegalEntitys.Bind(lei, false);
            }

            // reference to entity.Bank will trigger a Get() from Hiperspace, if null
            // then we need to create a Bank to be visible as a graph and cube dimension
            if (entity.AnyBIC is not null && entity.Bank is null)
            {
                var bank = new Bank
                {
                    AnyBIC = entity.AnyBIC
                };
                Banks.Bind(bank, false);
            }
        }
    }
}
