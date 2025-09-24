using DomainEventDemo.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo.Domain.Handlers
{
    public class AddHistoryLogHandler : IEventHandler<OrderCreatedEvent>
    {
        public void Handle(OrderCreatedEvent domainEvent)
        {
            Console.WriteLine($"📝 Ghi log: Order {domainEvent.OrderId} được tạo lúc {domainEvent.CreatedAt}");
        }
    }
}
