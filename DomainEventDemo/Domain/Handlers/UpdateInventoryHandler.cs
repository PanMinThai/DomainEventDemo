using DomainEventDemo.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo.Domain.Handlers
{
    public class UpdateInventoryHandler : IEventHandler<OrderCreatedEvent>
    {
        public void Handle(OrderCreatedEvent domainEvent)
        {
            Console.WriteLine($"📦 Cập nhật tồn kho cho đơn hàng {domainEvent.OrderId}");
        }
    }
}
