namespace GameSimulator.Hardware
{
    public class Computer
    {
        public HardwareSpecs Specs { get; }
        public int AvailableHdd { get; private set; }

        public Computer(HardwareSpecs specs)
        {
            Specs = specs;
            AvailableHdd = specs.HddSpaceGb;
        }

        public bool ConsumeHdd(int amount)
        {
            if (AvailableHdd >= amount)
            {
                AvailableHdd -= amount;
                return true;
            }
            return false;
        }
    }
}