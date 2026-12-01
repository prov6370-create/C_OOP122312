namespace module
{
    enum OrderStatus
    {
        New,
        Active,
        Delivered
    }

    class Order
    {
        public int Id { get; }
        public string Description { get; }
        public decimal WeightKg { get; }
        public decimal DistanceKm { get; }
        public OrderStatus Status { get; private set; } = OrderStatus.New;

        public Order(int id, string description, decimal weightKg, decimal distanceKm)
        {
            Id = id;
            Description = description;
            WeightKg = weightKg;
            DistanceKm = distanceKm;
        }

        internal void SetStatus(OrderStatus status) => Status = status;
    }
}
