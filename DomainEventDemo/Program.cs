using DomainEventDemo.Domain.Aggregates;
using DomainEventDemo.Domain.Handlers;
using DomainEventDemo.Infrastructure.EventDispatcher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var dispatcher = new EventDispatcher();

            // Đăng ký các handler
            dispatcher.RegisterHandler(new SendEmailHandler());
            dispatcher.RegisterHandler(new UpdateInventoryHandler());
            dispatcher.RegisterHandler(new AddHistoryLogHandler());

            var orderAggregate = new OrderAggregate(dispatcher);

            // Tạo order -> phát event -> handler chạy
            orderAggregate.CreateOrder("customer@example.com");
        }
    }
}
