using System;

namespace KooliProjekt.Application.Dto
{
    public class MyRegistrationListItemDto
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventStartDateTime { get; set; }
        public decimal EventPrice { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsUpcoming { get; set; }
        public int? InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public bool IsPaid { get; set; }
    }
}
