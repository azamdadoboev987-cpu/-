Console.WriteLine("Введите цену ");
decimal price = decimal.Parse(Console.ReadLine());
Console.WriteLine("Введите количество ");
decimal count = decimal.Parse(Console.ReadLine());
Console.WriteLine("Способ оплаты 1-наличными 2-Картой");
int pay =int.Parse(Console.ReadLine());
decimal total = price * count;
decimal to_pay = 0m;
string payment = "";
decimal discount = 0m;
if (total > 500)
{
    discount = total * 0.1m;
    to_pay = total - discount;

}
switch (pay)
{
    case 1:
        payment = "CASH";
        break;
    default:
        payment="CARD";
        break;
}

Console.WriteLine("-----------Чек-------");
Console.WriteLine($"Price {price}");
Console.WriteLine($"Count: {count}");
Console.WriteLine($"Pay with (1 or 2):{pay}");
Console.WriteLine($"Total: {total}");
Console.WriteLine($"Discount: {discount}");
Console.WriteLine($"To pay: {to_pay}");
Console.WriteLine($"Payment {payment}");
Console.WriteLine("---------------------");

