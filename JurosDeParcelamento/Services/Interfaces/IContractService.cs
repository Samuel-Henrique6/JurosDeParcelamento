using JurosDeParcelamento.Entities;

namespace JurosDeParcelamento.Services.Interfaces
{
    public interface IContractService
    {
        Contract ProcessInstallments (Contract contract);
    }
}
