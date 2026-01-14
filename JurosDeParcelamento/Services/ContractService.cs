using JurosDeParcelamento.Services.Interfaces;
using JurosDeParcelamento.Entities;

namespace JurosDeParcelamento.Services
{
    public class ContractService : IContractService
    {
        private readonly IOnlyPaymentService _onlyPaymentService;

        public ContractService( IOnlyPaymentService onlyPaymentService)
        {
            _onlyPaymentService = onlyPaymentService;
        }

        public Contract ProcessInstallments(Contract contract)
        {
            double basicQuota = contract.TotalValue / contract.QtyInstallments;
            for (int i = 1; i <= contract.QtyInstallments; i++)
            {
                DateTime date = contract.Date.AddMonths(i);
                double updateQuota = basicQuota + _onlyPaymentService.Interest(basicQuota, i);
                double fullQuota = updateQuota + _onlyPaymentService.PaymentFee(updateQuota);
                contract.AddInstallment(new Installment(date, fullQuota));
            }

            return contract;
        }

    }
}
