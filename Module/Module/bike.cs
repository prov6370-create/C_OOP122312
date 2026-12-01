namespace module
{
    class Bike : Transport
    {
        private const decimal MaxDistanceKm = 10m;

        public Bike(int id, string name, decimal maxWeightKg)
            : base(id, name, maxWeightKg)
        {
        }

        public override decimal CalculateCost(Order order) => 20m + 5m * order.DistanceKm;

        public override bool CanTake(Order order) =>
            base.CanTake(order) && order.DistanceKm <= MaxDistanceKm;
    }
}
