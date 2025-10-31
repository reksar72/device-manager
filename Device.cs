using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public enum DeviceType
{
    Computer,
    GamingConsole,
    VRHeadset
}

public enum DeviceStatus
{
    Free,
    Busy,
    Maintenance
}

public struct Specifications
{
    public string CPU;
    public string GPU;
    public int RAM;

    public Specifications(string cpu, string gpu, int ram)
    {
        CPU = cpu;
        GPU = gpu;
        RAM = ram;
    }
}

public class Device : IComparable<Device>
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; }

    public DeviceType Type { get; set; }

    public DeviceStatus Status { get; set; }

    [Range(0.1, 10000)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public double Rating { get; set; }

    [Range(1, 1000)]
    public int UsageCount { get; set; }

    public DateTime CreatedDate { get; set; }

    public Specifications Specs { get; set; }

    public Device()
    {
        CreatedDate = DateTime.Now;
        Status = DeviceStatus.Free;
    }

    public int CompareTo(Device other)
    {
        return Id.CompareTo(other.Id);
    }

    public override bool Equals(object obj)
    {
        return obj is Device device && Id == device.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Type: {Type}, Status: {Status}, Price: {Price}, Rating: {Rating}";
    }
}