# listlab - Mini Shop (ASP.NET Core MVC)

A simple ASP.NET Core MVC (.NET 10) web application that displays a list of products, supports searching by name, filters by category, and shows a details page for each product.

## Features
- **Product Listing:** Displays all products from an in-memory `List<Product>`.
- **Search:** Filters products by name via query string (`?search=...`). Shows *"No products found"* if nothing matches.
- **Filter by Category:** Displays only products in the selected category (`?category=...`).
- **Product Details:** Dedicated page showing each product's name, price, category, and description.

## Project Structure
- `Models/Product.cs` (or `products.cs`): Defines the `Product` model (`Id`, `Name`, `Price`, `Category`, `Description`).
- `Controllers/ListsController.cs`: Contains the static product list and the `Index` (list, search, filter) and `Details` actions.
- `Views/Lists/Index.cshtml`: Displays the search form, category filter links, and product list.
- `Views/Lists/Details.cshtml`: Displays the details of a single product.

## How to Run
Open a terminal inside the `listlab` folder and run:

```bash
dotnet run
