namespace MauiAppInventario;

public partial class MainPage : ContentPage
{
    private Productos productos = new Productos();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarProductos();
    }

    private void CargarProductos()
    {
        lstProductos.ItemsSource = productos.ReadAll();
    }

    private async void cmdNuevo_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pagina2(0));
    }

    private async void lstProductos_SelectionChanged(
        object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Producto producto)
        {
            lstProductos.SelectedItem = null;

            await Navigation.PushAsync(
                new Pagina2(producto.Id));
        }
    }
}
