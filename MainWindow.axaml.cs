using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lab4;

public partial class MainWindow : Window
{
    private Repository<Device> devices = new();

    private DeviceAction<Device>? OnDeviceAdded;

    public MainWindow()
    {
        InitializeComponent();

        DeviceAction<Device> logger =
            d => System.Console.WriteLine(
                $"Added device: {d.Brand}");

        OnDeviceAdded = logger;
    }

    private void Add_Click(
        object? sender,
        RoutedEventArgs e)
    {
        string brand = BrandBox.Text ?? "";

        string? type =
            (TypeBox.SelectedItem as ComboBoxItem)?
            .Content?
            .ToString();

        Device? device = type switch
        {
            "Monitor" => new Monitor(brand),
            "Mouse" => new Mouse(brand),
            _ => null
        };

        if (device != null)
        {
            devices.Add(device);

            OnDeviceAdded?.Invoke(device);

            Refresh(devices.GetAll());
        }
    }

    private void Search_Click(
        object? sender,
        RoutedEventArgs e)
    {
        string keyword =
            SearchBox.Text?.ToLower() ?? "";

        DeviceFilter filter = delegate(Device d)
        {
            return d.Brand
                .ToLower()
                .Contains(keyword);
        };

        var filtered = devices.Filter(filter);

        Refresh(filtered);
    }

    private void Refresh(List<Device> list)
    {
        DeviceList.ItemsSource =
            list.Select(d =>
                $"{d.GetType().Name}: {d.Brand}")
            .ToList();
    }
}
