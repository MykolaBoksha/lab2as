namespace GameSimulator.Hardware
{
    public record HardwareSpecs(int CpuCores, int RamGb, int GpuVramGb, int HddSpaceGb, bool HasInternet);
}