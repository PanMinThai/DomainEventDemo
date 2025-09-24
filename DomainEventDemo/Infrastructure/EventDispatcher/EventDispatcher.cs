using DomainEventDemo.Domain.Events;
using DomainEventDemo.Domain.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainEventDemo.Infrastructure.EventDispatcher
{
    public class EventDispatcher
    {
        private readonly Dictionary<Type, List<object>> _handlers = new();

        // Đăng ký handler
        public void RegisterHandler<TEvent>(IEventHandler<TEvent> handler) where TEvent : IDomainEvent
        {
            var eventType = typeof(TEvent);
            if (!_handlers.ContainsKey(eventType))
                _handlers[eventType] = new List<object>();

            _handlers[eventType].Add(handler);
        }

        // Publish event đến tất cả handler đã đăng ký
        public void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent
        {
            var eventType = domainEvent.GetType();
            if (_handlers.ContainsKey(eventType))
            {
                foreach (var handlerObj in _handlers[eventType])
                {
                    var handler = (IEventHandler<TEvent>)handlerObj;
                    handler.Handle(domainEvent);
                }
            }
        }
    }
}
