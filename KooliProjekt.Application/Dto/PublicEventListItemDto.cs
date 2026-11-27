using System;

namespace KooliProjekt.Application.Dto
{
    public class PublicEventListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public decimal Price { get; set; }
        public bool IsRegistered { get; set; }
    }
}
