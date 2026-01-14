namespace JurosDeParcelamento.Entities
{
    public class Contract
    {
        public int Number { get; set; }
        public DateTime Date { get; set; }
        public double TotalValue { get; set; }
        public int QtyInstallments { get; set; }
        public List<Installment> Installments { get; set; }

        public Contract(int number, DateTime date, double totalValue, int qtyInstallments )
        {
            Number = number;
            Date = date;
            TotalValue = totalValue;
            QtyInstallments = qtyInstallments;
            Installments =  new List<Installment>();
        }

        public void AddInstallment(Installment installment)
        {
            Installments.Add(installment);
        }
    }
}
