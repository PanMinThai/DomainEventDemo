using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo.Domain.Events
{
    public class OrderCreatedEvent : IDomainEvent
    {
        public Guid OrderId { get; }       
        public string CustomerEmail { get; }
        public DateTime CreatedAt { get; }

        public OrderCreatedEvent(Guid orderId, string email)
        {
            OrderId = orderId;
            CustomerEmail = email;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
