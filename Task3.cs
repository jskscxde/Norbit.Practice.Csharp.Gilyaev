using System;

namespace Norbit.Practice.Csharp.Gilyaev
{
    public class Product
    {
        public string ProductName { get; set; }
        public string ProductManufacturer { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductExpirationDate { get; set; }
        public DateOnly ProductManufacturingDate { get; set; }

        public Product(
            string name,
            string manufacturer,
            decimal price,
            int expirationDate,
            DateOnly manufacturingDate)
        {
            ProductName = name;
            ProductManufacturer = manufacturer;
            ProductPrice = price;
            ProductExpirationDate = expirationDate;
            ProductManufacturingDate = manufacturingDate;
        }

        public override string ToString()
        {
            return $" Наименование = {ProductName}\n" +
                   $" Производитель = {ProductManufacturer}\n" +
                   $" Цена = {ProductPrice} руб.\n" +
                   $" Срок годности = {ProductExpirationDate} дней\n" +
                   $" Дата производства = {ProductManufacturingDate}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Введите наименование товара: ");
            string name = Console.ReadLine();

            Console.Write("Введите производителя товара: ");
            string manufacturer = Console.ReadLine();

            Console.Write("Введите цену товара: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Введите срок годности товара (кол-во дней): ");
            int expirationDate = int.Parse(Console.ReadLine());

            Console.Write("Введите дату изготовления товара (дд.мм.гггг): ");
            DateOnly manufacturingDate = DateOnly.Parse(Console.ReadLine());

            Product product = new Product(
                name,
                manufacturer,
                price,
                expirationDate,
                manufacturingDate);

            Console.WriteLine("\nИнформация о товаре:");
            Console.WriteLine(product.ToString());
        }
    }
}