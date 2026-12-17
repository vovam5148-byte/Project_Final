using System.Globalization;

namespace OnlineStore;

internal class Program
{
    private static readonly List<Product> Products = new()
    {
        new(1, "Смартфон Samsung Galaxy", "Электроника", 59990m, 8),
        new(2, "Наушники JBL", "Электроника", 7990m, 15),
        new(3, "Ноутбук Lenovo", "Электроника", 84990m, 4),
        new(4, "Футболка Basic", "Одежда", 1490m, 20),
        new(5, "Кроссовки Nike", "Одежда", 9990m, 6),
        new(6, "Рюкзак городской", "Аксессуары", 3490m, 10),
        new(7, "Книга «Чистый код»", "Книги", 1890m, 12),
        new(8, "Настольная игра", "Развлечения", 2590m, 7)
    };

    private static readonly List<CartItem> Cart = new();
    private static readonly List<Order> Orders = new();
    private static int nextOrderId = 1;

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("======================================");
        Console.WriteLine("          ONLINE STORE");
        Console.WriteLine("     Магазин товаров онлайн");
        Console.WriteLine("======================================");

        Console.Write("Введите ваше имя: ");
        string customerName = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(customerName))
            customerName = "Покупатель";

        bool isRunning = true;
        while (isRunning)
        {
            ShowMainMenu();
            Console.Write("Выберите действие: ");

            switch (Console.ReadLine())
            {
                case "1":
                    ShowProducts(Products);
                    break;
                case "2":
                    SearchProducts();
                    break;
                case "3":
                    ShowCategories();
                    break;
                case "4":
                    AddToCart();
                    break;
                case "5":
                    ShowCart();
                    break;
                case "6":
                    RemoveFromCart();
                    break;
                case "7":
                    Checkout(customerName);
                    break;
                case "8":
                    ShowOrders(customerName);
                    break;
                case "0":
                    Console.WriteLine("Спасибо за покупки! До свидания.");
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Такого пункта нет. Попробуйте ещё раз.");
                    break;
            }

            if (isRunning)
                Pause();
        }
    }

    private static void ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("--------------- МЕНЮ ----------------");
        Console.WriteLine("1. Посмотреть все товары");
        Console.WriteLine("2. Найти товар");
        Console.WriteLine("3. Товары по категориям");
        Console.WriteLine("4. Добавить товар в корзину");
        Console.WriteLine("5. Посмотреть корзину");
        Console.WriteLine("6. Удалить товар из корзины");
        Console.WriteLine("7. Оформить заказ");
        Console.WriteLine("8. Мои заказы");
        Console.WriteLine("0. Выход");
        Console.WriteLine("--------------------------------------");
    }

    private static void ShowProducts(IEnumerable<Product> products)
    {
        Console.WriteLine();
        Console.WriteLine("ID | Название                         | Категория      | Цена       | Остаток");
        Console.WriteLine(new string('-', 88));
        foreach (Product product in products)
        {
            Console.WriteLine($"{product.Id,-2} | {product.Name,-32} | {product.Category,-14} | {product.Price,9:N2} ₽ | {product.Stock,7}");
        }
    }

    private static void SearchProducts()
    {
        Console.Write("Введите название товара: ");
        string query = Console.ReadLine()?.Trim() ?? "";
        var found = Products.Where(p =>
            p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        if (found.Count == 0)
            Console.WriteLine("Ничего не найдено.");
        else
            ShowProducts(found);
    }

    private static void ShowCategories()
    {
        var categories = Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        Console.WriteLine("Категории:");
        for (int i = 0; i < categories.Count; i++)
            Console.WriteLine($"{i + 1}. {categories[i]}");

        Console.Write("Выберите категорию: ");
        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 || choice > categories.Count)
        {
            Console.WriteLine("Некорректный номер категории.");
            return;
        }

        ShowProducts(Products.Where(p => p.Category == categories[choice - 1]));
    }

    private static void AddToCart()
    {
        ShowProducts(Products);
        Console.Write("Введите ID товара: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID должен быть числом.");
            return;
        }

        Product? product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            Console.WriteLine("Товар с таким ID не найден.");
            return;
        }

        Console.Write("Введите количество: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
        {
            Console.WriteLine("Количество должно быть положительным числом.");
            return;
        }

        int alreadyInCart = Cart.Where(item => item.Product.Id == id).Sum(item => item.Quantity);
        if (quantity + alreadyInCart > product.Stock)
        {
            Console.WriteLine($"Недостаточно товара на складе. Доступно: {product.Stock - alreadyInCart}.");
            return;
        }

        CartItem? existing = Cart.FirstOrDefault(item => item.Product.Id == id);
        if (existing is null)
            Cart.Add(new CartItem(product, quantity));
        else
            existing.Quantity += quantity;

        Console.WriteLine($"Добавлено в корзину: {product.Name} × {quantity}.");
    }

    private static void ShowCart()
    {
        if (Cart.Count == 0)
        {
            Console.WriteLine("Корзина пока пуста.");
            return;
        }

        Console.WriteLine("-------------- КОРЗИНА ---------------");
        decimal total = 0;
        foreach (CartItem item in Cart)
        {
            decimal lineTotal = item.Product.Price * item.Quantity;
            total += lineTotal;
            Console.WriteLine($"{item.Product.Name} × {item.Quantity} = {lineTotal:N2} ₽");
        }
        Console.WriteLine("--------------------------------------");
        Console.WriteLine($"ИТОГО: {total:N2} ₽");
    }

    private static void RemoveFromCart()
    {
        if (Cart.Count == 0)
        {
            Console.WriteLine("Корзина пуста.");
            return;
        }

        ShowCart();
        Console.Write("Введите ID товара для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID должен быть числом.");
            return;
        }

        CartItem? item = Cart.FirstOrDefault(cartItem => cartItem.Product.Id == id);
        if (item is null)
        {
            Console.WriteLine("Такого товара нет в корзине.");
            return;
        }

        Cart.Remove(item);
        Console.WriteLine("Товар удалён из корзины.");
    }

    private static void Checkout(string customerName)
    {
        if (Cart.Count == 0)
        {
            Console.WriteLine("Нельзя оформить пустую корзину.");
            return;
        }

        ShowCart();
        Console.Write("Введите адрес доставки: ");
        string address = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(address))
        {
            Console.WriteLine("Адрес доставки не может быть пустым.");
            return;
        }

        Console.WriteLine("Способ оплаты:");
        Console.WriteLine("1. При получении");
        Console.WriteLine("2. Банковская карта (демо-режим)");
        Console.Write("Ваш выбор: ");
        string payment = Console.ReadLine() switch
        {
            "1" => "При получении",
            "2" => "Банковская карта (демо-режим)",
            _ => ""
        };

        if (payment == "")
        {
            Console.WriteLine("Способ оплаты не выбран. Заказ не создан.");
            return;
        }

        decimal total = Cart.Sum(item => item.Product.Price * item.Quantity);
        var orderItems = Cart.Select(item => new CartItem(item.Product, item.Quantity)).ToList();

        foreach (CartItem item in Cart)
            item.Product.Stock -= item.Quantity;

        var order = new Order(nextOrderId++, customerName, address, payment, orderItems, total, DateTime.Now);
        Orders.Add(order);
        Cart.Clear();

        Console.WriteLine();
        Console.WriteLine($"Заказ №{order.Id} успешно оформлен!");
        Console.WriteLine($"Сумма: {order.Total:N2} ₽");
        Console.WriteLine("Статус: Принят в обработку");
    }

    private static void ShowOrders(string customerName)
    {
        List<Order> customerOrders = Orders
            .Where(order => order.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (customerOrders.Count == 0)
        {
            Console.WriteLine("У вас пока нет оформленных заказов.");
            return;
        }

        foreach (Order order in customerOrders)
        {
            Console.WriteLine();
            Console.WriteLine($"Заказ №{order.Id} от {order.CreatedAt:g}");
            Console.WriteLine($"Адрес: {order.Address}");
            Console.WriteLine($"Оплата: {order.PaymentMethod}");
            Console.WriteLine($"Сумма: {order.Total:N2} ₽");
            Console.WriteLine("Товары:");
            foreach (CartItem item in order.Items)
                Console.WriteLine($"- {item.Product.Name} × {item.Quantity}");
            Console.WriteLine("Статус: Принят в обработку");
        }
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}

internal class Product(int id, string name, string category, decimal price, int stock)
{
    public int Id { get; } = id;
    public string Name { get; } = name;
    public string Category { get; } = category;
    public decimal Price { get; } = price;
    public int Stock { get; set; } = stock;
}

internal class CartItem(Product product, int quantity)
{
    public Product Product { get; } = product;
    public int Quantity { get; set; } = quantity;
}

internal class Order(int id, string customerName, string address, string paymentMethod,
    List<CartItem> items, decimal total, DateTime createdAt)
{
    public int Id { get; } = id;
    public string CustomerName { get; } = customerName;
    public string Address { get; } = address;
    public string PaymentMethod { get; } = paymentMethod;
    public List<CartItem> Items { get; } = items;
    public decimal Total { get; } = total;
    public DateTime CreatedAt { get; } = createdAt;
}
