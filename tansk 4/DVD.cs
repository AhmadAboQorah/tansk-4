using System;

namespace tansk_4
{
    internal class DVD : LibraryItem
    {
        public DVD(string id) : base(id)
        {
        }

        public string Director { get; set; }

        private double _runtimeMinutes;

        public double RuntimeMinutes
        {
            get { return _runtimeMinutes; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Runtime must be greater than zero.");

                _runtimeMinutes = value;
            }
        }

        public override string GetSummary()
        {
            return $"DVD: {Title}, Director: {Director}, Runtime: {RuntimeMinutes}, Year: {YearPublished}";
        }
    }
}