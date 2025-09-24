using DomainEventDemo.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo.Domain.Handlers
{
    public class SendEmailHandler : IEventHandler<OrderCreatedEvent>
    {
        public void Handle(OrderCreatedEvent domainEvent)
        {
            Console.WriteLine($"📧 Gửi email xác nhận cho {domainEvent.CustomerEmail}");
        }
    }
}
