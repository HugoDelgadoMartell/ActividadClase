using System;
using System.Linq;
using ActividadClase;

var productos = Producto.ListaProductos();
var precio = Producto.ListaProductos().Select(p => p.Precio).ToList();
var stock = Producto.ListaProductos().Select(s => s.Stock).ToList();

// Muestra los 3 productos mas caros 

Console.WriteLine("Los 3 productos mas caros son:");
var productosMasCaros = productos.OrderByDescending(p => p.Precio).Take(3);
foreach (var producto in productosMasCaros)
{
    Console.WriteLine($"- {producto.Nombre}: ${producto.Precio}");
}

Separador();

void Separador()
{
    Console.WriteLine();
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine();
}


//Calcula cuantos productos tienen un precio menos a S/500

int contador = productos.Count(p => p.Precio < 500);
Console.WriteLine($"Cantidad de productos con precio menor a $500: {contador}");

Separador();

//Crea una consulta Linq que muestre productos con stock mayor a 20 , ordenado alfabeticamente

Console.WriteLine("Productos con stock mayor a 20, ordenados alfabéticamente:");
var productosConStockMayorA20 = productos
    .Where(p => p.Stock > 20)
    .OrderBy(p => p.Nombre);
foreach (var producto in productosConStockMayorA20) { 
    Console.WriteLine($"- {producto.Nombre}: Stock {producto.Stock}");
}   

Separador();

//Calcula el stock total por categoria usando GroupBy

var stockTotalPorCategoria = productos
    .GroupBy(p => p.Categoria)
    .Select(g => new
    {
        Categoria = g.Key,
        StockTotal = g.Sum(p => p.Stock)
    });

Console.WriteLine("Stock total por categoría:");

foreach (var categoria in stockTotalPorCategoria)
{
    Console.WriteLine($"- {categoria.Categoria}: Stock Total {categoria.StockTotal}");
}


Separador();


//Mostrar los productos cuyo nombre empiece con "C"
Console.WriteLine("Productos cuyo nombre empieza con 'C':");
var productosConC = productos
    .Where(p => p.Nombre.StartsWith("C"));
foreach (var producto in productosConC)
{
    Console.WriteLine($"- {producto.Nombre}");
}
Separador();


//listar productos de la categoria "Decoracion"
Console.WriteLine("Productos de la categoría 'Decoración':");
var productosDecoracion = productos
    .Where(p => p.Categoria == "Decoración");
foreach (var producto in productosDecoracion)
{
    Console.WriteLine($"- {producto.Nombre}");
}
Separador();


