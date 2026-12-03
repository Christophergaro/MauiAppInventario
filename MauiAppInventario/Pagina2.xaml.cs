namespace MauiAppInventario;

public partial class Pagina2 : ContentPage
{
    private Productos productos = new Productos();
    private int idProducto;

    public Pagina2(int id)
    {
        InitializeComponent();

        idProducto = id;

        if (idProducto == 0)
        {
            cmdEliminar.IsVisible = false;
        }
        else
        {
            CargarProducto();
        }
    }

    private void CargarProducto()
    {
        Producto? producto = productos.ReadById(idProducto);

        if (producto != null)
        {
            txtNombre.Text = producto.Nombre;
            txtPrecio.Text = producto.Precio.ToString();
            txtCantidad.Text = producto.Cantidad.ToString();
        }
    }

    private async void cmdGuardar_Clicked(
        object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            !double.TryParse(txtPrecio.Text, out double precio) ||
            !int.TryParse(txtCantidad.Text, out int cantidad) ||
            !double.IsFinite(precio) ||
            precio < 0 || cantidad < 0)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Ingrese correctamente todos los datos",
                "Aceptar");

            return;
        }

        Producto producto = new Producto
        {
            Id = idProducto,
            Nombre = txtNombre.Text.Trim(),
            Precio = precio,
            Cantidad = cantidad
        };

        if (idProducto == 0)
        {
            productos.Create(producto);
        }
        else
        {
            productos.Update(producto);
        }

        await DisplayAlertAsync(
            "Inventario",
            "Producto guardado correctamente",
            "Aceptar");

        await Navigation.PopAsync();
    }

    private async void cmdEliminar_Clicked(
        object? sender, EventArgs e)
    {
        bool respuesta = await DisplayAlertAsync(
            "Eliminar",
            "¿Desea eliminar este producto?",
            "Si",
            "No");

        if (respuesta)
        {
            productos.Delete(idProducto);

            await Navigation.PopAsync();
        }
    }

    private async void cmdCancelar_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}