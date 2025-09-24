using DomainEventDemo.Domain.Events;
using DomainEventDemo.Infrastructure.EventDispatcher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo.Domain.Aggregates
{
    public class OrderAggregate
    {
        private readonly EventDispatcher _dispatcher;

        public OrderAggregate(EventDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public void CreateOrder(string customerEmail)
        {
            // Tạo Order
            var orderId = Guid.NewGuid();
            Console.WriteLine($"✅ Order {orderId} được tạo thành công!");

            // Phát sinh Domain Event
            var orderCreatedEvent = new OrderCreatedEvent(orderId, customerEmail);

            // Publish event -> gửi đến Dispatcher
            _dispatcher.Dispatch(orderCreatedEvent);
        }
    }
}
