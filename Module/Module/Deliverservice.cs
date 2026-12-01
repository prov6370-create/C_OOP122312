using System;
using System.Collections.Generic;

namespace module
{
    interface IPaymentMethod
    {
        string Name { get; }
        void Pay(decimal amount);
    }

    class CardPayment : IPaymentMethod
    {
        public string Name => "карткою";

        public void Pay(decimal amount) =>
            Console.WriteLine($"Оплата {Name}: {amount:F2} грн.");
    }

    class CashPayment : IPaymentMethod
    {
        public string Name => "готівкою";

        public void Pay(decimal amount) =>
            Console.WriteLine($"Оплата {Name}: {amount:F2} грн.");
    }

    class DeliveryRecord
    {
        public Order Order { get; }
        public Transport Transport { get; }
        public decimal Cost { get; }
        public string PaymentMethod { get; }

        public DeliveryRecord(Order order, Transport transport, decimal cost, string paymentMethod)
        {
            Order = order;
            Transport = transport;
            Cost = cost;
            PaymentMethod = paymentMethod;
        }
    }

    class DeliveryService
    {
        private readonly Dictionary<int, Transport> _transports = new Dictionary<int, Transport>();
        private readonly Dictionary<int, Order> _orders = new Dictionary<int, Order>();
        private readonly Dictionary<int, Transport> _activeOrders = new Dictionary<int, Transport>();
        private readonly List<DeliveryRecord> _history = new List<DeliveryRecord>();

        public void AddTransport(Transport transport)
        {
            if (transport.Id <= 0 || _transports.ContainsKey(transport.Id))
            {
                Console.WriteLine("Помилка: некоректний або повторний ID транспорту.");
                return;
            }

            _transports.Add(transport.Id, transport);
        }

        public void AddOrder(Order order)
        {
            if (order.Id <= 0 || _orders.ContainsKey(order.Id))
            {
                Console.WriteLine("Помилка: некоректний або повторний ID замовлення.");
                return;
            }

            if (order.WeightKg <= 0 || order.DistanceKm <= 0)
            {
                Console.WriteLine("Помилка: вага й відстань мають бути додатними.");
                return;
            }

            _orders.Add(order.Id, order);
        }

        public void ShowCosts(int orderId)
        {
            if (!TryFindOrder(orderId, out Order order))
                return;

            bool found = false;

            foreach (Transport transport in _transports.Values)
            {
                if (!transport.CanTake(order))
                    continue;

                string status = transport.IsBusy ? "зайнятий" : "вільний";
                Console.WriteLine($"{transport.Name}: {transport.CalculateCost(order):F2} грн. ({status})");
                found = true;
            }

            if (!found)
                Console.WriteLine("Немає транспорту, який може взяти це замовлення.");
        }

        public void AssignOrder(int orderId, int transportId)
        {
            if (!TryFindOrder(orderId, out Order order))
                return;

            if (order.Status != OrderStatus.New)
            {
                Console.WriteLine("Помилка: замовлення вже призначене або доставлене.");
                return;
            }

            if (!_transports.TryGetValue(transportId, out Transport transport))
            {
                Console.WriteLine("Помилка: транспорт не знайдено.");
                return;
            }

            if (transport.IsBusy)
            {
                Console.WriteLine($"Помилка: транспорт «{transport.Name}» зайнятий.");
                return;
            }

            if (!transport.CanTake(order))
            {
                Console.WriteLine($"Помилка: транспорт «{transport.Name}» не може взяти це замовлення.");
                return;
            }

            transport.Occupy();
            order.SetStatus(OrderStatus.Active);
            _activeOrders.Add(orderId, transport);

            Console.WriteLine($"Замовлення №{orderId} призначено транспорту «{transport.Name}».");
        }

        public void DeliverOrder(int orderId, IPaymentMethod payment)
        {
            if (!_activeOrders.TryGetValue(orderId, out Transport transport))
            {
                Console.WriteLine($"Помилка: активне замовлення №{orderId} не знайдено.");
                return;
            }

            Order order = _orders[orderId];
            decimal cost = transport.CalculateCost(order);

            payment.Pay(cost);
            _history.Add(new DeliveryRecord(order, transport, cost, payment.Name));

            order.SetStatus(OrderStatus.Delivered);
            transport.Release();
            _activeOrders.Remove(orderId);

            Console.WriteLine($"Замовлення №{orderId} доставлено. Транспорт звільнено.");
        }

        public void ShowActiveOrders()
        {
            if (_activeOrders.Count == 0)
            {
                Console.WriteLine("Активних замовлень немає.");
                return;
            }

            foreach (KeyValuePair<int, Transport> pair in _activeOrders)
            {
                Order order = _orders[pair.Key];

                Console.WriteLine(
                    $"№{order.Id}: {order.Description}, {order.WeightKg} кг, " +
                    $"{order.DistanceKm} км; транспорт: {pair.Value.Name}.");
            }
        }

        public void ShowDeliveryHistory()
        {
            if (_history.Count == 0)
            {
                Console.WriteLine("Історія доставок порожня.");
                return;
            }

            foreach (DeliveryRecord record in _history)
            {
                Console.WriteLine(
                    $"№{record.Order.Id}: {record.Order.Description}; " +
                    $"транспорт: {record.Transport.Name}; " +
                    $"вартість: {record.Cost:F2} грн.; оплата: {record.PaymentMethod}.");
            }
        }

        private bool TryFindOrder(int orderId, out Order order)
        {
            if (_orders.TryGetValue(orderId, out order))
                return true;

            Console.WriteLine($"Помилка: замовлення №{orderId} не знайдено.");
            return false;
        }
    }
}
