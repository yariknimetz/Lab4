using System.Collections.Generic;
using System.Linq;

Lab4

public static class DeviceHelper
{
    public static List<T> SearchByBrand<T>(
        List<T> devices,
        string keyword)
        where T : Device
    {
        return devices
            .Where(d => d.Brand.ToLower().Contains(keyword.ToLower()))
            .ToList();
    }
}
