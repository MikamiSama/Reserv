namespace Reserv
{
    public class Reservoir
    {
        public double Volume { get; }
        public string Material { get; }
        public bool IsFilled { get; private set; }
        public double CurrentVolume { get; private set; }

        public Reservoir(double volume)
        {
            Volume = volume;
            Material = "Unknown";
            IsFilled = false;
            CurrentVolume = 0;
        }

        public Reservoir(double volume, string material)
        {
            Volume = volume;
            Material = material;
            IsFilled = false;
            CurrentVolume = 0;
        }

        public Reservoir(double volume, string material, bool isFilled)
        {
            Volume = volume;
            Material = material;
            IsFilled = isFilled;
            CurrentVolume = isFilled ? volume : 0;
        }

        public void Fill(double amount)
        {
            if (amount <= 0) return;
            CurrentVolume += amount;
            if (CurrentVolume >= Volume)
            {
                CurrentVolume = Volume;
                IsFilled = true;
            }
            else
            {
                IsFilled = false;
            }
        }

        public void Empty(double amount)
        {
            if (amount <= 0) return;
            CurrentVolume -= amount;
            if (CurrentVolume <= 0)
            {
                CurrentVolume = 0;
                IsFilled = false;
            }
            else if (CurrentVolume < Volume)
            {
                IsFilled = false;
            }
        }

        public void FillToTop()
        {
            CurrentVolume = Volume;
            IsFilled = true;
        }

        public void EmptyAll()
        {
            CurrentVolume = 0;
            IsFilled = false;
        }
    }
}