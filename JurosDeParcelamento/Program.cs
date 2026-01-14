using JurosDeParcelamento.Services;
using JurosDeParcelamento.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using JurosDeParcelamento.Entities;

var serviceCollection = new ServiceCollection();

serviceCollection.AddScoped<IOnlyPaymentService, PaypalService>();
serviceCollection.AddScoped<IContractService, ContractService>();

var serviceProvider = serviceCollection.BuildServiceProvider();

Console.WriteLine("Enter contract data");
Console.Write("Number: ");
int number = Convert.ToInt32(Console.ReadLine());
Console.Write("Date (dd/MM/yyyy): ");
string date = Convert.ToString(Console.ReadLine());
Console.Write("Contract value: ");
double value = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter number of installments: ");
int qtyInstallment = Convert.ToInt32(Console.ReadLine());

Contract contract = new Contract(number, Convert.ToDateTime(date), value, qtyInstallment);

var contractService = serviceProvider.GetService<IContractService>();

var contratoProcessado = contractService.ProcessInstallments(contract);

Console.WriteLine("Installments: ");
foreach (var installment in contratoProcessado.Installments)
{
    Console.WriteLine(installment.ToString());
}