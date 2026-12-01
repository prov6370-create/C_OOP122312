namespace module
{
    abstract class Transport
    {
        public int Id { get; }
        public string Name { get; }
        public decimal MaxWeightKg { get; }
        public bool IsBusy { get; private set; }

        protected Transport(int id, string name, decimal maxWeightKg)
        {
            Id = id;
            Name = name;
            MaxWeightKg = maxWeightKg;
        }

        public abstract decimal CalculateCost(Order order);

        public virtual bool CanTake(Order order) => order.WeightKg <= MaxWeightKg;

        internal void Occupy() => IsBusy = true;

        internal void Release() => IsBusy = false;
    }
}
