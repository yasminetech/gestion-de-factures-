using System;

namespace examen_de_fin_de_cursus
{
    public class Invoice
    {
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public DateTime PaymentDeadline { get; set; }
        public string PaymentMethod { get; set; }
        public string Observation { get; set; }

        public Invoice()
        {
            Date = DateTime.Now;
            PaymentDeadline = DateTime.Now.AddDays(30);
        }
    }
}
