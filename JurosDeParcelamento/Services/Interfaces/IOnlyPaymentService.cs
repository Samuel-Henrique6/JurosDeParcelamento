namespace JurosDeParcelamento.Services.Interfaces
{
    public interface IOnlyPaymentService
    {
        double PaymentFee(double amount);
        double Interest(double amount, int months);
    }
}
